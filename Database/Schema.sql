CREATE TABLE [Users] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [Username] NVARCHAR(256) NOT NULL UNIQUE,
    [PasswordHash] NVARCHAR(MAX) NOT NULL,
    [Role] NVARCHAR(64) NOT NULL,
    [IsActive] BIT NOT NULL,
    [CreatedAt] DATETIME2 NOT NULL
);

CREATE TABLE [Doctors] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(256) NOT NULL,
    [Email] NVARCHAR(256) NOT NULL,
    [Phone] NVARCHAR(64) NOT NULL,
    [Address] NVARCHAR(512) NOT NULL,
    [DateOfBirth] DATETIME2 NOT NULL,
    [Specialty] NVARCHAR(128) NOT NULL,
    [LicenseNumber] NVARCHAR(128) NOT NULL UNIQUE,
    [CreatedAt] DATETIME2 NOT NULL
);

CREATE TABLE [Patients] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(256) NOT NULL,
    [Email] NVARCHAR(256) NOT NULL UNIQUE,
    [Phone] NVARCHAR(64) NOT NULL,
    [Address] NVARCHAR(512) NOT NULL,
    [DateOfBirth] DATETIME2 NOT NULL,
    [Gender] NVARCHAR(64) NOT NULL,
    [BloodGroup] NVARCHAR(16) NOT NULL,
    [CreatedAt] DATETIME2 NOT NULL
);

CREATE TABLE [Appointments] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [PatientId] INT NOT NULL,
    [DoctorId] INT NOT NULL,
    [AppointmentDate] DATETIME2 NOT NULL,
    [Status] NVARCHAR(64) NOT NULL,
    [Notes] NVARCHAR(MAX) NULL,
    [CreatedAt] DATETIME2 NOT NULL,
    CONSTRAINT [FK_Appointments_Patients] FOREIGN KEY ([PatientId]) REFERENCES [Patients]([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Appointments_Doctors] FOREIGN KEY ([DoctorId]) REFERENCES [Doctors]([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Billings] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [PatientId] INT NOT NULL,
    [Amount] DECIMAL(18,2) NOT NULL,
    [Paid] BIT NOT NULL,
    [DueDate] DATETIME2 NOT NULL,
    [PaymentMethod] NVARCHAR(128) NOT NULL,
    [InvoiceNumber] NVARCHAR(128) NOT NULL,
    [CreatedAt] DATETIME2 NOT NULL,
    CONSTRAINT [FK_Billings_Patients] FOREIGN KEY ([PatientId]) REFERENCES [Patients]([Id]) ON DELETE CASCADE
);

CREATE TABLE [MedicalRecords] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [PatientId] INT NOT NULL,
    [DoctorId] INT NOT NULL,
    [RecordDate] DATETIME2 NOT NULL,
    [Diagnosis] NVARCHAR(MAX) NOT NULL,
    [Treatment] NVARCHAR(MAX) NOT NULL,
    [Notes] NVARCHAR(MAX) NULL,
    [CreatedAt] DATETIME2 NOT NULL,
    CONSTRAINT [FK_MedicalRecords_Patients] FOREIGN KEY ([PatientId]) REFERENCES [Patients]([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_MedicalRecords_Doctors] FOREIGN KEY ([DoctorId]) REFERENCES [Doctors]([Id]) ON DELETE NO ACTION
);
