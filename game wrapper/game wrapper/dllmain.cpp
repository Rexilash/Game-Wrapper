#include "pch.h"
#include <windows.h>
#include <iostream>


void ApplyHardwareLimits() {

	// path to ini.file
	LPCSTR iniPath = ".\\settings.ini";

	// read values from ini file and default arguments
	int coreCount = GetPrivateProfileIntA("Limits", "CoreCount", 4, iniPath);
	int ramLimitMB = GetPrivateProfileIntA("Limits", "MaxRAM_MB", 4096, iniPath);

	
	HANDLE hProcess = GetCurrentProcess();

	// CPU affinity
	DWORD_PTR mask = (1ULL << coreCount) - 1;
	SetProcessAffinityMask(hProcess, mask);

	// RAM limits
	SIZE_T maxMemory = (SIZE_T)ramLimitMB * 1024 * 1024;
	SetProcessWorkingSetSizeEx(hProcess, (SIZE_T)512 * 1024 * 1024, maxMemory, QUOTA_LIMITS_HARDWS_MAX_ENABLE);
}

void ForceBorderLess(HWND hwnd) {
	if (hwnd == NULL) return;

	LPCSTR iniPath = ".\\settings.ini";

	// screen res
	int screenW = GetSystemMetrics(SM_CXSCREEN);
	int screenH = GetSystemMetrics(SM_CYSCREEN);

	int targetW = GetPrivateProfileIntA("Video", "Wdth", screenW, iniPath);
	int targetH = GetPrivateProfileIntA("Video", "Height", screenH, iniPath);

	// remove window styling
	SetWindowLong(hwnd, GWL_STYLE, WS_POPUP | WS_VISIBLE);

	// move and resize to fill screen
	SetWindowPos(hwnd, HWND_TOP, 0, 0, screenW, screenH, SWP_FRAMECHANGED | SWP_SHOWWINDOW);

	SetWindowPos(hwnd, HWND_TOP, 0, 0, screenW, screenH, SWP_NOMOVE | SWP_NOSIZE | SWP_NOZORDER | SWP_FRAMECHANGED);
}

void DrawDynamicCrosshir(HWND hwnd) {
	HDC hdc = GetDC(hwnd);
	RECT rect;
	GetClientRect(hwnd, &rect);

	int w = rect.right - rect.left;
	int h = rect.bottom - rect.top;
	int centerX = w / 2;
	int centerY = h / 2;

	int thickness = (int)(h * 0.002);

	HPEN hPen = CreatePen(PS_SOLID, thickness, RGB(0, 0, 0));
	SelectObject(hdc, hPen);

	//horizontalLine
	MoveToEx(hdc, 0, h / 2, NULL);
	LineTo(hdc, w, h / 2);

	//verticalLine
	MoveToEx(hdc, w / 2, 0, NULL);
	LineTo(hdc, w / 2, h);

	ReleaseDC(hwnd, hdc);
	DeleteObject(hPen);
}

struct EnumData {
	DWORD dwProcessId;
	HWND hWnd;
};

BOOL CALLBACK EnumProc(HWND hWnd, LPARAM lParam) {
	EnumData& data = *(EnumData*)lParam;
	DWORD dwProcessId;
	GetWindowThreadProcessId(hWnd, &dwProcessId);

	if (data.dwProcessId == dwProcessId && GetWindow(hWnd, GW_OWNER) == NULL && IsWindowVisible(hWnd)) {
		data.hWnd = hWnd;
		return FALSE;
	}
	return TRUE;
}

HWND FindMainWindow() {
	EnumData data = { GetCurrentProcessId(), NULL };
	EnumWindows(EnumProc, (LPARAM)&data);
	return data.hWnd;
}

DWORD WINAPI MainThread(LPVOID lpParam) {
	HWND hwnd = NULL;
	DWORD keyHoldStartTime = 0;
	const DWORD holdDuration = 5000;

	while (hwnd == NULL) {
		hwnd = FindMainWindow();
	}

	// Read the toggle from the INI
	LPCSTR iniPath = ".\\settings.ini";
	int crosshairEnabled = GetPrivateProfileIntA("Features", "Crosshair", 0, iniPath);

	while (true) {
		if (crosshairEnabled == 1) {
			DrawDynamicCrosshir(hwnd);
		}
		if (GetAsyncKeyState(VK_END) & 0x8000) {
			if (keyHoldStartTime == 0) {
				keyHoldStartTime = GetTickCount();
			}
			else if (GetTickCount() - keyHoldStartTime >= holdDuration) {
				break;
			}
		}
		else {
			keyHoldStartTime = 0;
		}
		Sleep(200);
	}

	return 0;
}

BOOL APIENTRY DllMain(HMODULE hModule, DWORD ul_reason_for_call, LPVOID lpReserved) {
	switch (ul_reason_for_call) {
	case DLL_PROCESS_ATTACH:
		ApplyHardwareLimits(); // Runs once
		CreateThread(NULL, 0, MainThread, hModule, 0, NULL); // Runs forever
		break;
	}
	return TRUE;
}