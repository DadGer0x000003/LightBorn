using System;
using System.Net;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;
using System.Collections.Generic;

using Newtonsoft.Json;
using LightBorn.Preventive;

namespace LightBorn.Protection
{
    internal sealed class NetworkMonitor
    {
        private static Dictionary<string, string> NetworkThreats = new Dictionary<string, string>();
        private const string ThreatDatabaseURL = "https://threatfox.abuse.ch/export/json/ip-port/full/";
        private static readonly string DatabaseFile = Path.Combine(Settings.DataDirectory, "network-threats.json");


        public static async Task LoadThreats()
        {
            if (File.Exists(DatabaseFile))
            {
                string content = File.ReadAllText(DatabaseFile);
                NetworkThreats = JsonConvert.DeserializeObject<Dictionary<string, string>>(content);
            }
            else
            {
                await DownloadLatestAsync();
            }

            Console.WriteLine($"Loaded {NetworkThreats.Count} network threats.");
        }

        public static void Check(string hostname, int pid, string process)
        {
            if (NetworkThreats.ContainsKey(hostname)) 
            {
                string threatType = string.IsNullOrEmpty(NetworkThreats[hostname]) ? "Unknown" : NetworkThreats[hostname];
                Incident.Report(IncidentType.NetworkThreat, pid, process, hostname + " - " + threatType);
            }
        }


        public static async Task<OperationStatus> DownloadLatestAsync(Action<int> progressCallback = null)
        {
            byte[] zipData;

            using (WebClient wc = new WebClient())
            {
                wc.DownloadProgressChanged += (sender, e) =>
                {
                    progressCallback?.Invoke(e.ProgressPercentage);
                };

                try
                {
                    // Асинхронная загрузка данных
                    zipData = await wc.DownloadDataTaskAsync(new Uri(ThreatDatabaseURL));
                }
                catch (Exception ex)
                {
                    return new OperationStatus { Status = false, Message = "Download error: " + ex.Message };
                }
            }

            // Проверка загруженных данных
            if (zipData == null || zipData.Length == 0)
            {
                return new OperationStatus { Status = false, Message = "Downloaded data is empty" };
            }

            try
            {
                // Распаковка ZIP
                using (MemoryStream memoryStream = new MemoryStream(zipData))
                {
                    using (ZipArchive archive = new ZipArchive(memoryStream, ZipArchiveMode.Read))
                    {
                        ZipArchiveEntry entry = archive.GetEntry("full_ip-port.json");
                        if (entry == null)
                        {
                            return new OperationStatus { Status = false, Message = "ZIP Entry 'full_ip-port.json' not found" };
                        }

                        using (Stream stream = entry.Open())
                        using (StreamReader reader = new StreamReader(stream))
                        {
                            string jsonContent = reader.ReadToEnd();
                            if (string.IsNullOrWhiteSpace(jsonContent))
                            {
                                return new OperationStatus { Status = false, Message = "JSON content is empty or null" };
                            }

                            // Парсинг JSON
                            Dictionary<string, List<Dictionary<string, string>>> parsedJson;
                            try
                            {
                                parsedJson = JsonConvert.DeserializeObject<Dictionary<string, List<Dictionary<string, string>>>>(jsonContent);
                            }
                            catch (JsonException ex)
                            {
                                return new OperationStatus { Status = false, Message = "JSON parsing error: " + ex.Message };
                            }

                            if (parsedJson == null)
                            {
                                return new OperationStatus { Status = false, Message = "Parsed JSON is null" };
                            }

                            // Фильтрация данных
                            Dictionary<string, string> filteredData = new Dictionary<string, string>();
                            foreach (var iocList in parsedJson.Values)
                            {
                                foreach (var ioc in iocList)
                                {
                                    // Проверка наличия ключей и фильтрация
                                    if (ioc.ContainsKey("ioc_type") && ioc["ioc_type"] == "ip:port" &&
                                        ioc.ContainsKey("ioc_value"))
                                    {
                                        string iocValue = ioc["ioc_value"];
                                        string tags = ioc.ContainsKey("tags") ? ioc["tags"] : "";

                                        if (filteredData.ContainsKey(iocValue))
                                        {
                                            // Добавляем новые теги к существующим
                                            filteredData[iocValue] += $", {tags}";
                                        }
                                        else
                                        {
                                            filteredData[iocValue] = tags;
                                        }
                                    }
                                }
                            }

                            // Сохранение результатов в файл
                            try
                            {
                                string resultContent = JsonConvert.SerializeObject(filteredData, Formatting.None);
                                File.WriteAllText(DatabaseFile, resultContent);
                            }
                            catch (Exception ex)
                            {
                                return new OperationStatus { Status = false, Message = "File write error: " + ex.Message };
                            }

                            NetworkThreats = filteredData;

                            return new OperationStatus { Status = true, Message = "Download completed successfully" };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return new OperationStatus { Status = false, Message = "Error processing ZIP data: " + ex.Message };
            }
        }


    }
}
