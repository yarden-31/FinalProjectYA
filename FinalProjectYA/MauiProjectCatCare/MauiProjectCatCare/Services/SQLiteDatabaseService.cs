using MauiSkillTester;
using Models;
using SQLite;
using CatTask = Models.Task;
// Keep these two alias lines so C# doesn't confuse System.Threading.Tasks.Task with Models.Task
using Task = System.Threading.Tasks.Task;

namespace Services;

/// <summary>
/// מימוש שירות בסיס הנתונים המקומי SQLite הכולל בקרת גישה לפי 3 רמות הרשאה (אורח / רשום / מנהל)
/// </summary>
public class SQLiteDatabaseService : IDatabaseService
{
    private SQLiteAsyncConnection? _connection;
    private readonly string _databasePath;
    private readonly SQLiteOpenFlags _flags;

    public SQLiteDatabaseService() : this(
        Path.Combine(FileSystem.AppDataDirectory, "CatCare.db3"),
        SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache)
    {
    }

    public SQLiteDatabaseService(string databasePath, SQLiteOpenFlags flags)
    {
        _databasePath = databasePath;
        _flags = flags;
    }

    /// <summary>
    /// בקרת גישה בשכבת השירותים: מוודאת שהמשתמש מחובר או מנהל
    /// </summary>
    private static void EnsureLoggedIn(string actionName)
    {
        if (AppSession.CurrentUser == null)
        {
            throw new UnauthorizedAccessException(
                $"אין הרשאת גישה לפעולה '{actionName}'. יש להתחבר תחילה.");
        }
    }

    private static void EnsureAdmin(string actionName)
    {
        if (!AppSession.IsAdmin)
        {
            throw new UnauthorizedAccessException(
                $"אין הרשאת גישה לפעולה '{actionName}'. נדרשת הרשאת מנהל (Admin).");
        }
    }

    /// <summary>
    /// אתחול עצל (Lazy Initialization): יצירת החיבור, הטבלאות ונתוני פתיחה
    /// </summary>
    public async Task InitializeAsync()
    {
        if (_connection != null)
            return;

        _connection = new SQLiteAsyncConnection(_databasePath, _flags);

        // יצירת כל הטבלאות בהתאם למודלים שלך
        await _connection.CreateTableAsync<User>();
        await _connection.CreateTableAsync<CatDetail>();
        await _connection.CreateTableAsync<Shift>();
        await _connection.CreateTableAsync<CatTask>();
        await _connection.CreateTableAsync<CareReminder>();
        await _connection.CreateTableAsync<MedicalCondition>();
        await _connection.CreateTableAsync<Medication>();
        await _connection.CreateTableAsync<Vaccination>();
        await _connection.CreateTableAsync<VetVisit>();

        await SeedInitialDataAsync();
    }

    /// <summary>
    /// זריעת נתוני דוגמה ראשוניים: משתמש מנהל, משתמש רגיל וחתול לדוגמה
    /// </summary>
    private async Task SeedInitialDataAsync()
    {
        if (_connection == null) return;

        int userCount = await _connection.Table<User>().CountAsync();
        if (userCount == 0)
        {
            await _connection.InsertAsync(new User
            {
                Username = "admin",
                Password = "123",
                Email = "admin@catcare.com",
                FirstName = "מנהל",
                LastName = "המערכת",
                Role = "Admin"
            });

            await _connection.InsertAsync(new User
            {
                Username = "demo",
                Password = "123",
                Email = "demo@catcare.com",
                FirstName = "משתמש",
                LastName = "לדוגמה",
                Role = "Customer"
            });
        }

        int catCount = await _connection.Table<CatDetail>().CountAsync();
        if (catCount == 0)
        {
            await _connection.InsertAsync(new CatDetail
            {
                Name = "מיצי",
                BirthMonth = 5,
                BirthYear = 2022,
                Gender = CatGender.Female,
                Breed = "מעורב",
                Weight = 4.2,
                ChipNumber = "123456789",
                LastUpdated = DateTime.Now
            });
        }
    }

