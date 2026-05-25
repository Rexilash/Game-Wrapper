#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#include <tlhelp32.h>
#include <psapi.h>
#include <iostream>
#include <vector>
#include <string>
#include <sstream>
#include <thread>
#include <atomic>

struct WindowInfo {
  DWORD pid;
  HWND hwnd;
  wchar_t windowTitle[256];
};

struct EnumContext {
  WindowInfo* list;
  int maxCount;
  int currentCount;
};

BOOL CALLBACK EnumWindowsProc(HWND hwnd, LPARAM lParam) {
  EnumContext* context = reinterpret_cast<EnumContext*>(lParam);
  if (context->currentCount >= context->maxCount) return FALSE;

  if (!IsWindowVisible(hwnd)) return TRUE;

  int length = GetWindowTextLengthW(hwnd);
  if (length == 0) return TRUE;

  HWND shellHwnd = GetShellWindow();
  if (hwnd == shellHwnd) return TRUE;

  WindowInfo& info = context->list[context->currentCount];
  GetWindowTextW(hwnd, info.windowTitle, 256);
  
  GetWindowThreadProcessId(hwnd, &info.pid);
  info.hwnd = hwnd;

  context->currentCount++;
  return TRUE;
}


// process list
__declspec(dllexport) int GetVisibleWindows(WindowInfo* windowList, int maxCount) {
  EnumContext context = { windowList, maxCount, 0 };
      
    // Enumerate all top-level windows on the screen
  EnumWindows(EnumWindowsProc, reinterpret_cast<LPARAM>(&context));
      
  return context.currentCount; // Returns the total count of active, visible windows
}
// window style and res
__declspec(dllexport) void ApplyWindowSettings(HWND gameHWND, int mode, int width, int height) {
  if (!gameHWND || !IsWindow(gameHWND)) return;
  
  LONG lStyle = GetWindowLong(gameHWND, GWL_STYLE);

  if (mode == 0) {
    lStyle &= ~(WS_CAPTION | WS_THICKFRAME | WS_MINIMIZEBOX | WS_MAXIMIZEBOX | WS_SYSMENU);
    lStyle |= WS_POPUP | WS_VISIBLE;
    SetWindowLong(gameHWND, GWL_STYLE, lStyle);
    SetWindowPos(gameHWND, HWND_NOTOPMOST, 0, 0, width, height, SWP_FRAMECHANGED | SWP_NOACTIVATE | SWP_SHOWWINDOW);
    SendMessage(gameHWND, WM_NCACTIVATE, TRUE, 0);
  }
  else if (mode == 1) {
    lStyle |= (WS_CAPTION | WS_THICKFRAME | WS_SYSMENU);
    SetWindowLong(gameHWND, GWL_STYLE, lStyle);
    SetWindowPos(gameHWND, HWND_NOTOPMOST, 100, 100, width, height,  SWP_FRAMECHANGED | SWP_SHOWWINDOW);
  }
}

// CPU limits
__declspec(dllexport) bool SetCpuCoreLimit(DWORD processID, DWORD_PTR coreBitmask) {
  HANDLE hProcess = OpenProcess(PROCESS_SET_INFORMATION, FALSE, processID);
  if (hProcess == NULL) return false;

  bool result = SetProcessAffinityMask(hProcess, coreBitmask);
  CloseHandle(hProcess);
  return result;
}

/* engine cap for fps
__declspec (dllexport) void ThrottleProcessThreads(DWORD processID,  double targetFrameTimeMs) {
  HANDLE hThreadSnap = CreateToolhelp32Snapshot(TH32CS_SNAPTHREAD, 0);
  if (hThreadSnap == INVALID_HANDLE_VALUE) return;

  THREADENTRY32 te32;
  te32.dwSize = sizeof(THREADENTRY32);

  if (Thread32First(hThreadSnap, &te32)) {
    do {
      if (te32.th32OwnerProcessID == processID) {
        HANDLE hThread = OpenThread(THREAD_SUSPEND_RESUME, FALSE, te32.th32ThreadID);
        if (hThread != NULL) {
          SuspendThread(hThread);
          Sleep(static_cast<DWORD>(targetFrameTimeMs));
          ResumeThread(hThread);
          CloseHandle(hThread);
        }
      }
    } while (Thread32Next(hThreadSnap, &te32));
  }
  CloseHandle(hThreadSnap);
}*/

