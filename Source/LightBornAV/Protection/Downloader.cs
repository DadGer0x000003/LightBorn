using System;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;

using LightBorn.Extensions;
using LightBorn.Preventive;

namespace LightBorn.Protection
{
    internal sealed class Downloader
    {
        private static readonly HashSet<string> executableExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".exe",   // Основные исполняемые файлы
            ".com",   // Старые исполняемые файлы DOS
            ".bat",   // Пакетные файлы (batch scripts)
            ".cmd",   // Командные файлы Windows
            ".msi",   // Инсталляторы Windows
            ".msp",   // Патчи (Windows Installer patches)
            ".vbs",   // Скрипты VBScript
            ".js",    // Скрипты JavaScript
            ".wsh",   // Скрипты Windows Script Host
            ".reg",   // Регистр файлов
            ".scf",   // Скрипты, используемые для запуска команд
            ".pif",   // Появились в старых версиях Windows
            ".jse",   // Защищенные JavaScript-файлы
            ".wsf",   // Windows Script File (поддерживает сочетания скриптов)
            ".vbe",   // Защищенные VBScript файлы
            ".lnk",   // Ссылки (ярлыки)
            ".url"    // URL файлы (ссылки на веб-страницы)
        };

        private static readonly HashSet<string> downloaderExecutables = new HashSet<string>()
        {
            "bitsadmin",
            "cmd",
            "powershell",
            "mshta",
            "curl",
            "wget",
            "wscript",
            "cscript",
            "rundll32",
            "certutil",
        };

        public static void Handle(Microsoft.Diagnostics.Tracing.Parsers.Kernel.FileIOReadWriteTraceData data)
        {
            string fileExtension = Path.GetExtension(data.FileName).ToLower();
            if (executableExtensions.Contains(fileExtension))
            {
                Process process = data.GetProcess();

                if (
                      process != null &&
                     !process.IsSignedBinary() ||
                     downloaderExecutables.Contains(data.ProcessName.ToLower())
                   )
                {
                    Incident.Report(IncidentType.Win32Downloader, data.ProcessID, data.ProcessName, data.FileName);
                }

            }
        }
    }
}
