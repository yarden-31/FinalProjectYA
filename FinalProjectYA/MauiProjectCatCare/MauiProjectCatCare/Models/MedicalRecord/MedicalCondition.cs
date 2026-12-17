
using System;
using SQLite;

namespace MauiProjectCatCare.Models.MedicalRecord
{
    // Stores information about a cat's diagnosed medical conditions, including the condition's name,
    // diagnosis date, description and additional notes.
    // This allows owners to keep track of ongoing or previously diagnosed conditions.
    public class MedicalCondition
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        // Connects condition to a cat
        [NotNull]
        public int CatId { get; set; }

        // ----------------------------------
        //       MEDICAL CONDITION DETAILS
        // ----------------------------------

        // For example 
        [NotNull]
        public string ConditionName { get; set; } = string.Empty;

        public DateTime? DiagnosisDate { get; set; }

        public string Description { get; set; } = string.Empty;

        public string Notes { get; set; } = string.Empty;
    }
}
