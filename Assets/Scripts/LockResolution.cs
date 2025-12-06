using UnityEngine;
using System;
using System.Runtime.InteropServices;

public class LockResolution : MonoBehaviour
{
#if UNITY_STANDALONE_WIN

    // Win32 constants
    const int GWL_STYLE = -16;
    const int WS_SIZEBOX = 0x00040000;      // Allows resizing
    const int WS_MAXIMIZEBOX = 0x00010000;  // Maximize button

    const uint SWP_SHOWWINDOW = 0x0040;

    [DllImport("user32.dll")]
    static extern IntPtr GetActiveWindow();

    [DllImport("user32.dll")]
    static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll")]
    static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

    [DllImport("user32.dll")]
    static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter,
        int X, int Y, int cx, int cy, uint uFlags);

    // ===============================
    // CONFIGURE YOUR RESOLUTION HERE
    // ===============================
    public int targetWidth = 1280;
    public int targetHeight = 720;

    void Start()
    {
        // Prevent Unity from allowing fullscreen switches (Alt+Enter)
        Screen.fullScreen = false;

        // Set fixed resolution (windowed)
        Screen.SetResolution(targetWidth, targetHeight, false);

        // Modify window style to remove resizing + maximize
        ApplyWindowLock();

        // Center window on screen
        CenterWindow();
    }

    void ApplyWindowLock()
    {
        IntPtr window = GetActiveWindow();
        int style = GetWindowLong(window, GWL_STYLE);

        // Remove ability to resize
        style &= ~WS_SIZEBOX;

        // Remove maximize button
        style &= ~WS_MAXIMIZEBOX;

        SetWindowLong(window, GWL_STYLE, style);
    }

    void CenterWindow()
    {
        IntPtr window = GetActiveWindow();

        int screenW = Screen.currentResolution.width;
        int screenH = Screen.currentResolution.height;

        int posX = (screenW - targetWidth) / 2;
        int posY = (screenH - targetHeight) / 2;

        SetWindowPos(window, IntPtr.Zero, posX, posY, targetWidth, targetHeight, SWP_SHOWWINDOW);
    }

#endif
}
