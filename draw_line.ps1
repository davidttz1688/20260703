$code = @"
using System;
using System.Runtime.InteropServices;
using System.Threading;

public class MouseSimulator {
    [DllImport("user32.dll")]
    public static extern bool SetCursorPos(int X, int Y);

    [DllImport("user32.dll")]
    public static extern void mouse_event(uint dwFlags, int dx, int dy, uint dwData, int dwExtraInfo);

    [DllImport("user32.dll")]
    public static extern int GetSystemMetrics(int nIndex);

    private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
    private const uint MOUSEEVENTF_LEFTUP = 0x0004;

    public static void DragLeftToRight() {
        int screenWidth = GetSystemMetrics(0);  // SM_CXSCREEN
        int screenHeight = GetSystemMetrics(1); // SM_CYSCREEN

        // 螢幕中心 y 座標
        int centerY = screenHeight / 2;
        // 起始與結束 x 座標 (在螢幕中間區域，從 40% 寬度畫到 60% 寬度)
        int startX = (int)(screenWidth * 0.4);
        int endX = (int)(screenWidth * 0.6);

        // 1. 移動到起點
        SetCursorPos(startX, centerY);
        Thread.Sleep(300);

        // 2. 按下左鍵
        mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, 0);
        Thread.Sleep(100);

        // 3. 拖曳移動到終點 (由左向右)
        int steps = 100;
        for (int i = 0; i <= steps; i++) {
            int currentX = startX + (int)((endX - startX) * ((double)i / steps));
            SetCursorPos(currentX, centerY);
            Thread.Sleep(10); // 控制拖曳速度 (微秒級延遲)
        }

        Thread.Sleep(100);

        // 4. 放開左鍵
        mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
    }
}
"@

# 檢查是否已載入類型，避免重複執行時報錯
if ($null -eq ("MouseSimulator" -as [type])) {
    Add-Type -TypeDefinition $code
}

Write-Host "準備執行滑鼠劃線程式..."
Write-Host "滑鼠將會移到螢幕中央偏左，然後按住左鍵向右拖曳。"
Write-Host "請在 3 秒內將滑鼠放開，讓程式自動控制..."
for ($i = 3; $i -gt 0; $i--) {
    Write-Host "$i..."
    Start-Sleep -Seconds 1
}

[MouseSimulator]::DragLeftToRight()
Write-Host "執行完畢！"
