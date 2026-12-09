#define UNICODE
#define _UNICODE
#include <windows.h>
#include <stdio.h>
#include <stdlib.h>
#include <wchar.h>

#define ID_EDIT   900
#define ID_BTN0   1000

#define BTN_W 60
#define BTN_H 50
#define GAP   10
#define COLS  4
#define ROWS  5
#define EDIT_H 40

static const wchar_t *g_labels[ROWS][COLS] = {
    { L"C", L"\x232B", L"(", L")" },
    { L"7", L"8", L"9", L"/" },
    { L"4", L"5", L"6", L"*" },
    { L"1", L"2", L"3", L"-" },
    { L"0", L".", L"=", L"+" }
};

static HWND g_hEdit;
static HFONT g_hFont;
static BOOL g_fresh = FALSE;

static const wchar_t *p;
static int g_err;

static double ParseExpr(void);

static void SkipSpaces(void) { while (*p == L' ') p++; }

static double ParseFactor(void)
{
    SkipSpaces();
    if (*p == L'-') { p++; return -ParseFactor(); }
    if (*p == L'+') { p++; return ParseFactor(); }
    if (*p == L'(')
    {
        p++;
        double v = ParseExpr();
        SkipSpaces();
        if (*p == L')') p++; else g_err = g_err ? g_err : 1;
        return v;
    }
    wchar_t *end;
    double v = wcstod(p, &end);
    if (end == p) { if (!g_err) g_err = 1; return 0; }
    p = end;
    return v;
}

static double ParseTerm(void)
{
    double v = ParseFactor();
    for (;;)
    {
        SkipSpaces();
        if (*p == L'*') { p++; v *= ParseFactor(); }
        else if (*p == L'/')
        {
            p++;
            double d = ParseFactor();
            if (d == 0.0) { if (!g_err) g_err = 2; return 0; }
            v /= d;
        }
        else break;
    }
    return v;
}

static double ParseExpr(void)
{
    double v = ParseTerm();
    for (;;)
    {
        SkipSpaces();
        if (*p == L'+') { p++; v += ParseTerm(); }
        else if (*p == L'-') { p++; v -= ParseTerm(); }
        else break;
    }
    return v;
}

static void Calculate(void)
{
    wchar_t buf[256];
    GetWindowTextW(g_hEdit, buf, 256);

    p = buf;
    g_err = 0;
    double result = ParseExpr();
    SkipSpaces();
    if (*p != L'\0' && !g_err) g_err = 1;

    if (g_err == 2)      SetWindowTextW(g_hEdit, L"Ділення на нуль");
    else if (g_err)      SetWindowTextW(g_hEdit, L"Помилка");
    else
    {
        wchar_t out[64];
        swprintf(out, 64, L"%.10g", result);
        SetWindowTextW(g_hEdit, out);
    }
    g_fresh = TRUE;
}

static void AppendText(const wchar_t *s)
{
    int len = GetWindowTextLengthW(g_hEdit);
    SendMessageW(g_hEdit, EM_SETSEL, len, len);
    SendMessageW(g_hEdit, EM_REPLACESEL, FALSE, (LPARAM)s);
}

static void OnButton(const wchar_t *t)
{
    wchar_t cur[256];

    if (wcscmp(t, L"C") == 0) { SetWindowTextW(g_hEdit, L""); g_fresh = FALSE; return; }

    if (wcscmp(t, L"=") == 0) { Calculate(); return; }

    if (wcscmp(t, L"\x232B") == 0)
    {
        GetWindowTextW(g_hEdit, cur, 256);
        int n = (int)wcslen(cur);
        if (g_fresh) { cur[0] = 0; g_fresh = FALSE; }
        else if (n > 0) cur[n - 1] = 0;
        SetWindowTextW(g_hEdit, cur);
        return;
    }

    BOOL isOp = (wcschr(L"+-*/", t[0]) != NULL);
    if (g_fresh)
    {
        GetWindowTextW(g_hEdit, cur, 256);
        BOOL isError = (cur[0] != L'-' && !iswdigit(cur[0]));
        if (!isOp || isError) SetWindowTextW(g_hEdit, L"");
        g_fresh = FALSE;
    }
    AppendText(t);
}

static LRESULT CALLBACK WndProc(HWND hwnd, UINT msg, WPARAM wParam, LPARAM lParam)
{
    switch (msg)
    {
    case WM_CREATE:
    {
        HINSTANCE hInst = ((LPCREATESTRUCT)lParam)->hInstance;
        g_hFont = CreateFontW(-22, 0, 0, 0, FW_NORMAL, 0, 0, 0, DEFAULT_CHARSET,
                              0, 0, CLEARTYPE_QUALITY, 0, L"Segoe UI");

        g_hEdit = CreateWindowExW(WS_EX_CLIENTEDGE, L"EDIT", L"",
                                  WS_CHILD | WS_VISIBLE | ES_RIGHT | ES_AUTOHSCROLL,
                                  GAP, GAP, COLS * BTN_W + (COLS - 1) * GAP, EDIT_H,
                                  hwnd, (HMENU)ID_EDIT, hInst, NULL);
        SendMessageW(g_hEdit, WM_SETFONT, (WPARAM)g_hFont, TRUE);

        for (int r = 0; r < ROWS; r++)
            for (int c = 0; c < COLS; c++)
            {
                HWND b = CreateWindowExW(0, L"BUTTON", g_labels[r][c],
                            WS_CHILD | WS_VISIBLE | BS_PUSHBUTTON,
                            GAP + c * (BTN_W + GAP),
                            GAP + EDIT_H + GAP + r * (BTN_H + GAP),
                            BTN_W, BTN_H,
                            hwnd, (HMENU)(INT_PTR)(ID_BTN0 + r * COLS + c), hInst, NULL);
                SendMessageW(b, WM_SETFONT, (WPARAM)g_hFont, TRUE);
            }
        return 0;
    }

    case WM_COMMAND:
        if (HIWORD(wParam) == BN_CLICKED && LOWORD(wParam) >= ID_BTN0)
        {
            int idx = LOWORD(wParam) - ID_BTN0;
            OnButton(g_labels[idx / COLS][idx % COLS]);
            SetFocus(hwnd);
        }
        return 0;

    case WM_DESTROY:
        DeleteObject(g_hFont);
        PostQuitMessage(0);
        return 0;
    }
    return DefWindowProcW(hwnd, msg, wParam, lParam);
}

int WINAPI wWinMain(HINSTANCE hInst, HINSTANCE hPrev, PWSTR cmd, int nShow)
{
    WNDCLASSW wc = {0};
    wc.lpfnWndProc   = WndProc;
    wc.hInstance     = hInst;
    wc.hCursor       = LoadCursor(NULL, IDC_ARROW);
    wc.hbrBackground = (HBRUSH)(COLOR_BTNFACE + 1);
    wc.lpszClassName = L"CalcWnd";
    RegisterClassW(&wc);

    RECT rc = { 0, 0,
                COLS * BTN_W + (COLS + 1) * GAP,
                EDIT_H + ROWS * BTN_H + (ROWS + 2) * GAP };
    DWORD style = WS_OVERLAPPED | WS_CAPTION | WS_SYSMENU | WS_MINIMIZEBOX;
    AdjustWindowRect(&rc, style, FALSE);

    HWND hwnd = CreateWindowExW(0, wc.lpszClassName, L"Калькулятор",
                                style | WS_VISIBLE,
                                CW_USEDEFAULT, CW_USEDEFAULT,
                                rc.right - rc.left, rc.bottom - rc.top,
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
