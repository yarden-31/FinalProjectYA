
using System;
using SQLite;

namespace MauiProjectCatCare.Models
{
    public class Task
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        // Connects task to a shift
        [NotNull]
        public int ShiftId { get; set; }

        // Staff member responsible for the task
        [NotNull]
        public int StaffId { get; set; }

        // Cat associated with the task (optional)
        public int? CatId { get; set; }

        // ----------------------------------
        //             TASK DETAILS
        // ----------------------------------

        [NotNull]
        public string TaskName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public TimeSpan? DueTime { get; set; }

        [NotNull]
        public bool IsCompleted { get; set; }

        public string Notes { get; set; } = string.Empty;
    }
}