    #region פעולות פתוחות לכל (אורח / רשום / מנהל)

    public async Task<User?> GetUserAsync(string username)
    {
        await InitializeAsync();
        return await _connection!.Table<User>()
            .Where(u => u.Username.ToLower() == username.ToLower())
            .FirstOrDefaultAsync();
    }

    public async Task<User?> ValidateUserAsync(string username, string password)
    {
        await InitializeAsync();
        return await _connection!.Table<User>()
            .Where(u => u.Username.ToLower() == username.ToLower() && u.Password == password)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> DoesUserExistAsync(string username)
    {
        await InitializeAsync();
        int count = await _connection!.Table<User>()
            .Where(u => u.Username.ToLower() == username.ToLower())
            .CountAsync();
        return count > 0;
    }

    public async Task<bool> RegisterUserAsync(User user)
    {
        await InitializeAsync();

        if (await DoesUserExistAsync(user.Username))
            return false;

        // בהרשמה רגילה ע"י אורח תמיד מקבלים תפקיד Customer בלבד
        user.Role = "Customer";
        int result = await _connection!.InsertAsync(user);
        return result > 0;
    }

    public async Task<List<CatDetail>> GetAllCatsAsync()
    {
        await InitializeAsync();
        return await _connection!.Table<CatDetail>()
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<CatDetail?> GetCatByIdAsync(int catId)
    {
        await InitializeAsync();
        return await _connection!.Table<CatDetail>()
            .Where(c => c.Id == catId)
            .FirstOrDefaultAsync();
    }

    #endregion

    #region פעולות למשתמש רשום ומנהל (Customer / Admin)

    public async Task<int> UpdateUserAsync(User user)
    {
        EnsureLoggedIn("עדכון פרטי משתמש");

        if (!AppSession.IsAdmin && AppSession.CurrentUser?.Id != user.Id)
            throw new UnauthorizedAccessException("אין הרשאה לעדכן פרטים של משתמש אחר.");

        await InitializeAsync();
        return await _connection!.UpdateAsync(user);
    }

    // --- ניהול חתולים ---
    public async Task<int> AddCatAsync(CatDetail cat)
    {
        EnsureLoggedIn("הוספת חתול");
        await InitializeAsync();
        cat.LastUpdated = DateTime.Now;
        return await _connection!.InsertAsync(cat);
    }

    public async Task<int> UpdateCatAsync(CatDetail cat)
    {
        EnsureLoggedIn("עדכון פרטי חתול");
        await InitializeAsync();
        cat.LastUpdated = DateTime.Now;
        return await _connection!.UpdateAsync(cat);
    }

    // --- משמרות (Shifts) ---
    public async Task<List<Shift>> GetAllShiftsAsync()
    {
        EnsureLoggedIn("צפייה במשמרות");
        await InitializeAsync();
        return await _connection!.Table<Shift>()
            .OrderByDescending(s => s.ShiftDate)
            .ToListAsync();
    }

    public async Task<List<Shift>> GetShiftsByStaffAsync(int staffId)
    {
        EnsureLoggedIn("צפייה במשמרות לפי איש צוות");
        await InitializeAsync();
        return await _connection!.Table<Shift>()
            .Where(s => s.StaffId == staffId)
            .OrderByDescending(s => s.ShiftDate)
            .ToListAsync();
    }

    public async Task<List<Shift>> GetShiftsNeedingVolunteersAsync()
    {
        EnsureLoggedIn("צפייה במשמרות שצריכות מתנדבים");
        await InitializeAsync();
        return await _connection!.Table<Shift>()
            .Where(s => s.VolunteersNeeded && !s.IsCompleted)
            .OrderBy(s => s.ShiftDate)
            .ToListAsync();
    }

    public async Task<int> SetShiftCompletedAsync(int shiftId, bool isCompleted)
    {
        EnsureLoggedIn("עדכון סטטוס משמרת");
        await InitializeAsync();
        var shift = await _connection!.Table<Shift>().Where(s => s.Id == shiftId).FirstOrDefaultAsync();
        if (shift == null) return 0;
        shift.IsCompleted = isCompleted;
        return await _connection.UpdateAsync(shift);
    }

    // --- משימות (Tasks) ---
    public async Task<List<CatTask>> GetTasksByShiftAsync(int shiftId)
    {
        EnsureLoggedIn("צפייה במשימות לפי משמרת");
        await InitializeAsync();
        return await _connection!.Table<CatTask>()
            .Where(t => t.ShiftId == shiftId)
            .ToListAsync();
    }

    public async Task<List<CatTask>> GetTasksByStaffAsync(int staffId)
    {
        EnsureLoggedIn("צפייה במשימות לפי איש צוות");
        await InitializeAsync();
        return await _connection!.Table<CatTask>()
            .Where(t => t.StaffId == staffId)
            .ToListAsync();
    }

    public async Task<List<CatTask>> GetTasksByCatAsync(int catId)
    {
        EnsureLoggedIn("צפייה במשימות לפי חתול");
        await InitializeAsync();
        return await _connection!.Table<CatTask>()
            .Where(t => t.CatId == catId)
            .ToListAsync();
    }

    public async Task<int> AddTaskAsync(CatTask task)
    {
        EnsureLoggedIn("הוספת משימה");
        await InitializeAsync();
        return await _connection!.InsertAsync(task);
    }

    public async Task<int> UpdateTaskAsync(CatTask task)
    {
        EnsureLoggedIn("עדכון משימה");
        await InitializeAsync();
        return await _connection!.UpdateAsync(task);
    }

    public async Task<int> SetTaskCompletedAsync(int taskId, bool isCompleted)
    {
        EnsureLoggedIn("סימון משימה כהושלמה");
        await InitializeAsync();
        var task = await _connection!.Table<CatTask>().Where(t => t.Id == taskId).FirstOrDefaultAsync();
        if (task == null) return 0;
        task.IsCompleted = isCompleted;
        return await _connection.UpdateAsync(task);
    }

    // --- תזכורות טיפול (CareReminder) ---
    public async Task<List<CareReminder>> GetCareRemindersByCatAsync(int catId)
    {
        EnsureLoggedIn("צפייה בתזכורות");
        await InitializeAsync();
        return await _connection!.Table<CareReminder>()
            .Where(r => r.CatId == catId)
            .OrderBy(r => r.DueDate)
            .ToListAsync();
    }

    public async Task<List<CareReminder>> GetUpcomingCareRemindersAsync()
    {
        EnsureLoggedIn("צפייה בתזכורות קרובות");
        await InitializeAsync();
        return await _connection!.Table<CareReminder>()
            .Where(r => !r.IsCompleted)
            .OrderBy(r => r.DueDate)
            .ToListAsync();
    }

    public async Task<int> AddCareReminderAsync(CareReminder reminder)
    {
        EnsureLoggedIn("הוספת תזכורת");
        await InitializeAsync();
        return await _connection!.InsertAsync(reminder);
    }

    public async Task<int> UpdateCareReminderAsync(CareReminder reminder)
    {
        EnsureLoggedIn("עדכון תזכורת");
        await InitializeAsync();
        return await _connection!.UpdateAsync(reminder);
    }

    public async Task<int> SetCareReminderCompletedAsync(int reminderId, bool isCompleted)
    {
        EnsureLoggedIn("עדכון סטטוס תזכורת");
        await InitializeAsync();
        var reminder = await _connection!.Table<CareReminder>().Where(r => r.Id == reminderId).FirstOrDefaultAsync();
        if (reminder == null) return 0;
        reminder.IsCompleted = isCompleted;
        return await _connection.UpdateAsync(reminder);
    }

    // --- מצבים רפואיים (MedicalCondition) ---
    public async Task<List<MedicalCondition>> GetMedicalConditionsByCatAsync(int catId)
    {
        EnsureLoggedIn("צפייה במצבים רפואיים");
        await InitializeAsync();
        return await _connection!.Table<MedicalCondition>()
            .Where(m => m.CatId == catId)
            .ToListAsync();
    }

    public async Task<int> AddMedicalConditionAsync(MedicalCondition condition)
    {
        EnsureLoggedIn("הוספת מצב רפואי");
        await InitializeAsync();
        return await _connection!.InsertAsync(condition);
    }

    public async Task<int> UpdateMedicalConditionAsync(MedicalCondition condition)
    {
        EnsureLoggedIn("עדכון מצב רפואי");
        await InitializeAsync();
        return await _connection!.UpdateAsync(condition);
    }

    // --- תרופות (Medication) ---
    public async Task<List<Medication>> GetMedicationsByCatAsync(int catId)
    {
        EnsureLoggedIn("צפייה בתרופות");
        await InitializeAsync();
        return await _connection!.Table<Medication>()
            .Where(m => m.CatId == catId)
            .ToListAsync();
    }

    public async Task<List<Medication>> GetActiveMedicationsByCatAsync(int catId)
    {
        EnsureLoggedIn("צפייה בתרופות פעילות");
        await InitializeAsync();
        return await _connection!.Table<Medication>()
            .Where(m => m.CatId == catId && m.IsActive)
            .ToListAsync();
    }

    public async Task<int> AddMedicationAsync(Medication medication)
    {
        EnsureLoggedIn("הוספת תרופה");
        await InitializeAsync();
        return await _connection!.InsertAsync(medication);
    }

    public async Task<int> UpdateMedicationAsync(Medication medication)
    {
        EnsureLoggedIn("עדכון תרופה");
        await InitializeAsync();
        return await _connection!.UpdateAsync(medication);
    }

    // --- חיסונים (Vaccination) ---
    public async Task<List<Vaccination>> GetVaccinationsByCatAsync(int catId)
    {
        EnsureLoggedIn("צפייה בחיסונים");
        await InitializeAsync();
        return await _connection!.Table<Vaccination>()
            .Where(v => v.CatId == catId)
            .OrderByDescending(v => v.DateGiven)
            .ToListAsync();
    }

    public async Task<int> AddVaccinationAsync(Vaccination vaccination)
    {
        EnsureLoggedIn("הוספת חיסון");
        await InitializeAsync();
        return await _connection!.InsertAsync(vaccination);
    }

    public async Task<int> UpdateVaccinationAsync(Vaccination vaccination)
    {
        EnsureLoggedIn("עדכון חיסון");
        await InitializeAsync();
        return await _connection!.UpdateAsync(vaccination);
    }

    // --- ביקורי וטרינר (VetVisit) ---
    public async Task<List<VetVisit>> GetVetVisitsByCatAsync(int catId)
    {
        EnsureLoggedIn("צפייה בביקורי וטרינר");
        await InitializeAsync();
        return await _connection!.Table<VetVisit>()
            .Where(v => v.CatId == catId)
            .OrderByDescending(v => v.VisitDate)
            .ToListAsync();
    }

    public async Task<int> AddVetVisitAsync(VetVisit visit)
    {
        EnsureLoggedIn("הוספת ביקור וטרינר");
        await InitializeAsync();
        return await _connection!.InsertAsync(visit);
    }

    public async Task<int> UpdateVetVisitAsync(VetVisit visit)
    {
        EnsureLoggedIn("עדכון ביקור וטרינר");
        await InitializeAsync();
        return await _connection!.UpdateAsync(visit);
    }

    #endregion

    #region פעולות למנהל מערכת בלבד (Admin Only)

    public async Task<List<User>> GetAllUsersAsync()
    {
        EnsureAdmin("צפייה ברשימת כל המשתמשים");
        await InitializeAsync();
        return await _connection!.Table<User>().OrderBy(u => u.Id).ToListAsync();
    }

    public async Task<bool> AddUserByAdminAsync(User user)
    {
        EnsureAdmin("הוספת משתמש ע\"י מנהל");
        await InitializeAsync();

        if (await DoesUserExistAsync(user.Username))
            return false;

        user.Role = user.Role == "Admin" ? "Admin" : "Customer";
        int result = await _connection!.InsertAsync(user);
        return result > 0;
    }

    public async Task<int> UpdateUserRoleAsync(int userId, string newRole)
    {
        EnsureAdmin("עדכון הרשאת משתמש");
        if (AppSession.CurrentUser?.Id == userId)
            throw new InvalidOperationException("לא ניתן לשנות את הרשאת המנהל המחובר כרגע.");

        await InitializeAsync();
        var user = await _connection!.Table<User>().Where(u => u.Id == userId).FirstOrDefaultAsync();
        if (user == null) return 0;

        user.Role = newRole == "Admin" ? "Admin" : "Customer";
        return await _connection.UpdateAsync(user);
    }

    public async Task<int> DeleteUserAsync(User user)
    {
        EnsureAdmin("מחיקת משתמש");
        if (AppSession.CurrentUser?.Id == user.Id)
            throw new InvalidOperationException("לא ניתן למחוק את המנהל המחובר כרגע.");

        await InitializeAsync();
        return await _connection!.DeleteAsync(user);
    }

    public async Task<int> DeleteCatAsync(CatDetail cat)
    {
        EnsureAdmin("מחיקת חתול");
        await InitializeAsync();

        // מחיקה מדורגת (Cascade Delete) של כל הנתונים הרפואיים והמשימות של החתול
        await _connection!.Table<CareReminder>().Where(r => r.CatId == cat.Id).DeleteAsync();
        await _connection!.Table<MedicalCondition>().Where(m => m.CatId == cat.Id).DeleteAsync();
        await _connection!.Table<Medication>().Where(m => m.CatId == cat.Id).DeleteAsync();
        await _connection!.Table<Vaccination>().Where(v => v.CatId == cat.Id).DeleteAsync();
        await _connection!.Table<VetVisit>().Where(v => v.CatId == cat.Id).DeleteAsync();
        await _connection!.Table<CatTask>().Where(t => t.CatId == cat.Id).DeleteAsync();

        return await _connection!.DeleteAsync(cat);
    }

    public async Task<int> AddShiftAsync(Shift shift)
    {
        EnsureAdmin("הוספת משמרת");
        await InitializeAsync();
        return await _connection!.InsertAsync(shift);
    }

    public async Task<int> UpdateShiftAsync(Shift shift)
    {
        EnsureAdmin("עדכון משמרת");
        await InitializeAsync();
        return await _connection!.UpdateAsync(shift);
    }

    public async Task<int> DeleteShiftAsync(Shift shift)
    {
        EnsureAdmin("מחיקת משמרת");
        await InitializeAsync();
        await _connection!.Table<CatTask>().Where(t => t.ShiftId == shift.Id).DeleteAsync();
        return await _connection!.DeleteAsync(shift);
    }

    public async Task<int> DeleteTaskAsync(CatTask task)
    {
        EnsureAdmin("מחיקת משימה");
        await InitializeAsync();
        return await _connection!.DeleteAsync(task);
    }

    public async Task<int> DeleteCareReminderAsync(CareReminder reminder)
    {
        EnsureAdmin("מחיקת תזכורת");
        await InitializeAsync();
        return await _connection!.DeleteAsync(reminder);
    }

    public async Task<int> DeleteMedicalConditionAsync(MedicalCondition condition)
    {
        EnsureAdmin("מחיקת מצב רפואי");
        await InitializeAsync();
        return await _connection!.DeleteAsync(condition);
    }

    public async Task<int> DeleteMedicationAsync(Medication medication)
    {
        EnsureAdmin("מחיקת תרופה");
        await InitializeAsync();
        return await _connection!.DeleteAsync(medication);
    }

    public async Task<int> DeleteVaccinationAsync(Vaccination vaccination)
    {
        EnsureAdmin("מחיקת חיסון");
        await InitializeAsync();
        return await _connection!.DeleteAsync(vaccination);
    }

    public async Task<int> DeleteVetVisitAsync(VetVisit visit)
    {
        EnsureAdmin("מחיקת ביקור וטרינר");
        await InitializeAsync();
        return await _connection!.DeleteAsync(visit);
    }

    #endregion
}