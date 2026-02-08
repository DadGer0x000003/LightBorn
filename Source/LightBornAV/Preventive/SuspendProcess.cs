using System;
using System.Runtime.InteropServices;

namespace LightBorn.Preventive
{
    internal sealed class SuspendProcess
    {
        #region WinApi

        // Import OpenProcessToken to open the access token of the current process
        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool OpenProcessToken(IntPtr ProcessHandle, uint DesiredAccess, out IntPtr TokenHandle);

        // Import LookupPrivilegeValue to retrieve the LUID for the SeDebugPrivilege
        [DllImport("advapi32.dll", SetLastError = true)]
        public static extern bool LookupPrivilegeValue(string lpSystemName, string lpName, ref LUID_LH lpLuid);

        // Import AdjustTokenPrivileges to enable or disable privileges on the token
        [DllImport("advapi32.dll", SetLastError = true)]
        public static extern bool AdjustTokenPrivileges(IntPtr TokenHandle, bool DisableAllPrivileges, ref TOKEN_PRIVILEGES NewState, uint BufferLength, IntPtr PreviousState, IntPtr ReturnLength);

        // Import GetCurrentProcess to retrieve the current process handle
        [DllImport("kernel32.dll")]
        public static extern IntPtr GetCurrentProcess();

        // Import NtQueryInformationProcess to query process information like critical status
        [DllImport("ntdll.dll", SetLastError = true)]
        private static extern int NtQueryInformationProcess(
            IntPtr ProcessHandle,
            int ProcessInformationClass,
            ref int ProcessInformation,
            int ProcessInformationLength,
            out int ReturnLength
        );

        // Import NtSetInformationProcess to change information about a process (e.g., disable critical status)
        [DllImport("ntdll.dll", SetLastError = true)]
        private static extern int NtSetInformationProcess(
            IntPtr ProcessHandle,
            int ProcessInformationClass,
            ref int ProcessInformation,
            int ProcessInformationLength
        );

        // Import NtSuspendProcess to suspend a process
        [DllImport("ntdll.dll", SetLastError = true)]
        private static extern int NtSuspendProcess(IntPtr processHandle);

        // Import NtResumeProcess to resume a suspended process
        [DllImport("ntdll.dll", SetLastError = true)]
        private static extern int NtResumeProcess(IntPtr processHandle);

        // Import OpenProcess to open a process with specific access rights
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr OpenProcess(ProcessAccessFlags processAccess, bool bInheritHandle, int processId);

        // Import CloseHandle to close an open process handle
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr hObject);

        // Struct to represent the token privileges
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public struct TOKEN_PRIVILEGES
        {
            public uint PrivilegeCount;
            public LUID_LH Privileges;
        }

        // Struct to represent LUID (Locally Unique Identifier)
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public struct LUID_LH
        {
            public uint LowPart;
            public uint HighPart;
        }

        // Enum defining the flags for process access rights
        [Flags]
        private enum ProcessAccessFlags : uint
        {
            QueryInformation = 0x0400, // Query process information
            SuspendResume = 0x0800, // Suspend and resume process
            AllAccess = 0x1F0FFF // Full access to process
        }

        // Constant to enable SeDebugPrivilege
        const uint SE_PRIVILEGE_ENABLED = 0x00000002;

        #endregion

        // Method to suspend a process and return operation status
        public static OperationStatus Suspend(int pid)
        {
            OperationStatus status = new OperationStatus();
            status.Status = false; // Default to failure

            // Open the process with necessary access rights
            IntPtr processHandle = OpenProcess(ProcessAccessFlags.SuspendResume | ProcessAccessFlags.QueryInformation, false, pid);
            if (processHandle == IntPtr.Zero)
            {
                status.Message = "Failed to open process.";
                return status;
            }

            int isCritical = 0;
            int returnLength;

            // Query if the process is critical
            int criticalStatus = NtQueryInformationProcess(
                processHandle,
                0x1D, // ThreadBreakOnTermination in PROCESSINFOCLASS
                ref isCritical,
                sizeof(int),
                out returnLength
            );

            // If the process is critical, disarm it
            if (criticalStatus == 0 && isCritical != 0 && SetDebugPrivilege(true))
            {
                int BreakOnTermination = 0;
                NtSetInformationProcess(processHandle, 0x1D, ref BreakOnTermination, sizeof(int));
                SetDebugPrivilege(false);
            }

            // Suspend the process regardless of its critical status
            try
            {
                int result = NtSuspendProcess(processHandle);
                if (result != 0)
                {
                    status.Message = $"NtSuspendProcess failed with code {result}.";
                    return status;
                }

                status.Status = true; // Operation successful
                status.Message = "Process suspended successfully.";
            }
            finally
            {
                // Close the process handle
                CloseHandle(processHandle);
            }

            return status;
        }

        // Method to resume a suspended process and return operation status
        public static OperationStatus Resume(int pid)
        {
            OperationStatus status = new OperationStatus();
            status.Status = false; // Default to failure

            // Open the process with necessary access rights to resume
            IntPtr processHandle = OpenProcess(ProcessAccessFlags.SuspendResume, false, pid);
            if (processHandle == IntPtr.Zero)
            {
                status.Message = "Failed to open process.";
                return status;
            }

            try
            {
                int result = NtResumeProcess(processHandle);
                if (result != 0)
                {
                    status.Message = $"NtResumeProcess failed with code {result}.";
                    return status;
                }

                status.Status = true; // Operation successful
                status.Message = "Process resumed successfully.";
            }
            finally
            {
                // Close the process handle
                CloseHandle(processHandle);
            }

            return status;
        }

        // Method to set or unset the debug privilege for the current process
        public static bool SetDebugPrivilege(bool enable)
        {
            IntPtr hToken = IntPtr.Zero;
            // Open the process token for adjusting privileges
            if (!OpenProcessToken(GetCurrentProcess(), 0x0020 /* TOKEN_ADJUST_PRIVILEGES */, out hToken))
            {
                Console.WriteLine("OpenProcessToken failed");
                return false;
            }

            LUID_LH luid = new LUID_LH();
            // Lookup the LUID for SeDebugPrivilege
            if (!LookupPrivilegeValue(null, "SeDebugPrivilege", ref luid))
            {
                Console.WriteLine("LookupPrivilegeValue failed");
                return false;
            }

            // Set up the token privileges
            TOKEN_PRIVILEGES tp = new TOKEN_PRIVILEGES();
            tp.PrivilegeCount = 1;
            tp.Privileges = luid;
            if (enable)
            {
                tp.Privileges.LowPart |= SE_PRIVILEGE_ENABLED; // Enable the privilege
            }

            // Adjust the token privileges
            if (!AdjustTokenPrivileges(hToken, false, ref tp, 0, IntPtr.Zero, IntPtr.Zero))
            {
                Console.WriteLine("AdjustTokenPrivileges failed");
                return false;
            }

            return true;
        }
    }

   
}
