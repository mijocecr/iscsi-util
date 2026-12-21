using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using ISCSI_Util.Helpers;
using Xunit;

namespace ISCSI_Util.Tests;

/// <summary>
/// The loading dialogs and the startup window must keep painting while
/// environment probes and journalctl run. These tests simulate a single-
/// threaded Avalonia dispatcher and verify that the work stays on a worker.
/// </summary>
public class UiThreadResponsivenessTests
{
    [Fact]
    public void EnvironmentProbeRunsOffTheCallerContext()
    {
        RunOnPump(() => EnvironmentProbesAsync.InspectIscsiAsync(() =>
        {
            Thread.Sleep(150);
            return new IscsiEnvironment.Probe(
                false, false, false, false, false, false, false);
        }));
    }

    [Fact]
    public void SudoProbeRunsOffTheCallerContext()
    {
        RunOnPump(() => EnvironmentProbesAsync.CurrentUserHasSudoAsync(() =>
        {
            Thread.Sleep(150);
            return false;
        }));
    }

    [Fact]
    public void SystemLogReaderRunsOffTheCallerContext()
    {
        RunOnPump(() => LogReader.ReadSystemLogAsync(async () =>
        {
            await Task.Delay(150);
            return "journal line";
        }));
    }

    private static void RunOnPump(Func<Task> start)
    {
        var context = new PumpSynchronizationContext();
        Exception? failure = null;
        bool heartbeatSeenDuringWork = false;

        var uiThread = new Thread(() =>
        {
            try
            {
                SynchronizationContext.SetSynchronizationContext(context);

                var task = start();

                using var heartbeat = new CancellationTokenSource();
                var heartbeatThread = new Thread(() =>
                {
                    while (!heartbeat.IsCancellationRequested)
                    {
                        // Heartbeats are test infrastructure, not app work.
                        context.PostHeartbeat();
                        Thread.Sleep(1);
                    }
                });
                heartbeatThread.Start();

                while (!task.IsCompleted)
                {
                    context.PumpOne(TimeSpan.FromMilliseconds(5));
                    if (!task.IsCompleted && context.Heartbeats > 0)
                    {
                        heartbeatSeenDuringWork = true;
                    }
                }

                heartbeat.Cancel();
                heartbeatThread.Join();
                context.Drain();
                task.GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                failure = ex;
            }
        });

        uiThread.Start();
        Assert.True(uiThread.Join(TimeSpan.FromSeconds(60)), "Caller thread was blocked.");
        Assert.Null(failure);
        Assert.True(heartbeatSeenDuringWork, "The caller's dispatcher was frozen during work.");
        Assert.True(context.Posts == 0, "Work was marshalled back to the caller's UI context.");
    }

    /// <summary>
    /// Minimal single-threaded dispatcher: callbacks are queued and only run
    /// when PumpOne/Drain is called on the owning thread.
    /// </summary>
    private sealed class PumpSynchronizationContext : SynchronizationContext
    {
        private readonly BlockingCollection<(SendOrPostCallback Callback, object? State)> _queue = new();
        private int _heartbeats;
        private int _posts;

        public int Heartbeats => Volatile.Read(ref _heartbeats);

        public int Posts => Volatile.Read(ref _posts);

        public void RegisterHeartbeat() => Interlocked.Increment(ref _heartbeats);

        public void PostHeartbeat() => _queue.Add((_ => RegisterHeartbeat(), null));

        public override void Post(SendOrPostCallback d, object? state)
        {
            Interlocked.Increment(ref _posts);
            _queue.Add((d, state));
        }

        public void PumpOne(TimeSpan timeout)
        {
            if (_queue.TryTake(out var work, (int)timeout.TotalMilliseconds))
            {
                work.Callback(work.State);
            }
        }

        public void Drain()
        {
            while (_queue.TryTake(out var work))
            {
                work.Callback(work.State);
            }
        }
    }
}
