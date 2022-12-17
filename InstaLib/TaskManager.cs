using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32.TaskScheduler;

namespace InstaLib
{
    public static class TaskManager
    {
        public static void CreateTask(string taskName, string path, TaskTrigger trigger, bool rootAccess = false, string description = "")
        {
            try
            {
                using (TaskService ts = new TaskService())
                {
                    TaskDefinition td = ts.NewTask();
                    td.RegistrationInfo.Description = description;
                    if(rootAccess) td.Principal.RunLevel = TaskRunLevel.Highest;
                    td.Triggers.Add(ResolveTrigger(TaskTrigger.LogonAny));
                    td.Actions.Add(new ExecAction(path));
                    ts.RootFolder.RegisterTaskDefinition(taskName, td);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void RemoveTask(string taskName)
        {
            try
            {
                using (TaskService ts = new TaskService())
                {
                    for (int i = 0; i < ts.RootFolder.Tasks.Count; i++)
                        if (ts.RootFolder.Tasks[i].Name == taskName)
                        {
                            ts.RootFolder.DeleteTask(taskName);
                            break;
                        }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static Trigger ResolveTrigger(TaskTrigger trigger)
        {
            switch(trigger)
            {
                case TaskTrigger.LogonAny:
                    return new LogonTrigger() { UserId = null };
                default: return null;
            }
        }
    }

    public enum TaskTrigger
    {
        LogonAny = 5
    }
}
