# Security Policy

## Supported versions

Security fixes are applied to the latest release. Please make sure you are
running the most recent version before reporting an issue.

## Reporting a vulnerability

**Do not open a public issue for security problems.**

Use GitHub's private vulnerability reporting:
<https://github.com/mijocecr/iscsi-util/security/advisories/new>

Include:

- The affected version and distribution.
- A description of the problem and its impact.
- Steps to reproduce, if possible.
- Any relevant logs, with secrets removed.

You will receive an acknowledgement as soon as possible. Please allow time for
a fix to be prepared and released before disclosing the issue publicly.

## Scope

iSCSI-Util configures the iSCSI initiator and runs privileged `iscsiadm`
commands through `sudo`. Reports about the following are especially relevant:

- Command injection or argument injection in privileged operations.
- Leakage of CHAP credentials or secrets in logs, UI or files.
- Unsafe handling of `iscsid` configuration or persistent mounts.
- Operations that could disconnect storage without confirmation.
