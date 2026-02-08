using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections.Concurrent;

using LightBorn.Forms;
using LightBorn.Protection;

namespace LightBorn.Preventive
{
    public enum IncidentType : byte
    {
        DataTheft,
        BadUSB,
        UACBypass,
        SystemModification,
        NetworkThreat,
        CryptocurrencyThreat,
        Win32Downloader,
    }

    internal sealed class Incident
    {
        // Используем ConcurrentDictionary для отслеживания инцидентов
        private static ConcurrentDictionary<string, bool> Cache = new ConcurrentDictionary<string, bool>();
        private static readonly string IncidentStorage = Path.Combine(Settings.DataDirectory, "Reports.dat");


        private static void WriteIncidentTable(string typeStr, string processStr, string dateStr, string fileStr)
        {
            if (Program.mainForm.dataGridViewIncidents.InvokeRequired)
            {
                Program.mainForm.dataGridViewIncidents.Invoke(new Action(() =>
                {
                    Program.mainForm.dataGridViewIncidents.Rows.Add(typeStr, processStr, dateStr, fileStr);
                }));
            }
            else
            {
                Program.mainForm.dataGridViewIncidents.Rows.Add(typeStr, processStr, dateStr, fileStr);
            }
        }

        private static void WriteReport(IncidentType type, int pid = -1, string process = null, string file = null)
        {
            string pidStr = pid > 0 ? $" ({pid})" : "";
            string typeStr = type.ToString();
            string processStr = string.IsNullOrEmpty(process) ? "Unknown" : process + pidStr;
            string dateStr = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string fileStr = string.IsNullOrEmpty(file) ? "Unknown" : file;
            string payload = string.Join("\t", typeStr, processStr, dateStr, fileStr);

            WriteIncidentTable(typeStr, processStr, dateStr, fileStr);
            File.AppendAllText(IncidentStorage, payload + "\n", Encoding.UTF8);
        }

        public static void LoadReports()
        {
            if (File.Exists(IncidentStorage))
            {
                foreach (string line in File.ReadAllLines(IncidentStorage, Encoding.UTF8).Where(l => !string.IsNullOrWhiteSpace(l)))
                {
                    string[] parts = line.Split('\t');
                    WriteIncidentTable(parts[0], parts[1], parts[2], parts[3]);
                }
            }
        }

        public static void ProcessResult(DialogResult result, IncidentType type, int pid = -1)
        {
            if (type == IncidentType.UACBypass && result == DialogResult.Abort)
            {
                UACBypass.RecoverRegistry();
            }

            if (result == DialogResult.Ignore && pid > 0)
            {
                try
                {
                    SuspendProcess.Resume(pid);
                } catch { }
            }
        }

        public static void Report(IncidentType type, int pid = -1, string process = null, string file = null)
        {
            string identifier = string.Format("{0}-{1}-{2}", type.ToString(), pid.ToString(), process == null ? string.Empty : process);

            // Проверяем, есть ли инцидент в кэше
            if (!Cache.ContainsKey(identifier))
            {
                // Добавляем инцидент в кэш, если его там нет
                Cache[identifier] = true;

                WriteReport(type, pid, process, file);

                if (pid > 0)
                {
                    try
                    {
                        SuspendProcess.Suspend(pid);
                    } catch { }
                }

                switch (type)
                {
                    case IncidentType.DataTheft:
                        {
                            Console.WriteLine($"[DataTheft :: REJECT] Read access for {process} ({pid}) to {file}");
                            ProcessResult(IncidentForm.AlertIncident("Data theft alert", $"Rejected read access for {process} ({pid}) file:\n{file}"), type, pid);
                            break;
                        }
                    case IncidentType.BadUSB:
                        {
                            Console.WriteLine($"[BadUSB :: REJECT] Disconnect USB device to unblock input!");
                            ProcessResult(IncidentForm.AlertIncident("BadUSB alert", $"Disconnect USB device to unblock input!", false), type, pid);
                            break;
                        }
                    case IncidentType.UACBypass:
                        {
                            Console.WriteLine($"[UACBypass :: REJECT] {process} ({pid})");
                            ProcessResult(IncidentForm.AlertIncident("UAC Bypass alert", $"Process {process} ({pid}) tries to bypass UAC!"), type, pid);
                            break;
                        }
                    case IncidentType.CryptocurrencyThreat:
                        {
                            Console.WriteLine($"[CryptoCurrencyThreat :: REJECT] {process}");
                            ProcessResult(IncidentForm.AlertIncident("Crypto-Scam Alert", process, false), type);
                            break;
                        }
                    case IncidentType.SystemModification:
                        {
                            Console.WriteLine($"[SystemModifications :: WARN] {process} ({pid}) modified file: {file}");
                            ProcessResult(IncidentForm.AlertIncident("System Modifications alert", $"{process} ({pid}) modified file:\n{file}"), type, pid);
                            break;
                        }
                    case IncidentType.NetworkThreat:
                        {
                            Console.WriteLine($"[NetworkThreat :: REJECT] {process} ({pid}) hostname: {file}");
                            ProcessResult(IncidentForm.AlertIncident("Network Threat alert", $"{process} ({pid}) requested:\n{file}"), type, pid);
                            break;
                        }
                    case IncidentType.Win32Downloader:
                        {
                            Console.WriteLine($"[Win32Downloader :: REJECT] {process} ({pid}) dropped files: {file}");
                            ProcessResult(IncidentForm.AlertIncident("Win32Downloader alert", $"{process} ({pid}) dropped binary:\n{file}"), type, pid);
                            break;
                        }
                }
            }
        }
    }
}
