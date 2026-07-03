# 20260703 - 滑鼠自動劃線工具

本專案提供多種方式在 Windows 系統上模擬「滑鼠移到螢幕中間，按住左鍵由左向右拖曳劃線」的自動化腳本與程式。

## 項目內容

- `MouseDrawer.cs`：C# 原始碼，支援全域鍵盤監聽（按下 `E` 鍵觸發劃線，`ESC` 鍵退出程式）。
- `draw_line.ps1`：PowerShell 腳本版本，直接執行即可在 3 秒後進行一次劃線。
- `draw_line.py`：Python 腳本版本（使用 `ctypes` 標準庫，免安裝第三方套件）。

---

## 執行與使用方式

### 1. C# 鍵盤監聽版本（推薦）

此版本可在背景執行，並在您按下鍵盤 **`E`** 鍵時自動劃線。

#### 編譯方式：
在 Windows PowerShell 中執行以下指令編譯：
```powershell
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /out:MouseDrawer.exe MouseDrawer.cs
```

#### 執行方式：
雙擊執行產生的 `MouseDrawer.exe`，或在命令列執行：
```powershell
.\MouseDrawer.exe
```
* 按下鍵盤 **`E`** 鍵：觸發滑鼠自動移至中心並向右劃線。
* 按下鍵盤 **`ESC`** 鍵：安全關閉程式。

---

### 2. PowerShell 單次執行版本

直接以系統管理員或繞過執行權限執行腳本，會在 3 秒倒數後自動執行一次劃線：
```powershell
powershell -ExecutionPolicy Bypass -File .\draw_line.ps1
```

---

### 3. Python 單次執行版本

直接以 Python 執行（使用 Windows 原生 API，免安裝額外套件），同樣在 3 秒倒數後自動執行一次劃線：
```bash
python draw_line.py
```