std::atomic<bool> g_isThrottling{false};
std::thread g_throttleThread;

void ThrottleWorkerLoop(DWORD processID, double targetFrameTimeMs) {
  std::cout << "[Engine] Background throttle look active for PID: " << processID << "\n";

  while (g_isThrottling) {
    HANDLE hThreadSnap = CreateToolhelp32Snapshot(TH32CS_SNAPTHREAD, 0);
    if (hThreadSnap == INVALID_HANDLE_VALUE) break;

    THREADENTRY32 te32;
    te32.dwSize = sizeof(THREADENTRY32);

    if (Thread32First(hThreadSnap, &te32)) {
      do {
        if (te32.th32OwnerProcessID == processID) {
          HANDLE hThread = OpenThread(THREAD_SUSPEND_RESUME, FALSE, te32.th32ThreadID);
          if (hThread != NULL) {
            SuspendThread(hThread);
            Sleep(static_cast<DWORD>(targetFrameTimeMs));
            ResumeThread(hThread);
            CloseHandle(hThread);
          }
        }
      } while (Thread32Next(hThreadSnap, &te32) && g_isThrottling);
    }
    CloseHandle(hThreadSnap);
    if (!g_isThrottling) break;

    Sleep(1);
  }
}

void StartThrottling(DWORD processID, double targetFrameTimeMs) {
  if (g_isThrottling) {
    g_isThrottling = false;
    if (g_throttleThread.joinable()) g_throttleThread.join();
  }
  if (targetFrameTimeMs > 0) {
    g_isThrottling = true;
    g_throttleThread = std::thread(ThrottleWorkerLoop, processID, targetFrameTimeMs);
  }
}

/*
HWND g_crosshairHWND = NULL;

 crosshair
__declspec(dllexport) HWND CreateAttachedCrosshair(HWND gameHWND, int r, int g, int b, int size) {
  if(!gameHWND || !IsWindow(gameHWND)) return NULL;

  if (g_crosshairHWND && IsWindow(g_crosshairHWND)) {
    DestroyWindow(g_crosshairHWND);
    g_crosshairHWND = NULL;
  }

  HINSTANCE hInstance = GetModuleHandle(NULL);
  LPCWSTR className = L"AttachedCrosshairClass";

  WNDCLASSW checkWc;
  if (!GetClassInfoW(hInstance, className, &checkWc)) {
    WNDCLASSW wc = {};
    wc.lpfnWndProc = DefWindowProcW;
    wc.hInstance = hInstance;
    wc.lpszClassName = className;
    wc.hbrBackground = (HBRUSH)GetStockObject(BLACK_BRUSH);
    RegisterClassW(&wc);
  }
  

  RECT rect;
  GetClientRect(gameHWND, &rect);

  double centerX = static_cast<double>(rect.right - rect.left) / 2.0;
  double centerY = static_cast<double>(rect.bottom - rect.top) / 2.0;

  double posX = centerX - (static_cast<double>(size) / 2.0);
  double posY = centerY - (static_cast<double>(size) / 2.0);

  g_crosshairHWND = CreateWindowExW(
    WS_EX_LAYERED | WS_EX_TRANSPARENT,
    className, L"",
    WS_CHILD | WS_VISIBLE,
    static_cast<int>(posX), static_cast<int>(posY), size, size,
    gameHWND, NULL, hInstance, NULL
  );
  SetLayeredWindowAttributes(g_crosshairHWND, RGB(0, 0, 0), 255, LWA_COLORKEY);
  return g_crosshairHWND;
} */

__declspec(dllexport) void GetPrimaryDisplayResolution(int* width, int* height) {
  *width = GetSystemMetrics(SM_CXSCREEN);
  *height = GetSystemMetrics(SM_CYSCREEN);
}

__declspec(dllexport) int GetCpuCoreCount() {
  SYSTEM_INFO sysInfo;
  GetSystemInfo(&sysInfo);
  return static_cast<int>(sysInfo.dwNumberOfProcessors);
}

std::vector<std::string> splitString(const std::string& str, char delimiter) {
  std::vector<std::string> tokens;
  std::string token;
  std::stringstream ss(str);
  while(std::getline(ss, token, delimiter)) {
    tokens.push_back(token);
  }
  return tokens;
}

