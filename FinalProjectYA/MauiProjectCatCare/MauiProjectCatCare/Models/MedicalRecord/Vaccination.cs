using System;
using SQLite;

namespace MauiProjectCatCare.Models.MedicalRecord
{
    // Stores each cat's vaccination records, including the vaccine name, date it was administered,
    // next due date and additional notes.
    // It allows owners to keep track of completed and upcoming vaccinations.
    public class Vaccination
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        // Connects vaccination to a cat
        [NotNull]
        public int CatId { get; set; }


        // ----------------------------------
        //       VACCINATION DETAILS
        // ----------------------------------

        [NotNull]
        public string VaccineName { get; set; } = string.Empty;

        [NotNull]
        public DateTime? DateGiven { get; set; }

        // When the next dose is due
        public DateTime? NextDueDate { get; set; }
            
        public bool IsCompleted { get; set; }

        public string Notes { get; set; } = string.Empty;
    }
}
