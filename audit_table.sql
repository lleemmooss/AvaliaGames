CREATE TABLE AuditLog (
    Id INT IDENTITY PRIMARY KEY,
    TableName NVARCHAR(100),
    Operation NVARCHAR(10), -- INSERT, UPDATE, DELETE
    RecordId NVARCHAR(100), -- Id do registro afetado
    OldData NVARCHAR(MAX),  
    NewData NVARCHAR(MAX),  
    ChangedAt DATETIME DEFAULT GETDATE(),
    ChangedBy NVARCHAR(100) NULL 
);
