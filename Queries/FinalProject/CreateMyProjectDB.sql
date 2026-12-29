-- ==========================================
--              CAT DETAILS
-- ==========================================

CREATE TABLE CatDetail
(
    Id INTEGER PRIMARY KEY,
    Name TEXT NOT NULL,
    BirthMonth INTEGER,
    BirthYear INTEGER NOT NULL,
    ChipNumber TEXT,
    Gender INTEGER NOT NULL,
    Breed TEXT,
    Weight REAL,
    LastUpdated INTEGER NOT NULL
);


-- ==========================================
--              VACCINATIONS
-- ==========================================

CREATE TABLE Vaccination
(
    Id INTEGER PRIMARY KEY,
    CatId INTEGER NOT NULL,
    VaccineName TEXT NOT NULL,
    DateGiven INTEGER NOT NULL,
    NextDueDate INTEGER,
    IsCompleted INTEGER NOT NULL DEFAULT 0,
    Notes TEXT,

    FOREIGN KEY (CatId) REFERENCES CatDetail(Id)
);


-- ==========================================
--                VET VISITS
-- ==========================================

CREATE TABLE VetVisit
(
    Id INTEGER PRIMARY KEY,
    CatId INTEGER NOT NULL,
    VisitDate INTEGER NOT NULL,
    Reason TEXT NOT NULL,
    Diagnosis TEXT,
    Treatment TEXT,
    Notes TEXT,

    FOREIGN KEY (CatId) REFERENCES CatDetail(Id)
);


-- ==========================================
--                MEDICATION
-- ==========================================

CREATE TABLE Medication
(
    Id INTEGER PRIMARY KEY,
    CatId INTEGER NOT NULL,
    MedicationName TEXT NOT NULL,
    Dosage TEXT NOT NULL,
    StartDate INTEGER NOT NULL,
    EndDate INTEGER NOT NULL,
    Instructions TEXT,
    IsActive INTEGER NOT NULL DEFAULT 1,
    Notes TEXT,

    FOREIGN KEY (CatId) REFERENCES CatDetail(Id)
);


-- ==========================================
--           MEDICAL CONDITIONS
-- ==========================================

CREATE TABLE MedicalCondition
(
    Id INTEGER PRIMARY KEY,
    CatId INTEGER NOT NULL,
    ConditionName TEXT NOT NULL,
    DiagnosisDate INTEGER,
    Description TEXT,
    Notes TEXT,

    FOREIGN KEY (CatId) REFERENCES CatDetail(Id)
);


-- ==========================================
--               CARE REMINDERS
-- ==========================================

CREATE TABLE CareReminder
(
    Id INTEGER PRIMARY KEY ,
    CatId INTEGER NOT NULL,
    Title TEXT NOT NULL,
    Description TEXT,
    DueDate INTEGER NOT NULL,
    IsCompleted INTEGER NOT NULL DEFAULT 0,
    Notes TEXT,

    FOREIGN KEY (CatId) REFERENCES CatDetail(Id)
);


-- ==========================================
--                   USERS
-- ==========================================

CREATE TABLE Users
(
    Id INTEGER PRIMARY KEY,
    Username TEXT NOT NULL UNIQUE,
    Password TEXT NOT NULL,
    Email TEXT NOT NULL,
    Role TEXT NOT NULL DEFAULT 'Customer',
    FirstName TEXT NOT NULL,
    LastName TEXT NOT NULL
);


-- ==========================================
--                   SHIFTS
-- ==========================================

CREATE TABLE Shift
(
    Id INTEGER PRIMARY KEY,
    StaffId INTEGER NOT NULL,
    ShiftDate INTEGER NOT NULL,
    ShiftType INTEGER NOT NULL,
    StartTime INTEGER NOT NULL,
    VolunteersNeeded INTEGER NOT NULL DEFAULT 0,
    IsCompleted INTEGER NOT NULL DEFAULT 0,
    Notes TEXT,

    FOREIGN KEY (StaffId) REFERENCES Users(Id)
);


-- ==========================================
--                    TASKS
-- ==========================================

CREATE TABLE "Task"
(
    Id INTEGER PRIMARY KEY,
    ShiftId INTEGER NOT NULL,
    StaffId INTEGER NOT NULL,
    CatId INTEGER,
    TaskName TEXT NOT NULL,
    Description TEXT,
    DueTime INTEGER,
    IsCompleted INTEGER NOT NULL DEFAULT 0,
    Notes TEXT,

    FOREIGN KEY (ShiftId) REFERENCES Shift(Id),
    FOREIGN KEY (StaffId) REFERENCES Users(Id),
    FOREIGN KEY (CatId) REFERENCES CatDetail(Id)
);
