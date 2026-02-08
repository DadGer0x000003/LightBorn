using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;

using Microsoft.Win32;
using Microsoft.Win32.TaskScheduler;

namespace LightBorn.Scanning
{

    public enum AutorunType
    {
        TaskScheduler,
        StartupFolder,
        RegistryRun
    }

    public class AutorunEntry
    {
        private string _executablePath;
        public string Name { get; set; }
        public string Description { get; set; }
        public AutorunType Type { get; set; }
        public string ExecutablePath
        {
            get { return _executablePath; }
            set { _executablePath = Environment.ExpandEnvironmentVariables(value); }
        }
        public string Arguments { get; set; }

        public override string ToString()
        {
            return string.Format("{0} | {1} | {2} | {3} | {4} {5}", Type.ToString(), HasValidSignature() ? "ValidSig" : "InvalidSig", Name, Description, ExecutablePath, Arguments);
        }

        public bool Exists() => !string.IsNullOrEmpty(ExecutablePath) && File.Exists(ExecutablePath);

        public bool HasValidSignature()
        {
            if (!Exists()) { return false; }

            WinTrust.WinVerifyTrustResult result = WinTrust.GetFileWinVerifyTrustResult(ExecutablePath);
            return result == WinTrust.WinVerifyTrustResult.TRUST_SUCCESS;
        }
    }

    public static class Autorun
    {
        /// <summary>
        /// Main method to get all autorun entries from different sources (Task Scheduler, Startup Folder, Registry).
        /// </summary>
        public static IEnumerable<AutorunEntry> GetAllAutorunEntries()
        {
            // Search through Task Scheduler
            TaskService taskService = new TaskService();
            foreach (AutorunEntry entry in TraverseFolders(taskService.RootFolder))
            {
                yield return entry;
            }

            // Search through Startup Folder
            foreach (AutorunEntry entry in GetStartupFolderEntries())
            {
                yield return entry;
            }

            // Search through Registry Run keys
            foreach (AutorunEntry entry in GetRegistryRunEntries())
            {
                yield return entry;
            }
        }

        /// <summary>
        /// Recursively traverses through all folders in Task Scheduler to get tasks.
        /// </summary>
        private static IEnumerable<AutorunEntry> TraverseFolders(TaskFolder folder)
        {
            foreach (Task task in folder.Tasks)
            {
                if (task.Definition.Actions.Count > 0)
                {
                    ExecAction execAction = task.Definition.Actions
                                        .OfType<ExecAction>()
                                        .FirstOrDefault();

                    yield return new AutorunEntry
                    {
                        Name = task.Path,
                        Description = task.Definition.RegistrationInfo.Description,
                        Type = AutorunType.TaskScheduler,
                        ExecutablePath = execAction?.Path ?? string.Empty,
                        Arguments = execAction?.Arguments ?? string.Empty,
                    };
                }
            }

            // Recursively visit subfolders
            foreach (TaskFolder subFolder in folder.SubFolders)
            {
                foreach (AutorunEntry entry in TraverseFolders(subFolder))
                {
                    yield return entry;
                }
            }
        }

        /// <summary>
        /// Retrieves autorun entries from the user's Startup Folder.
        /// </summary>
        private static IEnumerable<AutorunEntry> GetStartupFolderEntries()
        {
            string startupFolderPath = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
            if (Directory.Exists(startupFolderPath))
            {
                foreach (string filePath in Directory.GetFiles(startupFolderPath))
                {
                    yield return new AutorunEntry
                    {
                        Name = Path.GetFileName(filePath),
                        Type = AutorunType.StartupFolder,
                        ExecutablePath = filePath,
                        Arguments = string.Empty,
                        Description = GetFileDescription(filePath),
                    };
                }
            }
        }

        /// <summary>
        /// Retrieves autorun entries from the Registry Run keys.
        /// </summary>
        private static IEnumerable<AutorunEntry> GetRegistryRunEntries()
        {
            // Read both user-specific (HKCU) and system-wide (HKLM) registry keys
            foreach (string registryKeyPath in new string[] { @"Software\Microsoft\Windows\CurrentVersion\Run", @"Software\Microsoft\Windows\CurrentVersion\RunOnce" })
            {
                foreach (AutorunEntry entry in ReadRegistryKeys(Registry.CurrentUser, registryKeyPath))
                {
                    yield return entry;
                }
                foreach (AutorunEntry entry in ReadRegistryKeys(Registry.LocalMachine, registryKeyPath))
                {
                    yield return entry;
                }
            }
        }
        /// <summary>
        /// Reads the Registry keys to find autorun entries.
        /// </summary>
        private static IEnumerable<AutorunEntry> ReadRegistryKeys(RegistryKey baseKey, string subKeyPath)
        {
            using (RegistryKey subKey = baseKey.OpenSubKey(subKeyPath))
            {
                if (subKey != null)
                {
                    foreach (string valueName in subKey.GetValueNames())
                    {
                        string value = subKey.GetValue(valueName) as string;
                        if (!string.IsNullOrEmpty(value))
                        {
                            string executablePath = string.Empty;
                            string arguments = string.Empty;

                            // Check if the path is enclosed in quotes
                            if (value.StartsWith("\""))
                            {
                                // Handle paths with quotes
                                int closingQuoteIndex = value.IndexOf('"', 1);
                                if (closingQuoteIndex > 0)
                                {
                                    executablePath = value.Substring(1, closingQuoteIndex - 1);
                                    arguments = value.Substring(closingQuoteIndex + 1).Trim();
                                }
                                else
                                {
                                    // Malformed entry, treat everything as the executable path
                                    executablePath = value.Trim('"');
                                }
                            }
                            else
                            {
                                // Handle paths without quotes
                                // Assume everything up to the first valid file extension is part of the path
                                int spaceIndex = value.IndexOf(' ');
                                while (spaceIndex > 0)
                                {
                                    string possiblePath = value.Substring(0, spaceIndex);
                                    if (System.IO.File.Exists(possiblePath) || System.IO.Directory.Exists(possiblePath))
                                    {
                                        executablePath = possiblePath;
                                        arguments = value.Substring(spaceIndex).Trim();
                                        break;
                                    }
                                    spaceIndex = value.IndexOf(' ', spaceIndex + 1);
                                }

                                // If no valid path found, treat the entire value as the path
                                if (string.IsNullOrEmpty(executablePath))
                                {
                                    executablePath = value;
                                }
                            }

                            yield return new AutorunEntry
                            {
                                Name = valueName,
                                Type = AutorunType.RegistryRun,
                                ExecutablePath = executablePath,
                                Arguments = arguments,
                                Description = GetFileDescription(executablePath),
                            };
                        }
                    }
                }
            }
        }


        /// <summary>
        /// Retrieves the description of a file from its version info.
        /// </summary>
        /// <param name="filePath">The path to the file.</param>
        /// <returns>The file description, or a fallback message if unavailable.</returns>
        private static string GetFileDescription(string filePath)
        {
            if (File.Exists(filePath))
            {
                try
                {
                    var fileInfo = FileVersionInfo.GetVersionInfo(filePath);
                    return fileInfo.FileDescription ?? string.Empty;
                }
                catch { }
            }
            return string.Empty;
        }



    }

}
