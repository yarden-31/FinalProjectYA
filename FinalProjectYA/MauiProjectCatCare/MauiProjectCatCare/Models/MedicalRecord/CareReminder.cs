
using System;
using SQLite;

namespace MauiProjectCatCare.Models.MedicalRecord
{
    // Stores reminders for upcoming cat care activities, including vaccinations, vet appointments,
    // flea treatments and medication refills.
    // It includes a due date and completion status to help owners stay on top of their cat's care.
    public class CareReminder
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        // Connects reminder to a cat
        [NotNull]
        public int CatId { get; set; }

        // ----------------------------------
        //          REMINDER DETAILS
        // ----------------------------------

        [NotNull]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [NotNull]
        public DateTime DueDate { get; set; }

        public bool IsCompleted { get; set; }

        public string Notes { get; set; } = string.Empty;
    }
}
