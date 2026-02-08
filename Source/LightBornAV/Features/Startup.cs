using System;
using System.IO;
using Microsoft.Win32.TaskScheduler;

namespace LightBorn.Features
{
    internal sealed class Startup
    {
        private const string taskName = "LightBorn";

        public static void Install()
        {
            string exePath = System.Reflection.Assembly.GetExecutingAssembly().Location;

            // Define the arguments you want to pass to the executable
            string arguments = "--minimized";

            // Create or get the task scheduler
            using (TaskService taskService = new TaskService())
            {
                // Check if the task already exists
                Task existingTask = taskService.GetTask(taskName);
                if (existingTask != null)
                {
                    return;
                }

                // Create a new task definition
                TaskDefinition taskDefinition = taskService.NewTask();
                taskDefinition.RegistrationInfo.Description = "LightBorn antivirus";

                // Set the task to trigger at logon
                taskDefinition.Triggers.Add(new LogonTrigger { Delay = TimeSpan.FromSeconds(10) });

                // Define the action to execute the current executable with arguments
                taskDefinition.Actions.Add(new ExecAction(exePath, arguments, Path.GetDirectoryName(exePath)));

                // Set the task to run with the highest privileges
                taskDefinition.Principal.RunLevel = TaskRunLevel.Highest;

                // Register the task
                taskService.RootFolder.RegisterTaskDefinition(taskName, taskDefinition);
            }
        }
    }
}
