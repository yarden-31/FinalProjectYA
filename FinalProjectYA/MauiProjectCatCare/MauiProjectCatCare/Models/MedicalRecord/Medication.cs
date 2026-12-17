using System;
using SQLite;

namespace MauiProjectCatCare.Models.MedicalRecord
{
    // Stores information about medications prescribed or given to a cat, including the medication name,
    // dosage, start and end dates, instructions and additional notes.
    public class Medication
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        // Connects medication to a cat
        [NotNull]
        public int CatId { get; set; }

        // ----------------------------------
        //         MEDICATION DETAILS
        // ----------------------------------

        [NotNull]
        public string MedicationName { get; set; } = string.Empty;

        [NotNull]
        public string Dosage { get; set; } = string.Empty;

        [NotNull]
        public DateTime? StartDate { get; set; }

        [NotNull]
        public DateTime? EndDate { get; set; }

        public string Instructions { get; set; } = string.Empty;

        [NotNull]
        public bool IsActive { get; set; } = true;

        public string Notes { get; set; } = string.Empty;
    }
}
