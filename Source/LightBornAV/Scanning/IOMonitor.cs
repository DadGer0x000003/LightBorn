using System;
using System.Management;

using Microsoft.Diagnostics.Tracing.Parsers;
using Microsoft.Diagnostics.Tracing.Session;

using LightBorn.Protection;

namespace LightBorn.Scanning
{
    internal sealed class IOMonitor
    {

        public static void StartETWMonitoring()
        {

            if (!(TraceEventSession.IsElevated() ?? false))
            {
                Console.WriteLine("Run as admin");
                return;
            }

            Console.WriteLine("Started ETW monitoring");

            // Analyze connected USB devices
            ManagementEventWatcher watcher = new ManagementEventWatcher() 
            {
                Query = new WqlEventQuery("SELECT * FROM __InstanceOperationEvent WITHIN 1 WHERE TargetInstance ISA 'Win32_PnPEntity'"),
            };
            watcher.EventArrived += new EventArrivedEventHandler((sender, e) =>
            {
                // Protects from Bad USB
                if (Program.configData.ProtectBadUSB)
                {
                    BadUSB.OnDeviceAction(sender, e);
                }
            });
            watcher.Start();

            


            // ETW
            using (TraceEventSession session = new TraceEventSession("LightBorn"))
            {
                session.StopOnDispose = true;
                // Enable filesystem monitoring
                session.EnableKernelProvider(
                    KernelTraceEventParser.Keywords.FileIO | KernelTraceEventParser.Keywords.FileIOInit |
                    KernelTraceEventParser.Keywords.Registry | KernelTraceEventParser.Keywords.Process |

                    KernelTraceEventParser.Keywords.NetworkTCPIP
                );

                /*session.Source.Kernel.ProcessStart += evt =>
                {
                    string commandLine = evt.CommandLine ?? string.Empty;
                    string imageName = evt.ImageFileName ?? string.Empty;

                    Console.WriteLine(imageName + " " + commandLine);
                };*/

                session.Source.Kernel.TcpIpConnect += (data) =>
                {
                    Console.WriteLine(data.daddr + ":" + data.dport +", "+ data.ProcessID +", "+ data.ProcessName);
                    NetworkMonitor.Check(data.daddr + ":" + data.dport, data.ProcessID, data.ProcessName);
                };
                


                // Process registry changes
                session.Source.Kernel.RegistryOpen += (data) =>
                {
                    if (Program.configData.ProtectUACBypass)
                    {
                        // Protects UAC bypass
                        UACBypass.HandleRegistry(data);
                    }
                };
                
                // Process File read
                session.Source.Kernel.FileIORead += data =>
                {
                    if (!string.IsNullOrEmpty(data.FileName))
                    {
                        // Protects browsers from stealers
                        if (Program.configData.ProtectDataTheft)
                        {
                            DataTheft.ProcessReadOperation(data);
                        }
                    }
                };

                // Process File write
                session.Source.Kernel.FileIOWrite += data => 
                {
                    if (!string.IsNullOrEmpty(data.FileName))
                    {
                        // Prevents system modifications
                        if (Program.configData.ProtectModifications)
                        {
                            SystemModifications.Handle(data);
                        }
                        // Protects from dropped binaries
                        if (Program.configData.ProtectDownloaders)
                        {
                            Downloader.Handle(data);
                        }
                    }
                };


                // Начинаем обработку событий
                session.Source.Process();
            }

            watcher.Stop();
        }
    }
}
