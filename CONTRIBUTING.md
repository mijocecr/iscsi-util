# Contributing to iSCSI-Util

Thanks for your interest in improving iSCSI-Util. Bug reports, feature
suggestions and pull requests are welcome.

## Before you start

- Search existing issues to avoid duplicates.
- For large changes, open an issue first so the approach can be discussed.
- Test against a disposable iSCSI target or a lab SAN. Never disconnect
  production storage to try a change.

## Development setup

Requirements:

- .NET 10 SDK
- `open-iscsi` (`iscsiadm`, `iscsid`)
- A Linux desktop session for the GUI

Build and test:

```bash
dotnet build ISCSI-Util.sln -c Release
dotnet test ISCSI-Util.sln -c Release
```

Run from source:

```bash
dotnet run --project ISCSI-Util
```

## Pull requests

- Keep changes focused and explain the motivation in the description.
- Add or update tests when behavior changes.
- Make sure the build has no warnings and all tests pass.
- Follow the existing code style and keep user-facing text in English.
- Update `README.md` and `CHANGELOG.md` when a change is user-visible.

## Commit messages

Use short, imperative English subjects, for example:

```
Keep CHAP secrets out of captured command output
```

## Packaging

Release builds are produced with `scripts/build-release.sh`. The generated
`ISCSI-Util.tar.gz` is the source used by the AUR `iscsi-util-bin` package, so it
must keep `iscsi-util.desktop` and `iscsi-util.png` at its root.
