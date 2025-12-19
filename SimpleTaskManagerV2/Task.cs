using System;
using System.Drawing;

namespace SimpleTaskManagerV2
{
    public enum Priority { Low, Medium, High }
    public enum TaskStatus { Pending, Completed, Overdue }

    // ADVANCED OOP: Abstraction via Interface
    public interface ITaskItem
    {
        string GetDisplaySummary();
    }

    // ADVANCED OOP: Inheritance via Abstract Base Class
    public abstract class TaskBase : ITaskItem
    {
        public string Subject { get; set; } = string.Empty;
        public DateTime Deadline { get; set; }
        public string Description { get; set; } = string.Empty;
        public Priority TaskPriority { get; set; }
        public TaskStatus Status { get; set; }
        public bool IsImportant { get; set; }
        public DateTime DateCreated { get; set; }

        public abstract string GetDisplaySummary(); // Polymorphism
    }

    public class Task : TaskBase
    {
        public Task()
        {
            DateCreated = DateTime.Now;
            Status = TaskStatus.Pending;
        }

        public override string GetDisplaySummary() => $"{Subject} - {Status}";

        public void ApplyAutomaticLogic()
        {
            // Calculate the difference between the deadline and today
            TimeSpan timeRemaining = Deadline.Date - DateTime.Now.Date;
            int daysRemaining = timeRemaining.Days;

            // Automatically update Status to Overdue if the date has passed
            if (daysRemaining < 0)
            {
                Status = TaskStatus.Overdue;
            }
            else if (Status == TaskStatus.Overdue && daysRemaining >= 0)
            {
                // If it was overdue but the user moved the deadline to the future, reset to Pending
                Status = TaskStatus.Pending;
            }

            // Automatically update Priority based on urgency
            if (daysRemaining >= 5) TaskPriority = Priority.Low;
            else if (daysRemaining >= 3) TaskPriority = Priority.Medium;
            else TaskPriority = Priority.High;
        }
        public int CompareTo(Task other)
        {
            if (other == null) return 1;
            // Natural ordering based on Deadline
            return this.Deadline.CompareTo(other.Deadline);
        }
    }
}