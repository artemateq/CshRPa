#define UNICODE
#define _UNICODE
#include <windows.h>
#include <stdlib.h>
#include <time.h>

#define ID_BUTTON 1001
#define BTN_W 120
#define BTN_H 40

static HWND g_hBtn;

static void MoveButtonRandomly(HWND hwnd)
{
    RECT rc;
    GetClientRect(hwnd, &rc);

    int maxX = rc.right - BTN_W;
    int maxY = rc.bottom - BTN_H;
    if (maxX < 0) maxX = 0;
    if (maxY < 0) maxY = 0;

    int x = rand() % (maxX + 1);
    int y = rand() % (maxY + 1);

    SetWindowPos(g_hBtn, NULL, x, y, BTN_W, BTN_H, SWP_NOZORDER);
}

static LRESULT CALLBACK WndProc(HWND hwnd, UINT msg, WPARAM wParam, LPARAM lParam)
{
    switch (msg)
    {
    case WM_CREATE:
        g_hBtn = CreateWindowExW(0, L"BUTTON", L"Натисни мене",
                                 WS_CHILD | WS_VISIBLE | BS_PUSHBUTTON,
                                 100, 100, BTN_W, BTN_H,
                                 hwnd, (HMENU)ID_BUTTON,
                                 ((LPCREATESTRUCT)lParam)->hInstance, NULL);
        return 0;

    case WM_COMMAND:
        if (LOWORD(wParam) == ID_BUTTON && HIWORD(wParam) == BN_CLICKED)
            MoveButtonRandomly(hwnd);
        return 0;

    case WM_SIZE:
    {
        if (!g_hBtn) return 0;
        RECT rc, br;
        GetClientRect(hwnd, &rc);
        GetWindowRect(g_hBtn, &br);
        MapWindowPoints(HWND_DESKTOP, hwnd, (LPPOINT)&br, 2);
        if (br.right > rc.right || br.bottom > rc.bottom)
            MoveButtonRandomly(hwnd);
        return 0;
    }

    case WM_DESTROY:
        PostQuitMessage(0);
        return 0;
    }
    return DefWindowProcW(hwnd, msg, wParam, lParam);
}

int WINAPI wWinMain(HINSTANCE hInst, HINSTANCE hPrev, PWSTR cmd, int nShow)
{
    srand((unsigned)time(NULL));

    WNDCLASSW wc = {0};
    wc.lpfnWndProc   = WndProc;
    wc.hInstance     = hInst;
    wc.hCursor       = LoadCursor(NULL, IDC_ARROW);
    wc.hbrBackground = (HBRUSH)(COLOR_WINDOW + 1);
    wc.lpszClassName = L"RandomButtonWnd";
    RegisterClassW(&wc);

    HWND hwnd = CreateWindowExW(0, wc.lpszClassName, L"Кнопка-втікачка",
                                WS_OVERLAPPEDWINDOW | WS_VISIBLE,
                                CW_USEDEFAULT, CW_USEDEFAULT, 500, 400,
                                NULL, NULL, hInst, NULL);
    if (!hwnd) return 1;
    ShowWindow(hwnd, nShow);

    MSG msg;
    while (GetMessageW(&msg, NULL, 0, 0) > 0)
    {
        TranslateMessage(&msg);
        DispatchMessageW(&msg);
    }
    return (int)msg.wParam;
}
