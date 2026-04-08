CREATE TABLE dbo.Managers
(
    ManagerId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(150) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    RoleName NVARCHAR(50) NOT NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_Managers_IsActive DEFAULT (1),
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Managers_CreatedAt DEFAULT (SYSDATETIME())
);
GO

CREATE TABLE dbo.LeadSources
(
    LeadSourceId INT IDENTITY(1,1) PRIMARY KEY,
    SourceName NVARCHAR(100) NOT NULL UNIQUE
);
GO

CREATE TABLE dbo.VisaTypes
(
    VisaTypeId INT IDENTITY(1,1) PRIMARY KEY,
    VisaTypeName NVARCHAR(100) NOT NULL UNIQUE
);
GO

CREATE TABLE dbo.Countries
(
    CountryId INT IDENTITY(1,1) PRIMARY KEY,
    CountryName NVARCHAR(100) NOT NULL UNIQUE
);
GO

CREATE TABLE dbo.LeadStages
(
    LeadStageId INT PRIMARY KEY,
    StageName NVARCHAR(100) NOT NULL,
    SortOrder INT NOT NULL,
    IsFinal BIT NOT NULL
);
GO

CREATE TABLE dbo.Leads
(
    LeadId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(150) NOT NULL,
    PhoneNumber NVARCHAR(30) NOT NULL,
    LeadSourceId INT NOT NULL,
    VisaTypeId INT NULL,
    CountryId INT NULL,
    LeadStageId INT NOT NULL,
    ManagerId INT NULL,
    Notes NVARCHAR(MAX) NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Leads_CreatedAt DEFAULT (SYSDATETIME()),
    UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_Leads_UpdatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT UQ_Leads_PhoneNumber UNIQUE (PhoneNumber),
    CONSTRAINT FK_Leads_LeadSources FOREIGN KEY (LeadSourceId) REFERENCES dbo.LeadSources(LeadSourceId),
    CONSTRAINT FK_Leads_VisaTypes FOREIGN KEY (VisaTypeId) REFERENCES dbo.VisaTypes(VisaTypeId),
    CONSTRAINT FK_Leads_Countries FOREIGN KEY (CountryId) REFERENCES dbo.Countries(CountryId),
    CONSTRAINT FK_Leads_LeadStages FOREIGN KEY (LeadStageId) REFERENCES dbo.LeadStages(LeadStageId),
    CONSTRAINT FK_Leads_Managers FOREIGN KEY (ManagerId) REFERENCES dbo.Managers(ManagerId)
);
GO

CREATE TABLE dbo.LeadComments
(
    LeadCommentId INT IDENTITY(1,1) PRIMARY KEY,
    LeadId INT NOT NULL,
    AuthorManagerId INT NULL,
    CommentText NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_LeadComments_CreatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_LeadComments_Leads FOREIGN KEY (LeadId) REFERENCES dbo.Leads(LeadId) ON DELETE CASCADE,
    CONSTRAINT FK_LeadComments_Managers FOREIGN KEY (AuthorManagerId) REFERENCES dbo.Managers(ManagerId)
);
GO

CREATE TABLE dbo.LeadTasks
(
    LeadTaskId INT IDENTITY(1,1) PRIMARY KEY,
    LeadId INT NOT NULL,
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    AssignedManagerId INT NULL,
    DueAt DATETIME2 NOT NULL,
    IsCompleted BIT NOT NULL CONSTRAINT DF_LeadTasks_IsCompleted DEFAULT (0),
    CompletedAt DATETIME2 NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_LeadTasks_CreatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_LeadTasks_Leads FOREIGN KEY (LeadId) REFERENCES dbo.Leads(LeadId) ON DELETE CASCADE,
    CONSTRAINT FK_LeadTasks_Managers FOREIGN KEY (AssignedManagerId) REFERENCES dbo.Managers(ManagerId)
);
GO

CREATE TABLE dbo.LeadAttachments
(
    LeadAttachmentId INT IDENTITY(1,1) PRIMARY KEY,
    LeadId INT NOT NULL,
    FileName NVARCHAR(255) NOT NULL,
    FilePath NVARCHAR(500) NOT NULL,
    UploadedByManagerId INT NULL,
    UploadedAt DATETIME2 NOT NULL CONSTRAINT DF_LeadAttachments_UploadedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_LeadAttachments_Leads FOREIGN KEY (LeadId) REFERENCES dbo.Leads(LeadId) ON DELETE CASCADE,
    CONSTRAINT FK_LeadAttachments_Managers FOREIGN KEY (UploadedByManagerId) REFERENCES dbo.Managers(ManagerId)
);
GO

CREATE TABLE dbo.ActivityLog
(
    ActivityLogId INT IDENTITY(1,1) PRIMARY KEY,
    LeadId INT NOT NULL,
    ManagerId INT NULL,
    ActionType NVARCHAR(50) NOT NULL,
    Description NVARCHAR(500) NOT NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_ActivityLog_CreatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_ActivityLog_Leads FOREIGN KEY (LeadId) REFERENCES dbo.Leads(LeadId) ON DELETE CASCADE,
    CONSTRAINT FK_ActivityLog_Managers FOREIGN KEY (ManagerId) REFERENCES dbo.Managers(ManagerId)
);
GO

CREATE TABLE dbo.Notifications
(
    NotificationId INT IDENTITY(1,1) PRIMARY KEY,
    ManagerId INT NOT NULL,
    LeadId INT NULL,
    NotificationType NVARCHAR(50) NOT NULL,
    NotificationText NVARCHAR(300) NOT NULL,
    IsRead BIT NOT NULL CONSTRAINT DF_Notifications_IsRead DEFAULT (0),
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Notifications_CreatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_Notifications_Managers FOREIGN KEY (ManagerId) REFERENCES dbo.Managers(ManagerId),
    CONSTRAINT FK_Notifications_Leads FOREIGN KEY (LeadId) REFERENCES dbo.Leads(LeadId)
);
GO

INSERT INTO dbo.LeadStages (LeadStageId, StageName, SortOrder, IsFinal)
VALUES
    (1, N'Неразобранное', 1, 0),
    (2, N'Первый контакт', 2, 0),
    (3, N'Консультация', 3, 0),
    (4, N'Сбор документов', 4, 0),
    (5, N'Подача заявки', 5, 0),
    (6, N'Успешная сделка', 6, 1),
    (7, N'Неуспешная сделка', 7, 1);
GO

INSERT INTO dbo.LeadSources (SourceName)
VALUES
    (N'Форма записи'),
    (N'Интернет-портал'),
    (N'ВКонтакте'),
    (N'Рекомендация'),
    (N'WIX');
GO

INSERT INTO dbo.VisaTypes (VisaTypeName)
VALUES
    (N'Туристическая'),
    (N'Гостевая'),
    (N'Студенческая'),
    (N'Рабочая'),
    (N'Бизнес');
GO

INSERT INTO dbo.Countries (CountryName)
VALUES
    (N'Франция'),
    (N'Испания'),
    (N'Италия'),
    (N'Германия'),
    (N'Китай'),
    (N'Греция'),
    (N'США');
GO

INSERT INTO dbo.Managers (FullName, Email, PasswordHash, RoleName)
VALUES
    (N'Анна Смирнова', N'anna@visacenter.local', N'demo', N'Менеджер'),
    (N'Дмитрий Лебедев', N'dmitry@visacenter.local', N'demo', N'Менеджер'),
    (N'Елена Орлова', N'elena@visacenter.local', N'demo', N'Менеджер'),
    (N'Администратор CRM', N'admin@visacenter.local', N'demo', N'Администратор');
GO
