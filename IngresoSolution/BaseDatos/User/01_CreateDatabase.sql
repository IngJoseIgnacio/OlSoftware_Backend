-- Create UserService Database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'Ol_UserServiceDB')
BEGIN
    CREATE DATABASE Ol_UserServiceDB;
    PRINT 'Ol_UserServiceDB created successfully.';
END
ELSE
BEGIN
    PRINT 'Ol_UserServiceDB already exists.';
END
GO