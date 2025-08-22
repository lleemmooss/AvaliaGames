-- ============================================
-- TRIGGERS DE AUDITORIA PARA AVALIAGAMES
-- TABELAS: Users, Publishers, Games, Reviews
-- Usando CONTEXT_INFO() para ChangedBy
-- ============================================

-- ===========================
-- Trigger Users
-- ===========================
CREATE TRIGGER trg_Users_Audit
ON dbo.Users
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- INSERT
    INSERT INTO dbo.AuditLog (TableName, Operation, RecordId, NewData, ChangedBy)
    SELECT 
        'Users', 
        'INSERT', 
        CAST(i.Id AS NVARCHAR), 
        (SELECT * FROM inserted i2 WHERE i2.Id = i.Id FOR JSON AUTO),
        CONVERT(NVARCHAR(100), CONTEXT_INFO())
    FROM inserted i;

    -- UPDATE
    INSERT INTO dbo.AuditLog (TableName, Operation, RecordId, OldData, NewData, ChangedBy)
    SELECT 
        'Users', 
        'UPDATE', 
        CAST(i.Id AS NVARCHAR),
        (SELECT * FROM deleted d WHERE d.Id = i.Id FOR JSON AUTO),
        (SELECT * FROM inserted i2 WHERE i2.Id = i.Id FOR JSON AUTO),
        CONVERT(NVARCHAR(100), CONTEXT_INFO())
    FROM inserted i
    INNER JOIN deleted d ON i.Id = d.Id;

    -- DELETE
    INSERT INTO dbo.AuditLog (TableName, Operation, RecordId, OldData, ChangedBy)
    SELECT 
        'Users', 
        'DELETE', 
        CAST(d.Id AS NVARCHAR),
        (SELECT * FROM deleted d2 WHERE d2.Id = d.Id FOR JSON AUTO),
        CONVERT(NVARCHAR(100), CONTEXT_INFO())
    FROM deleted d;
END
GO

-- ===========================
-- Trigger Publishers
-- ===========================
CREATE TRIGGER trg_Publishers_Audit
ON dbo.Publishers
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- INSERT
    INSERT INTO dbo.AuditLog (TableName, Operation, RecordId, NewData, ChangedBy)
    SELECT 
        'Publishers', 
        'INSERT', 
        CAST(i.Id AS NVARCHAR), 
        (SELECT * FROM inserted i2 WHERE i2.Id = i.Id FOR JSON AUTO),
        CONVERT(NVARCHAR(100), CONTEXT_INFO())
    FROM inserted i;

    -- UPDATE
    INSERT INTO dbo.AuditLog (TableName, Operation, RecordId, OldData, NewData, ChangedBy)
    SELECT 
        'Publishers', 
        'UPDATE', 
        CAST(i.Id AS NVARCHAR),
        (SELECT * FROM deleted d WHERE d.Id = i.Id FOR JSON AUTO),
        (SELECT * FROM inserted i2 WHERE i2.Id = i.Id FOR JSON AUTO),
        CONVERT(NVARCHAR(100), CONTEXT_INFO())
    FROM inserted i
    INNER JOIN deleted d ON i.Id = d.Id;

    -- DELETE
    INSERT INTO dbo.AuditLog (TableName, Operation, RecordId, OldData, ChangedBy)
    SELECT 
        'Publishers', 
        'DELETE', 
        CAST(d.Id AS NVARCHAR),
        (SELECT * FROM deleted d2 WHERE d2.Id = d.Id FOR JSON AUTO),
        CONVERT(NVARCHAR(100), CONTEXT_INFO())
    FROM deleted d;
END
GO

-- ===========================
-- Trigger Games
-- ===========================
CREATE TRIGGER trg_Games_Audit
ON dbo.Games
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- INSERT
    INSERT INTO dbo.AuditLog (TableName, Operation, RecordId, NewData, ChangedBy)
    SELECT 
        'Games', 
        'INSERT', 
        CAST(i.Id AS NVARCHAR), 
        (SELECT * FROM inserted i2 WHERE i2.Id = i.Id FOR JSON AUTO),
        CONVERT(NVARCHAR(100), CONTEXT_INFO())
    FROM inserted i;

    -- UPDATE
    INSERT INTO dbo.AuditLog (TableName, Operation, RecordId, OldData, NewData, ChangedBy)
    SELECT 
        'Games', 
        'UPDATE', 
        CAST(i.Id AS NVARCHAR),
        (SELECT * FROM deleted d WHERE d.Id = i.Id FOR JSON AUTO),
        (SELECT * FROM inserted i2 WHERE i2.Id = i.Id FOR JSON AUTO),
        CONVERT(NVARCHAR(100), CONTEXT_INFO())
    FROM inserted i
    INNER JOIN deleted d ON i.Id = d.Id;

    -- DELETE
    INSERT INTO dbo.AuditLog (TableName, Operation, RecordId, OldData, ChangedBy)
    SELECT 
        'Games', 
        'DELETE', 
        CAST(d.Id AS NVARCHAR),
        (SELECT * FROM deleted d2 WHERE d2.Id = d.Id FOR JSON AUTO),
        CONVERT(NVARCHAR(100), CONTEXT_INFO())
    FROM deleted d;
END
GO

-- ===========================
-- Trigger Reviews
-- ===========================
CREATE TRIGGER trg_Reviews_Audit
ON dbo.Reviews
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- INSERT
    INSERT INTO dbo.AuditLog (TableName, Operation, RecordId, NewData, ChangedBy)
    SELECT 
        'Reviews', 
        'INSERT', 
        CAST(i.Id AS NVARCHAR), 
        (SELECT * FROM inserted i2 WHERE i2.Id = i.Id FOR JSON AUTO),
        CONVERT(NVARCHAR(100), CONTEXT_INFO())
    FROM inserted i;

    -- UPDATE
    INSERT INTO dbo.AuditLog (TableName, Operation, RecordId, OldData, NewData, ChangedBy)
    SELECT 
        'Reviews', 
        'UPDATE', 
        CAST(i.Id AS NVARCHAR),
        (SELECT * FROM deleted d WHERE d.Id = i.Id FOR JSON AUTO),
        (SELECT * FROM inserted i2 WHERE i2.Id = i.Id FOR JSON AUTO),
        CONVERT(NVARCHAR(100), CONTEXT_INFO())
    FROM inserted i
    INNER JOIN deleted d ON i.Id = d.Id;

    -- DELETE
    INSERT INTO dbo.AuditLog (TableName, Operation, RecordId, OldData, ChangedBy)
    SELECT 
        'Reviews', 
        'DELETE', 
        CAST(d.Id AS NVARCHAR),
        (SELECT * FROM deleted d2 WHERE d2.Id = d.Id FOR JSON AUTO),
        CONVERT(NVARCHAR(100), CONTEXT_INFO())
    FROM deleted d;
END
GO
