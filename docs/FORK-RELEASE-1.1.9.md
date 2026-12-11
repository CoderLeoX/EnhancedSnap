## What’s new / 更新内容

### English

- System-following transparency for the top snap bar, with an opaque fallback when Windows transparency effects are disabled.
- Settings remembers its last normal window size when closed and reopened.
- Dragging a window out of an Enhanced Snap layout restores its pre-snap size while the mouse button is still held. The window preserves the title-bar grip, avoids repeated resizing and continues the gesture.
- Retains the larger layout previews and the optional automatic gap filling from 1.1.3.

### 简体中文

- 顶部布局选择界面支持系统透明效果，关闭系统透明效果时使用不透明背景。
- 设置窗口关闭后重新打开，记忆上次的正常尺寸。
- 按住标题栏拖出布局时恢复贴靠前的窗口大小；改进鼠标横向和纵向抓取位置，避免闪烁和抖动。
- 保留更清晰的顶部布局及可关闭的自动补空位功能。

**Requirements:** Windows 11 x64, build 22000 or newer. Windows 10 compatibility is a separate experimental preview and is not part of this release.

**Downloads:** MSI installer, portable ZIP, SHA256SUMS.txt. These are unsigned community fork builds, not the upstream Microsoft Store version. Verify the checksums before installing.

The binaries are the exact artifacts from the [successful 1.1.9 preview workflow](https://github.com/CoderLeoX/EnhancedSnap/actions/runs/48755998530), with Windows build, unit tests and SHA-256 checks passed. The transparency, settings-size persistence and drag-to-restore interaction passed manual testing on Windows 11; behavior in other apps and environments may differ.
