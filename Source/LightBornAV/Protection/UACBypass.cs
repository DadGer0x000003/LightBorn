using System;

using Microsoft.Win32;

using LightBorn.Preventive;

namespace LightBorn.Protection
{
    internal sealed class UACBypass
    {
        private const string DelegateExecute = "Software\\Classes\\ms-settings\\Shell\\Open";

        public static void HandleRegistry(Microsoft.Diagnostics.Tracing.Parsers.Kernel.RegistryTraceData data)
        {
            if (data.KeyName == DelegateExecute && data.ProcessName.ToLower() != "regedit")
            {
                Incident.Report(IncidentType.UACBypass, data.ProcessID, data.ProcessName);
            }
        }

        public static void RecoverRegistry() => Registry.CurrentUser.DeleteSubKeyTree(DelegateExecute, false);
        
    }
}
