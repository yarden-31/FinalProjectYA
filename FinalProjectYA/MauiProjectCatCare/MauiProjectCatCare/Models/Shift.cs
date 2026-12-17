using System;
using SQLite;

namespace MauiProjectCatCare.Models
{
    public enum ShiftType
    {
        Morning, Evening
    }

    public class Shift
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        // Staff member assigned to the shift
        [NotNull]
        public int StaffId { get; set; }

        // ----------------------------------
        //             SHIFT DETAILS
        // ----------------------------------

        [NotNull]
        public DateTime ShiftDate { get; set; }

        [NotNull]
        public ShiftType ShiftType { get; set; }

        [NotNull]
        public TimeSpan StartTime { get; set; }

        // Whether volunteers are needed
        [NotNull]
        public bool VolunteersNeeded { get; set; }

        // Whether the shift has been completed
        [NotNull]
        public bool IsCompleted { get; set; }

        public string Notes { get; set; } = string.Empty;
    }
}