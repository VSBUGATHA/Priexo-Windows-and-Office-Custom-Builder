<div align="center">

# Priexo Windows and Office Custom Builder

**One sleek, portable Windows powerhouse combining [`Priexo-Custom-WinISOBuilder`](https://github.com/VSBUGATHA/Priexo-Custom-WinISOBuilder) and [`Priexo-OfficeCustomBuilder`](https://github.com/VSBUGATHA/Priexo-OfficeCustomBuilder) — styled with the modern dark aesthetic of [`Cleany`](https://github.com/VSBUGATHA/Cleany).**

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%2F%2011%20(x64)-6EDC9C?style=flat-square&labelColor=18181B)](https://github.com/VSBUGATHA/Priexo-Windows-and-Office-Custom-Builder/releases)
[![Size](https://img.shields.io/badge/Portable%20EXE-~3.3%20MB-EC4899?style=flat-square&labelColor=18181B)](https://github.com/VSBUGATHA/Priexo-Windows-and-Office-Custom-Builder/releases)
[![UI Theme](https://img.shields.io/badge/Theme-Cleany%20Dark%20UI-FACC15?style=flat-square&labelColor=18181B)](https://github.com/VSBUGATHA/Cleany)
[![Zero Modifications](https://img.shields.io/badge/Core%20Apps-100%25%20Unmodified%20Embedded-6EDC9C?style=flat-square&labelColor=18181B)](#zero-modification-architecture)

[**Download Latest Release (v1.0.0)**](https://github.com/VSBUGATHA/Priexo-Windows-and-Office-Custom-Builder/releases/tag/v1.0.0)

</div>

---

## Why This App Stands Out

- **Two Full Builders in One Single Portable `.exe` (~3.3 MB)** — No installer, no extra DLLs, no external runtime setup. Just launch and switch seamlessly between **Custom Windows Builder** (left tab) and **Office Custom Builder** (right tab).
- **Cleany-Inspired Dark Desktop UI** — Crafted directly from Cleany's obsidian palette (`#111113` canvas, `#18181B` cards, `#222226` elevated surfaces, `#0D0D10` console/inputs, `#6EDC9C` mint accents, `#F2C14E` warning highlights), rounded Windows 11 corners, custom caption buttons (`—`, `□`, `×`), and Cleany's signature pink/yellow pill navigation tabs (`#EC4899` active / `#FACC15` inactive).
- **Zero-Modification Integrity** — Both original applications are embedded **byte-for-byte unmodified** inside the host executable (verified by SHA-256). No decompilation, no logic patches, no regression risk.
- **Non-Destructive Runtime Dark Theme** — Live WinForms controls (including `ComboBox`es, `ProgressBar`s, disabled buttons, and `TabControl` wizard pills) are dynamically themed at runtime without altering a single byte of either embedded app.
- **Instant Multitasking Between Tabs** — Click either top pill tab or press **`Ctrl+Tab`** / **`Ctrl+Shift+Tab`** to switch instantly without interrupting background work.
- **Safe Close Protection** — Closing the combined window forwards `FormClosing` to both embedded forms, preserving the original build-in-progress confirmation prompt and clean cancellation.
- **Self-Contained Engines Included** — All original embedded tools (`oscdimg.exe`, Microsoft ODT `odt_setup.exe.gz`, and the classic `iso_wizard.exe.gz` wizard) remain fully intact and load seamlessly from their respective assemblies.
- **Fast Startup & DPI-Aware** — Compiles as a native `x64` `.NET Framework 4.x` GUI executable with `requireAdministrator` elevation ready for Windows drive capture and ISO building.

---

## Screenshots

### 1. Custom Windows Builder (Left Tab)
Capture a customized Windows drive (OS + installed apps), compress it with **Fast Capture -> Ultra ESD**, and build a bootable **BIOS/UEFI ISO** with live `oscdimg.exe` detection, progress bar, and deep-obsidian activity log.

<p align="center">
  <img src="screenshots/custom-windows-builder.png" alt="Custom Windows Builder tab in Cleany dark theme" width="900" />
</p>

### 2. Office Custom Builder — Step 1: Mode (Right Tab)
Choose between **Direct Installation**, **Custom Offline Installation ISO** (with the classic `Setup.exe` tree wizard), or **M365 Online Installer (Custom)** — powered by a built-in self-contained deployment engine.

<p align="center">
  <img src="screenshots/office-1-mode.png" alt="Office Custom Builder - 1. Mode" width="900" />
</p>

### 3. Office Custom Builder — Step 2: Office Version & Options
Pick your **Office Product / Edition**, **Architecture** (`x64` / `x86`), **Language**, and **Update Channel** with live ProductID preview and crisp custom dark dropdowns.

<p align="center">
  <img src="screenshots/office-2-version.png" alt="Office Custom Builder - 2. Office Version" width="900" />
</p>

### 4. Office Custom Builder — Step 3: Select Apps
Use one-click presets or individually toggle **Word, Excel, PowerPoint, Access, Outlook (Classic/New), OneNote, Publisher, Teams, OneDrive, Groove, and Lync** with an instant included/excluded summary.

<p align="center">
  <img src="screenshots/office-3-select-apps.png" alt="Office Custom Builder - 3. Select Apps" width="900" />
</p>

### 5. Office Custom Builder — Step 4: Review & Create Offline ISO
Review your configuration, set the output ISO path & volume label, preview the generated XML, toggle auto cleanup / mount verification / open folder, and build directly inside the integrated dark console.

<p align="center">
  <img src="screenshots/office-4-create-iso.png" alt="Office Custom Builder - 4. Create ISO" width="900" />
</p>

---

## Zero-Modification Architecture

| Component | Details | SHA-256 |
|---|---|---|
| **`PriexoCustomWinISOBuilder.exe`** | Embedded verbatim (`198,144` bytes, `oscdimg.exe` intact) | `467332D2076A3B12999BC62357F078CFB173078CD355C4035E04603EAE46A6C3` |
| **`Priexo OfficeCustomBuilder.exe`** | Embedded verbatim (`3,153,408` bytes, `odt_setup.exe.gz` & `iso_wizard.exe.gz` intact) | `1506ACDF5F88D8CCE9962204BF4E22D4DD50B578D9518DABCBBB720B74207B1A` |
| **`Priexo Windows and Office Custom Builder.exe`** | Combined `x64` release (`3,387,392` bytes, Cleany dark shell) | `BB192F8622E1485C94772D56D4A1ED18A74BD3B2DD4AC38661C77E87CB4A9F2D` |

---

## Usage

1. Download **`Priexo Windows and Office Custom Builder.exe`** from the [**Releases page**](https://github.com/VSBUGATHA/Priexo-Windows-and-Office-Custom-Builder/releases/tag/v1.0.0).
2. Run it on **Windows 10 / 11 (x64)** — accept the **Administrator (UAC)** prompt required for Windows ISO capture and deployment.
3. Switch between **Custom Windows Builder** (left pill tab) and **Office Custom Builder** (right pill tab) via mouse click or **`Ctrl+Tab`**.

---

## Build From Source

Requires Windows with the built-in 64-bit `.NET Framework 4.x` C# compiler (`csc.exe`) and the two original unmodified executables:

```powershell
.\build.ps1 `
  -WinIsoBuilderExe "D:\SOFTWARES\PRIEXO\PriexoCustomWinISOBuilder.exe" `
  -OfficeCustomBuilderExe "D:\SOFTWARES\PRIEXO\Priexo OfficeCustomBuilder.exe"
```

---

## Credits

- [`Priexo-Custom-WinISOBuilder`](https://github.com/VSBUGATHA/Priexo-Custom-WinISOBuilder)
- [`Priexo-OfficeCustomBuilder`](https://github.com/VSBUGATHA/Priexo-OfficeCustomBuilder)
- [`Cleany`](https://github.com/VSBUGATHA/Cleany) — UI design system, color palette, typography, and window chrome inspiration
