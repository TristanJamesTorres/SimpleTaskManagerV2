using System;
using System.Collections.Generic;

namespace SimpleTaskManagerV2
{
    internal class TaskManager
    {
        private static TaskManager? _instance;
        public static TaskManager Instance => _instance ??= new TaskManager();

        // DATA STRUCTURE: Dynamic List of Task objects
        private List<Task> _tasks = new List<Task>();

        public void AddTask(Task task)
        {
            task.ApplyAutomaticLogic();
            _tasks.Add(task);
        }

        public List<Task> GetAllTasks() => _tasks;

        public int GetTotalTasksCount() => _tasks.Count;
        // Add similar methods for GetPendingTasksCount, etc., as needed.

        public void RemoveTask(Task task)
        {
            if (_tasks.Contains(task))
            {
                _tasks.Remove(task);
            }
        }
    }
}