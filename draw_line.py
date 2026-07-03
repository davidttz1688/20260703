import ctypes
import time

def drag_left_to_right():
    # 載入 Windows user32.dll
    user32 = ctypes.windll.user32
    
    # 取得螢幕解析度
    screen_width = user32.GetSystemMetrics(0)  # SM_CXSCREEN
    screen_height = user32.GetSystemMetrics(1) # SM_CYSCREEN

    # 計算座標 (螢幕中心 y，x 從 40% 到 60% 寬度)
    center_y = screen_height // 2
    start_x = int(screen_width * 0.4)
    end_x = int(screen_width * 0.6)

    # 滑鼠事件常數
    MOUSEEVENTF_LEFTDOWN = 0x0002
    MOUSEEVENTF_LEFTUP = 0x0004

    # 1. 將滑鼠移到起點
    user32.SetCursorPos(start_x, center_y)
    time.sleep(0.3)

    # 2. 按住左鍵
    user32.mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, 0)
    time.sleep(0.1)

    # 3. 由左向右拖曳
    steps = 100
    for i in range(steps + 1):
        current_x = start_x + int((end_x - start_x) * (i / steps))
        user32.SetCursorPos(current_x, center_y)
        time.sleep(0.01)  # 控制移動速度

    time.sleep(0.1)

    # 4. 放開左鍵
    user32.mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, 0)

if __name__ == "__main__":
    print("準備執行滑鼠劃線程式...")
    print("滑鼠將會移到螢幕中央偏左，然後按住左鍵向右拖曳。")
    print("請在 3 秒內將滑鼠放開，讓程式自動控制...")
    for i in range(3, 0, -1):
        print(f"{i}...")
        time.sleep(1)
    
    drag_left_to_right()
    print("執行完畢！")
