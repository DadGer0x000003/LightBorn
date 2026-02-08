using System;
using System.IO;

namespace LightBorn.Features
{
    internal sealed class ScareCrow
    {
        private static readonly string[] ProcessNames = new string[] 
        {
            "ProcessHacker",
            "HTTPDebuggerUI",
            "Fiddler",
            "de4dot",
            "dnspy",
            "wireshark",
            "windbg",
            "vmwaretray",
        };

        private static readonly string DriversDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "drivers");

        private static readonly string[] FakeDrivers = new string[] // .sys
        {
            "vmnet",
            "vmmouse",
            "vmusb",
            "vm3dmp",
            "vmci",
            "vmhgfs",
            "vmmemctl",
            "vmx86",
            "vmrawdsk",
            "vmusbmouse",
            "vmkdb",
            "vmnetuserif",
            "vmnetadapter",
        };

    }
}
