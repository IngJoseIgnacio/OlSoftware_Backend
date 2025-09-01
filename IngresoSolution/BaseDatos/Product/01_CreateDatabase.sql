-- Create ProductService Database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'Ol_ProductServiceDB')
BEGIN
    CREATE DATABASE Ol_ProductServiceDB;
    PRINT 'Ol_ProductServiceDB created successfully.';
END
ELSE
BEGIN
    PRINT 'Ol_ProductServiceDB already exists.';
END
GO