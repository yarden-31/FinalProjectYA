using Models;
using Task = System.Threading.Tasks.Task;
using CatTask = Models.Task;

namespace Services;

/// <summary>
/// חוזה שירות בסיס הנתונים - מגדיר את כל הפעולות לפי 3 רמות הרשאה (אורח / משתמש רשום / מנהל)
/// </summary>
public interface IDatabaseService
{
    // אתחול מסד הנתונים והטבלאות
    Task InitializeAsync();

    // --- פעולות פתוחות לכל (אורח / משתמש רשום / מנהל) ---
    Task<User?> GetUserAsync(string username);
    Task<bool> RegisterUserAsync(User user);
    Task<User?> ValidateUserAsync(string username, string password);
    Task<bool> DoesUserExistAsync(string username);

    // צפייה בחתולים (פתוח גם לאורח)
    Task<List<CatDetail>> GetAllCatsAsync();
    Task<CatDetail?> GetCatByIdAsync(int catId);

    // --- פעולות למשתמש רשום / מתנדב / צוות ומנהל (Customer / Admin) ---
    Task<int> UpdateUserAsync(User user);

    // ניהול חתולים
    Task<int> AddCatAsync(CatDetail cat);
    Task<int> UpdateCatAsync(CatDetail cat);

    // משמרות (Shifts)
    Task<List<Shift>> GetAllShiftsAsync();
    Task<List<Shift>> GetShiftsByStaffAsync(int staffId);
    Task<List<Shift>> GetShiftsNeedingVolunteersAsync();
    Task<int> SetShiftCompletedAsync(int shiftId, bool isCompleted);

    // משימות (Tasks)
    Task<List<CatTask>> GetTasksByShiftAsync(int shiftId);
    Task<List<CatTask>> GetTasksByStaffAsync(int staffId);
    Task<List<CatTask>> GetTasksByCatAsync(int catId);
    Task<int> AddTaskAsync(CatTask task);
    Task<int> UpdateTaskAsync(CatTask task);
    Task<int> SetTaskCompletedAsync(int taskId, bool isCompleted);

    // תיק רפואי - תזכורות טיפול (CareReminder)
    Task<List<CareReminder>> GetCareRemindersByCatAsync(int catId);
    Task<List<CareReminder>> GetUpcomingCareRemindersAsync();
    Task<int> AddCareReminderAsync(CareReminder reminder);
    Task<int> UpdateCareReminderAsync(CareReminder reminder);
    Task<int> SetCareReminderCompletedAsync(int reminderId, bool isCompleted);

    // תיק רפואי - מצבים רפואיים (MedicalCondition)
    Task<List<MedicalCondition>> GetMedicalConditionsByCatAsync(int catId);
    Task<int> AddMedicalConditionAsync(MedicalCondition condition);
    Task<int> UpdateMedicalConditionAsync(MedicalCondition condition);

    // תיק רפואי - תרופות (Medication)
    Task<List<Medication>> GetMedicationsByCatAsync(int catId);
    Task<List<Medication>> GetActiveMedicationsByCatAsync(int catId);
    Task<int> AddMedicationAsync(Medication medication);
    Task<int> UpdateMedicationAsync(Medication medication);

    // תיק רפואי - חיסונים (Vaccination)
    Task<List<Vaccination>> GetVaccinationsByCatAsync(int catId);
    Task<int> AddVaccinationAsync(Vaccination vaccination);
    Task<int> UpdateVaccinationAsync(Vaccination vaccination);

    // תיק רפואי - ביקורי וטרינר (VetVisit)
    Task<List<VetVisit>> GetVetVisitsByCatAsync(int catId);
    Task<int> AddVetVisitAsync(VetVisit visit);
    Task<int> UpdateVetVisitAsync(VetVisit visit);

    // --- פעולות למנהל מערכת בלבד (Admin) ---
    Task<List<User>> GetAllUsersAsync();
    Task<bool> AddUserByAdminAsync(User user);
    Task<int> UpdateUserRoleAsync(int userId, string newRole);
    Task<int> DeleteUserAsync(User user);

    Task<int> DeleteCatAsync(CatDetail cat);

    Task<int> AddShiftAsync(Shift shift);
    Task<int> UpdateShiftAsync(Shift shift);
    Task<int> DeleteShiftAsync(Shift shift);

    Task<int> DeleteTaskAsync(CatTask task);
    Task<int> DeleteCareReminderAsync(CareReminder reminder);
    Task<int> DeleteMedicalConditionAsync(MedicalCondition condition);
    Task<int> DeleteMedicationAsync(Medication medication);
    Task<int> DeleteVaccinationAsync(Vaccination vaccination);
    Task<int> DeleteVetVisitAsync(VetVisit visit);
}