using System;
using System.IO;
using System.Management;
using System.Collections.Generic;


namespace LightBorn.Scanning
{
    internal sealed class Processes
    {
        

        public struct ProcessEntry
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string ExecutablePath { get; set; }
            public string Description { get; set; }
            public string CommandLine { get; set; }
            public double WorkingSetSize { get; set; }
            public string Memory { get => Utils.ConvertToHumanReadableSize(WorkingSetSize); }
            


            public override string ToString()
            {
                return string.Format("{0} | {1} | {2} | {3} | {4} {5} | {6}", Id, HasValidSignature() ? "ValidSig" : "InvalidSig", Name, Description, ExecutablePath, CommandLine, Memory);
            }


            public bool Exists() => !string.IsNullOrEmpty(ExecutablePath) && File.Exists(ExecutablePath);

            public bool HasValidSignature()
            {
                if (!Exists()) { return false; }

                WinTrust.WinVerifyTrustResult result = WinTrust.GetFileWinVerifyTrustResult(ExecutablePath);
                return result == WinTrust.WinVerifyTrustResult.TRUST_SUCCESS;
            }

        }

        public static IEnumerable<ProcessEntry> Scan()
        {
            string query = "SELECT ProcessId, Name, ExecutablePath, Description, CommandLine, WorkingSetSize FROM Win32_Process";
            using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(query))
            {
                foreach (ManagementObject process in searcher.Get())
                {
                    yield return new ProcessEntry()
                    {
                        Name = process["Name"].ToString(),
                        Id = Convert.ToInt32(process["ProcessId"]),
                        ExecutablePath = process["ExecutablePath"]?.ToString() ?? string.Empty,
                        Description = process["Description"]?.ToString() ?? string.Empty,
                        CommandLine = process["CommandLine"]?.ToString() ?? string.Empty,
                        WorkingSetSize = Convert.ToDouble(process["WorkingSetSize"]),
                    };
                }
            } 
        }

    }
}
