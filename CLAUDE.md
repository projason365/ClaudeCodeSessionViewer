# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 專案概述

Claude Code session 紀錄（`~/.claude/projects/<Project>/<SessionId>.jsonl`）的 Markdown 檢視器。.NET Framework 4.8 WinForms，以 Edge WebView2 呈現。

## 建置與執行

```powershell
# 建置（SDK-style csproj，引用 Microsoft.NETFramework.ReferenceAssemblies，不需安裝 4.8 Developer Pack）
dotnet build ClaudeCodeSessionViewer.sln -c Debug

# 執行；可帶多個 jsonl 路徑，每個檔案開一個分頁
.\ClaudeCodeSessionViewer\bin\Debug\net48\ClaudeCodeSessionViewer.exe "<path>.jsonl"
```

- 應用程式圖示 `Resources/app.ico`（16～256 多解析度）由 `tools/generate-icon.ps1` 以 GDI+ 向量繪製產生，修改圖示請改腳本後以 Windows PowerShell 5.1 重新執行（可加 `-PreviewFile` 輸出預覽），不要直接編輯 ico。256 以 PNG 存放，其餘為 32 位元 BMP（.NET Framework 的 `Icon` 類別讀不到 PNG 項目，視窗圖示最大取到 128）。
- 沒有測試專案。驗證解析/渲染邏輯時，可在 Windows PowerShell 5.1（`powershell.exe`，.NET Framework 執行環境）以 `[Reflection.Assembly]::LoadFrom()` 載入 `bin\Debug\net48` 下的 dll 與 exe，直接呼叫 `JsonlSessionParser.Load` → `MarkdownBuilder.Build` → `HtmlRenderer.Render`。pwsh 7 是 .NET Core，無法這樣載入。
- 測試時請複製 session 檔到暫存目錄再操作（例如測自動重新載入時附加內容），不要改動 `~/.claude/projects` 下的真實檔案。

## 架構

資料流：`jsonl` → `JsonlSessionParser`（對話模型）→ `MarkdownBuilder`（Markdown）→ `HtmlRenderer`（完整 HTML）→ 寫入暫存檔 → WebView2 以虛擬主機載入。

- **`Services/JsonlSessionParser.cs`**：只處理 `user` / `assistant` / `system` / `ai-title` 記錄，其餘類型（`api-request*`、`permission-mode`、`file-history-*` 等）一律忽略，以容忍新版 Claude Code 新增的記錄類型。重點行為：
  - `Load()` 先檢查開頭 50 行是否為 Claude Code session（有 `type` 且有 `sessionId`/`uuid`/`leafUuid`），否則丟 `InvalidSessionFileException`，UI 據此顯示警告。
  - 依 `uuid` 去重；相同 `message.id` 的多行 assistant 記錄合併為一則訊息。
  - `tool_result` 掛到對應 `tool_use` 的 `ContentBlock.Result`，不另成訊息。
  - 以 `FileShare.ReadWrite` 開檔，因為 Claude Code 可能仍在寫入；不完整的行計入 `SkippedLines` 而非中斷。
