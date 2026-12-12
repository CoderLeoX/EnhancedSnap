## What's new / 更新内容

- **In-app updates:** Settings → Updates includes manual checking, optional automatic check-and-notify, and optional check-and-download. Manual-only is the default.
- **Verified downloads:** applicable MSI packages are size-checked and SHA-256-verified, and are launched through regular Windows Installer after your confirmation. The elevated engine checks and notifies only; portable and Store installations use their own update routes. Unsigned installers are never silently installed.
- **Windows 10/11 copy:** unified interface text in all three languages and updated the README, usage and privacy information. The original upstream project is credited separately.
- Preserves all v1.1.10 enhancements, including Windows 10 compatibility and the Win11-specific visual effects.

- 新增应用内更新：仅手动、检查并通知、检查并下载；默认仅手动。
- 下载的安装包经过 SHA-256 验证，用户确认后使用正常的 Windows 安装流程，不静默安装未签名的程序。
- 统一 Windows 10 / 11 界面文案，维护三语言 README、使用文档和隐私说明，保留原项目署名。

**Requirements:** Windows 10 1809 (build 17763) or later, x64, including Windows 11. Windows 10 2004 was previously manually tested; other older builds are compatibility targets.

**Downloads:** MSI, portable ZIP and SHA256SUMS.txt. These are unsigned community-fork builds, not the original Microsoft Store edition. SHA-256 verifies integrity, not publisher identity.

The exact preview packages from [Windows CI run 48773079661](https://github.com/CoderLeoX/EnhancedSnap/actions/runs/48773079661) passed the Windows build, all 236 unit tests and checksum verification. The preview was also manually accepted; a subsequent newer release is needed for an end-to-end live upgrade exercise.
