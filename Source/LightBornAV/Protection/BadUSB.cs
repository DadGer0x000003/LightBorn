using System;
using System.Text;
using System.Threading;
using System.Management;
using System.Diagnostics;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Runtime.InteropServices;

using LightBorn.Preventive;

namespace LightBorn.Protection
{
    internal sealed class BadUSB
    {


        // A set to keep track of connected USB devices
        private static HashSet<string> connectedDevices = new HashSet<string>();

        // Flags for keylogger status and input blocking state
        private static bool KeyloggerEnabled = false;
        private static bool InputBlocked = false;

        // A thread for running the keylogger
        private static Thread KeyboardThread = null;

        // String to store captured key logs
        private static string KeyLogs = string.Empty;

        // Synchronization context for thread communication
        private static SynchronizationContext synchronizationContext = SynchronizationContext.Current ?? new SynchronizationContext();

        #region WinApi

        // Windows API constants and method declarations for keylogging and input blocking
        private const int WM_KEYDOWN = 0x0100;
        private const int WHKEYBOARDLL = 13;
        private static IntPtr _hookID = IntPtr.Zero;
        private static LowLevelKeyboardProc _proc = HookCallback;

        // External API methods
        [DllImport("user32.dll")]
        public static extern bool BlockInput(bool block);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        // Delegate for keyboard hook callback
        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

