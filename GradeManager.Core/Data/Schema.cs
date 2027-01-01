namespace GradeManager.Core.Data;

/// <summary>
/// The database structure. Each entry upgrades the file by one version, so to change
/// the schema later, add a new entry rather than editing one that has been released.
/// </summary>
public static class Schema
{
    public static readonly string[] Migrations =
    [
        // Version 1: accounts, preferences, students, subjects and assessment components
        """
        CREATE TABLE User (
            Id              INTEGER PRIMARY KEY,
            Username        TEXT    NOT NULL UNIQUE COLLATE NOCASE,
            PasswordHash    TEXT    NOT NULL,
            RecoveryHash    TEXT    NOT NULL,
            FailedAttempts  INTEGER NOT NULL DEFAULT 0,
            LockedUntil     TEXT
        );

        CREATE TABLE AppSetting (
            Key    TEXT PRIMARY KEY,
            Value  TEXT NOT NULL
        );

        CREATE TABLE Programme (
            Id    INTEGER PRIMARY KEY,
            Code  TEXT NOT NULL UNIQUE COLLATE NOCASE,
            Name  TEXT NOT NULL
        );

        CREATE TABLE Student (
            Id             INTEGER PRIMARY KEY,
            StudentNumber  TEXT    NOT NULL UNIQUE COLLATE NOCASE,
            FullName       TEXT    NOT NULL,
            Email          TEXT,
            Phone          TEXT,
            DateOfBirth    TEXT,
            ProgrammeId    INTEGER NOT NULL REFERENCES Programme(Id),
            Semester       INTEGER NOT NULL CHECK (Semester BETWEEN 1 AND 8),
            Photo          BLOB,
            IsActive       INTEGER NOT NULL DEFAULT 1
        );
        CREATE INDEX IX_Student_FullName ON Student(FullName);
        CREATE INDEX IX_Student_ProgrammeId ON Student(ProgrammeId);

        CREATE TABLE Subject (
            Id           INTEGER PRIMARY KEY,
            Code         TEXT    NOT NULL UNIQUE COLLATE NOCASE,
            Name         TEXT    NOT NULL,
            CreditHours  INTEGER NOT NULL CHECK (CreditHours > 0),
            ProgrammeId  INTEGER NOT NULL REFERENCES Programme(Id),
            Semester     INTEGER NOT NULL CHECK (Semester BETWEEN 1 AND 8)
        );
        CREATE INDEX IX_Subject_ProgrammeId ON Subject(ProgrammeId);

        CREATE TABLE AssessmentComponent (
            Id            INTEGER PRIMARY KEY,
            SubjectId     INTEGER NOT NULL REFERENCES Subject(Id) ON DELETE CASCADE,
            Name          TEXT    NOT NULL COLLATE NOCASE,
            MaximumMarks  INTEGER NOT NULL CHECK (MaximumMarks > 0),
            Weighting     INTEGER NOT NULL CHECK (Weighting BETWEEN 1 AND 100),
            UNIQUE (SubjectId, Name)
        );
        """
    ];
}
