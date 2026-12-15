# Enhanced Snap 1.1.15 (Windows 10/11 x64)

## What's new / 更新内容

- In-app update now offers **Download and install**, with progress and verification, including when Windows Settings runs under an administrator token. It uses a protected administrator-only cache for explicit elevated downloads.
- No elevated background downloads, no silent installation, no change to UAC or Windows security prompts. MSI file size and SHA-256 are verified, and the installer is opened for user confirmation.
- Better detection of MSI installations; the release page remains an optional fallback for portable or unsupported installations.
- Retains the v1.1.14 layout changes and the Windows 10 1809+ / Windows 11 x64 compatibility target.

- 应用内更新新增「下载并安装」和进度显示，适配管理员权限环境下的手动更新。
- 管理员手动更新使用受保护的安装包缓存，仍校验大小及 SHA-256，不修改 UAC 或绕过 Windows 安全确认。
- 改进 MSI 安装类型识别；保留发布页作为备用入口，并保留 1.1.14 的全部布局更新。

The installer is unsigned; Windows may ask you to confirm its publisher. This community fork retains the original MIT license and upstream attribution. Download the MSI or portable ZIP and verify against SHA256SUMS.txt.
