## What's new / 更新内容

- Windows 10 compatibility: x64 platform baseline 1809 (build 17763); verified on Windows 10 Enterprise 2004 (19041.508).
- Use native title bars, solid popup/group surfaces and system window corners on Windows 10. Windows 11 retains its visual effects.
- Installer checks the correct registry view before evaluating the OS requirement.
- Retains every v1.1.9 improvement: optional gap filling, larger layout previews, system-following transparency on Windows 11, settings-window size persistence and smooth held-drag restoration with title-bar grip preservation.

- 新增 Windows 10 兼容支持，修复低版本 Windows 10 安装失败；最低目标 1809（17763），已在企业版 2004（19041.508）实测通过。
- 保留 v1.1.9 全部功能；Windows 10 使用系统标题栏、纯色背景和原生边框降级。

**Requirements:** Windows 10 1809 or later, x64 (including Windows 11). Other older Windows 10 builds have not all been manually tested. Microsoft's support lifecycle varies by Windows edition; use a supported OS where possible.

**Downloads:** MSI, portable ZIP and SHA256SUMS.txt. These are unsigned community fork builds, not the upstream Microsoft Store edition.

The binaries are byte-for-byte the packages from the [successful compatibility build](https://github.com/CoderLeoX/EnhancedSnap/actions/runs/48760187619) that passed manual Windows 10 testing, renamed for the general Windows x64 release. Windows 11 v1.1.9 was manually validated, and 1.1.10 retains its interaction code.
