using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ZaloPCLiteApp
{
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
        public const int HWND_BROADCAST = 0xFFFF;

        [StructLayout(LayoutKind.Sequential)]
        public struct PROCESS_POWER_THROTTLING_STATE
        {
            public uint Version;
            public uint ControlMask;
            public uint StateMask;
        }

        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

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

        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern uint RegisterWindowMessage(string lpString);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetProcessDpiAwarenessContext(IntPtr dpiContext);

        public static void EnableDpiAwareness()
        {
            try { SetProcessDpiAwarenessContext(new IntPtr(-4)); } catch { }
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
    }

    internal sealed class PcLiteSettings
    {
        public bool DisableGpu = true;
        public bool AutoOptimize = true;
        public int TrimIntervalSeconds = 30;
        public string CustomZaloExePath = "";

        public static string DataRoot
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ZaloPCLite"); }
        }

        public static string IniPath
        {
            get { return Path.Combine(DataRoot, "ZaloPCLite.ini"); }
        }

        public static PcLiteSettings Load()
        {
            var s = new PcLiteSettings();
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
                    else if (k.Equals("AutoOptimize", StringComparison.OrdinalIgnoreCase)) s.AutoOptimize = (v == "1" || v.Equals("true", StringComparison.OrdinalIgnoreCase));
                    else if (k.Equals("TrimIntervalSeconds", StringComparison.OrdinalIgnoreCase) && int.TryParse(v, out iv) && iv >= 10 && iv <= 600) s.TrimIntervalSeconds = iv;
                    else if (k.Equals("ZaloExePath", StringComparison.OrdinalIgnoreCase)) s.CustomZaloExePath = v;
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
                    "# Cau hinh Zalo PC Lite Launcher & RAM Optimizer",
                    "DisableGpu=" + (DisableGpu ? "1" : "0"),
                    "AutoOptimize=" + (AutoOptimize ? "1" : "0"),
                    "TrimIntervalSeconds=" + TrimIntervalSeconds,
                    "ZaloExePath=" + (CustomZaloExePath ?? "")
                };
                File.WriteAllLines(IniPath, lines);
            }
            catch { }
        }
    }

    internal static class ZaloLocator
    {
        // Note: All flags below are verified NOT to be in Zalo's debug-guard.js DISALLOWED_DEBUG_SWITCHES.
        public static string BuildSafeChromiumArgs(bool disableGpu, bool startHidden)
        {
            var flags = new List<string>
            {
                "--enable-low-end-device-mode",
                "--renderer-process-limit=2",
                "--disk-cache-size=33554432",
                "--media-cache-size=16777216",
                "--disable-background-networking",
                "--disable-component-update",
                "--disable-features=MediaRouter,Translate,AutofillServerCommunication,OptimizationHints,InterestFeedContentSuggestions"
            };
            if (disableGpu)
            {
                flags.Add("--disable-gpu");
                flags.Add("--disable-gpu-compositing");
            }
            if (startHidden)
            {
                flags.Add("--hidden");
            }
            return string.Join(" ", flags.ToArray());
        }

        public static string FindLatestZaloExe(string customPath)
        {
            if (!string.IsNullOrEmpty(customPath) && File.Exists(customPath))
                return customPath;

            var candidateRoots = new List<string>();
            string[] localAppDatas =
            {
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                Environment.GetEnvironmentVariable("LOCALAPPDATA"),
                Path.Combine(Environment.GetEnvironmentVariable("USERPROFILE") ?? "", @"AppData\Local")
            };
            foreach (string lad in localAppDatas)
            {
                if (!string.IsNullOrEmpty(lad))
                {
                    string p = Path.Combine(lad, @"Programs\Zalo");
                    if (!candidateRoots.Contains(p)) candidateRoots.Add(p);
                }
            }
            candidateRoots.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Zalo"));
            candidateRoots.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Zalo"));

            foreach (string baseDir in candidateRoots)
            {
                if (!Directory.Exists(baseDir)) continue;
                Version bestVer = null;
                string bestPath = null;
                try
                {
                    foreach (string dir in Directory.GetDirectories(baseDir, "Zalo-*"))
                    {
                        string exe = Path.Combine(dir, "Zalo.exe");
                        if (!File.Exists(exe)) continue;
                        string folderName = Path.GetFileName(dir);
                        string verStr = folderName.Substring("Zalo-".Length);
                        Version v;
                        if (!Version.TryParse(verStr, out v)) v = new Version(0, 0);
                        if (bestVer == null || v > bestVer)
                        {
                            bestVer = v;
                            bestPath = exe;
                        }
                    }
                }
                catch { }
                if (bestPath != null) return bestPath;

                string stub = Path.Combine(baseDir, "Zalo.exe");
                if (File.Exists(stub)) return stub;
            }
            return null;
        }

        public static List<Process> GetZaloProcesses(bool includeAttest)
        {
            var list = new List<Process>();
            // Intentionally do NOT include ZaloCall so voice/video calls are never throttled.
            string[] names = includeAttest ? new[] { "Zalo", "ZaloAttest" } : new[] { "Zalo" };
            foreach (string name in names)
            {
                try
                {
                    foreach (var p in Process.GetProcessesByName(name))
                    {
                        list.Add(p);
                    }
                }
                catch { }
            }
            return list;
        }

        public static bool IsZaloActiveWindow(HashSet<uint> zaloPids, out bool hasVisibleWindow)
        {
            hasVisibleWindow = false;
            IntPtr fg = NativeWin32.GetForegroundWindow();
            if (fg != IntPtr.Zero)
            {
                uint fgPid;
                NativeWin32.GetWindowThreadProcessId(fg, out fgPid);
                if (zaloPids.Contains(fgPid))
                {
                    hasVisibleWindow = true;
                    return true;
                }
            }

            bool foundVisible = false;
            NativeWin32.EnumWindows((hWnd, lParam) =>
            {
                if (!NativeWin32.IsWindowVisible(hWnd) || NativeWin32.IsIconic(hWnd)) return true;
                uint pid;
                NativeWin32.GetWindowThreadProcessId(hWnd, out pid);
                if (!zaloPids.Contains(pid)) return true;
                var sb = new StringBuilder(128);
                if (NativeWin32.GetWindowText(hWnd, sb, sb.Capacity) > 0)
                {
                    foundVisible = true;
                    return false;
                }
                return true;
            }, IntPtr.Zero);

            hasVisibleWindow = foundVisible;
            return false;
        }

        public static long CleanSafeZaloCache(out int foldersCleaned)
        {
            foldersCleaned = 0;
            long freedBytes = 0;
            string zaloData = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ZaloData");
            if (!Directory.Exists(zaloData))
            {
                string envAppData = Environment.GetEnvironmentVariable("APPDATA");
                if (!string.IsNullOrEmpty(envAppData))
                    zaloData = Path.Combine(envAppData, "ZaloData");
            }
            if (!Directory.Exists(zaloData)) return 0;

            string[] safeCacheDirs =
            {
                "Cache",
                "Code Cache",
                "GPUCache",
                "DawnCache",
                "DawnGraphiteCache",
                "DawnWebGPUCache",
                "GrShaderCache",
                "ShaderCache",
                "Crashpad",
                @"Partitions\zalo\Cache",
                @"Partitions\zalo\Code Cache",
                @"Partitions\zalo\GPUCache",
                @"Partitions\zalo\DawnCache"
            };

            foreach (string rel in safeCacheDirs)
            {
                string full = Path.Combine(zaloData, rel);
                if (!Directory.Exists(full)) continue;
                bool touched = false;
                try
                {
                    foreach (string file in Directory.GetFiles(full, "*", SearchOption.AllDirectories))
                    {
                        try
                        {
                            long len = new FileInfo(file).Length;
                            File.Delete(file);
                            freedBytes += len;
                            touched = true;
                        }
                        catch { }
                    }
                }
                catch { }
                if (touched) foldersCleaned++;
            }
            return freedBytes;
        }
    }

    internal sealed class PcLiteController : ApplicationContext
    {
        private readonly PcLiteSettings _settings;
        private readonly NotifyIcon _trayIcon;
        private readonly ToolStripMenuItem _miStatus;
        private readonly ToolStripMenuItem _miAutoOpt;
        private readonly ToolStripMenuItem _miDisableGpu;
        private readonly System.Windows.Forms.Timer _pollTimer;
        private readonly HiddenMessageWindow _msgWindow;

        private bool _seenZaloRunning;
        private DateTime _zaloGoneSince = DateTime.MinValue;
        private DateTime _inactiveSince = DateTime.MinValue;
        private DateTime _lastTrimTime = DateTime.MinValue;
        private bool _lastEcoState;

        private sealed class HiddenMessageWindow : NativeWindow
        {
            private readonly uint _msgId;
            private readonly Action _onSignal;

            public HiddenMessageWindow(uint msgId, Action onSignal)
            {
                _msgId = msgId;
                _onSignal = onSignal;
                CreateHandle(new CreateParams { Caption = "ZaloPCLiteMsgWindow" });
            }

            protected override void WndProc(ref Message m)
            {
                if (_msgId != 0 && m.Msg == (int)_msgId)
                {
                    _onSignal();
                    return;
                }
                base.WndProc(ref m);
            }
        }

        public PcLiteController(PcLiteSettings settings, uint signalMsgId, bool startHidden)
        {
            _settings = settings;
            _msgWindow = new HiddenMessageWindow(signalMsgId, OnSecondInstanceSignal);

            Icon icon = SystemIcons.Application;
            try { icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath) ?? icon; } catch { }

            var menu = new ContextMenuStrip();
            _miStatus = new ToolStripMenuItem("Zalo PC Lite: đang khởi tạo...") { Enabled = false };

            var miTrim = new ToolStripMenuItem("Giải phóng RAM Zalo ngay");
            miTrim.Font = new Font(miTrim.Font, FontStyle.Bold);
            miTrim.Click += (s, e) => ManualTrim(true);

            _miAutoOpt = new ToolStripMenuItem("Tự động tối ưu khi ẩn / chạy nền")
            {
                Checked = _settings.AutoOptimize,
                CheckOnClick = true
            };
            _miAutoOpt.Click += (s, e) =>
            {
                _settings.AutoOptimize = _miAutoOpt.Checked;
                _settings.Save();
                if (!_settings.AutoOptimize) RestoreNormalPriority();
            };

            _miDisableGpu = new ToolStripMenuItem("Tắt GPU khi khởi chạy (tiết kiệm thêm RAM)")
            {
                Checked = _settings.DisableGpu,
                CheckOnClick = true
            };
            _miDisableGpu.Click += (s, e) =>
            {
                _settings.DisableGpu = _miDisableGpu.Checked;
                _settings.Save();
                var r = MessageBox.Show(
                    "Đã lưu cài đặt GPU. Khởi chạy lại Zalo PC với chế độ mới ngay bây giờ?",
                    "Zalo PC Lite",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (r == DialogResult.Yes) RestartZaloInLiteMode(false);
            };

            var miRestartZalo = new ToolStripMenuItem("Khởi chạy lại Zalo PC (chế độ Lite)");
            miRestartZalo.Click += (s, e) => RestartZaloInLiteMode(false);

            var miCleanCache = new ToolStripMenuItem("Dọn Cache Zalo PC (an toàn, giữ tin nhắn)");
            miCleanCache.Click += (s, e) => CleanCacheInteractive();

            var miExitOptimizer = new ToolStripMenuItem("Thoát trình tối ưu (giữ Zalo chạy)");
            miExitOptimizer.Click += (s, e) => { RestoreNormalPriority(); ExitApp(); };

            var miExitAll = new ToolStripMenuItem("Thoát cả Zalo PC & trình tối ưu");
            miExitAll.Click += (s, e) => { KillZaloProcesses(); ExitApp(); };

            menu.Items.Add(_miStatus);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(miTrim);
            menu.Items.Add(_miAutoOpt);
            menu.Items.Add(_miDisableGpu);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(miRestartZalo);
            menu.Items.Add(miCleanCache);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(miExitOptimizer);
            menu.Items.Add(miExitAll);

            _trayIcon = new NotifyIcon
            {
                Icon = icon,
                Text = "Zalo PC Lite Optimizer",
                Visible = true,
                ContextMenuStrip = menu
            };
            _trayIcon.DoubleClick += (s, e) => ManualTrim(true);
            _trayIcon.MouseUp += (s, e) =>
            {
                if (e.Button == MouseButtons.Right) UpdateStatusOnly();
            };

            LaunchOrAttachZalo(startHidden);

            _pollTimer = new System.Windows.Forms.Timer { Interval = 3000 };
            _pollTimer.Tick += (s, e) => PollTick();
            _pollTimer.Start();
        }

        private void OnSecondInstanceSignal()
        {
            var procs = ZaloLocator.GetZaloProcesses(false);
            bool running = procs.Count > 0;
            DisposeProcs(procs);
            if (!running)
            {
                LaunchOrAttachZalo(false);
            }
            else
            {
                ManualTrim(true);
            }
        }

        private void LaunchOrAttachZalo(bool startHidden)
        {
            var existing = ZaloLocator.GetZaloProcesses(false);
            bool alreadyRunning = existing.Count > 0;
            DisposeProcs(existing);

            if (alreadyRunning)
            {
                _seenZaloRunning = true;
                _trayIcon.ShowBalloonTip(
                    2500,
                    "Zalo PC Lite đã kết nối",
                    "Zalo PC đang chạy sẵn. Trình tối ưu đã tự động gắn vào để giảm RAM (bạn có thể chọn 'Khởi chạy lại Zalo PC' trong menu để áp dụng thêm cờ tắt GPU).",
                    ToolTipIcon.Info);
                return;
            }

            string exe = ZaloLocator.FindLatestZaloExe(_settings.CustomZaloExePath);
            if (exe == null)
            {
                MessageBox.Show(
                    "Không tìm thấy Zalo PC trong %LocalAppData%\\Programs\\Zalo.\nVui lòng cài đặt ZaloSetup trước.",
                    "Zalo PC Lite",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                ExitApp();
                return;
            }

            string args = ZaloLocator.BuildSafeChromiumArgs(_settings.DisableGpu, startHidden);
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = exe,
                    Arguments = args,
                    WorkingDirectory = Path.GetDirectoryName(exe),
                    UseShellExecute = false
                };
                Process.Start(psi);
                _trayIcon.ShowBalloonTip(
                    2500,
                    "Đang mở Zalo PC (chế độ Lite)",
                    _settings.DisableGpu
                        ? "Đã bật cờ Low-End Device + giới hạn Cache + Tắt GPU + tự động giải phóng RAM."
                        : "Đã bật cờ Low-End Device + giới hạn Cache + tự động giải phóng RAM.",
                    ToolTipIcon.Info);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể khởi chạy Zalo PC: " + ex.Message, "Zalo PC Lite", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ExitApp();
            }
        }

        private void RestartZaloInLiteMode(bool startHidden)
        {
            KillZaloProcesses();
            Thread.Sleep(1200);
            _seenZaloRunning = false;
            _zaloGoneSince = DateTime.MinValue;
            LaunchOrAttachZalo(startHidden);
        }

        private static void KillZaloProcesses()
        {
            var procs = ZaloLocator.GetZaloProcesses(true);
            foreach (var p in procs)
            {
                try { if (!p.HasExited) p.Kill(); } catch { }
            }
            DisposeProcs(procs);
        }

        private static void DisposeProcs(List<Process> procs)
        {
            foreach (var p in procs)
            {
                try { p.Dispose(); } catch { }
            }
        }

        private static double SumWorkingSetMB(List<Process> procs)
        {
            long sum = 0;
            foreach (var p in procs)
            {
                try { p.Refresh(); sum += p.WorkingSet64; } catch { }
            }
            return sum / (1024.0 * 1024.0);
        }

        private void RestoreNormalPriority()
        {
            var procs = ZaloLocator.GetZaloProcesses(true);
            foreach (var p in procs)
            {
                try { NativeWin32.SetEcoModeAndTrim((uint)p.Id, false, false); } catch { }
            }
            DisposeProcs(procs);
            _lastEcoState = false;
        }

        private void UpdateStatusOnly()
        {
            var procs = ZaloLocator.GetZaloProcesses(true);
            double mb = SumWorkingSetMB(procs);
            int cnt = procs.Count;
            DisposeProcs(procs);
            UpdateLabels(mb, cnt, _lastEcoState);
        }

        private void UpdateLabels(double mb, int count, bool eco)
        {
            string mode = eco ? "Tiết kiệm RAM" : "Hoạt động";
            _miStatus.Text = string.Format("Zalo PC: {0:F0} MB ({1} tiến trình) - {2}", mb, count, mode);
            string tip = string.Format("Zalo PC Lite: {0:F0} MB ({1} proc)", mb, count);
            if (tip.Length > 63) tip = tip.Substring(0, 63);
            _trayIcon.Text = tip;
        }

        private void ManualTrim(bool showBalloon)
        {
            var procs = ZaloLocator.GetZaloProcesses(true);
            if (procs.Count == 0)
            {
                DisposeProcs(procs);
                return;
            }
            double before = SumWorkingSetMB(procs);
            foreach (var p in procs)
            {
                try { NativeWin32.SetEcoModeAndTrim((uint)p.Id, _lastEcoState, true); } catch { }
            }
            double after = SumWorkingSetMB(procs);
            int cnt = procs.Count;
            DisposeProcs(procs);

            // Also trim self
            NativeWin32.SetEcoModeAndTrim((uint)Process.GetCurrentProcess().Id, true, true);
            _lastTrimTime = DateTime.UtcNow;
            UpdateLabels(after, cnt, _lastEcoState);

            if (showBalloon)
            {
                _trayIcon.ShowBalloonTip(
                    2500,
                    "Zalo PC Lite - Đã giải phóng RAM",
                    string.Format("RAM Zalo giảm từ {0:F0} MB xuống {1:F0} MB ({2} tiến trình).", before, after, cnt),
                    ToolTipIcon.Info);
            }
        }

        private void CleanCacheInteractive()
        {
            int folders;
            long freed = ZaloLocator.CleanSafeZaloCache(out folders);
            double mb = freed / (1024.0 * 1024.0);
            _trayIcon.ShowBalloonTip(
                3000,
                "Dọn Cache Zalo PC hoàn tất",
                string.Format("Đã dọn {0:F1} MB cache an toàn ({1} thư mục). Để dọn sạch tuyệt đối các file đang khóa, hãy thoát Zalo rồi chạy CleanZaloCache.ps1.", mb, folders),
                ToolTipIcon.Info);
        }

        private void PollTick()
        {
            var procs = ZaloLocator.GetZaloProcesses(true);
            try
            {
                if (procs.Count == 0)
                {
                    if (_seenZaloRunning)
                    {
                        if (_zaloGoneSince == DateTime.MinValue) _zaloGoneSince = DateTime.UtcNow;
                        else if ((DateTime.UtcNow - _zaloGoneSince).TotalSeconds >= 10)
                        {
                            ExitApp();
                            return;
                        }
                    }
                    UpdateLabels(0, 0, false);
                    return;
                }

                _seenZaloRunning = true;
                _zaloGoneSince = DateTime.MinValue;

                var pidSet = new HashSet<uint>();
                foreach (var p in procs) pidSet.Add((uint)p.Id);

                bool hasVisible;
                bool isForeground = ZaloLocator.IsZaloActiveWindow(pidSet, out hasVisible);

                if (!_settings.AutoOptimize)
                {
                    UpdateLabels(SumWorkingSetMB(procs), procs.Count, false);
                    return;
                }

                if (isForeground)
                {
                    _inactiveSince = DateTime.MinValue;
                    if (_lastEcoState)
                    {
                        foreach (var p in procs)
                            NativeWin32.SetEcoModeAndTrim((uint)p.Id, false, false);
                        _lastEcoState = false;
                    }
                }
                else
                {
                    if (_inactiveSince == DateTime.MinValue) _inactiveSince = DateTime.UtcNow;
                    double idleSec = (DateTime.UtcNow - _inactiveSince).TotalSeconds;
                    // Hidden to tray -> optimize quickly (5s); visible in background -> wait 20s
                    double threshold = hasVisible ? 20.0 : 5.0;
                    if (idleSec >= threshold)
                    {
                        bool shouldTrim = !_lastEcoState || (DateTime.UtcNow - _lastTrimTime).TotalSeconds >= _settings.TrimIntervalSeconds;
                        foreach (var p in procs)
                            NativeWin32.SetEcoModeAndTrim((uint)p.Id, true, shouldTrim);
                        NativeWin32.SetEcoModeAndTrim((uint)Process.GetCurrentProcess().Id, true, shouldTrim);
                        _lastEcoState = true;
                        if (shouldTrim) _lastTrimTime = DateTime.UtcNow;
                    }
                }

                UpdateLabels(SumWorkingSetMB(procs), procs.Count, _lastEcoState);
            }
            finally
            {
                DisposeProcs(procs);
            }
        }

        private void ExitApp()
        {
            try { _pollTimer.Stop(); _pollTimer.Dispose(); } catch { }
            try { _trayIcon.Visible = false; _trayIcon.Dispose(); } catch { }
            try { _msgWindow.DestroyHandle(); } catch { }
            ExitThread();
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

            bool startHidden = false;
            bool selfTest = false;
            string selfTestLog = null;
            foreach (string a in args)
            {
                if (a.Equals("--minimized", StringComparison.OrdinalIgnoreCase) || a.Equals("--hidden", StringComparison.OrdinalIgnoreCase))
                    startHidden = true;
                else if (a.Equals("--self-test", StringComparison.OrdinalIgnoreCase))
                    selfTest = true;
                else if (a.StartsWith("--self-test-log=", StringComparison.OrdinalIgnoreCase))
                    selfTestLog = a.Substring("--self-test-log=".Length);
            }

            if (selfTest)
            {
                RunSelfTest(selfTestLog);
                return;
            }

            uint signalMsg = NativeWin32.RegisterWindowMessage("ZaloPCLite_Signal_Msg");
            bool createdNew;
            using (var mutex = new Mutex(true, "Local\\ZaloPCLite_SingleInstance_Mutex", out createdNew))
            {
                if (!createdNew)
                {
                    NativeWin32.PostMessage(new IntPtr(NativeWin32.HWND_BROADCAST), signalMsg, IntPtr.Zero, IntPtr.Zero);
                    return;
                }

                var settings = PcLiteSettings.Load();
                Application.Run(new PcLiteController(settings, signalMsg, startHidden));
            }
        }

        private static void RunSelfTest(string logPath)
        {
            var sb = new StringBuilder();
            var settings = PcLiteSettings.Load();
            string exe = ZaloLocator.FindLatestZaloExe(settings.CustomZaloExePath);
            string flags = ZaloLocator.BuildSafeChromiumArgs(true, false);
            sb.AppendLine("ZaloExe=" + (exe ?? "NOT_FOUND"));
            sb.AppendLine("SafeFlags=" + flags);

            // Verify zero disallowed debug-guard.js switches
            string[] blocked =
            {
                "remote-debugging-port", "remote-debugging-pipe", "remote-debugging-address",
                "remote-allow-origins", "inspect", "inspect-brk", "inspect-port",
                "js-flags", "disable-web-security", "auto-open-devtools-for-tabs", "load-extension"
            };
            bool hasBlocked = false;
            foreach (string b in blocked)
            {
                if (flags.IndexOf("--" + b, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    hasBlocked = true;
                    sb.AppendLine("BLOCKED_FLAG_FOUND=" + b);
                }
            }
            sb.AppendLine("BlockedCheck=" + (hasBlocked ? "FAIL" : "PASS"));
            sb.AppendLine("SELFTEST=" + (exe != null && !hasBlocked ? "PASS" : "FAIL"));
            if (!string.IsNullOrEmpty(logPath))
                File.WriteAllText(logPath, sb.ToString());
        }
    }
}
