using System;
using System.IO;
using System.Linq;

using LightBorn.Preventive;

namespace LightBorn.Protection
{
    

    internal sealed class DataTheft
    {
        private static readonly string 
            RoamingAppdata = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            LocalAppdata = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            ProgramFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);


        /// <summary>
        /// Directories to protect
        /// </summary>
        public static readonly DirectoryProtection[] ProtectDirs = new DirectoryProtection[]
        {
            new DirectoryProtection
            {
                AllowedExecutors = new string[] { "chrome" },
                ProtectDirectories = new string[] { Path.Combine(LocalAppdata, "Google", "Chrome", "User Data") },
            },
            new DirectoryProtection 
            { 
                AllowedExecutors = new string[] { "firefox" },
                ProtectDirectories = new string[] { Path.Combine(RoamingAppdata, "Mozilla", "Firefox", "Profiles") }
            },
            new DirectoryProtection
            {
                AllowedExecutors = new string[] { "discord" },
                ProtectDirectories = new string[] { Path.Combine(RoamingAppdata, "discord") },
            }
        }.Where(dir => dir.ProtectDirectories.All(Directory.Exists)).ToArray();


        /// <summary>
        /// Process read operations
        /// </summary>
        /// <param name="data"></param>
        public static void ProcessReadOperation(Microsoft.Diagnostics.Tracing.Parsers.Kernel.FileIOReadWriteTraceData data)
        {
            foreach (DirectoryProtection dp in ProtectDirs)
            {
                if (dp.IsTargetDirectory(data.FileName))
                {
                    if (!dp.IsAllowedExecutor(data.ProcessName.ToLower()))
                    {
                        Incident.Report(IncidentType.DataTheft, data.ProcessID, data.ProcessName, data.FileName);
                    }
                    else
                    {
                        //Console.WriteLine($"[ALLOW] access for {data.ProcessName} to {data.FileName}");
                    }
                }
            }
        }

    }

    /// <summary>
    /// DirectoryProtection structure
    /// </summary>
    public struct DirectoryProtection
    {
        public string[] AllowedExecutors { get; set; }
        public string[] ProtectDirectories { get; set; }


        public bool IsAllowedExecutor(string binary)
        {
            if (Settings.AllowedProcesses.Contains(binary))
            {
                return true;
            }

            foreach (string executor in AllowedExecutors)
            {
                if (executor == binary)
                {
                    return true;
                }
            }
            return false;
        }

        public bool IsTargetDirectory(string directory)
        {
            foreach (string dir in ProtectDirectories)
            {
                if (directory.Contains(dir))
                {
                    return true;
                }
            }
            return false;
        }
    }

}
