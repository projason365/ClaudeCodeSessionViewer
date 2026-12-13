# Claude Code Session Viewer

以 Markdown 檢視 Claude Code 對話紀錄（`~/.claude/projects/<Project>/<SessionId>.jsonl`）的 Windows 桌面工具。

## 功能

- 左側列出 `~/.claude/projects` 下的專案與 session，可依專案路徑、標題或 Session ID 篩選；以空白分隔多個關鍵字時須全部符合（可分散在不同欄位），按 ✕ 或 Esc 清除
- 內容搜尋：在主視窗內容區下方的搜尋面板（高度可拖曳調整並自動記住），在所有 session（或左側清單目前顯示的 session）的對話內容中搜尋，可選擇一般文字、萬用字元（`*` `?`）或正規表示式；雙擊結果會開啟該 session，再用 Ctrl+F 在頁面中尋找；符合數與頁面中尋找的結果一致
- 清單可依名稱或最後修改時間排序（預設最後修改時間遞減）；再次點選目前的排序依據可切換遞增 / 遞減
- 對話以卡片呈現：使用者提問與 Claude 的完整回合各為一張卡片
- 工具呼叫與執行結果摺疊在一起；`Edit` 以 diff、`Bash` / `PowerShell` 以指令區塊顯示，過長的輸出會截斷
- 可切換顯示思考過程、工具呼叫、工具結果、子代理（Sidechain）與系統 / Meta 訊息
- 多分頁預覽，可同時開啟多個 session
- 自動重新載入：磁碟上的 jsonl 有變更時自動更新畫面，適合追蹤進行中的 session；也可手動強制重新載入
- 匯出 `.md`、複製 Markdown 到剪貼簿
- 支援拖放檔案、命令列參數開檔；開啟非 Claude Code session 的檔案時會顯示警告
- 支援高 DPI（Per-Monitor V2）
- 對話內容可選擇亮色、暗色或跟隨 Windows 的亮 / 暗色設定（工具列、清單等視窗外框維持亮色）
- 「設定」對話框可集中調整主題、側欄、清單排序、顯示選項與自動重新載入，並可恢復預設值；這些設定會自動記住

## 系統需求

- Windows 10 / 11
- .NET Framework 4.8
- [Microsoft Edge WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/)（Windows 11 已內建）

## 建置

使用 Visual Studio 開啟 `ClaudeCodeSessionViewer.sln`，或以 .NET SDK 建置：

```powershell
dotnet build ClaudeCodeSessionViewer.sln -c Release
```

輸出位於 `ClaudeCodeSessionViewer\bin\Release\net48\`。

## 使用方式

```powershell
# 直接啟動，從左側清單選擇 session
.\ClaudeCodeSessionViewer.exe

# 開啟指定檔案，多個檔案各開一個分頁
.\ClaudeCodeSessionViewer.exe "<path-to-session>.jsonl" "<another>.jsonl"
```

### 開啟 session 的方式

| 操作 | 結果 |
|---|---|
| 點選清單中的 session | 在目前分頁開啟 |
| Ctrl + 點選 / 滑鼠中鍵 | 在新分頁開啟 |
| 拖放 `.jsonl` 到視窗 | 每個檔案各開一個分頁 |
| 「開啟檔案」對話框 | 可一次選取多個檔案 |

### 快速鍵

| 快速鍵 | 功能 |
|---|---|
| Ctrl+O | 開啟檔案 |
| F5 | 重新載入目前分頁 |
| Shift+F5 | 重新掃描 session 清單 |
| Ctrl+B | 顯示 / 隱藏側欄 |
| Ctrl+T | 新分頁 |
| Ctrl+W | 關閉分頁（亦可用滑鼠中鍵點選分頁標籤） |
| Ctrl+Tab / Ctrl+Shift+Tab | 切換分頁 |
| Ctrl+S | 匯出 Markdown |
| Ctrl+, | 開啟設定 |
| Ctrl+Shift+F | 開啟內容搜尋面板（面板中按 Esc 關閉） |
| F1 | 顯示快速鍵說明（亦可點選工具列右側的「⌨ 快速鍵」） || Ctrl+F | 在頁面中尋找 |
| Esc（篩選框中） | 清除篩選 |

除了標註「篩選框中」「面板中」的按鍵外，快速鍵在主視窗任何位置都有效，包括焦點在右側內容區時。

### 狀態列

| 欄位 | 說明 |
|---|---|
| 訊息 N 則 | 解析出的對話訊息數 |
| 分支 | 錄製 session 時工作目錄的 Git 分支；`HEAD` 表示當時處於 detached HEAD 狀態 |
| Claude Code x.y.z | 錄製 session 時使用的 Claude Code 版本 |
| 載入於 | 最後一次從磁碟讀取檔案的時間 |

## 注意事項

- 本工具只讀取 session 檔，不會修改內容；Claude Code 正在寫入的檔案也能開啟。
- 以系統管理員身分執行時，Windows 會限制從一般權限的檔案總管拖放，程式已改用相容的拖放機制處理，標題列會顯示「（系統管理員）」。
- 對話內容中的連結會以系統預設瀏覽器開啟；頁面本身禁止執行腳本。
- 設定存放於 `%LOCALAPPDATA%\ClaudeCodeSessionViewer\settings.json`；WebView2 的使用者資料存放於 `%LOCALAPPDATA%\ClaudeCodeSessionViewer\WebView2`。

## 使用套件

- [Markdig](https://github.com/xoofx/markdig)：Markdown 轉 HTML
- [Microsoft.Web.WebView2](https://www.nuget.org/packages/Microsoft.Web.WebView2)：網頁內容呈現
- [Newtonsoft.Json](https://www.newtonsoft.com/json)：JSON 解析