std::string utf16ToUtf8(const wchar_t* wstr) {
  if (!wstr) return "";
  int sizeNeeded = WideCharToMultiByte(CP_UTF8, 0, wstr, -1, NULL, 0, NULL, NULL);
  std::string strTo(sizeNeeded - 1, 0);
  WideCharToMultiByte(CP_UTF8, 0, wstr, -1, &strTo[0], sizeNeeded, NULL, NULL);
  return strTo;
}

void processIncomingCommand(const std::string& command) {
  if (command.empty()) return;

  if (command.rfind("STOP_THROTTLE", 0) == 0) {
    g_isThrottling = false;
    if (g_throttleThread.joinable()) g_throttleThread.join();
    std::cout << "[Pipe] Throttle engine loop halted smoothly. \n";
    return;
  }

  std::vector<std::string> params = splitString(command, ',');
  if (params.size() < 7) return;

  HWND hwnd = reinterpret_cast<HWND>(std::stoull(params[0]));
  DWORD pid = std::stoul(params[1]);
  int windowMode = std::stoi(params[2]);
  int width = std::stoi(params[3]);
  int height = std::stoi(params[4]);
  DWORD_PTR mask = static_cast<DWORD_PTR>(std::stoull(params[5]));
  double fps = std::stod(params[6]);

  ApplyWindowSettings(hwnd, windowMode, width, height);
  SetCpuCoreLimit(pid, mask);

  if (fps > 0) {
    double frameBudgetMs = 1000.0 / fps;
    StartThrottling(pid, frameBudgetMs);
  }
}

int main() {
  while (true) {
    HANDLE hPipe = CreateNamedPipeA(
      "\\\\.\\pipe\\EnginePipe",
      PIPE_ACCESS_DUPLEX,
      PIPE_TYPE_MESSAGE | PIPE_READMODE_MESSAGE | PIPE_WAIT,
      1, 2048, 2048, 0, NULL
    );

    if (hPipe == INVALID_HANDLE_VALUE) {
      Sleep(1000);
      continue;
    }

    BOOL connected = ConnectNamedPipe(hPipe, NULL) ? TRUE : (GetLastError() == ERROR_PIPE_CONNECTED);

    if (connected) {
      char buffer[2048] = {0};
      DWORD bytesRead = 0;

      if (ReadFile(hPipe, buffer, sizeof(buffer) - 1, &bytesRead, NULL)) {
        std::string request(buffer);

        if(request.rfind("GET_SPECS", 0) == 0) {
          int screenWidth = GetSystemMetrics(SM_CXSCREEN);
          int screenHeight = GetSystemMetrics(SM_CYSCREEN);

          SYSTEM_INFO sysInfo;
          GetSystemInfo(&sysInfo);
          int coreCount = sysInfo.dwNumberOfProcessors;

          WindowInfo rawWindows[50];
          int totalWindows = GetVisibleWindows(rawWindows, 50);

          std::stringstream responseStream;
          responseStream << screenWidth << "," << screenHeight << "," << coreCount;

          for (int i = 0; i < totalWindows; i++) {
            responseStream << "|" <<  rawWindows[i].pid
            << "," << reinterpret_cast<uintptr_t>(rawWindows[i].hwnd)
            << "," << utf16ToUtf8(rawWindows[i].windowTitle);
          }
          responseStream << "\n";

          std::string outData = responseStream.str();
          DWORD bytesWritten = 0;
          WriteFile(hPipe, outData.c_str(), static_cast<DWORD>(outData.length()), &bytesWritten, NULL);
          FlushFileBuffers(hPipe);
        }
        else {
          processIncomingCommand(request);
          std::string ack = "SUCCESS\n";
          DWORD bytesWritten = 0;
          WriteFile(hPipe, ack.c_str(), static_cast<DWORD>(ack.length()), &bytesWritten, NULL);
          FlushFileBuffers(hPipe);
        }
      }
    }
    DisconnectNamedPipe(hPipe);
    CloseHandle(hPipe);
  }
  g_isThrottling = false;
  if (g_throttleThread.joinable()) g_throttleThread.join();
  return 0;
}
