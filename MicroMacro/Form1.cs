using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MicroMacro
{
    public partial class Form1 : Form
    {
        Stopwatch playbackStopwatch = new Stopwatch();
        Timer uiTimer = new Timer();

        private Point? lastMousePos = null;

        bool Recording = false;
        bool Playing = false;

        List<Instruction> Macro = new List<Instruction>();
        Stopwatch stopwatch = new Stopwatch();

        private HashSet<Keys> pressedKeys = new HashSet<Keys>();

        int mouseStartX = 0;
        int mouseStartY = 0;

        private bool IsModifierHeld(Keys modifier)
        {
            return (Control.ModifierKeys & modifier) == modifier;
        }

        private void GlobalHooks_OnKeyPressed(Keys key, bool down)
        {
            if (down)
            {
                if(key == Keys.F2 && !IsModifierHeld(Keys.LShiftKey))
                {
                    attemptRecording();
                }
                else
                {
                    if(IsModifierHeld(Keys.LShiftKey) && key == Keys.F2)
                    {
                        attemptPlayback();
                    }
                }
            }

            if (!Recording) return;

            float delay = (float)stopwatch.Elapsed.TotalMilliseconds;

            if (down)
            {
                if (!pressedKeys.Contains(key)) // Only record first press
                {
                    Macro.Add(new Instruction($"KeyDown:{key}", delay));
                    pressedKeys.Add(key);
                    stopwatch.Restart();
                }
            }
            else
            {
                Macro.Add(new Instruction($"KeyUp:{key}", delay));
                pressedKeys.Remove(key);
                stopwatch.Restart();
            }
        }

        private void GlobalHooks_OnMouseEvent(string action)
        {
            if (!Recording) return;
            float delay = (float)stopwatch.Elapsed.TotalMilliseconds;

            if (action.StartsWith("MouseMove"))
            {
                // Parse current mouse position
                string[] parts = action.Split(':', ',');
                int x = int.Parse(parts[1]);
                int y = int.Parse(parts[2]);

                Point currentPos = new Point(x, y);

                if (lastMousePos.HasValue)
                {
                    int dx = currentPos.X - lastMousePos.Value.X;
                    int dy = currentPos.Y - lastMousePos.Value.Y;

                    // Only record if the mouse actually moved
                    if (dx != 0 || dy != 0)
                    {
                        Macro.Add(new Instruction($"MouseMoveDelta:{dx},{dy}", delay));
                        stopwatch.Restart();
                    }
                }

                lastMousePos = currentPos;
            }
            else
            {
                // Mouse button events
                Macro.Add(new Instruction(action, delay));
                stopwatch.Restart();
            }
        }


        public class Instruction
        {
            public string action = "";
            public float delay = 0; // in milliseconds

            public Instruction(string Action, float Delay)
            {
                action = Action;
                delay = Delay;
            }
        }

        private void UiTimer_Tick(object sender, EventArgs e)
        {
            if (!Playing) return;

            float elapsed = (float)playbackStopwatch.Elapsed.TotalMilliseconds;
            elapsed_time.Text = "Time Elapsed: " + (elapsed / 1000f).ToString("F2");

            int progressValue = (int)((elapsed / fullTime) * 100);
            progress.Value = Math.Max(0, Math.Min(100, progressValue));

            if (elapsed >= fullTime)
            {
                Playing = false;
                play.BackColor = Color.PaleGreen;
                play.Text = "Play";
                uiTimer.Stop();
            }
        }

        public Form1()
        {
            InitializeComponent();

            // Start global hooks
            GlobalHooks.Start();

            // Handle form closing to unhook
            this.FormClosing += (s, e) => GlobalHooks.Stop();

            uiTimer.Interval = 16; // ~60 FPS
            uiTimer.Tick += UiTimer_Tick;
        }

        // Start or stop recording
        async void attemptRecording()
        {
            if (!Recording && !Playing)
            {
                for(int i = 5; i > 0; i-=1)
                {
                    await Task.Delay(1000);
                    prerecord_timer.Text = "Recording in: " + i + "...";
                }
                prerecord_timer.Text = "Recording!";

                mouseStartX = MousePosition.X;
                mouseStartY = MousePosition.Y;

                Recording = true;
                Macro.Clear();
                stopwatch.Restart();
                record.BackColor = Color.Orange;
                record.Text = "STOP";

                GlobalHooks.OnKeyPressed += GlobalHooks_OnKeyPressed;
                GlobalHooks.OnMouseEvent += GlobalHooks_OnMouseEvent;
            }
            else if (!Playing)
            {
                Recording = false;
                stopwatch.Stop();
                record.BackColor = Color.LightCoral;
                record.Text = "Record";

                prerecord_timer.Text = "";

                GlobalHooks.OnKeyPressed -= GlobalHooks_OnKeyPressed;
                GlobalHooks.OnMouseEvent -= GlobalHooks_OnMouseEvent;
            }
            else
            {
                MessageBox.Show(
                    "Cannot start recording while playing!",
                    "Warning!",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        float timeElapsed = 0;
        float fullTime = 0;

        // Playback macro
        async void attemptPlayback()
        {
            if (!Recording && !Playing && Macro.Count > 0)
            {
                Playing = true;
                play.BackColor = Color.Orange;
                play.Text = "STOP";

                InputSimulator.SetMousePos(mouseStartX, mouseStartY);

                progress.Value = 0;
                elapsed_time.Text = "Time Elapsed: 0";
                timeElapsed = 0;
                fullTime = 0;

                foreach (var instr in Macro)
                {
                    fullTime += instr.delay; // Gain the full time of the Macro.
                }

                playbackStopwatch.Restart();
                uiTimer.Start();

                foreach (var instr in Macro)
                {
                    await Task.Delay((int)instr.delay);

                    Debug.WriteLine(instr.action);

                    if (instr.action.StartsWith("KeyDown:"))
                    {
                        string keyStr = instr.action.Substring("KeyDown:".Length);
                        if (Enum.TryParse(keyStr, out Keys key))
                            InputSimulator.KeyDown(key);
                    }
                    else if (instr.action.StartsWith("KeyUp:"))
                    {
                        string keyStr = instr.action.Substring("KeyUp:".Length);
                        if (Enum.TryParse(keyStr, out Keys key))
                            InputSimulator.KeyUp(key);
                    }
                    else if (instr.action.StartsWith("MouseMoveDelta:"))
                    {
                        string[] parts = instr.action.Substring("MouseMoveDelta:".Length).Split(',');
                        int dx = int.Parse(parts[0]);
                        int dy = int.Parse(parts[1]);
                        InputSimulator.MoveMouseDelta(dx, dy);
                    }
                    else if (instr.action == "MouseDown:Left")
                    {
                        InputSimulator.MouseDown(true);
                        // TODO: add mouse button press
                    }
                    else if (instr.action == "MouseUp:Left")
                    {
                        InputSimulator.MouseUp(true);
                        // TODO: add mouse button release
                    }
                }


                Playing = false;
                play.BackColor = Color.PaleGreen;
                play.Text = "Play";

                playbackStopwatch.Stop();
                uiTimer.Stop();
            }
            else if (!Recording)
            {
                Playing = false;
                play.BackColor = Color.PaleGreen;
                play.Text = "Play";
            }
        }



        private void record_Click(object sender, EventArgs e)
        {
            attemptRecording();
        }

        private void play_Click(object sender, EventArgs e)
        {
            attemptPlayback();
        }

        private void exit_button_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        #region Global Hooks
        static class GlobalHooks
        {
            public static event Action<Keys, bool> OnKeyPressed;
            public static event Action<string> OnMouseEvent;

            private const int WH_KEYBOARD_LL = 13;
            private const int WH_MOUSE_LL = 14;
            private const int WM_KEYDOWN = 0x0100;
            private const int WM_KEYUP = 0x0101;
            private const int WM_LBUTTONDOWN = 0x0201;
            private const int WM_LBUTTONUP = 0x0202;
            private const int WM_RBUTTONDOWN = 0x0204;
            private const int WM_RBUTTONUP = 0x0205;
            private const int WM_MOUSEMOVE = 0x0200;

            private static LowLevelKeyboardProc _kbProc = KeyboardHookCallback;
            private static LowLevelMouseProc _mouseProc = MouseHookCallback;
            private static IntPtr _kbHookID = IntPtr.Zero;
            private static IntPtr _mouseHookID = IntPtr.Zero;

            public static void Start()
            {
                _kbHookID = SetHook(_kbProc, WH_KEYBOARD_LL);
                _mouseHookID = SetHook(_mouseProc, WH_MOUSE_LL);
            }

            public static void Stop()
            {
                UnhookWindowsHookEx(_kbHookID);
                UnhookWindowsHookEx(_mouseHookID);
            }

            private static IntPtr SetHook(Delegate proc, int hookType)
            {
                using (Process curProcess = Process.GetCurrentProcess())
                using (ProcessModule curModule = curProcess.MainModule)
                {
                    if (hookType == WH_KEYBOARD_LL)
                        return SetWindowsHookEx(hookType, (LowLevelKeyboardProc)proc, GetModuleHandle(curModule.ModuleName), 0);
                    else
                        return SetWindowsHookEx(hookType, (LowLevelMouseProc)proc, GetModuleHandle(curModule.ModuleName), 0);
                }
            }

            private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);
            private delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);

            private static IntPtr KeyboardHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
            {
                if (nCode >= 0)
                {
                    int vkCode = Marshal.ReadInt32(lParam);
                    if (wParam == (IntPtr)WM_KEYDOWN)
                        OnKeyPressed?.Invoke((Keys)vkCode, true);
                    else if (wParam == (IntPtr)WM_KEYUP)
                        OnKeyPressed?.Invoke((Keys)vkCode, false);
                }
                return CallNextHookEx(_kbHookID, nCode, wParam, lParam);
            }

            private static IntPtr MouseHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
            {
                if (nCode >= 0)
                {
                    MSLLHOOKSTRUCT hookStruct = Marshal.PtrToStructure<MSLLHOOKSTRUCT>(lParam);

                    switch ((int)wParam)
                    {
                        case WM_MOUSEMOVE:
                            OnMouseEvent?.Invoke($"MouseMove:{hookStruct.pt.x},{hookStruct.pt.y}");
                            break;
                        case WM_LBUTTONDOWN:
                            OnMouseEvent?.Invoke("MouseDown:Left");
                            break;
                        case WM_LBUTTONUP:
                            OnMouseEvent?.Invoke("MouseUp:Left");
                            break;
                        case WM_RBUTTONDOWN:
                            OnMouseEvent?.Invoke("MouseDown:Right");
                            break;
                        case WM_RBUTTONUP:
                            OnMouseEvent?.Invoke("MouseUp:Right");
                            break;
                    }
                }
                return CallNextHookEx(_mouseHookID, nCode, wParam, lParam);
            }

            [StructLayout(LayoutKind.Sequential)]
            private struct POINT { public int x; public int y; }
            [StructLayout(LayoutKind.Sequential)]
            private struct MSLLHOOKSTRUCT { public POINT pt; public uint mouseData, flags, time; public IntPtr dwExtraInfo; }

            [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
            private static extern IntPtr SetWindowsHookEx(int idHook, Delegate lpfn, IntPtr hMod, uint dwThreadId);

            [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
            [return: MarshalAs(UnmanagedType.Bool)]
            private static extern bool UnhookWindowsHookEx(IntPtr hhk);

            [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
            private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

            [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
            private static extern IntPtr GetModuleHandle(string lpModuleName);
        }
        #endregion
    }

    public static class InputSimulator
    {
        //public static void SetCursorPos(int x, int y)
        //{
        //    SetCursorPos(x, y);
        //}

        [DllImport("user32.dll")]
        static extern bool SetCursorPos(int X, int Y);

        public static void SetMousePos(int x, int y)
        {
            SetCursorPos(x, y);
        }

        [StructLayout(LayoutKind.Sequential)]
        struct INPUT
        {
            public uint type;
            public InputUnion U;
        }

        [StructLayout(LayoutKind.Explicit)]
        struct InputUnion
        {
            [FieldOffset(0)] public MOUSEINPUT mi;
            [FieldOffset(0)] public KEYBDINPUT ki;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public uint mouseData;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct KEYBDINPUT
        {
            public ushort wVk;
            public ushort wScan;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [DllImport("user32.dll", SetLastError = true)]
        static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        // Constants
        const uint INPUT_MOUSE = 0;
        const uint INPUT_KEYBOARD = 1;

        const uint KEYEVENTF_KEYUP = 0x0002;
        const uint MOUSEEVENTF_MOVE = 0x0001;

        // --- Keyboard ---
        public static void KeyDown(Keys key)
        {
            INPUT[] inputs = new INPUT[]
            {
            new INPUT
            {
                type = INPUT_KEYBOARD,
                U = new InputUnion
                {
                    ki = new KEYBDINPUT { wVk = (ushort)key }
                }
            }
            };
            SendInput((uint)inputs.Length, inputs, Marshal.SizeOf(typeof(INPUT)));
        }

        public static void KeyUp(Keys key)
        {
            INPUT[] inputs = new INPUT[]
            {
            new INPUT
            {
                type = INPUT_KEYBOARD,
                U = new InputUnion
                {
                    ki = new KEYBDINPUT { wVk = (ushort)key, dwFlags = KEYEVENTF_KEYUP }
                }
            }
            };
            SendInput((uint)inputs.Length, inputs, Marshal.SizeOf(typeof(INPUT)));
        }

        // --- Mouse Movement (relative) ---
        public static void MoveMouseDelta(int dx, int dy)
        {
            INPUT[] inputs = new INPUT[]
            {
            new INPUT
            {
                type = INPUT_MOUSE,
                U = new InputUnion
                {
                    mi = new MOUSEINPUT { dx = dx, dy = dy, dwFlags = MOUSEEVENTF_MOVE }
                }
            }
            };
            SendInput((uint)inputs.Length, inputs, Marshal.SizeOf(typeof(INPUT)));
        }

        const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        const uint MOUSEEVENTF_LEFTUP = 0x0004;
        const uint MOUSEEVENTF_RIGHTDOWN = 0x0008;
        const uint MOUSEEVENTF_RIGHTUP = 0x0010;

        public static void MouseDown(bool left)
        {
            uint flag = left ? MOUSEEVENTF_LEFTDOWN : MOUSEEVENTF_RIGHTDOWN;
            INPUT[] inputs = new INPUT[]
            {
        new INPUT
        {
            type = INPUT_MOUSE,
            U = new InputUnion
            {
                mi = new MOUSEINPUT { dwFlags = flag }
            }
        }
            };
            SendInput((uint)inputs.Length, inputs, Marshal.SizeOf(typeof(INPUT)));
        }

        public static void MouseUp(bool left)
        {
            uint flag = left ? MOUSEEVENTF_LEFTUP : MOUSEEVENTF_RIGHTUP;
            INPUT[] inputs = new INPUT[]
            {
        new INPUT
        {
            type = INPUT_MOUSE,
            U = new InputUnion
            {
                mi = new MOUSEINPUT { dwFlags = flag }
            }
        }
            };
            SendInput((uint)inputs.Length, inputs, Marshal.SizeOf(typeof(INPUT)));
        }

    }
}
