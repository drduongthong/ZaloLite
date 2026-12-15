using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace ZaloLiteApp
{
    #region WebView2 COM Interop (Zero external DLLs)

    [StructLayout(LayoutKind.Sequential)]
    internal struct RECT
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct EventRegistrationToken
    {
        public long Value;
    }

    [ComImport, Guid("2fde08a8-1e9a-4766-8c05-95a9ceb9d1c5"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface ICoreWebView2EnvironmentOptions
    {
        [return: MarshalAs(UnmanagedType.LPWStr)]
        string get_AdditionalBrowserArguments();
        void put_AdditionalBrowserArguments([MarshalAs(UnmanagedType.LPWStr)] string value);

        [return: MarshalAs(UnmanagedType.LPWStr)]
        string get_Language();
        void put_Language([MarshalAs(UnmanagedType.LPWStr)] string value);

        [return: MarshalAs(UnmanagedType.LPWStr)]
        string get_TargetCompatibleBrowserVersion();
        void put_TargetCompatibleBrowserVersion([MarshalAs(UnmanagedType.LPWStr)] string value);

        [return: MarshalAs(UnmanagedType.Bool)]
        bool get_AllowSingleSignOnUsingOSPrimaryAccount();
        void put_AllowSingleSignOnUsingOSPrimaryAccount([MarshalAs(UnmanagedType.Bool)] bool value);
    }

    [ComImport, Guid("4e8a3389-c9d8-4bd2-b6b5-124fee6cc14d"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface ICoreWebView2CreateCoreWebView2EnvironmentCompletedHandler
    {
        [PreserveSig]
        int Invoke(int errorCode, [MarshalAs(UnmanagedType.Interface)] ICoreWebView2Environment createdEnvironment);
    }

    [ComImport, Guid("b96d755e-0319-4e92-a296-23436f46a1fc"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface ICoreWebView2Environment
    {
        [PreserveSig]
        int CreateCoreWebView2Controller(IntPtr parentWindow, [MarshalAs(UnmanagedType.Interface)] ICoreWebView2CreateCoreWebView2ControllerCompletedHandler handler);
        [PreserveSig]
        int CreateWebResourceResponse(IntPtr content, int statusCode, [MarshalAs(UnmanagedType.LPWStr)] string reasonPhrase, [MarshalAs(UnmanagedType.LPWStr)] string headers, out IntPtr response);
        [PreserveSig]
        int get_BrowserVersionString([MarshalAs(UnmanagedType.LPWStr)] out string versionInfo);
        [PreserveSig]
        int add_NewBrowserVersionAvailable(IntPtr eventHandler, out EventRegistrationToken token);
        [PreserveSig]
        int remove_NewBrowserVersionAvailable(EventRegistrationToken token);
    }

    [ComImport, Guid("6c4819f3-c9b7-4260-8127-c9f5bde7f68c"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface ICoreWebView2CreateCoreWebView2ControllerCompletedHandler
    {
        [PreserveSig]
        int Invoke(int errorCode, [MarshalAs(UnmanagedType.Interface)] ICoreWebView2Controller createdController);
    }

    [ComImport, Guid("4d00c0d1-9434-4eb6-8078-8697a560334f"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface ICoreWebView2Controller
    {
        [PreserveSig] int get_IsVisible([MarshalAs(UnmanagedType.Bool)] out bool isVisible);
        [PreserveSig] int put_IsVisible([MarshalAs(UnmanagedType.Bool)] bool isVisible);
        [PreserveSig] int get_Bounds(out RECT bounds);
        [PreserveSig] int put_Bounds(RECT bounds);
        [PreserveSig] int get_ZoomFactor(out double zoomFactor);
        [PreserveSig] int put_ZoomFactor(double zoomFactor);
        [PreserveSig] int add_ZoomFactorChanged(IntPtr eventHandler, out EventRegistrationToken token);
        [PreserveSig] int remove_ZoomFactorChanged(EventRegistrationToken token);
        [PreserveSig] int SetBoundsAndZoomFactor(RECT bounds, double zoomFactor);
        [PreserveSig] int MoveFocus(int reason);
        [PreserveSig] int add_MoveFocusRequested(IntPtr eventHandler, out EventRegistrationToken token);
        [PreserveSig] int remove_MoveFocusRequested(EventRegistrationToken token);
        [PreserveSig] int add_GotFocus(IntPtr eventHandler, out EventRegistrationToken token);
        [PreserveSig] int remove_GotFocus(EventRegistrationToken token);
        [PreserveSig] int add_LostFocus(IntPtr eventHandler, out EventRegistrationToken token);
        [PreserveSig] int remove_LostFocus(EventRegistrationToken token);
        [PreserveSig] int add_AcceleratorKeyPressed(IntPtr eventHandler, out EventRegistrationToken token);
        [PreserveSig] int remove_AcceleratorKeyPressed(EventRegistrationToken token);
        [PreserveSig] int get_ParentWindow(out IntPtr parentWindow);
        [PreserveSig] int put_ParentWindow(IntPtr parentWindow);
        [PreserveSig] int NotifyParentWindowPositionChanged();
        [PreserveSig] int Close();
        [PreserveSig] int get_CoreWebView2([MarshalAs(UnmanagedType.Interface)] out ICoreWebView2 coreWebView2);
    }

    [ComImport, Guid("e562e4f0-d7fa-43ac-8d71-c05150499f00"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface ICoreWebView2Settings
    {
        [PreserveSig] int get_IsScriptEnabled([MarshalAs(UnmanagedType.Bool)] out bool isScriptEnabled);
        [PreserveSig] int put_IsScriptEnabled([MarshalAs(UnmanagedType.Bool)] bool isScriptEnabled);
        [PreserveSig] int get_IsWebMessageEnabled([MarshalAs(UnmanagedType.Bool)] out bool isWebMessageEnabled);
        [PreserveSig] int put_IsWebMessageEnabled([MarshalAs(UnmanagedType.Bool)] bool isWebMessageEnabled);
        [PreserveSig] int get_AreDefaultScriptDialogsEnabled([MarshalAs(UnmanagedType.Bool)] out bool areDefaultScriptDialogsEnabled);
        [PreserveSig] int put_AreDefaultScriptDialogsEnabled([MarshalAs(UnmanagedType.Bool)] bool areDefaultScriptDialogsEnabled);
        [PreserveSig] int get_IsStatusBarEnabled([MarshalAs(UnmanagedType.Bool)] out bool isStatusBarEnabled);
        [PreserveSig] int put_IsStatusBarEnabled([MarshalAs(UnmanagedType.Bool)] bool isStatusBarEnabled);
        [PreserveSig] int get_AreDevToolsEnabled([MarshalAs(UnmanagedType.Bool)] out bool areDevToolsEnabled);
        [PreserveSig] int put_AreDevToolsEnabled([MarshalAs(UnmanagedType.Bool)] bool areDevToolsEnabled);
        [PreserveSig] int get_AreDefaultContextMenusEnabled([MarshalAs(UnmanagedType.Bool)] out bool enabled);
        [PreserveSig] int put_AreDefaultContextMenusEnabled([MarshalAs(UnmanagedType.Bool)] bool enabled);
        [PreserveSig] int get_AreHostObjectsAllowed([MarshalAs(UnmanagedType.Bool)] out bool allowed);
        [PreserveSig] int put_AreHostObjectsAllowed([MarshalAs(UnmanagedType.Bool)] bool allowed);
        [PreserveSig] int get_IsZoomControlEnabled([MarshalAs(UnmanagedType.Bool)] out bool enabled);
        [PreserveSig] int put_IsZoomControlEnabled([MarshalAs(UnmanagedType.Bool)] bool enabled);
        [PreserveSig] int get_IsBuiltInErrorPageEnabled([MarshalAs(UnmanagedType.Bool)] out bool enabled);
        [PreserveSig] int put_IsBuiltInErrorPageEnabled([MarshalAs(UnmanagedType.Bool)] bool enabled);
    }

    [ComImport, Guid("d4c185fe-c81c-4989-97af-2d3fa7ab5651"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface ICoreWebView2NewWindowRequestedEventHandler
    {
        [PreserveSig]
        int Invoke([MarshalAs(UnmanagedType.Interface)] ICoreWebView2 sender, [MarshalAs(UnmanagedType.Interface)] ICoreWebView2NewWindowRequestedEventArgs args);
    }

    [ComImport, Guid("34acb11c-fc37-4418-9132-f9c21d1eafb9"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface ICoreWebView2NewWindowRequestedEventArgs
    {
        [PreserveSig] int get_Uri([MarshalAs(UnmanagedType.LPWStr)] out string uri);
        [PreserveSig] int put_NewWindow([MarshalAs(UnmanagedType.Interface)] ICoreWebView2 newWindow);
        [PreserveSig] int get_NewWindow([MarshalAs(UnmanagedType.Interface)] out ICoreWebView2 newWindow);
        [PreserveSig] int put_Handled([MarshalAs(UnmanagedType.Bool)] bool handled);
        [PreserveSig] int get_Handled([MarshalAs(UnmanagedType.Bool)] out bool handled);
        [PreserveSig] int get_IsUserInitiated([MarshalAs(UnmanagedType.Bool)] out bool isUserInitiated);
        [PreserveSig] int GetDeferral(out IntPtr deferral);
        [PreserveSig] int get_WindowFeatures(out IntPtr value);
    }

    [ComImport, Guid("15e1c6a3-c72a-4df3-91d7-d097fbec6bfd"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface ICoreWebView2PermissionRequestedEventHandler
    {
        [PreserveSig]
        int Invoke([MarshalAs(UnmanagedType.Interface)] ICoreWebView2 sender, [MarshalAs(UnmanagedType.Interface)] ICoreWebView2PermissionRequestedEventArgs args);
    }

    [ComImport, Guid("973ae2ef-ff18-4894-8fb2-3c758f046810"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface ICoreWebView2PermissionRequestedEventArgs
    {
        [PreserveSig] int get_Uri([MarshalAs(UnmanagedType.LPWStr)] out string uri);
        [PreserveSig] int get_PermissionKind(out int permissionKind);
        [PreserveSig] int get_IsUserInitiated([MarshalAs(UnmanagedType.Bool)] out bool isUserInitiated);
        [PreserveSig] int get_State(out int state);
        [PreserveSig] int put_State(int state);
        [PreserveSig] int GetDeferral(out IntPtr deferral);
    }

    [ComImport, Guid("f5f2b923-953e-4042-9f95-f3a118e1afd4"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface ICoreWebView2DocumentTitleChangedEventHandler
    {
        [PreserveSig]
        int Invoke([MarshalAs(UnmanagedType.Interface)] ICoreWebView2 sender, [MarshalAs(UnmanagedType.IUnknown)] object args);
    }

    [ComImport, Guid("76eceacb-0462-4d94-ac83-423a6793775e"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface ICoreWebView2
    {
        [PreserveSig] int get_Settings([MarshalAs(UnmanagedType.Interface)] out ICoreWebView2Settings settings);
        [PreserveSig] int get_Source([MarshalAs(UnmanagedType.LPWStr)] out string uri);
        [PreserveSig] int Navigate([MarshalAs(UnmanagedType.LPWStr)] string uri);
        [PreserveSig] int NavigateToString([MarshalAs(UnmanagedType.LPWStr)] string htmlContent);
        [PreserveSig] int add_NavigationStarting(IntPtr eventHandler, out EventRegistrationToken token);
        [PreserveSig] int remove_NavigationStarting(EventRegistrationToken token);
        [PreserveSig] int add_ContentLoading(IntPtr eventHandler, out EventRegistrationToken token);
        [PreserveSig] int remove_ContentLoading(EventRegistrationToken token);
        [PreserveSig] int add_SourceChanged(IntPtr eventHandler, out EventRegistrationToken token);
        [PreserveSig] int remove_SourceChanged(EventRegistrationToken token);
        [PreserveSig] int add_HistoryChanged(IntPtr eventHandler, out EventRegistrationToken token);
        [PreserveSig] int remove_HistoryChanged(EventRegistrationToken token);
        [PreserveSig] int add_NavigationCompleted(IntPtr eventHandler, out EventRegistrationToken token);
        [PreserveSig] int remove_NavigationCompleted(EventRegistrationToken token);
        [PreserveSig] int add_FrameNavigationStarting(IntPtr eventHandler, out EventRegistrationToken token);
        [PreserveSig] int remove_FrameNavigationStarting(EventRegistrationToken token);
        [PreserveSig] int add_FrameNavigationCompleted(IntPtr eventHandler, out EventRegistrationToken token);
        [PreserveSig] int remove_FrameNavigationCompleted(EventRegistrationToken token);
        [PreserveSig] int add_ScriptDialogOpening(IntPtr eventHandler, out EventRegistrationToken token);
        [PreserveSig] int remove_ScriptDialogOpening(EventRegistrationToken token);
        [PreserveSig] int add_PermissionRequested([MarshalAs(UnmanagedType.Interface)] ICoreWebView2PermissionRequestedEventHandler eventHandler, out EventRegistrationToken token);
        [PreserveSig] int remove_PermissionRequested(EventRegistrationToken token);
        [PreserveSig] int add_ProcessFailed(IntPtr eventHandler, out EventRegistrationToken token);
        [PreserveSig] int remove_ProcessFailed(EventRegistrationToken token);
        [PreserveSig] int AddScriptToExecuteOnDocumentCreated([MarshalAs(UnmanagedType.LPWStr)] string javaScript, IntPtr handler);
        [PreserveSig] int RemoveScriptToExecuteOnDocumentCreated([MarshalAs(UnmanagedType.LPWStr)] string id);
        [PreserveSig] int ExecuteScript([MarshalAs(UnmanagedType.LPWStr)] string javaScript, IntPtr handler);
        [PreserveSig] int CapturePreview(int imageFormat, IntPtr imageStream, IntPtr handler);
        [PreserveSig] int Reload();
        [PreserveSig] int PostWebMessageAsJson([MarshalAs(UnmanagedType.LPWStr)] string webMessageAsJson);
        [PreserveSig] int PostWebMessageAsString([MarshalAs(UnmanagedType.LPWStr)] string webMessageAsString);
        [PreserveSig] int add_WebMessageReceived(IntPtr eventHandler, out EventRegistrationToken token);
        [PreserveSig] int remove_WebMessageReceived(EventRegistrationToken token);
        [PreserveSig] int CallDevToolsProtocolMethod([MarshalAs(UnmanagedType.LPWStr)] string methodName, [MarshalAs(UnmanagedType.LPWStr)] string parametersAsJson, IntPtr handler);
        [PreserveSig] int get_BrowserProcessId(out uint value);
        [PreserveSig] int get_CanGoBack([MarshalAs(UnmanagedType.Bool)] out bool canGoBack);
        [PreserveSig] int get_CanGoForward([MarshalAs(UnmanagedType.Bool)] out bool canGoForward);
        [PreserveSig] int GoBack();
        [PreserveSig] int GoForward();
        [PreserveSig] int GetDevToolsProtocolEventReceiver([MarshalAs(UnmanagedType.LPWStr)] string eventName, out IntPtr receiver);
        [PreserveSig] int Stop();
        [PreserveSig] int add_NewWindowRequested([MarshalAs(UnmanagedType.Interface)] ICoreWebView2NewWindowRequestedEventHandler eventHandler, out EventRegistrationToken token);
        [PreserveSig] int remove_NewWindowRequested(EventRegistrationToken token);
        [PreserveSig] int add_DocumentTitleChanged([MarshalAs(UnmanagedType.Interface)] ICoreWebView2DocumentTitleChangedEventHandler eventHandler, out EventRegistrationToken token);
        [PreserveSig] int remove_DocumentTitleChanged(EventRegistrationToken token);
        [PreserveSig] int get_DocumentTitle([MarshalAs(UnmanagedType.LPWStr)] out string title);
        [PreserveSig] int AddHostObjectToScript([MarshalAs(UnmanagedType.LPWStr)] string name, ref object obj);
        [PreserveSig] int RemoveHostObjectFromScript([MarshalAs(UnmanagedType.LPWStr)] string name);
        [PreserveSig] int OpenDevToolsWindow();
        [PreserveSig] int add_ContainsFullScreenElementChanged(IntPtr eventHandler, out EventRegistrationToken token);
        [PreserveSig] int remove_ContainsFullScreenElementChanged(EventRegistrationToken token);
        [PreserveSig] int get_ContainsFullScreenElement([MarshalAs(UnmanagedType.Bool)] out bool containsFullScreenElement);
        [PreserveSig] int add_WebResourceRequested(IntPtr eventHandler, out EventRegistrationToken token);
        [PreserveSig] int remove_WebResourceRequested(EventRegistrationToken token);
        [PreserveSig] int AddWebResourceRequestedFilter([MarshalAs(UnmanagedType.LPWStr)] string uri, int resourceContext);
        [PreserveSig] int RemoveWebResourceRequestedFilter([MarshalAs(UnmanagedType.LPWStr)] string uri, int resourceContext);
        [PreserveSig] int add_WindowCloseRequested(IntPtr eventHandler, out EventRegistrationToken token);
        [PreserveSig] int remove_WindowCloseRequested(EventRegistrationToken token);
    }

    [ClassInterface(ClassInterfaceType.None)]
    internal sealed class EnvironmentOptions : ICoreWebView2EnvironmentOptions
    {
        private string _additionalBrowserArguments = "";
        private string _language = "vi-VN";
        private string _targetCompatibleBrowserVersion = "";
        private bool _allowSso = false;

        public string get_AdditionalBrowserArguments() { return _additionalBrowserArguments ?? ""; }
        public void put_AdditionalBrowserArguments(string value) { _additionalBrowserArguments = value; }
        public string get_Language() { return _language ?? "vi-VN"; }
        public void put_Language(string value) { _language = value; }
        public string get_TargetCompatibleBrowserVersion() { return _targetCompatibleBrowserVersion ?? ""; }
        public void put_TargetCompatibleBrowserVersion(string value) { _targetCompatibleBrowserVersion = value; }
        public bool get_AllowSingleSignOnUsingOSPrimaryAccount() { return _allowSso; }
        public void put_AllowSingleSignOnUsingOSPrimaryAccount(bool value) { _allowSso = value; }
    }

    #endregion

    #region Win32 Native Helpers (EcoQoS, Working Set Trim, Process Tree, Single Instance)

    internal static class NativeWin32
    {
        public const uint PROCESS_QUERY_LIMITED_INFORMATION = 0x1000;
        public const uint PROCESS_SET_QUOTA = 0x0100;
        public const uint PROCESS_SET_INFORMATION = 0x0200;
        public const int ProcessPowerThrottling = 4;
        public const uint PROCESS_POWER_THROTTLING_CURRENT_VERSION = 1;
        public const uint PROCESS_POWER_THROTTLING_EXECUTION_SPEED = 0x1;
        public const uint BELOW_NORMAL_PRIORITY_CLASS = 0x00004000;
        public const uint NORMAL_PRIORITY_CLASS = 0x00000020;
        public const uint TH32CS_SNAPPROCESS = 0x00000002;
        public const int HWND_BROADCAST = 0xFFFF;

        [StructLayout(LayoutKind.Sequential)]
        public struct PROCESS_POWER_THROTTLING_STATE
        {
            public uint Version;
            public uint ControlMask;
            public uint StateMask;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public struct PROCESSENTRY32
        {
            public uint dwSize;
            public uint cntUsage;
            public uint th32ProcessID;
            public IntPtr th32DefaultHeapID;
            public uint th32ModuleID;
            public uint cntThreads;
            public uint th32ParentProcessID;
            public int pcPriClassBase;
            public uint dwFlags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
            public string szExeFile;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern IntPtr LoadLibrary(string lpFileName);

        [DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
        public static extern IntPtr GetProcAddress(IntPtr hModule, string procName);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, uint dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CloseHandle(IntPtr hObject);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetProcessWorkingSetSizeEx(IntPtr hProcess, IntPtr dwMinimumWorkingSetSize, IntPtr dwMaximumWorkingSetSize, uint flags);

        [DllImport("psapi.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool EmptyWorkingSet(IntPtr hProcess);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetPriorityClass(IntPtr hProcess, uint dwPriorityClass);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetProcessInformation(IntPtr hProcess, int ProcessInformationClass, ref PROCESS_POWER_THROTTLING_STATE ProcessInformation, int ProcessInformationSize);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr CreateToolhelp32Snapshot(uint dwFlags, uint th32ProcessID);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool Process32First(IntPtr hSnapshot, ref PROCESSENTRY32 lppe);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool Process32Next(IntPtr hSnapshot, ref PROCESSENTRY32 lppe);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetProcessDpiAwarenessContext(IntPtr dpiContext);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern uint RegisterWindowMessage(string lpString);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        public static void EnableDpiAwareness()
        {
            try
            {
                // DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 = (HANDLE)-4
                SetProcessDpiAwarenessContext(new IntPtr(-4));
            }
            catch { }
        }

        public static List<uint> GetProcessTreePids(uint rootPid)
        {
            var result = new List<uint>();
            if (rootPid == 0) return result;
            var children = new Dictionary<uint, List<uint>>();

            IntPtr snap = CreateToolhelp32Snapshot(TH32CS_SNAPPROCESS, 0);
            if (snap == IntPtr.Zero || snap == new IntPtr(-1))
            {
                result.Add(rootPid);
                return result;
            }
            try
            {
                var pe = new PROCESSENTRY32();
                pe.dwSize = (uint)Marshal.SizeOf(typeof(PROCESSENTRY32));
                if (Process32First(snap, ref pe))
                {
                    do
                    {
                        List<uint> list;
                        if (!children.TryGetValue(pe.th32ParentProcessID, out list))
                        {
                            list = new List<uint>();
                            children[pe.th32ParentProcessID] = list;
                        }
                        list.Add(pe.th32ProcessID);
                    } while (Process32Next(snap, ref pe));
                }
            }
            finally
            {
                CloseHandle(snap);
            }

            var queue = new Queue<uint>();
            var visited = new HashSet<uint>();
            queue.Enqueue(rootPid);
            visited.Add(rootPid);
            while (queue.Count > 0)
            {
                uint cur = queue.Dequeue();
                result.Add(cur);
                List<uint> kids;
                if (children.TryGetValue(cur, out kids))
                {
                    foreach (uint k in kids)
                    {
                        if (visited.Add(k)) queue.Enqueue(k);
                    }
                }
            }
            return result;
        }

        public static void SetEcoModeAndTrim(uint pid, bool enableEco, bool trimRam)
        {
            IntPtr hProc = OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION | PROCESS_SET_QUOTA | PROCESS_SET_INFORMATION, false, pid);
            if (hProc == IntPtr.Zero) return;
            try
            {
                var state = new PROCESS_POWER_THROTTLING_STATE
                {
                    Version = PROCESS_POWER_THROTTLING_CURRENT_VERSION,
                    ControlMask = PROCESS_POWER_THROTTLING_EXECUTION_SPEED,
                    StateMask = enableEco ? PROCESS_POWER_THROTTLING_EXECUTION_SPEED : 0u
                };
                SetProcessInformation(hProc, ProcessPowerThrottling, ref state, Marshal.SizeOf(state));
                SetPriorityClass(hProc, enableEco ? BELOW_NORMAL_PRIORITY_CLASS : NORMAL_PRIORITY_CLASS);

                if (trimRam)
                {
                    EmptyWorkingSet(hProc);
                    SetProcessWorkingSetSizeEx(hProc, new IntPtr(-1), new IntPtr(-1), 0);
                }
            }
            catch { }
            finally
            {
                CloseHandle(hProc);
            }
        }

        public static double GetTotalWorkingSetMB(IEnumerable<uint> pids)
        {
            long bytes = 0;
            foreach (uint pid in pids)
            {
                try
                {
                    using (var p = Process.GetProcessById((int)pid))
                    {
                        bytes += p.WorkingSet64;
                    }
                }
                catch { }
            }
            return bytes / (1024.0 * 1024.0);
        }
    }

    #endregion

    #region Settings & AutoStart

    internal sealed class LiteSettings
    {
        public bool DisableGpu = true;
        public int MaxOldSpaceMB = 256;
        public int WindowWidth = 1120;
        public int WindowHeight = 760;
        public bool StartMinimized = false;

        public static string DataRoot
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ZaloLite"); }
        }

        public static string IniPath
        {
            get { return Path.Combine(DataRoot, "ZaloLite.ini"); }
        }

        public static string WebViewDataDir
        {
            get { return Path.Combine(DataRoot, "WebView2Data"); }
        }

        public static LiteSettings Load()
        {
            var s = new LiteSettings();
            try
            {
                if (!File.Exists(IniPath)) return s;
                foreach (string raw in File.ReadAllLines(IniPath))
                {
                    string line = raw.Trim();
                    if (line.Length == 0 || line.StartsWith("#") || line.StartsWith(";")) continue;
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    string k = line.Substring(0, eq).Trim();
                    string v = line.Substring(eq + 1).Trim();
                    int iv;
                    if (k.Equals("DisableGpu", StringComparison.OrdinalIgnoreCase)) s.DisableGpu = (v == "1" || v.Equals("true", StringComparison.OrdinalIgnoreCase));
                    else if (k.Equals("MaxOldSpaceMB", StringComparison.OrdinalIgnoreCase) && int.TryParse(v, out iv) && iv >= 128 && iv <= 2048) s.MaxOldSpaceMB = iv;
                    else if (k.Equals("WindowWidth", StringComparison.OrdinalIgnoreCase) && int.TryParse(v, out iv) && iv >= 500) s.WindowWidth = iv;
                    else if (k.Equals("WindowHeight", StringComparison.OrdinalIgnoreCase) && int.TryParse(v, out iv) && iv >= 400) s.WindowHeight = iv;
                    else if (k.Equals("StartMinimized", StringComparison.OrdinalIgnoreCase)) s.StartMinimized = (v == "1" || v.Equals("true", StringComparison.OrdinalIgnoreCase));
                }
            }
            catch { }
            return s;
        }

        public void Save()
        {
            try
            {
                Directory.CreateDirectory(DataRoot);
                var lines = new[]
                {
                    "# Cau hinh Zalo Lite (WebView2)",
                    "DisableGpu=" + (DisableGpu ? "1" : "0"),
                    "MaxOldSpaceMB=" + MaxOldSpaceMB,
                    "WindowWidth=" + WindowWidth,
                    "WindowHeight=" + WindowHeight,
                    "StartMinimized=" + (StartMinimized ? "1" : "0")
                };
                File.WriteAllLines(IniPath, lines);
            }
            catch { }
        }

        public static bool IsAutoStartEnabled()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", false))
                {
                    return key != null && key.GetValue("ZaloLite") != null;
                }
            }
            catch { return false; }
        }

        public static void SetAutoStart(bool enable)
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (key == null) return;
                    if (enable)
                        key.SetValue("ZaloLite", "\"" + Application.ExecutablePath + "\" --minimized");
                    else
                        key.DeleteValue("ZaloLite", false);
                }
            }
            catch { }
        }
    }

    #endregion

    internal sealed class ZaloLiteForm : Form,
        ICoreWebView2CreateCoreWebView2EnvironmentCompletedHandler,
        ICoreWebView2CreateCoreWebView2ControllerCompletedHandler,
        ICoreWebView2NewWindowRequestedEventHandler,
        ICoreWebView2PermissionRequestedEventHandler,
        ICoreWebView2DocumentTitleChangedEventHandler
    {
        private const string ZALO_URL = "https://chat.zalo.me/";

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int CreateWebViewEnvironmentWithOptionsInternalDelegate(
            [MarshalAs(UnmanagedType.I1)] bool checkRunningInstance,
            int runtimeType,
            [MarshalAs(UnmanagedType.LPWStr)] string userDataFolder,
            [MarshalAs(UnmanagedType.IUnknown)] object environmentOptions,
            [MarshalAs(UnmanagedType.Interface)] ICoreWebView2CreateCoreWebView2EnvironmentCompletedHandler handler);

        private readonly LiteSettings _settings;
        private readonly bool _selfTest;
        private readonly string _selfTestLog;
        private readonly uint _showMessageId;
        private readonly NotifyIcon _trayIcon;
        private readonly ToolStripMenuItem _miRamInfo;
        private readonly ToolStripMenuItem _miDisableGpu;
        private readonly ToolStripMenuItem _miAutoStart;
        private readonly System.Windows.Forms.Timer _ramTimer;
        private readonly Label _loadingLabel;

        private ICoreWebView2Environment _env;
        private ICoreWebView2Controller _controller;
        private ICoreWebView2 _webview;
        private uint _browserPid;
        private bool _reallyExit;
        private bool _isHiddenToTray;
        private DateTime _hiddenSince = DateTime.MinValue;
        private IntPtr _webViewDllHandle = IntPtr.Zero;
        private string _tempSelfTestDir;
        public bool RestartRequested { get; private set; }

        private void LogSelfTest(string msg)
        {
            try
            {
                if (!string.IsNullOrEmpty(_selfTestLog))
                    File.AppendAllText(_selfTestLog, msg + Environment.NewLine);
            }
            catch { }
        }

        public ZaloLiteForm(LiteSettings settings, uint showMessageId, bool startMinimized, bool selfTest, string selfTestLog)
        {
            _settings = settings;
            _showMessageId = showMessageId;
            _selfTest = selfTest;
            _selfTestLog = selfTestLog;

            Text = "Zalo Lite";
            Width = Math.Max(640, settings.WindowWidth);
            Height = Math.Max(480, settings.WindowHeight);
            MinimumSize = new Size(460, 420);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;

            try
            {
                Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch { }

            _loadingLabel = new Label
            {
                Text = "Đang khởi động Zalo Lite (WebView2)...",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 11f),
                ForeColor = Color.FromArgb(0, 104, 255)
            };
            Controls.Add(_loadingLabel);

            // Tray Menu
            var menu = new ContextMenuStrip();
            var miOpen = new ToolStripMenuItem("Mở Zalo Lite");
            miOpen.Font = new Font(miOpen.Font, FontStyle.Bold);
            miOpen.Click += (s, e) => RestoreFromTray();

            _miRamInfo = new ToolStripMenuItem("RAM hiện tại: đang đo...") { Enabled = false };

            var miTrim = new ToolStripMenuItem("Giải phóng RAM ngay");
            miTrim.Click += (s, e) => ManualTrimRam();

            var miReload = new ToolStripMenuItem("Tải lại trang (F5)");
            miReload.Click += (s, e) => { if (_webview != null) _webview.Reload(); };

            _miDisableGpu = new ToolStripMenuItem("Chế độ siêu nhẹ (Tắt GPU)")
            {
                Checked = _settings.DisableGpu,
                CheckOnClick = true
            };
            _miDisableGpu.Click += (s, e) =>
            {
                _settings.DisableGpu = _miDisableGpu.Checked;
                _settings.Save();
                var r = MessageBox.Show(
                    "Cài đặt GPU đã được lưu. Khởi động lại Zalo Lite ngay để áp dụng?",
                    "Zalo Lite",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (r == DialogResult.Yes) RestartApp();
            };

            _miAutoStart = new ToolStripMenuItem("Khởi động cùng Windows")
            {
                Checked = LiteSettings.IsAutoStartEnabled(),
                CheckOnClick = true
            };
            _miAutoStart.Click += (s, e) => LiteSettings.SetAutoStart(_miAutoStart.Checked);

            var miCleanCache = new ToolStripMenuItem("Xóa bộ nhớ đệm (giữ đăng nhập)");
            miCleanCache.Click += (s, e) => CleanCacheAndRestart();

            var miExit = new ToolStripMenuItem("Thoát hoàn toàn");
            miExit.Click += (s, e) => { _reallyExit = true; Close(); };

            menu.Items.Add(miOpen);
            menu.Items.Add(_miRamInfo);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(miTrim);
            menu.Items.Add(miReload);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(_miDisableGpu);
            menu.Items.Add(_miAutoStart);
            menu.Items.Add(miCleanCache);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(miExit);

            _trayIcon = new NotifyIcon
            {
                Icon = Icon ?? SystemIcons.Application,
                Text = "Zalo Lite",
                Visible = !selfTest,
                ContextMenuStrip = menu
            };
            _trayIcon.DoubleClick += (s, e) => RestoreFromTray();
            _trayIcon.MouseUp += (s, e) =>
            {
                if (e.Button == MouseButtons.Right) UpdateRamStats(false);
            };

            _ramTimer = new System.Windows.Forms.Timer { Interval = 15000 };
            _ramTimer.Tick += (s, e) => OnRamTimerTick();
            _ramTimer.Start();

            KeyPreview = true;
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.F5 && _webview != null)
                {
                    _webview.Reload();
                    e.Handled = true;
                }
            };

            Load += (s, e) =>
            {
                InitWebView2();
                if (startMinimized && !selfTest)
                {
                    BeginInvoke((Action)(() => HideToTray(false)));
                }
            };
            Resize += (s, e) =>
            {
                if (WindowState == FormWindowState.Minimized)
                {
                    if (!_isHiddenToTray) _hiddenSince = DateTime.UtcNow;
                    ApplyEcoAndTrim(true, true);
                }
                else
                {
                    ApplyEcoAndTrim(false, false);
                    ResizeWebView();
                }
            };
            Move += (s, e) =>
            {
                if (_controller != null) _controller.NotifyParentWindowPositionChanged();
            };
            FormClosing += OnFormClosingHandler;
            FormClosed += OnFormClosedHandler;
        }

        protected override void WndProc(ref Message m)
        {
            if (_showMessageId != 0 && m.Msg == (int)_showMessageId)
            {
                RestoreFromTray();
                return;
            }
            base.WndProc(ref m);
        }

        private static bool FindWebView2Runtime(out string dllPath, out string version)
        {
            dllPath = null;
            version = null;

            string[] regKeys =
            {
                @"SOFTWARE\WOW6432Node\Microsoft\EdgeUpdate\Clients\{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}",
                @"SOFTWARE\Microsoft\EdgeUpdate\Clients\{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}"
            };

            foreach (var hive in new[] { Registry.LocalMachine, Registry.CurrentUser })
            {
                foreach (var sub in regKeys)
                {
                    try
                    {
                        using (var k = hive.OpenSubKey(sub))
                        {
                            if (k == null) continue;
                            string pv = k.GetValue("pv") as string;
                            string loc = k.GetValue("location") as string;
                            if (!string.IsNullOrEmpty(pv) && !string.IsNullOrEmpty(loc))
                            {
                                string candidate = Path.Combine(loc, pv, "EBWebView", "x64", "EmbeddedBrowserWebView.dll");
                                if (File.Exists(candidate))
                                {
                                    dllPath = candidate;
                                    version = pv;
                                    return true;
                                }
                            }
                        }
                    }
                    catch { }
                }
            }

            // Fallback folder scan
            string[] roots =
            {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), @"Microsoft\EdgeWebView\Application"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"Microsoft\EdgeWebView\Application"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Microsoft\EdgeWebView\Application")
            };
            foreach (string root in roots)
            {
                if (!Directory.Exists(root)) continue;
                try
                {
                    var dirs = Directory.GetDirectories(root);
                    Array.Sort(dirs, StringComparer.OrdinalIgnoreCase);
                    Array.Reverse(dirs);
                    foreach (string d in dirs)
                    {
                        string candidate = Path.Combine(d, "EBWebView", "x64", "EmbeddedBrowserWebView.dll");
                        if (File.Exists(candidate))
                        {
                            dllPath = candidate;
                            version = Path.GetFileName(d);
                            return true;
                        }
                    }
                }
                catch { }
            }
            return false;
        }

        private void InitWebView2()
        {
            string dllPath, runtimeVer;
            if (!FindWebView2Runtime(out dllPath, out runtimeVer))
            {
                string msg = "Không tìm thấy Microsoft Edge WebView2 Runtime trên máy.\nVui lòng cài Edge WebView2 Runtime từ Microsoft.";
                if (_selfTest) { LogSelfTest("SELFTEST_FAIL: " + msg); Environment.Exit(2); }
                MessageBox.Show(msg, "Zalo Lite", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _reallyExit = true;
                Close();
                return;
            }
            if (_selfTest) LogSelfTest("Found WebView2: " + runtimeVer + " @ " + dllPath);

            _webViewDllHandle = NativeWin32.LoadLibrary(dllPath);
            if (_webViewDllHandle == IntPtr.Zero)
            {
                string msg = "Không thể nạp EmbeddedBrowserWebView.dll: " + dllPath;
                if (_selfTest) { LogSelfTest("SELFTEST_FAIL: " + msg); Environment.Exit(3); }
                MessageBox.Show(msg, "Zalo Lite", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _reallyExit = true;
                Close();
                return;
            }

            IntPtr procAddr = NativeWin32.GetProcAddress(_webViewDllHandle, "CreateWebViewEnvironmentWithOptionsInternal");
            if (procAddr == IntPtr.Zero)
            {
                string msg = "Không tìm thấy CreateWebViewEnvironmentWithOptionsInternal.";
                if (_selfTest) { LogSelfTest("SELFTEST_FAIL: " + msg); Environment.Exit(4); }
                MessageBox.Show(msg, "Zalo Lite", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _reallyExit = true;
                Close();
                return;
            }

            var createFn = (CreateWebViewEnvironmentWithOptionsInternalDelegate)Marshal.GetDelegateForFunctionPointer(
                procAddr, typeof(CreateWebViewEnvironmentWithOptionsInternalDelegate));

            string userDataDir = _selfTest
                ? (_tempSelfTestDir = Path.Combine(Path.GetTempPath(), "ZaloLite_SelfTest_" + Process.GetCurrentProcess().Id))
                : LiteSettings.WebViewDataDir;
            Directory.CreateDirectory(userDataDir);

            // Clean queued cache deletion marker if user requested cache wipe
            string wipeMarker = Path.Combine(LiteSettings.DataRoot, ".clearcache");
            if (!_selfTest && File.Exists(wipeMarker))
            {
                try { File.Delete(wipeMarker); } catch { }
                WipeWebViewCaches(userDataDir);
            }

            var argsList = new List<string>
            {
                "--enable-low-end-device-mode",
                "--renderer-process-limit=2",
                "--disk-cache-size=33554432",
                "--media-cache-size=16777216",
                "--js-flags=--max-old-space-size=" + _settings.MaxOldSpaceMB,
                "--disable-background-networking",
                "--disable-component-update",
                "--disable-sync",
                "--disable-extensions",
                "--disable-domain-reliability",
                "--disable-breakpad",
                "--disable-features=MediaRouter,Translate,AutofillServerCommunication,OptimizationHints,InterestFeedContentSuggestions,msEdgeSmartScreen,msEdgeShoppingAssistant,msEdgeCollections"
            };
            if (_settings.DisableGpu)
            {
                argsList.Add("--disable-gpu");
                argsList.Add("--disable-gpu-compositing");
            }

            var options = new EnvironmentOptions();
            options.put_AdditionalBrowserArguments(string.Join(" ", argsList.ToArray()));
            options.put_Language("vi-VN");
            options.put_TargetCompatibleBrowserVersion(runtimeVer);
            options.put_AllowSingleSignOnUsingOSPrimaryAccount(false);

            int hr = createFn(true, 0, userDataDir, options, this);
            if (hr != 0)
            {
                string msg = string.Format("Khởi tạo WebView2 thất bại (HRESULT 0x{0:X8}).", hr);
                if (_selfTest) { LogSelfTest("SELFTEST_FAIL: " + msg); Environment.Exit(5); }
                MessageBox.Show(msg, "Zalo Lite", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _reallyExit = true;
                Close();
            }
        }

        // ICoreWebView2CreateCoreWebView2EnvironmentCompletedHandler
        public int Invoke(int errorCode, ICoreWebView2Environment createdEnvironment)
        {
            if (errorCode != 0 || createdEnvironment == null)
            {
                string msg = string.Format("Tạo WebView2 Environment lỗi: 0x{0:X8}", errorCode);
                if (_selfTest) { LogSelfTest("SELFTEST_FAIL: " + msg); Environment.Exit(6); }
                MessageBox.Show(msg, "Zalo Lite", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _reallyExit = true;
                Close();
                return 0;
            }
            if (_selfTest)
            {
                string bv;
                createdEnvironment.get_BrowserVersionString(out bv);
                LogSelfTest("Env created! BrowserVersion=" + bv);
            }
            _env = createdEnvironment;
            int hr = _env.CreateCoreWebView2Controller(Handle, this);
            if (hr != 0 && _selfTest)
            {
                LogSelfTest(string.Format("SELFTEST_FAIL: CreateController hr=0x{0:X8}", hr));
                Environment.Exit(7);
            }
            return 0;
        }

        // ICoreWebView2CreateCoreWebView2ControllerCompletedHandler
        public int Invoke(int errorCode, ICoreWebView2Controller createdController)
        {
            if (errorCode != 0 || createdController == null)
            {
                string msg = string.Format("Tạo WebView2 Controller lỗi: 0x{0:X8}", errorCode);
                if (_selfTest) { LogSelfTest("SELFTEST_FAIL: " + msg); Environment.Exit(8); }
                MessageBox.Show(msg, "Zalo Lite", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _reallyExit = true;
                Close();
                return 0;
            }

            _controller = createdController;
            int hrCore = _controller.get_CoreWebView2(out _webview);
            if (_webview == null || hrCore != 0)
            {
                if (_selfTest) { LogSelfTest(string.Format("SELFTEST_FAIL: get_CoreWebView2 hr=0x{0:X8}", hrCore)); Environment.Exit(9); }
                return 0;
            }

            _loadingLabel.Visible = false;
            ResizeWebView();
            _controller.put_IsVisible(!_isHiddenToTray);

            // Configure clean settings
            ICoreWebView2Settings st;
            if (_webview.get_Settings(out st) == 0 && st != null)
            {
                st.put_IsScriptEnabled(true);
                st.put_AreDefaultContextMenusEnabled(true);
                st.put_AreDevToolsEnabled(false);
                st.put_IsStatusBarEnabled(false);
                st.put_IsZoomControlEnabled(true);
            }

            EventRegistrationToken tok;
            int hr1 = _webview.add_NewWindowRequested(this, out tok);
            int hr2 = _webview.add_PermissionRequested(this, out tok);
            int hr3 = _webview.add_DocumentTitleChanged(this, out tok);
            int hr4 = _webview.get_BrowserProcessId(out _browserPid);
            if (_selfTest)
            {
                LogSelfTest(string.Format("Handlers: newWin=0x{0:X} perm=0x{1:X} title=0x{2:X} pidHr=0x{3:X} pid={4}", hr1, hr2, hr3, hr4, _browserPid));
            }

            if (_selfTest)
            {
                _webview.NavigateToString("<html><head><title>ZaloLiteOK</title></head><body>OK</body></html>");
                var t = new System.Windows.Forms.Timer { Interval = 2500 };
                t.Tick += (s, e) =>
                {
                    t.Stop();
                    string title;
                    _webview.get_DocumentTitle(out title);
                    var pids = GetAllTrackedPids();
                    double ramBefore = NativeWin32.GetTotalWorkingSetMB(pids);
                    ApplyEcoAndTrim(true, true);
                    double ramAfter = NativeWin32.GetTotalWorkingSetMB(pids);
                    LogSelfTest(string.Format(
                        "SELFTEST_PASS: browserPid={0} procs={1} title='{2}' ramBefore={3:F1}MB ramAfterTrim={4:F1}MB",
                        _browserPid, pids.Count, title, ramBefore, ramAfter));
                    _reallyExit = true;
                    Close();
                };
                t.Start();
            }
            else
            {
                _webview.Navigate(ZALO_URL);
            }
            return 0;
        }

        // ICoreWebView2NewWindowRequestedEventHandler
        public int Invoke(ICoreWebView2 sender, ICoreWebView2NewWindowRequestedEventArgs args)
        {
            try
            {
                string uri;
                if (args.get_Uri(out uri) == 0 && !string.IsNullOrEmpty(uri))
                {
                    // Open external links in default browser; allow Zalo auth/media popups if needed
                    bool isExternal = uri.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                                   || uri.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
                    if (isExternal && !uri.Contains("id.zalo.me") && !uri.Contains("chat.zalo.me"))
                    {
                        args.put_Handled(true);
                        Process.Start(new ProcessStartInfo(uri) { UseShellExecute = true });
                    }
                }
            }
            catch { }
            return 0;
        }

        // ICoreWebView2PermissionRequestedEventHandler
        public int Invoke(ICoreWebView2 sender, ICoreWebView2PermissionRequestedEventArgs args)
        {
            try
            {
                string uri;
                int kind;
                args.get_Uri(out uri);
                args.get_PermissionKind(out kind);
                // PermissionKind: 1=Microphone, 2=Camera, 3=Geolocation, 4=Notifications, 6=ClipboardRead
                // PermissionState: 0=Default, 1=Allow, 2=Deny
                if (uri != null && uri.StartsWith("https://chat.zalo.me", StringComparison.OrdinalIgnoreCase))
                {
                    if (kind == 4 || kind == 6) // Auto-allow Notifications & Clipboard paste
                    {
                        args.put_State(1);
                    }
                }
            }
            catch { }
            return 0;
        }

        // ICoreWebView2DocumentTitleChangedEventHandler
        public int Invoke(ICoreWebView2 sender, object args)
        {
            try
            {
                string title;
                if (sender.get_DocumentTitle(out title) == 0 && !string.IsNullOrEmpty(title))
                {
                    string display = title.Contains("Zalo") ? title.Replace("Zalo", "Zalo Lite") : ("Zalo Lite - " + title);
                    Text = display;
                    string tip = display.Length > 60 ? display.Substring(0, 60) : display;
                    _trayIcon.Text = tip;
                }
            }
            catch { }
            return 0;
        }

        private void ResizeWebView()
        {
            if (_controller == null) return;
            var r = new RECT
            {
                Left = 0,
                Top = 0,
                Right = ClientSize.Width,
                Bottom = ClientSize.Height
            };
            _controller.put_Bounds(r);
        }

        private List<uint> GetAllTrackedPids()
        {
            var pids = new List<uint>();
            pids.Add((uint)Process.GetCurrentProcess().Id);
            if (_browserPid != 0)
            {
                foreach (uint p in NativeWin32.GetProcessTreePids(_browserPid))
                {
                    if (!pids.Contains(p)) pids.Add(p);
                }
            }
            return pids;
        }

        private void ApplyEcoAndTrim(bool enableEco, bool trimRam)
        {
            foreach (uint pid in GetAllTrackedPids())
            {
                NativeWin32.SetEcoModeAndTrim(pid, enableEco, trimRam);
            }
            if (trimRam)
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        private void UpdateRamStats(bool trimIfHidden)
        {
            var pids = GetAllTrackedPids();
            if (trimIfHidden && _isHiddenToTray && (DateTime.UtcNow - _hiddenSince).TotalSeconds >= 5)
            {
                ApplyEcoAndTrim(true, true);
            }
            double mb = NativeWin32.GetTotalWorkingSetMB(pids);
            _miRamInfo.Text = string.Format("RAM đang dùng: {0:F0} MB ({1} tiến trình)", mb, pids.Count);
        }

        private void OnRamTimerTick()
        {
            if (_selfTest) return;
            bool isInactive = _isHiddenToTray || WindowState == FormWindowState.Minimized;
            if (isInactive && (DateTime.UtcNow - _hiddenSince).TotalSeconds >= 5)
            {
                ApplyEcoAndTrim(true, true);
            }
        }

        private void ManualTrimRam()
        {
            var pids = GetAllTrackedPids();
            double before = NativeWin32.GetTotalWorkingSetMB(pids);
            ApplyEcoAndTrim(_isHiddenToTray, true);
            double after = NativeWin32.GetTotalWorkingSetMB(pids);
            _miRamInfo.Text = string.Format("RAM đang dùng: {0:F0} MB ({1} tiến trình)", after, pids.Count);
            _trayIcon.ShowBalloonTip(
                2500,
                "Zalo Lite - Đã giải phóng RAM",
                string.Format("RAM giảm từ {0:F0} MB xuống {1:F0} MB.", before, after),
                ToolTipIcon.Info);
        }

        private void HideToTray(bool showHint)
        {
            _isHiddenToTray = true;
            _hiddenSince = DateTime.UtcNow;
            if (_controller != null) _controller.put_IsVisible(false);
            Hide();
            ApplyEcoAndTrim(true, true);
            if (showHint)
            {
                _trayIcon.ShowBalloonTip(
                    2000,
                    "Zalo Lite đang chạy ngầm",
                    "Đã chuyển sang chế độ tiết kiệm RAM (Efficiency Mode). Nhấp đúp biểu tượng để mở lại.",
                    ToolTipIcon.Info);
            }
        }

        private void RestoreFromTray()
        {
            _isHiddenToTray = false;
            ApplyEcoAndTrim(false, false);
            Show();
            if (WindowState == FormWindowState.Minimized)
                WindowState = FormWindowState.Normal;
            if (_controller != null)
            {
                _controller.put_IsVisible(true);
                ResizeWebView();
            }
            Activate();
            NativeWin32.SetForegroundWindow(Handle);
        }

        private static void WipeWebViewCaches(string userDataDir)
        {
            string[] subDirs =
            {
                @"EBWebView\Default\Cache",
                @"EBWebView\Default\Code Cache",
                @"EBWebView\Default\GPUCache",
                @"EBWebView\Default\DawnCache",
                @"EBWebView\Default\DawnGraphiteCache",
                @"EBWebView\Default\DawnWebGPUCache",
                @"EBWebView\GrShaderCache",
                @"EBWebView\ShaderCache"
            };
            foreach (string rel in subDirs)
            {
                string full = Path.Combine(userDataDir, rel);
                try { if (Directory.Exists(full)) Directory.Delete(full, true); } catch { }
            }
        }

        private void CleanCacheAndRestart()
        {
            try
            {
                Directory.CreateDirectory(LiteSettings.DataRoot);
                File.WriteAllText(Path.Combine(LiteSettings.DataRoot, ".clearcache"), "1");
            }
            catch { }
            RestartApp();
        }

        private void RestartApp()
        {
            RestartRequested = true;
            _reallyExit = true;
            Close();
        }

        private void OnFormClosingHandler(object sender, FormClosingEventArgs e)
        {
            if (!_reallyExit && !_selfTest && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                HideToTray(false);
                return;
            }
            if (!_selfTest && WindowState == FormWindowState.Normal)
            {
                _settings.WindowWidth = Width;
                _settings.WindowHeight = Height;
                _settings.Save();
            }
        }

        private void OnFormClosedHandler(object sender, FormClosedEventArgs e)
        {
            try { _ramTimer.Stop(); } catch { }
            try { _trayIcon.Visible = false; _trayIcon.Dispose(); } catch { }
            try { if (_controller != null) _controller.Close(); } catch { }
            if (!string.IsNullOrEmpty(_tempSelfTestDir))
            {
                try { Directory.Delete(_tempSelfTestDir, true); } catch { }
            }
        }
    }

    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            NativeWin32.EnableDpiAwareness();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            bool selfTest = false;
            string selfTestLog = null;
            bool startMinimized = false;
            bool forceNoGpu = false;
            foreach (string a in args)
            {
                if (a.Equals("--self-test", StringComparison.OrdinalIgnoreCase)) selfTest = true;
                else if (a.StartsWith("--self-test-log=", StringComparison.OrdinalIgnoreCase)) selfTestLog = a.Substring("--self-test-log=".Length);
                else if (a.Equals("--minimized", StringComparison.OrdinalIgnoreCase)) startMinimized = true;
                else if (a.Equals("--disable-gpu", StringComparison.OrdinalIgnoreCase)) forceNoGpu = true;
            }

            if (selfTest && !string.IsNullOrEmpty(selfTestLog))
            {
                Application.ThreadException += (s, e) =>
                {
                    try { File.AppendAllText(selfTestLog, "THREAD_EX: " + e.Exception + Environment.NewLine); } catch { }
                    Environment.Exit(99);
                };
                AppDomain.CurrentDomain.UnhandledException += (s, e) =>
                {
                    try { File.AppendAllText(selfTestLog, "UNHANDLED_EX: " + e.ExceptionObject + Environment.NewLine); } catch { }
                };
            }

            uint showMsg = NativeWin32.RegisterWindowMessage("ZaloLite_RestoreWindow_Msg");
            Mutex mutex = null;
            if (!selfTest)
            {
                bool createdNew;
                mutex = new Mutex(true, "Local\\ZaloLite_SingleInstance_Mutex", out createdNew);
                if (!createdNew)
                {
                    NativeWin32.PostMessage(new IntPtr(NativeWin32.HWND_BROADCAST), showMsg, IntPtr.Zero, IntPtr.Zero);
                    return;
                }
            }

            bool restart = false;
            try
            {
                var settings = LiteSettings.Load();
                if (forceNoGpu) settings.DisableGpu = true;
                if (settings.StartMinimized) startMinimized = true;
                using (var form = new ZaloLiteForm(settings, showMsg, startMinimized, selfTest, selfTestLog))
                {
                    Application.Run(form);
                    restart = form.RestartRequested;
                }
            }
            finally
            {
                if (mutex != null)
                {
                    try { mutex.ReleaseMutex(); mutex.Dispose(); } catch { }
                }
            }
            if (restart)
            {
                Thread.Sleep(400);
                try { Process.Start(Application.ExecutablePath); } catch { }
            }
        }
    }
}
