using System;
using SQLite;

namespace MauiProjectCatCare.Models
{
    // Stores the basic information about each cat, including its name, birth month and year,
    // calculated age, microchip number, gender, breed and weight.
    // It also records when the cat's information was last updated.


    // Male = 0, Female = 1
    public enum CatGender
    {
        Male, Female
    }

    public class CatDetail
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull]
        public String Name { get; set; } = string.Empty;

        // ----------------------------------
        //             CAT AGE
        // ----------------------------------

        public int? BirthMonth { get; set; }

        [NotNull]
        public int BirthYear { get; set; }

        [Ignore]
        public double Age
        {
            get
            {
                if (BirthYear < 1) return 0;

                DateTime today = DateTime.Today;

                if (BirthMonth == null)
                {
                    return today.Year - BirthYear;
                }

                int months = (today.Year - BirthYear) * 12 + today.Month - BirthMonth.Value;

                if (months < 0) return 0;

                return Math.Round(months / 12.0, 1);
            }
        }

        // ----------------------------------
        //           CAT DETAILS
        // ----------------------------------

        public string ChipNumber { get; set; } = string.Empty;

        [NotNull]
        public CatGender Gender { get; set; }

        public string Breed { get; set; } = string.Empty;

        // Weight in kilograms (can be unknown)
        public double? Weight { get; set; }

        // When information was last updated
        [NotNull]
        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }
}
