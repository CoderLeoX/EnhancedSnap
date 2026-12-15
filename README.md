<h1 align="center">Enhanced Snap · Community Fork</h1>

<p align="center">Custom window layouts, snap groups, even spacing and optional in-app updates for Windows 10 and 11.</p>

> **Unofficial community fork maintained by [CoderLeoX](https://github.com/CoderLeoX).** Original project: [VikaKumaChR/EnhancedSnap](https://github.com/VikaKumaChR/EnhancedSnap), created by VikaKumaChR and the upstream contributors. This fork is not an official upstream release and is not affiliated with or endorsed by the upstream maintainers or Microsoft. Original names and assets are retained for identification; their ownership is not claimed by this fork.

<p align="center"><a href="https://github.com/CoderLeoX/EnhancedSnap/releases/latest">Download</a> · <a href="#install">Install</a> · <a href="#quick-start">Quick start</a> · <a href="#updates">Updates</a> · <a href="#documentation">Documentation</a> · <a href="CHANGELOG.md">Changelog</a> · <a href="README.zh-TW.md">正體中文</a> · <a href="README.zh-CN.md">简体中文</a></p>

---

## Changes in this fork

- **In-app updates (v1.1.11+):** check for the latest stable GitHub release, or opt in to automatic checking and downloads. MSI installation always requires confirmation.
- **Optional gap filling:** turn off **Fill empty zones when dragging** in General to keep empty snap-group zones from capturing a dragged window.
- **Larger top snap bar:** clearer 104 × 64 effective-pixel layout previews on typical landscape screens, a single gallery without category tabs, and DPI-aware scaling.
- **System-following transparency:** on Windows 11, the top snap bar respects the Windows transparency setting. Windows 10 uses a solid background.
- **Remember settings-window size:** resizing and reopening Settings preserves its last normal size.
- **Natural unsnapping:** restore the pre-snap size during the same held drag; preserve the title-bar grip and avoid repeated resizing or flicker.
- **One Windows 10/11 build:** a single x64 installer and portable ZIP. The Windows 10 compatibility appearance uses the system title bar, solid surfaces and native corners.

## Why

Windows Snap makes arranging windows easy, but its built-in layouts and spacing leave limited room for customization. Enhanced Snap keeps familiar drag-to-edge and drag-to-top gestures while adding custom layouts for different displays, gap control and snap groups. Windows 11 retains rounded corners and system-following effects; Windows 10 uses compatible system borders and solid surfaces.

## Replaces Windows Snap

With **Replace Windows Snap** enabled, Enhanced Snap takes over window snapping and gives it back the moment
Enhanced Snap is paused, quits or is uninstalled (after a crash, on its next start). Windows that Windows Snap already
arranged become Enhanced Snap groups.

The visual comparisons below describe Windows 11; Windows 10 uses the compatibility appearance.

| Windows Snap | Enhanced Snap |
| --- | --- |
| Snap layouts on the maximize button and <kbd>Win</kbd> + <kbd>Z</kbd> | The same flyout, with Windows' layouts and **snap suggestions** in Windows' own look, plus a full-size preview of the zone you point at; **the same sets as the snap bar** |
| Drag to a side, a corner or the top; the snap bar | The same gestures, and windows **keep their rounded corners and spacing**; near the top the snap bar peeks, and slides all the way down when the pointer reaches the top centre |
| The snap bar always offers the same few layouts | **Your own layouts in the snap layout menu**: Default, Top and bottom and a Custom set of up to 12; all enabled layouts appear directly in the top bar, preferred set first. Default and Top and bottom can be turned off independently. The preferred-group selector appears only when multiple groups are available. The maximize-button flyout retains tabs |
| Snap Assist | Live thumbnails in the remaining zones; mouse or keyboard |
| Snap groups in taskbar previews, <kbd>Alt</kbd> + <kbd>Tab</kbd> and Task View | The same **Group \| …** entries — peek from the taskbar, click to bring the group back, **X closes all its windows** — listed first when you switch from one of its windows |
| A group's empty zone stays empty until Snap Assist runs again | **Drag any window into the empty space** to join the group (optional; disable in General) |
| A divider on the seam between two windows | An acrylic divider on **every gap**, and no window is squeezed below its minimum size |
| Snaps apps running as administrator | The same, after one prompt (installer and ZIP versions) |
| Square corners, edge to edge | An Edge-style **frame behind each group** in Mica, Mica Alt, Acrylic or a solid color |

## More than Windows Snap

- **Spacing you set** – between windows and around the screen edges, scaled for each monitor's DPI; every window's
  visible frame lands on its zone to the pixel.
- **Layouts for each monitor** – 14 templates, from halves and thirds to a center focus for ultrawide screens and rows
  for portrait ones, plus your own columns and rows.
- **Zones on demand** – hold <kbd>Shift</kbd> while dragging to see every zone; add <kbd>Ctrl</kbd> to span several.
- **Keyboard** – <kbd>Win</kbd> + arrow keys move a window between zones and across monitors; <kbd>Win</kbd> +
  <kbd>↑</kbd> fills the screen *with* rounded corners (press again to maximize).
- **Live** – change the spacing or a layout and snapped windows re-flow at once; they stay in their zones when the
  resolution, taskbar or monitors change.
- **Restore on unsnap** – drag a snapped window out and it gets its original size back.
- **Lightweight by design** – snapping is event-driven. Optional automatic update checks run about once a day.
- **Private** – no telemetry. Only the optional GitHub update feature connects to the network.
- **Excluded apps**, **launch at sign-in**, **English / 繁體中文 / 简体中文**.

## Install

Requires Windows 10 1809 (build 17763) or later, x64, including Windows 11. Windows 10 2004 was manually tested; other older builds are compatibility targets, not a guarantee of testing. On Windows 10, the app uses the system title bar, solid surfaces and native window corners.

- **[This fork's GitHub Releases](https://github.com/CoderLeoX/EnhancedSnap/releases/latest)**: Windows 10/11 x64 MSI and portable ZIP, with SHA-256 checksums.
- **Original upstream edition:** [upstream releases](https://github.com/VikaKumaChR/EnhancedSnap/releases/latest) or [Microsoft Store](https://apps.microsoft.com/detail/9p14s84633ll?mode=direct). The Store listing belongs to the original project, not this fork.

<details>
<summary>Why Windows may warn about a GitHub download, and how to check one</summary>

The GitHub downloads are not code-signed yet, so Microsoft Edge may say the file *isn't commonly downloaded*, Chrome
may call it uncommon, Windows may show *Windows protected your PC* with an unknown publisher, and Smart App Control,
if it is on, may block the app. That means Windows doesn't know the file yet, not that anything was found in it.

Before you open it, run `Get-FileHash .\EnhancedSnap-<version>-x64.msi` in PowerShell in your Downloads folder. The
hash must match the SHA-256 shown next to the file on the release page and its line in `SHA256SUMS.txt`; if it
doesn't, delete the file. Smart App Control has no per-app exception: if it blocks the app, use the original upstream Store version.
More in [code signing](docs/CODE_SIGNING.md).

</details>

## Updates

In **Settings → Updates**, select **Check for updates** for the latest stable release of this fork, or choose a mode:

| Mode | Behavior |
| --- | --- |
| Manual only (default) | No background update requests. Check whenever you want. |
| Check and notify | Checks about once a day and notifies you if a newer version is available. |
| Check and download | Also downloads the matching MSI in the background when running without administrator rights. |

MSI downloads are size- and SHA-256-verified, and installation still requires your confirmation in Windows Installer. No silent installation of unsigned packages. An elevated engine only checks and notifies; an explicit Download and install action in Settings uses an administrator-only cache if necessary. Portable users download a new ZIP from Releases, and the original Store edition updates through the Store.

## Quick start

1. Install the MSI, or extract the portable ZIP and run `EnhancedSnap.exe`.
2. In **General**, enable **Replace Windows Snap** and **Snap layouts at the top of the screen**.
3. Drag a window to the top edge, then drop it onto a zone. In **Layouts**, choose the templates that appear in the menu.

## Documentation

- **Using it**: [usage](docs/USAGE.md) (the basics, shortcuts, settings and logs) ·
  [known limitations](docs/LIMITATIONS.md) · [privacy](PRIVACY.md)
- **How it works**: [design](docs/DESIGN.md) · [energy and rendering](docs/ENERGY.md) ·
  [building from source](docs/BUILDING.md) · [code signing](docs/CODE_SIGNING.md)
- **What's next**: [roadmap](docs/ROADMAP.md) · [changelog](CHANGELOG.md)

## License and contributors

The original [MIT License](LICENSE) and copyright notice are preserved; third-party components retain their respective licenses ([notices](THIRD-PARTY-NOTICES.md)). Credit for the original project and its inherited code and assets belongs to its [upstream contributors](https://github.com/VikaKumaChR/EnhancedSnap/graphs/contributors). Fork-specific changes are tracked in the repository history and changelog.
