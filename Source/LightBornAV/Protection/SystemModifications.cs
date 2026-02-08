using System;
using System.IO;
using System.Linq;

using LightBorn.Preventive;

namespace LightBorn.Protection
{
    internal sealed class SystemModifications
    {
        private static readonly string HostsFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "drivers", "etc", "hosts");
    
    
        public static void Handle(Microsoft.Diagnostics.Tracing.Parsers.Kernel.FileIOReadWriteTraceData data)
        {
            if (
                    // Target file/dir check
                    (data.FileName == HostsFile || data.FileName.Contains(Settings.DataDirectory) || data.FileName.Contains(Settings.WorkDirectory)) &&
                    // Process check
                    !Settings.AllowedProcesses.Contains(data.ProcessName.ToLower())
                )
            {
                Incident.Report(IncidentType.SystemModification, data.ProcessID, data.ProcessName, data.FileName);
            }
        }

    }
}
