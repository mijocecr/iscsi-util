---

🌐  English | [Español](assets/readme-es.md)

---

<img width="630" height="738" alt="Captura de pantalla_20261201_175051" src="https://github.com/user-attachments/assets/dcf7d566-321e-429f-bfa3-91dcaf2e9297" />

---

# iSCSI‑Util

[![Release](https://img.shields.io/github/v/release/mijocecr/iscsi-util?label=release)](https://github.com/mijocecr/iscsi-util/releases/latest)
[![AUR](https://img.shields.io/aur/version/iscsi-util-bin?label=AUR)](https://aur.archlinux.org/packages/iscsi-util-bin)
[![CI](https://github.com/mijocecr/iscsi-util/actions/workflows/ci.yml/badge.svg)](https://github.com/mijocecr/iscsi-util/actions/workflows/ci.yml)
[![License](https://img.shields.io/github/license/mijocecr/iscsi-util)](LICENSE)

ISCSI -> (Internet Small Computer System Interface)

iSCSI‑Util is a graphical application designed to simplify the management of iSCSI connections on Linux systems.  
It provides a clear and accessible interface for discovering storage targets, establishing sessions, configuring authentication, and reviewing system activity, without requiring direct interaction with command‑line tools.

The goal of the project is to offer a reliable, easy‑to‑use utility that helps administrators and advanced users work with iSCSI in a more intuitive and organized way.

---

## Manuals

- [User manual (English, PDF)](docs/ISCSI-Util-Manual-EN.pdf)
- [Manual de uso (Español, PDF)](docs/ISCSI-Util-Manual.pdf)

---

## Purpose

iSCSI‑Util was created to address a common need: managing iSCSI targets and sessions in a way that is both straightforward and visually structured.  
While the underlying iSCSI tools are powerful, they can be difficult to use efficiently in day‑to‑day workflows.  
This application presents those capabilities through a modern interface that focuses on clarity, safety, and ease of use.

---

## Key Features

- **Target Discovery**  
  Detect available iSCSI targets on a remote server using a guided workflow.

- **Session Management**  
  Connect to and disconnect from targets with clear status information and confirmation steps.

- **Multi‑LUN Support**  
  Targets that expose several logical units are shown as a target with independent LUN children, each with its own device, filesystem, mount point and size.

- **Per‑LUN Actions**
  Select a specific LUN in the Targets panel and connect, mount, initialize, or enable autostart for that LUN without affecting the others.

- **Hot LUN Rescan**  
  Detect newly exposed LUNs or capacity changes without restarting the iSCSI session or unmounting volumes. Mounted ext2/3/4, XFS and Btrfs filesystems are expanded online when the underlying device grows.

- **Safe Boot Persistence**  
  Generate fstab and systemd entries with `_netdev`, `nofail` and `x-systemd.requires=iscsid.service` so a boot without network storage does not block the system.

- **Authentication Configuration**  
  Set up CHAP and Mutual CHAP credentials on a per‑target basis, with a dedicated overview panel for reviewing all stored configurations.

- **System Information and Logs**  
  View relevant log entries and service information to assist with troubleshooting and monitoring.

- **Disk Initialization**  
  Prepare newly attached iSCSI disks through a controlled and clearly documented process.

- **Persistent Configuration**  
  Store per‑target settings in a structured JSON format, allowing the application to remember and reuse configurations.

- **Modern Cross‑Platform Interface**  
  Built with Avalonia, providing a consistent experience across Linux environments.

---

## Installation

Pre‑built packages and release archives are available on the project’s GitHub page:

**https://github.com/mijocecr/iscsi-util/releases**

Download the latest release, extract the contents, and run the application directly.

AUR (Arch Linux / Manjaro / EndeavourOS)
iSCSI‑Util is available in the Arch User Repository.

Install with yay:
```bash
yay -S iscsi-util-bin
```
Install with paru:
```bash
paru -S iscsi-util-bin
```
Manual AUR clone:

```bash
git clone https://aur.archlinux.org/iscsi-util-bin.git
cd iscsi-util-bin
makepkg -si
```

---

## Running iSCSI‑Util

### From source:
```bash
git clone https://github.com/mijocecr/iscsi-util.git
cd iscsi-util
dotnet run
```

---

## Requirements

To function correctly, iSCSI‑Util requires:

- A Linux system with `open-iscsi` installed  
- `systemd` for managing the iSCSI service  
- Administrative privileges for certain operations (such as connecting to targets or initializing disks)

---

## Usage Overview

iSCSI‑Util is organized into several sections, each focused on a specific aspect of iSCSI management:

- **Status** —  Review system‑level information, iSCSI service state, and overall health.
- **Targets** — Discover and review available iSCSI targets.  
- **Sessions** — Monitor active connections and their status.  
- **Configuration** — Manage authentication and advanced options.  
- **Logs** — Inspect relevant system messages.  


Each section is designed to guide the user through the required steps with clear labels, structured layouts, and informative messages.

---

## Changelog

See [CHANGELOG.md](CHANGELOG.md) for the changes in each release.

---

## Contributing

Contributions, suggestions, and issue reports are welcome.  
Please use the GitHub issue tracker or submit a pull request to participate in the project’s development.

---

## License

iSCSI‑Util is distributed under the **MIT License**, allowing free use, modification, and distribution.

---
Project Status
---

iSCSI‑Util is stable, safe, and suitable for production use in home servers, homelabs, and small office environments. 
It focuses on reliability and does not modify any ISCSI settings outside the user’s explicit actions.


---

<img width="1376" height="768" alt="image" src="https://github.com/user-attachments/assets/f28ea584-7eff-4bfe-a962-ee7d6ed9e68f" />


---

Youtube Video
---
**https://youtu.be/y89rcjFPikw**
