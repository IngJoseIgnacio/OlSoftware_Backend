USE Ol_ProductServiceDB;
GO

-- Insert sample products
IF NOT EXISTS (SELECT 1 FROM Products)
BEGIN
    INSERT INTO Products (Id, Name, Description, Price, Category, IsActive, CreatedAt, CreatedBy)
    VALUES
        (NEWID(), 'Laptop Gaming', 'High-performance gaming laptop with RTX graphics', 1299.99, 'Electronics', 1, GETUTCDATE(), 'system'),
        (NEWID(), 'Wireless Headphones', 'Noise-cancelling wireless headphones', 199.99, 'Electronics', 1, GETUTCDATE(), 'system'),
        (NEWID(), 'Office Chair', 'Ergonomic office chair with lumbar support', 299.99, 'Furniture', 1, GETUTCDATE(), 'system'),
        (NEWID(), 'Desk Lamp', 'LED desk lamp with adjustable brightness', 49.99, 'Home', 1, GETUTCDATE(), 'system'),
        (NEWID(), 'Programming Book', 'Complete guide to .NET development', 39.99, 'Books', 1, GETUTCDATE(), 'system');
    
    PRINT 'Sample products created.';
END
ELSE
BEGIN
    PRINT 'Products already exist.';
END
GO