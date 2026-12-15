<h1 align="center">Enhanced Snap · 社群分支</h1>

<p align="center">適用於 Windows 10 / 11 的視窗管理工具，支援自訂版面配置、貼齊群組、等距間隔及選用的應用程式內更新。</p>

> **由 [CoderLeoX](https://github.com/CoderLeoX) 維護的非官方社群 Fork。** 原專案：[VikaKumaChR/EnhancedSnap](https://github.com/VikaKumaChR/EnhancedSnap)，由 VikaKumaChR 及原專案貢獻者開發。本分支不是原專案的官方發佈版，與原作者及 Microsoft 並無隸屬關係，亦不代表其背書。原專案名稱、圖示等素材僅用於識別原專案，本分支不主張其所有權。

<p align="center"><a href="https://github.com/CoderLeoX/EnhancedSnap/releases/latest">下載</a> · <a href="#安裝">安裝</a> · <a href="#快速入門">快速入門</a> · <a href="#應用程式內更新">更新</a> · <a href="#文件">文件</a> · <a href="CHANGELOG.md">更新記錄</a> · <a href="README.md">English</a> · <a href="README.zh-CN.md">简体中文</a></p>

---

## 本分支的變更

- **應用程式內更新（自 v1.1.11 起）**：支援手動檢查 GitHub 最新正式版，亦可開啟自動檢查及下載；MSI 安裝仍需確認。
- **可關閉自動填補空位**：於一般設定關閉「拖曳時自動填補空位」，拖曳視窗經過群組的空位時不再自動貼齊。
- **更清楚的頂端貼齊列**：常見橫向螢幕的縮圖為 104 × 64 邏輯像素，統一展示版面配置、無需切換分類，並依 DPI 縮放。
- **頂端貼齊列透明效果跟隨系統**：於 Windows 11 遵循系統的透明效果設定。Windows 10 使用純色背景。
- **記憶設定視窗大小**：調整設定視窗後，下次開啟時恢復上次的正常視窗尺寸。
- **自然拖出貼齊區域**：按住標題列拖曳時還原貼齊前的尺寸，保持滑鼠抓取位置，避免重複縮放及閃爍。
- **Windows 10 / 11 通用**：使用同一個 x64 安裝程式或免安裝版。Windows 10 採用系統標題列、純色背景及原生外框。

## 為什麼需要它

Windows 內建貼齊操作方便，但版面配置和視窗間隔的自訂空間有限。Enhanced Snap 保留熟悉的拖到側邊、拖到頂端操作，並為不同顯示器提供自訂版面配置、間隔和貼齊群組。Windows 11 保留圓角及跟隨系統的效果；Windows 10 採用相容的系統外框及純色背景。

## 取代 Windows 貼齊

開啟「取代 Windows 貼齊」後，Enhanced Snap 會接手視窗貼齊；暫停、結束或解除安裝時立即還原（若程式異常結束，下次啟動時也會自動還原）。
接手時，已由 Windows 貼齊排列好的視窗會自動轉為 Enhanced Snap 群組。

下列視覺比較以 Windows 11 為準，Windows 10 採用相容外觀。

| Windows 貼齊 | Enhanced Snap |
| :-: | :-: |
| 最大化按鈕與 <kbd>Win</kbd>＋<kbd>Z</kbd> 的貼齊版面配置 | 相同的浮出視窗，提供 Windows 的版面配置與**貼齊建議**，外觀與 Windows 一致；停在區域上時還會在螢幕上預覽實際位置；**與貼齊列使用同一組版面配置** |
| 拖曳到側邊、角落、頂端；貼齊列 | 相同手勢，且視窗**保留圓角與間距**；視窗拖近頂端時，貼齊列先在頂端露出一截，指標到達頂端中央再完整展開 |
| 貼齊列永遠只有固定幾種版面配置 | **貼齊版面配置選單放您自己的版面配置**：預設、上下分割，以及最多 12 個的自訂組合；頂端直接顯示所有已啟用的版面配置，偏好組合優先；可分別關閉預設和上下分割；僅在多個組合可用時顯示優先組合選擇，最大化按鈕彈出視窗保留分類切換 |
| 貼齊輔助 | 在剩餘區域顯示其他視窗的即時縮圖，可用滑鼠或鍵盤選擇 |
| 工作列預覽、<kbd>Alt</kbd>＋<kbd>Tab</kbd> 與工作檢視中的貼齊群組 | 相同的 **群組 \| …**：可從工作列預覽群組、按一下叫回整個群組，**按 X 會關閉群組中的所有視窗**；從群組的視窗切換時排在第一個 |
| 群組中的空區域要等貼齊輔助再次出現才能補上 | **把任何視窗拖到空位上**即可加入群組（可於一般設定關閉） |
| 視窗接縫上的分隔線 | **每個間隙**都有壓克力分隔條，任何視窗都不會被壓到低於最小尺寸 |
| 可貼齊以系統管理員身分執行的應用程式 | 相同，Windows 只詢問一次（安裝程式與免安裝版） |
| 直角、邊對邊 | 每個群組後方都有 Edge 風格的**底板**，可選雲母、雲母 Alt、壓克力或純色 |

## 不只是 Windows 貼齊

- **自訂間距**：可調整視窗之間與畫面邊緣的距離（依各顯示器 DPI 縮放），每個視窗的可見外框都會精準對齊區域。
- **每個顯示器各自的版面配置**：14 種範本，從左右各半、三等分，到超寬螢幕的中央焦點與直式螢幕的上下排列，也可以自訂欄與列。
- **需要時才顯示區域**：拖曳時按住 <kbd>Shift</kbd> 顯示所有區域，再按住 <kbd>Ctrl</kbd> 可跨越多個區域。
- **鍵盤**：<kbd>Win</kbd>＋方向鍵在區域間（以及跨顯示器）移動視窗；<kbd>Win</kbd>＋<kbd>↑</kbd> 以**圓角填滿**整個畫面（再按一次才最大化）。
- **即時套用**：調整間距或版面配置時，已貼齊的視窗會立即重新排列；解析度、工作列或顯示器變更時也會保持在原區域。
- **取消貼齊時還原大小**：把已貼齊的視窗拖出來，會恢復成原本的大小。
- **輕巧設計**：視窗貼齊由事件驅動；選用的自動更新約每天檢查一次。
- **重視隱私**：沒有遙測，僅選用的 GitHub 更新功能會連線。
- **排除的應用程式**、**登入時啟動**、**English／繁體中文／简体中文**。

## 安裝

需要 Windows 10 1809（組建 17763）以上、x64，包含 Windows 11。已在 Windows 10 2004 實機測試；其他較舊版本是相容性目標，不代表均已實測。在 Windows 10 上，應用程式使用系統標題列、純色背景及原生外框。

- **[本分支 GitHub Releases](https://github.com/CoderLeoX/EnhancedSnap/releases/latest)**：Windows 10 / 11 x64 的 MSI 安裝程式、免安裝 ZIP 與 SHA-256 校驗檔。
- **原專案官方版本**：[原專案 Releases](https://github.com/VikaKumaChR/EnhancedSnap/releases/latest) 或 [Microsoft Store](https://apps.microsoft.com/detail/9p14s84633ll?mode=direct)。Store 版屬於原專案，不是本分支的發佈版。

<details>
<summary>為什麼 Windows 可能對 GitHub 下載的檔案發出警告，以及如何核對</summary>

GitHub 下載的檔案目前尚未進行程式碼簽章，所以 Microsoft Edge 可能提示檔案不常被下載，Chrome 可能標示為不常見，
Windows 可能顯示 SmartScreen 的藍色視窗（英文版標題 *Windows protected your PC*）、發行者不明，開著 Smart App Control
時也可能擋下這個 app。這表示 Windows 還不認識這個檔案，不是在檔案裡發現了什麼。

開啟前，在下載資料夾開啟 PowerShell，執行 `Get-FileHash .\EnhancedSnap-<版本>-x64.msi`。雜湊值要和 Release
頁面上檔案旁的 SHA-256、以及 `SHA256SUMS.txt` 裡對應的那一行完全相同；不同就刪除檔案。Smart App Control 無法針對單一
app 放行：若它擋下這個 app，請改用原專案 Store 版。詳見[程式碼簽章](docs/CODE_SIGNING.md)（英文）。

</details>

## 應用程式內更新

於「設定 → 更新」按下「檢查更新」，查詢本分支最新正式版，或選擇以下模式：

| 更新模式 | 行為 |
| --- | --- |
| 僅手動（預設） | 不發出背景更新請求，需要時手動檢查。 |
| 檢查並通知 | 約每天檢查一次，發現新版本時傳送通知。 |
| 檢查並下載 | 非系統管理員權限執行時，額外於背景下載相符的 MSI 安裝程式。 |

MSI 下載時會核對檔案大小及 SHA-256，安裝仍需您在 Windows Installer 中確認，不會無人值守安裝未簽章的程式。以系統管理員身分執行的引擎僅檢查並通知；在設定中主動點擊「下載並安裝」時使用僅系統管理員可存取的受保護目錄。免安裝版從 Release 下載新 ZIP，原專案 Store 版由 Store 更新。

## 快速入門

1. 安裝 MSI，或解壓縮免安裝 ZIP 後執行 `EnhancedSnap.exe`。
2. 在「一般」中開啟「取代 Windows 貼齊」及「在畫面頂端顯示貼齊版面配置」。
3. 將視窗拖到螢幕頂端，再放到選取的區域。可在「版面配置」選擇選單顯示的範本。

## 文件

- **使用**：[使用方式](docs/USAGE.zh-TW.md)（基本操作、快速鍵、設定與記錄檔）·
  [已知限制](docs/LIMITATIONS.zh-TW.md) · [隱私權](PRIVACY.md)
- **運作方式**：[設計文件](docs/DESIGN.md) · [節能與渲染](docs/ENERGY.zh-TW.md) ·
  [從原始碼建置](docs/BUILDING.zh-TW.md) · [程式碼簽章](docs/CODE_SIGNING.md)
- **後續**：[後續更新](docs/ROADMAP.md) · [更新記錄](CHANGELOG.md)

隱私權、設計文件、程式碼簽章、後續更新與更新記錄目前只有英文版。

## 授權與貢獻者

保留原專案的 [MIT 授權](LICENSE)及版權聲明；第三方元件仍適用各自的授權（[第三方聲明](THIRD-PARTY-NOTICES.md)）。原專案及繼承的程式碼、素材應歸功於[原專案貢獻者](https://github.com/VikaKumaChR/EnhancedSnap/graphs/contributors)。本分支新增變更記錄於提交歷史和更新記錄。
