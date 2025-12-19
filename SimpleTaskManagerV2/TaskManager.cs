using System;
using System.Collections.Generic;
using System.Linq;

namespace SimpleTaskManagerV2
{
    internal class TaskManager
    {
        private static TaskManager? _instance;
        public static TaskManager Instance => _instance ??= new TaskManager();

        // We use a List to store the actual data
        private List<Task> tasks = new List<Task>();

        public void AddTask(Task task)
        {
            task.ApplyAutomaticLogic(); //
            tasks.Add(task); //
        }

        // This replaces the simple return with PriorityQueue logic
        public List<Task> GetAllTasks()
        {
            // Create a PriorityQueue where the Task is the element 
            // and the Deadline is the priority value.
            var pq = new PriorityQueue<Task, DateTime>();

            foreach (var task in tasks)
            {
                // Overdue dates (past) are smaller numbers than future dates,
                // so they naturally move to the head of the queue.
                pq.Enqueue(task, task.Deadline);
            }

            // Convert back to a list in the correct priority order for the UI
            var sortedTasks = new List<Task>();
            while (pq.Count > 0)
            {
                sortedTasks.Add(pq.Dequeue());
            }

            return sortedTasks;
        }

        public int GetTotalTasksCount() => tasks.Count; //

        public void RemoveTask(Task task)
        {
            if (tasks.Contains(task))
            {
                tasks.Remove(task); //
            }
        }
    }
}