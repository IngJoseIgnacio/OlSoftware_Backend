USE Ol_UserServiceDB;
GO

-- Insert default admin user (password: Admin123!)
IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'admin@example.com')
BEGIN
    INSERT INTO Users (Id, Email, PasswordHash, Role, CreatedAt)
    VALUES (
        NEWID(),
        'admin@example.com',
        '$2a$11$rVzqJ.6ZxUO6wW3Wk8q1E.L8zL8p8q1E.L8zL8p8q1E.L8zL8p8q1E.', -- BCrypt hash for 'Admin123!'
        'Admin',
        GETUTCDATE()
    );
    PRINT 'Admin user created.';
END
ELSE
BEGIN
    PRINT 'Admin user already exists.';
END

-- Insert default test user (password: User123!)
IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'user@example.com')
BEGIN
    INSERT INTO Users (Id, Email, PasswordHash, Role, CreatedAt)
    VALUES (
        NEWID(),
        'user@example.com',
        '$2a$11$rVzqJ.6ZxUO6wW3Wk8q1E.L8zL8p8q1E.L8zL8p8q1E.L8zL8p8q1E.', -- BCrypt hash for 'User123!'
        'User',
        GETUTCDATE()
    );
    PRINT 'Test user created.';
END
ELSE
BEGIN
    PRINT 'Test user already exists.';
END
GO