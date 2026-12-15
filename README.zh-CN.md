<h1 align="center">Enhanced Snap · 社区分支</h1>

<p align="center">适用于 Windows 10 / 11 的窗口管理工具，支持自定义布局、贴靠组、均匀间距和可选的应用内更新。</p>

> **由 [CoderLeoX](https://github.com/CoderLeoX) 维护的非官方社区 Fork。** 原项目：[VikaKumaChR/EnhancedSnap](https://github.com/VikaKumaChR/EnhancedSnap)，由 VikaKumaChR 和原项目贡献者开发。本分支不是原项目的官方发布版，与原作者或 Microsoft 不存在隶属关系，也不代表其背书。保留原项目名称、图标等素材仅用于识别原项目，本分支不主张对其拥有权。

<p align="center"><a href="https://github.com/CoderLeoX/EnhancedSnap/releases/latest">下载</a> · <a href="#安装">安装</a> · <a href="#快速上手">快速上手</a> · <a href="#应用内更新">更新</a> · <a href="#文档">文档</a> · <a href="CHANGELOG.md">更新日志</a> · <a href="README.md">English</a> · <a href="README.zh-TW.md">正體中文</a></p>

---

## 本分支的改动

- **应用内更新（v1.1.11 起）**：支持手动检查 GitHub 最新正式版，也可开启自动检查和下载；MSI 安装仍需确认。
- **可关闭自动补空位**：在常规设置中关闭「拖动时自动补空位」，拖动窗口经过贴靠组空位时不再自动贴靠。
- **更清晰的顶部布局**：常见横屏下缩略图为 104 × 64 逻辑像素，统一展示布局、无需切换分类，并随 DPI 缩放。
- **顶部布局透明效果跟随系统**：在 Windows 11 上遵循系统的透明效果设置。Windows 10 使用纯色背景。
- **记忆设置窗口大小**：调整设置窗口后，下次打开恢复上次的正常窗口尺寸。
- **自然拖出布局**：按住标题栏拖动时恢复贴靠前尺寸，保持鼠标抓取位置，避免反复缩放和闪烁。
- **Windows 10 / 11 通用**：使用同一个 x64 安装包或免安装包。Windows 10 使用系统标题栏、纯色背景和原生窗口边框。

## 为什么需要它

Windows 自带贴靠方便，但内置布局和窗口间距的自定义空间有限。Enhanced Snap 保留熟悉的拖到边缘、拖到顶部操作，并为不同显示器提供自定义布局、间距和贴靠组。Windows 11 保留圆角和跟随系统的效果；Windows 10 使用兼容的系统边框和纯色背景。

## 替代 Windows 贴靠

开启「替代 Windows 贴靠」后，Enhanced Snap 会接手窗口贴靠；暂停、退出或卸载时会立即恢复（如果程序异常退出，下次启动时也会恢复）。
接手时，已经由 Windows 贴靠排列好的窗口会自动转为 Enhanced Snap 的贴靠组。

以下视觉效果对比以 Windows 11 为准，Windows 10 使用兼容外观。

| Windows 贴靠 | Enhanced Snap |
| :-: | :-: |
| 最大化按钮和 <kbd>Win</kbd>＋<kbd>Z</kbd> 的贴靠布局 | 同样的弹出菜单，提供 Windows 的布局和**贴靠建议**，外观与 Windows 一致；指针停在区域上时，还会在屏幕上预览窗口的实际位置；**与拖到顶部时的菜单使用同一组布局** |
| 拖动到侧边、角落或顶部；屏幕顶部的贴靠布局 | 同样的手势，窗口**保留圆角和间距**；窗口拖近顶部时，菜单先在顶部露出一截，指针到达顶部中央时再完全展开 |
| 屏幕顶部的贴靠布局总是只有固定几种 | **在贴靠布局菜单里放你自己的布局**：默认、上下分割，以及最多 12 个布局的自定义组合；顶部直接显示全部已启用布局，优先展示首选组合；可分别关闭默认和上下分割；仅在多个组合可用时显示优先组合选择，最大化按钮弹窗保留分类切换 |
| 贴靠助手 | 在剩余区域显示其他窗口的实时缩略图，可以用鼠标或键盘选择 |
| 任务栏预览、<kbd>Alt</kbd>＋<kbd>Tab</kbd> 和任务视图中的贴靠组 | 同样的 **组 \| …** 条目：可以从任务栏预览整组窗口，单击即可让整组回到前面，**点 X 会关闭组内的所有窗口**；从组内窗口切换时排在最前面 |
| 贴靠组中的空区域要等贴靠助手再次出现才能补上 | **把任意窗口拖到空位上**即可加入贴靠组（可在常规设置中关闭） |
| 两个窗口接缝上的分隔线 | **每个间隙**都有亚克力分隔条，任何窗口都不会被压到小于它的最小尺寸 |
| 可以贴靠以管理员身份运行的应用 | 同样可以，Windows 只询问一次（安装版和免安装版） |
| 直角、一个挨一个 | 每个贴靠组后方都有 Edge 风格的**底板**，可选云母、云母 Alt、亚克力或纯色 |

## 不只是 Windows 贴靠

- **间距由你设置**：窗口之间和屏幕边缘的距离都可以调整（按各显示器的 DPI 缩放），每个窗口的可见边框都会精确落在区域边界上。
- **每个显示器各自的布局**：14 种模板，从左右平分、三等分，到超宽屏的中央焦点和竖屏的上下平分，也可以自定义列和行。
- **需要时才显示区域**：拖动时按住 <kbd>Shift</kbd> 显示所有区域，再按住 <kbd>Ctrl</kbd> 可以跨越多个区域。
- **键盘**：<kbd>Win</kbd>＋方向键在区域之间（以及在显示器之间）移动窗口；<kbd>Win</kbd>＋<kbd>↑</kbd> 以**圆角填满**整个屏幕（再按一次才最大化）。
- **即时生效**：调整间距或布局时，已贴靠的窗口会立即重新排列；分辨率、任务栏或显示器变化时，窗口也会留在原来的区域。
- **取消贴靠时恢复大小**：把已贴靠的窗口拖出来，它会恢复原来的大小。
- **轻量设计**：窗口贴靠由事件驱动；可选的自动更新约每天检查一次。
- **注重隐私**：没有遥测；仅可选的 GitHub 更新功能会联网。
- **排除的应用**、**登录时启动**、**English／繁體中文／简体中文** 界面。

## 安装

需要 Windows 10 1809（内部版本 17763）或更高、x64，包括 Windows 11。已在 Windows 10 2004 实测，其他较旧版本属于兼容性目标，尚不代表全部实测通过。在 Windows 10 上，应用使用系统标题栏、纯色背景和原生窗口边框。

- **[本分支 GitHub Releases](https://github.com/CoderLeoX/EnhancedSnap/releases/latest)**：Windows 10 / 11 x64 的 MSI 安装包、免安装 ZIP 和 SHA-256 校验文件。
- **原项目官方版本**：[原项目 Releases](https://github.com/VikaKumaChR/EnhancedSnap/releases/latest) 或 [Microsoft Store](https://apps.microsoft.com/detail/9p14s84633ll?mode=direct)。Store 版属于原项目，不是本分支的发布版。

<details>
<summary>为什么 Windows 可能对从 GitHub 下载的文件发出警告，以及如何验证</summary>

GitHub 上的下载目前还没有代码签名，所以 Microsoft Edge 可能提示文件不常被下载，Chrome 可能把它标为不常见，
Windows 可能显示 SmartScreen 的蓝色窗口（英文版标题 *Windows protected your PC*）、发布者未知，开着 Smart App Control
时也可能拦下这个应用。这表示 Windows 还不认识这个文件，并不是在文件里发现了什么。

打开之前，在下载文件夹打开 PowerShell，运行 `Get-FileHash .\EnhancedSnap-<版本>-x64.msi`。哈希值要和 Release
页面上文件旁边的 SHA-256 以及 `SHA256SUMS.txt` 里对应的一行完全相同；不同就删除文件。Smart App Control
无法对单个应用放行：如果它拦下这个应用，请改用原项目 Store 版。详见[代码签名](docs/CODE_SIGNING.md)（英文）。

</details>

## 应用内更新

在「设置 → 更新」中点击「检查更新」，查询本分支最新正式版，也可以选择以下模式：

| 更新模式 | 行为 |
| --- | --- |
| 仅手动（默认） | 不发起后台更新请求，需要时手动检查。 |
| 检查并通知 | 约每天检查一次，发现新版本时发送通知。 |
| 检查并下载 | 非管理员权限运行时，额外后台下载匹配的 MSI 安装包。 |

MSI 下载时核验文件大小和 SHA-256，安装仍需你在 Windows Installer 中确认，不会静默安装未签名的程序。管理员权限运行的引擎只检查并通知；在设置中主动点击“下载并安装”时使用仅管理员可访问的受保护目录。免安装版从 Release 下载新 ZIP，原项目 Store 版由 Store 更新。

## 快速上手

1. 安装 MSI，或解压免安装 ZIP 后运行 `EnhancedSnap.exe`。
2. 在「常规」中打开「替代 Windows 贴靠」和「在屏幕顶部显示贴靠布局」。
3. 将窗口拖到屏幕顶部，再放到所选区域。可在「布局」中选择菜单显示的模板。

## 文档

- **使用**：[使用方法](docs/USAGE.md)（基本操作、快捷键、设置和日志）·
  [已知限制](docs/LIMITATIONS.md) · [隐私](PRIVACY.md)
- **工作原理**：[设计](docs/DESIGN.md) · [节能与渲染](docs/ENERGY.md) ·
  [从源代码构建](docs/BUILDING.md) · [代码签名](docs/CODE_SIGNING.md)
- **后续**：[路线图](docs/ROADMAP.md) · [更新日志](CHANGELOG.md)

以上文档目前只有英文版。

## 许可证和贡献者

保留原项目的 [MIT 许可证](LICENSE)和版权声明；第三方组件仍适用各自的许可证（[第三方声明](THIRD-PARTY-NOTICES.md)）。原项目及其继承的代码、素材应归功于[原项目贡献者](https://github.com/VikaKumaChR/EnhancedSnap/graphs/contributors)。本分支新增改动记录在提交历史和更新日志中。
