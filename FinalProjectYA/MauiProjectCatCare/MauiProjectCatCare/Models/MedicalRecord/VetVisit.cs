using System;
using SQLite;

namespace MauiProjectCatCare.Models.MedicalRecord
{
    // Stores information about each veterinary visit, including the visit date, reason for the visit,
    // diagnosis, treatment provided and additional notes.
    // It allows owners to keep track of their cat's medical history.
    public class VetVisit
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        // Connects visit to a cat
        [NotNull]
        public int CatId { get; set; }

        // ----------------------------------
        //          VET VISIT DETAILS
        // ----------------------------------

        [NotNull]
        public DateTime VisitDate { get; set; }

        [NotNull]
        public string Reason { get; set; } = string.Empty;

        public string Diagnosis { get; set; } = string.Empty;

        public string Treatment { get; set; } = string.Empty;

        public string Notes { get; set; } = string.Empty;
    }
}
