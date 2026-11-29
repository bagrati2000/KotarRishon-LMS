-- Kotar Rishon LMS - SQLite schema only
-- No user records, credentials, tokens or organizational content.

PRAGMA foreign_keys = ON;
BEGIN TRANSACTION;

CREATE TABLE Users (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    FirstName     TEXT    NOT NULL,
    LastName      TEXT    NOT NULL,
    Email         TEXT    NOT NULL UNIQUE,
    PasswordHash  TEXT    NOT NULL,
    IsVerified    BOOLEAN DEFAULT 0,
    RegisterDate  TEXT    DEFAULT (datetime('now'))
);

CREATE TABLE Stages (
    Id                INTEGER PRIMARY KEY AUTOINCREMENT,
    Name              TEXT    NOT NULL,
    OrderIndex        INTEGER NOT NULL DEFAULT 0,
    CreatedByEditorId INTEGER NOT NULL,
    CreatedAt         TEXT    DEFAULT (datetime('now')),
    UpdatedAt         TEXT    DEFAULT (datetime('now')),
    FOREIGN KEY (CreatedByEditorId) REFERENCES Users(Id)
);

CREATE TABLE LearningUnits (
    Id                INTEGER PRIMARY KEY AUTOINCREMENT,
    StageId           INTEGER NOT NULL,
    CreatedByEditorId INTEGER NOT NULL,
    Title             TEXT    NOT NULL,
    SubTitle          TEXT,
    Purpose           TEXT,
    WhenToUse         TEXT,
    ImageUrl          TEXT,
    VideoUrl          TEXT,
    FileUrl           TEXT,
    EstimatedMinutes  INTEGER,
    IsMandatory       BOOLEAN DEFAULT 1,
    Status            TEXT    DEFAULT 'Draft',
    OrderIndex        INTEGER DEFAULT 0,
    CreatedAt         TEXT    DEFAULT (datetime('now')),
    UpdatedAt         TEXT    DEFAULT (datetime('now')), VideoDescription TEXT DEFAULT '', FileDescription TEXT DEFAULT '',
    FOREIGN KEY (StageId)           REFERENCES Stages(Id),
    FOREIGN KEY (CreatedByEditorId) REFERENCES Users(Id)
);

CREATE TABLE UnitSteps (
    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
    UnitId     INTEGER NOT NULL,
    StepNumber INTEGER NOT NULL,
    Title      TEXT    NOT NULL,
    Content    TEXT,
    ImageUrl   TEXT,
    FOREIGN KEY (UnitId) REFERENCES LearningUnits(Id)
);

CREATE TABLE Quizzes (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    UnitId        INTEGER NOT NULL UNIQUE,
    QuizType      TEXT    DEFAULT 'knowledge',
    ExternalUrl   TEXT,
    PassingScore  INTEGER DEFAULT 80,
    BlockNextUnit BOOLEAN DEFAULT 0,
    FeedbackText  TEXT, FeedbackTextFail TEXT,
    FOREIGN KEY (UnitId) REFERENCES LearningUnits(Id)
);

CREATE TABLE QuizQuestions (
    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
    QuizId       INTEGER NOT NULL,
    QuestionText TEXT    NOT NULL,
    QuestionType TEXT    DEFAULT 'multiple',
    OrderIndex   INTEGER DEFAULT 0,
    FOREIGN KEY (QuizId) REFERENCES Quizzes(Id)
);

CREATE TABLE QuizAnswers (
    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
    QuestionId INTEGER NOT NULL,
    AnswerText TEXT    NOT NULL,
    IsCorrect  BOOLEAN DEFAULT 0,
    FOREIGN KEY (QuestionId) REFERENCES QuizQuestions(Id)
);

CREATE TABLE UserUnitProgress (
    Id                INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId            INTEGER NOT NULL,
    UnitId            INTEGER NOT NULL,
    Status            TEXT    DEFAULT 'not_started',
    CurrentStepNumber INTEGER DEFAULT 1,
    QuizScore         INTEGER,
    QuizPassed        BOOLEAN DEFAULT 0,
    StartedAt         TEXT,
    CompletedAt       TEXT,
    UNIQUE(UserId, UnitId),
    FOREIGN KEY (UserId) REFERENCES Users(Id),
    FOREIGN KEY (UnitId) REFERENCES LearningUnits(Id)
);

CREATE TABLE "UserRoles"(
	"Id"     Integer PRIMARY KEY AUTOINCREMENT,
	"UserId" Integer NOT NULL,
	"Role"   Text NOT NULL DEFAULT 'User',
	CONSTRAINT "link_Users_UserRoles" FOREIGN KEY ( "UserId" ) REFERENCES "Users"( "Id" )
 );

CREATE TABLE BlackList (
    ID            INTEGER PRIMARY KEY AUTOINCREMENT,
    Token         TEXT    NOT NULL,
    BlacklistedAt TEXT    DEFAULT (datetime('now')),
    ExpiresAt     TEXT    NOT NULL
);

CREATE TABLE Notifications (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UnitId INTEGER,
    UnitTitle TEXT,
    StageName TEXT,
    CreatedAt TEXT DEFAULT (datetime('now'))
);

COMMIT;
