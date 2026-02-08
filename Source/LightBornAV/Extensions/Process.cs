using System;
using System.Management;
using System.Diagnostics;

using Microsoft.Diagnostics.Tracing.Parsers.Kernel;

using LightBorn.Scanning;
using LightBorn.Preventive;

namespace LightBorn.Extensions
{
    public static class ProcessExtensions
    {
        public static Process GetProcess(this FileIOReadWriteTraceData data)
        {
            try
            {
                // Получаем процесс по PID
                return Process.GetProcessById(data.ProcessID);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving process for PID {data.ProcessID}: {ex.Message}");
                return null;
            }
        }


        public static OperationStatus Suspend(this Process process) => SuspendProcess.Suspend(process.Id);
        public static OperationStatus Resume(this Process process) => SuspendProcess.Resume(process.Id);


        /// <summary>
        /// Gets the executable path of the process.
        /// First tries to get the path via MainModule.FileName, if it fails, tries WMI.
        /// </summary>
        public static string GetExecutablePath(this Process process)
        {
            if (process != null)
            {
                try
                {
                    string exePath = process?.MainModule?.FileName;
                    if (!string.IsNullOrEmpty(exePath))
                    {
                        return exePath;
                    }
                }
                catch (Exception)
                {
                    string query = "SELECT ExecutablePath FROM Win32_Process WHERE ProcessId = " + process.Id;
                    ManagementObjectSearcher searcher = new ManagementObjectSearcher(query);
                    ManagementObjectCollection queryCollection = searcher.Get();

                    foreach (ManagementObject obj in queryCollection)
                    {
                        string executablePath = obj["ExecutablePath"] as string;
                        if (!string.IsNullOrEmpty(executablePath))
                        {
                            return executablePath;
                        }
                    }

                }
            }
            return null;
        }

        public static bool IsSignedBinary(this Process process) 
        {
            
            string path = process.GetExecutablePath();
            return !string.IsNullOrEmpty(path) && WinTrust.VerifyFileAuthenticode(path) == WinTrust.VerifyResult.SIGNATURE_VALID;
        }


        /// <summary>
        /// Gets the command line of the process.
        /// </summary>
        /// <param name="process">The process instance.</param>
        /// <returns>The command line string, or null if it cannot be retrieved.</returns>
        public static string GetCommandLine(this Process process)
        {
            if (process != null)
            {
                try
                {
                    string query = "SELECT CommandLine FROM Win32_Process WHERE ProcessId = " + process.Id;
                    using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(query))
                    using (ManagementObjectCollection results = searcher.Get())
                    {
                        foreach (ManagementObject obj in results)
                        {
                            return obj["CommandLine"]?.ToString();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error retrieving command line: {ex.Message}");
                }
            }
            
            return null;
        }

        /// <summary>
        /// Gets the parent process of the current process.
        /// </summary>
        /// <param name="process">The process instance.</param>
        /// <returns>The parent process, or null if it cannot be determined.</returns>
        public static Process GetParentProcess(this Process process)
        {
            if (process != null)
            {
                try
                {
                    string query = "SELECT ParentProcessId FROM Win32_Process WHERE ProcessId = " + process.Id;
                    using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(query))
                    using (ManagementObjectCollection results = searcher.Get())
                    {
                        foreach (ManagementObject obj in results)
                        {
                            if (obj["ParentProcessId"] != null)
                            {
                                int parentId = Convert.ToInt32(obj["ParentProcessId"]);
                                return Process.GetProcessById(parentId);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error retrieving parent process: {ex.Message}");
                }
            }
            return null;
        }

    }



}
