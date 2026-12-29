USE master;
GO

-- Create the database if it does not exist.
IF DB_ID('PortfolioDb') IS NULL
BEGIN
    CREATE DATABASE PortfolioDb;
END
GO

USE PortfolioDb;
GO

-- Enquiries table. Matches backend/PortfolioApi/Models/Enquiry.cs.
IF OBJECT_ID('dbo.Enquiries', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Enquiries (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Email NVARCHAR(200) NOT NULL,
        Company NVARCHAR(200) NULL,
        Role NVARCHAR(200) NULL,
        Type NVARCHAR(20) NOT NULL,
        Subject NVARCHAR(200) NULL,
        Message NVARCHAR(MAX) NOT NULL,
        Status NVARCHAR(20) NOT NULL CONSTRAINT DF_Enquiries_Status DEFAULT ('New'),
        EmailNotificationStatus NVARCHAR(20) NOT NULL CONSTRAINT DF_Enquiries_EmailNotificationStatus DEFAULT ('Pending'),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Enquiries_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT CK_Enquiries_Type CHECK (Type IN ('Job', 'Project', 'General')),
        CONSTRAINT CK_Enquiries_Status CHECK (Status IN ('New', 'Read', 'Archived')),
        CONSTRAINT CK_Enquiries_EmailNotificationStatus CHECK (EmailNotificationStatus IN ('Pending', 'Sent', 'Failed'))
    );
END
GO

-- Indexes: newest-first listing, and status filtering.
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Enquiries_CreatedAt' AND object_id = OBJECT_ID('dbo.Enquiries'))
    CREATE NONCLUSTERED INDEX IX_Enquiries_CreatedAt ON dbo.Enquiries (CreatedAt DESC);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Enquiries_Status' AND object_id = OBJECT_ID('dbo.Enquiries'))
    CREATE NONCLUSTERED INDEX IX_Enquiries_Status ON dbo.Enquiries (Status, CreatedAt DESC);
GO

-- Sample rows. These are SAMPLES ONLY. Delete them before going live:
--   DELETE FROM Enquiries WHERE Email LIKE '%example.com';
IF NOT EXISTS (SELECT 1 FROM dbo.Enquiries WHERE Email = 'sample.recruiter@example.com')
BEGIN
    INSERT INTO dbo.Enquiries (Name, Email, Company, Role, Type, Subject, Message, Status, EmailNotificationStatus)
    VALUES
    ('Sample Recruiter', 'sample.recruiter@example.com', 'Sample Technologies', 'Talent Acquisition', 'Job', 'Business Analyst opening in Hyderabad', 'SAMPLE ROW - delete before going live. We have a Business Analyst opening in Hyderabad and would like to speak with you.', 'New', 'Pending'),
    ('Sample Founder', 'sample.founder@example.com', 'Sample Labs', 'Founder', 'Project', 'Stage-gate tool enquiry', 'SAMPLE ROW - delete before going live. We are building a stage-gate tool and would like your view on the requirements.', 'New', 'Pending');
END
GO