        // Additional external API methods for key state management
        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll", SetLastError = true)]
        static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true, CallingConvention = CallingConvention.Winapi)]
        private static extern short GetKeyState(int keyCode);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetKeyboardState(byte[] lpKeyState);

        [DllImport("user32.dll")]
        private static extern IntPtr GetKeyboardLayout(uint idThread);

        [DllImport("user32.dll")]
        private static extern int ToUnicodeEx(uint wVirtKey, uint wScanCode, byte[] lpKeyState, [Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pwszBuff, int cchBuff, uint wFlags, IntPtr dwhkl);

        [DllImport("user32.dll")]
        private static extern uint MapVirtualKey(uint uCode, uint uMapType);

        #endregion

        // Timer to automatically stop the keylogger after 15 seconds
        private static System.Timers.Timer timer = new System.Timers.Timer(15000)
        {
            AutoReset = false,
            Enabled = true,
        };


        // Method to start keylogger
        private static void StartKeyCapture()
        {
            Console.WriteLine("hook");
            _hookID = SetHook(_proc);  // Set the keyboard hook
            KeyloggerEnabled = true;
            Application.Run();  // Start capturing keystrokes
        }

        // Method to stop keylogger and print captured logs
        private static void StopKeyCapture()
        {
            KeyLogs = string.Empty;  // Clear the key logs
            KeyloggerEnabled = false;  // Disable keylogger
            UnhookWindowsHookEx(_hookID);  // Unhook the keyboard hook
            Console.WriteLine("Unhook");
            KeyboardThread = null;  // Reset the thread
        }

        // Method to set the global keyboard hook
        private static IntPtr SetHook(LowLevelKeyboardProc proc)
        {
            using (Process current = Process.GetCurrentProcess())
            {
                return SetWindowsHookEx(WHKEYBOARDLL, proc, GetModuleHandle(current.ProcessName), 0);
            }
        }

        // Callback function to handle key events
        private static IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (!KeyloggerEnabled)
            {
                return IntPtr.Zero;  // If keylogger is disabled, do nothing
            }

            if (nCode >= 0 && wParam == (IntPtr)WM_KEYDOWN)
            {
                int vkCode = Marshal.ReadInt32(lParam);
                bool capsLock = (GetKeyState(0x14) & 0xffff) != 0;
                bool shiftPress = (GetKeyState(0xA0) & 0x8000) != 0 || (GetKeyState(0xA1) & 0x8000) != 0;
                string currentKey = KeyboardLayout((uint)vkCode);  // Get the character of the key

                // Handle capslock and shift modifiers
                currentKey = capsLock || shiftPress ? currentKey.ToUpper() : currentKey.ToLower();

                // Special handling for function keys and common keys
                if ((Keys)vkCode >= Keys.F1 && (Keys)vkCode <= Keys.F24)
                {
                    currentKey = "[" + (Keys)vkCode + "]";
                }
                else
                {
                    // Handle some specific keys and format their output
                    switch (((Keys)vkCode).ToString())
                    {
                        case "Escape":
                        case "LControlKey":
                        case "RControlKey":
                        case "RShiftKey":
                        case "LShiftKey":
                        case "Tab":
                        case "Capital":
                            currentKey = string.Empty;  // Don't log modifier keys
                            break;
                        case "Space":
                            currentKey = " ";  // Log space as a space character
                            break;
                        case "LWin":
                            currentKey = "[WIN]";  // Log Windows key
                            break;
                    }
                }

                // Handle specific key actions like Enter and Backspace
                if (currentKey.Equals("Return"))
                {
                    KeyLogs += Environment.NewLine;
                }
                else if (currentKey.Equals("Back") && KeyLogs.Length > 0)
                {
                    KeyLogs = KeyLogs.Remove(KeyLogs.Length - 1, 1);  // Remove last character on Backspace
                }
                else
                {
                    KeyLogs += currentKey;  // Add the captured key to logs
                }
            }

            if (HandleKeyPress())  // Check if any suspicious keys are pressed
            {
                BlockUserInput();
                Incident.Report(IncidentType.BadUSB);
                StopKeyCapture();
                return IntPtr.Zero;
            }

            return CallNextHookEx(_hookID, nCode, wParam, lParam);  // Pass the key event to the next hook
        }

        // Method to handle keyboard layout and map virtual key codes to characters
        private static string KeyboardLayout(uint vkCode)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                byte[] vkBuffer = new byte[256];
                if (!GetKeyboardState(vkBuffer)) return string.Empty;  // Get keyboard state
                uint scanCode = MapVirtualKey(vkCode, 0);  // Get scan code for key
                IntPtr keyboardLayout = GetKeyboardLayout(GetWindowThreadProcessId(GetForegroundWindow(), out uint processId));
                ToUnicodeEx(vkCode, scanCode, vkBuffer, sb, 5, 0, keyboardLayout);  // Convert to character
                return sb.ToString();
            }
            catch { }
            return ((Keys)vkCode).ToString();  // Default return for unknown keys
        }

        // Method to handle keypress events and perform action when certain keys are pressed
        private static bool HandleKeyPress()
        {
            string log = KeyLogs.ToLower();
            // If the Windows key + R and "cmd" or "powershell" are typed, block input
            return (
                    (KeyLogs.Contains("[WIN]") && log.Contains("r")) &&  // Track WIN+R
                    (log.Contains("cmd") || log.Contains("powershell")) // Track CMD/Powershell
                    );
        }

        private static void BlockUserInput()
        {
            if (!InputBlocked)
            {
                synchronizationContext.Post(state =>
                {
                    BlockInput(true);  // Block input
                    InputBlocked = true;  // Set input as blocked
                }, null);
            }
        }


        private static void UnblockUserInput()
        {
            // If input is blocked, unblock it
            if (InputBlocked)
            {
                synchronizationContext.Post(state =>
                {
                    BlockInput(false);  // Unblock input
                    InputBlocked = false;
                }, null);
            }
        }


        // Method to handle USB device connection and start keylogger
        private static void OnDeviceConnected(string deviceId, string description)
        {
            if (KeyboardThread == null)
            {
                // Start the keylogger in a new thread
                KeyboardThread = new Thread(StartKeyCapture);
                KeyboardThread.SetApartmentState(ApartmentState.STA);
                KeyboardThread.Start();

                // Set a timer to stop the keylogger after 15 seconds
                timer.Elapsed += (obj, elapsed) =>
                {
                    StopKeyCapture();
                };

                // Start the timer to trigger the stop
                timer.Stop();
                timer.Start();
            }
        }

        // Method to handle USB device disconnection and stop keylogger
        private static void OnDeviceDisconnected(string deviceId, string description)
        {
            StopKeyCapture();  // Stop the keylogger when the device is disconnected
            UnblockUserInput(); // Allow user input
        }

        // Event handler for device connection and disconnection events
        public static void OnDeviceAction(object sender, EventArrivedEventArgs e)
        {
            // Extract device information from the event
            ManagementBaseObject targetInstance = (ManagementBaseObject)e.NewEvent.Properties["TargetInstance"].Value;
            string deviceId = targetInstance["DeviceID"].ToString();
            string description = targetInstance["Description"]?.ToString() ?? "Unknown Device";

            // Handle device connection event
            if (e.NewEvent.ClassPath.ClassName == "__InstanceCreationEvent")
            {
                if (!connectedDevices.Contains(deviceId))  // Check if the device is new
                {
                    Console.WriteLine($"USB device connected: {description} (ID: {deviceId})");
                    connectedDevices.Add(deviceId);  // Mark device as connected
                    OnDeviceConnected(deviceId, description);  // Start keylogger
                }
            }

            // Handle device disconnection event
            if (e.NewEvent.ClassPath.ClassName == "__InstanceDeletionEvent")
            {
                if (connectedDevices.Contains(deviceId))  // Check if the device is currently connected
                {
                    Console.WriteLine($"USB device disconnected: {description} (ID: {deviceId})");
                    connectedDevices.Remove(deviceId);  // Mark device as disconnected
                    OnDeviceDisconnected(deviceId, description);  // Stop keylogger
                }
            }
        }
    }
}
