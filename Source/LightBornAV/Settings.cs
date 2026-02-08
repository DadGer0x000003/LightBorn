using System;
using System.IO;
using System.Diagnostics;

using Newtonsoft.Json;

namespace LightBorn
{

    public struct ConfigEntry
    {
        public bool ProtectDataTheft { get; set; }
        public bool ProtectModifications { get; set; }
        public bool ProtectUACBypass { get; set; }
        public bool ProtectBadUSB { get; set; }
        public bool ProtectDownloaders { get; set; }
        public bool ScarecrowFeature { get; set; }
        public bool HistoryCleaner { get; set; }
    }

    public struct OperationStatus
    {
        public bool Status { get; set; }
        public string Message { get; set; }
    }

    internal sealed class Settings
    {
        public static readonly string WorkDirectory = Directory.GetCurrentDirectory();
        public static readonly string DataDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "LightBorn");
        private static readonly string ConfigFile = Path.Combine(DataDirectory, "Config.json");
        public static readonly Process CurrentProcess = Process.GetCurrentProcess();


        public static readonly string[] AllowedProcesses = new string[]
        {
            "explorer",
            "system",
            CurrentProcess.ProcessName.ToLower()
        };

        public static ConfigEntry SaveConfig()
        {
            ConfigEntry c = new ConfigEntry()
            {
                ProtectDataTheft = Program.mainForm.metroCheckBoxProtectStealers.Checked,
                ProtectModifications = Program.mainForm.metroCheckBoxProtectModifications.Checked,
                ProtectUACBypass = Program.mainForm.metroCheckBoxProtectUAC.Checked,
                ProtectBadUSB = Program.mainForm.metroCheckBoxProtectUSB.Checked,
                ProtectDownloaders = Program.mainForm.metroCheckBoxProtectDownloaders.Checked,
                ScarecrowFeature = Program.mainForm.metroCheckBoxScarecrow.Checked,
                HistoryCleaner = Program.mainForm.metroCheckBoxActivityCleaner.Checked,
            };
            string json = JsonConvert.SerializeObject(c, Formatting.Indented);
            File.WriteAllText(ConfigFile, json, encoding: System.Text.Encoding.UTF8);

            Program.configData = c;

            return c;
        }
        
        public static ConfigEntry LoadConfig()
        {
            if (!Directory.Exists(DataDirectory))
            {
                Directory.CreateDirectory(DataDirectory);
            }

            if (!File.Exists(ConfigFile)) 
            {
                return new ConfigEntry()
                {
                    ProtectDataTheft = true,
                    ProtectModifications = true,
                    ProtectUACBypass = true,
                    ProtectBadUSB = true,
                    ProtectDownloaders = true,
                    ScarecrowFeature = true,
                    HistoryCleaner = false,
                };
            }
            else
            {
                string json = File.ReadAllText(ConfigFile, encoding: System.Text.Encoding.UTF8);
                ConfigEntry c = JsonConvert.DeserializeObject<ConfigEntry>(json);
                return c;
            }
        }

    }
}
