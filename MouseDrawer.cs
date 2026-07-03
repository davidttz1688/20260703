using System;
using System.Runtime.InteropServices;
using System.Threading;

class Program
{
    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);

    [DllImport("user32.dll")]
    private static extern bool SetCursorPos(int X, int Y);

    [DllImport("user32.dll")]
    private static extern void mouse_event(uint dwFlags, int dx, int dy, uint dwData, int dwExtraInfo);

    [DllImport("user32.dll")]
    private static extern int GetSystemMetrics(int nIndex);

    private const int SM_CXSCREEN = 0;
    private const int SM_CYSCREEN = 1;

    private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
    private const uint MOUSEEVENTF_LEFTUP = 0x0004;

    private const int KEY_E = 0x45;       // E 鍵的虛擬鍵碼
    private const int KEY_ESC = 0x1B;     // Escape 鍵的虛擬鍵碼

    static void Main()
    {
        Console.Title = "Mouse Drawer - Press 'E' to draw, 'ESC' to exit";
        Console.WriteLine("====================================================");
        Console.WriteLine(" 滑鼠自動劃線工具已啟動！");
        Console.WriteLine(" 使用說明：");
        Console.WriteLine(" 1. 在任何畫面按下鍵盤上的 [E] 鍵");
        Console.WriteLine(" 2. 滑鼠會自動移到螢幕中間並「由左向右劃一痕」(模擬按住左鍵拖曳)");
        Console.WriteLine(" 3. 按下鍵盤上的 [ESC] 鍵可關閉此程式");
        Console.WriteLine("====================================================");
        Console.WriteLine("程式正在背景監聽按鍵，請按 'E' 測試...");

        while (true)
        {
            // 檢查 ESC 是否被按下，如果是則退出程式
            if ((GetAsyncKeyState(KEY_ESC) & 0x8000) != 0)
            {
                Console.WriteLine("偵測到 ESC 鍵，程式即將結束。");
                break;
            }

            // 檢查 E 鍵是否被按下
            if ((GetAsyncKeyState(KEY_E) & 0x8000) != 0)
            {
                Console.WriteLine(string.Format("[{0}] 偵測到按下 E 鍵，開始劃線...", DateTime.Now.ToString("HH:mm:ss")));
                DrawLine();
                
                // 等待 E 鍵釋放，避免重複觸發
                while ((GetAsyncKeyState(KEY_E) & 0x8000) != 0)
                {
                    Thread.Sleep(10);
                }
                Console.WriteLine("劃線完成，繼續監聽...");
            }

            Thread.Sleep(50); // 降低 CPU 使用率
        }
    }

    static void DrawLine()
    {
        int screenWidth = GetSystemMetrics(SM_CXSCREEN);
        int screenHeight = GetSystemMetrics(SM_CYSCREEN);

        int centerY = screenHeight / 2;
        int startX = (int)(screenWidth * 0.4); // 螢幕 40% 寬度處
        int endX = (int)(screenWidth * 0.6);   // 螢幕 60% 寬度處

        // 1. 移動到起點
        SetCursorPos(startX, centerY);
        Thread.Sleep(200);

        // 2. 按住左鍵
        mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, 0);
        Thread.Sleep(50);

        // 3. 由左向右拖曳
        int steps = 100;
        for (int i = 0; i <= steps; i++)
        {
            int currentX = startX + (int)((endX - startX) * ((double)i / steps));
            SetCursorPos(currentX, centerY);
            Thread.Sleep(5); // 每個步驟延遲 5 毫秒，使移動軌跡平滑
        }

        Thread.Sleep(50);

        // 4. 放開左鍵
        mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
    }
}
