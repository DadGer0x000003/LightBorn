using System;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

using LightBorn.Forms;
using LightBorn.Scanning;
using LightBorn.Features;
using LightBorn.Protection;
using LightBorn.Preventive;


namespace LightBorn
{

    /*
     
        - LightBorn -

    [Detects]
    Stealers,
    Scam/malware crypto-addresses u copied,
    Dropper/Loader protection.
    UAC bypass attempts (DelegateExecute),
    BadUSB,
    Hosts file modification,
    Self-protection.

    [Scans]
    Startup entries (Shell:startup, Registry, TaskScheduler)
    Process manager
    
     
     */


    internal static class Program
    {
        public static MainForm mainForm;
        public static ConfigEntry configData;

        /*
        TODO:
         Downloads analyzer
         Network analyzer
         Clipper detection
         +Crypto address checkup (https://gist.github.com/LimerBoy/94e26e82f5d2b8cb9d8046e77e9b28fa)
         */

        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThreadAttribute]
        static void Main()
        {
            // Load configuration data asynchronously
            configData = Settings.LoadConfig();
            NetworkMonitor.LoadThreats(); // Load threats async

            // Start ETW monitoring in a separate STA thread to avoid blocking the main UI thread
            Thread monitoringThread = new Thread(() =>
            {
                IOMonitor.StartETWMonitoring();
            })
            {
                // Set the thread to STA mode to handle operations requiring OLE
                IsBackground = true // Optional: ensures the thread doesn't block the application exit
            };

            monitoringThread.SetApartmentState(ApartmentState.STA); // Set STA for the background thread
            monitoringThread.Start();

            // Initialize and start the Windows Forms application
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            mainForm = new MainForm(); // Main form for the app

            // Fill up incident table
            Incident.LoadReports();

            if (Environment.GetCommandLineArgs().Contains("--minimized"))
            {
                Application.Run();
            }
            else
            {
                // Install startup
                Startup.Install();
                // Run the main form in the UI thread
                Application.Run(mainForm);
            }


        }
    }
}