- **`Services/MarkdownBuilder.cs`**：產出的 Markdown 同時用於畫面與匯出，因此以標準 Markdown 為主，只用 `<div class="msg ...">` 外框與 `<details>` 摺疊。連續的 assistant 訊息合併成同一張卡片（一個使用者回合）。文字中的 HTML 標籤會被跳脫；Claude Code 注入的自訂標籤（名稱含 `-`，如 `system-reminder`、`command-name`）轉成摺疊區塊或指令行。code fence 長度依內容動態決定。`DisplayOptions` 控制顯示項目與截斷上限。
- **`Services/HtmlRenderer.cs`**：Markdig pipeline 刻意**不用** `UseAdvancedExtensions`（GenericAttributes 會誤判 `{...}`）。頁面帶 CSP 禁止所有腳本與外部資源；CSS 來自內嵌資源 `Resources/viewer.css`（LogicalName 定義在 csproj）。
- **`Services/SessionRepository.cs`**：掃描 projects 目錄，讀檔案開頭取得 `cwd`、首則提問，並從檔案結尾（64KB → 1MB → 8MB 逐步擴大）找最後一筆 `ai-title`，與解析器（分頁標題）取同一個值；依檔案大小與修改時間快取。分頁載入後若標題不同，`MainForm.SyncListTitle` 會同步更新清單。清單的實際排序（名稱 / 最後修改時間、遞增 / 遞減，依使用者設定）在 `MainForm.PopulateTree` 的 `SortItems` 進行，專案與 session 套用相同規則。專案顯示名稱用記錄中的 `cwd`（資料夾名稱的編碼無法可靠還原）。
- **`Services/ContentSearch.cs`** + **`SearchPanel.cs`**：內容搜尋的對象是「依目前顯示選項渲染出的頁面文字」（`MarkdownBuilder.Build` → `HtmlRenderer.RenderBody` → 去除標籤、區塊元素換行、解碼實體），因此符合數與 WebView 的頁面尋找一致，被隱藏或截斷的內容不列入。不搜原始 jsonl（`api-request*` 等記錄會重複包含對話內容）。三種模式都轉成 `Regex`（含比對逾時）。`SearchPanel` 是 UserControl，放在主視窗內容區下方的 `splitContent.Panel2`（原本是浮動對話框，會擋住內容而改掉），收合時保留條件與結果；回呼由 `Initialize()` 設定（設計工具需要無參數建構函式）。面板高度以 96 DPI 邏輯像素存於設定（`SearchPanelHeight`，也可在設定對話框修改），寫法比照側欄寬度。開啟結果只開啟 session，刻意不在頁面中標示關鍵字（曾實作後移除以簡化設計）；定位交給 WebView2 內建的頁面尋找 (Ctrl+F)，其結果與內容搜尋的符合數一致。
- **`SessionTabPage.cs`**：每個分頁一個 WebView2，共用同一個 `CoreWebView2Environment`。HTML 寫到 `%TEMP%\ClaudeCodeSessionViewer\<pid>\tab<N>.html`，透過 `SetVirtualHostNameToFolderMapping`（`session.viewer.local`）載入，以避開 `NavigateToString` 的 2MB 上限（含截圖的 session 常達數 MB）。重新渲染前以腳本擷取捲動位置/展開狀態，載入後還原。檔案拖放靠宿主注入的腳本（不受頁面 CSP 限制）以 `postMessageWithAdditionalObjects` 回傳檔案路徑。焦點在 WebView2 時按鍵不會經過 WinForms 的 `ProcessCmdKey`，因此另注入 `ShortcutScript` 攔截 `MainForm.GlobalShortcuts` 清單內的按鍵（`keyCode` + 修飾鍵即 `Keys` 值），經 `ShortcutPressed` 事件轉給 `MainForm.HandleShortcut`；新增快速鍵時要同時改 `HandleShortcut` 的 switch、`GlobalShortcuts`，以及 `ShortcutHelpForm` 的說明清單（F1 / 工具列「快速鍵」顯示）。空白頁的動作連結使用 `https://session.viewer.local/__action/<名稱>`（不用自訂協定，未註冊協定可能不經過 NavigationStarting），在 `NavigationStarting` / `NewWindowRequested` 攔截並以白名單轉成 `ActionRequested`，由 `MainForm.OnPageAction` 處理。
- **`MainForm.cs`**：分頁管理、清單、工具列、狀態列。自動重新載入以 `pollTimer` 輪詢檔案長度與修改時間（不用 FileSystemWatcher）；背景分頁只標記 `NeedsReload` / `NeedsRender`，切換過去時才處理。非同步載入以遞增版本號丟棄過時結果。

## 需注意的平台細節

- **高 DPI**：PerMonitorV2 設定在 `App.config`（`app.manifest` 只宣告 supportedOS，不重複宣告 dpiAware）。`AutoScaleMode.Dpi`，設計尺寸以 96 DPI 為基準；執行期像素值要用 `LogicalToDeviceUnits` 換算。`SplitContainer` 側欄寬度與視窗大小在 `DpiChanged` 時手動修正，啟動時以 `FitToWorkingArea` 限制在螢幕工作區內。
- **系統管理員身分執行**：UIPI 會阻擋來自一般權限檔案總管的 OLE 拖放，因此改用 `WM_DROPFILES` + `ChangeWindowMessageFilterEx`，並關閉所有控制項與 WebView2 的 OLE 拖放目標。修改拖放邏輯時兩種權限都要考慮。
- **主題**：只作用於 WebView2 內容（WinForms 外框維持亮色）。以 `CoreWebView2.Profile.PreferredColorScheme` 決定 `viewer.css` 的 `prefers-color-scheme` 結果，切換時不需重新渲染；`DefaultBackgroundColor` 須與 CSS 的 `--bg` 一致以免閃爍。
- **使用者設定**（主題、自動重新載入、側欄顯示與寬度、搜尋面板高度、清單排序、顯示選項）存於 `%LOCALAPPDATA%\ClaudeCodeSessionViewer\settings.json`（`Services/AppSettings.cs`）。工具列、選單與 `SettingsForm` 都改同一份 `_settings`，`MainForm.ApplySettingsToUi()` 是唯一把設定反映到控制項的地方；同步期間以 `_syncingUi` 讓控制項事件不重複存檔或重繪。新增設定時：在 `AppSettings` 加欄位（預設值即「恢復預設值」的值）、在 `ApplySettingsToUi` 與 `SettingsForm` 的 `LoadFrom` / `ReadSettings` 各補一處。
- 側欄寬度以 96 DPI 邏輯像素儲存，套用時以 `LogicalToDeviceUnits` 換算；DPI 變更期間（`_dpiChanging`）的 `SplitterMoved` 不存檔。
- 在建構函式中還原設定時表單尚無 handle 與分頁，事件處理常式不可假設 UI 已就緒（例如 `TabControl.SelectedTab` 在無分頁且無 handle 時會丟 NRE）。
- 外部連結只允許 http/https/mailto，交由系統預設瀏覽器開啟；WebView2 本身只顯示產生的頁面。

## 慣例

- 程式碼註解、文件、提交訊息使用台灣繁體中文；註解說明設計意圖而非表面行為。
- `MainForm.Designer.cs` 是手寫但維持設計工具格式，新增控制項時沿用相同結構，以便在 Visual Studio 設計工具中開啟。
