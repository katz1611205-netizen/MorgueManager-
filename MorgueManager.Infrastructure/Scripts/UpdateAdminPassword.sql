-- =============================================
-- Script: Update Admin Password to "admin123"
-- Date: 2024-12-26
-- Description: Update admin user password hash
-- =============================================

USE MorgueDB;
GO

-- Kiểm tra user admin hiện tại
SELECT Id, Username, PasswordHash, IsActive, IsDeleted
FROM Users
WHERE Username = 'admin';
GO

-- Update mật khẩu admin thành "admin123"
-- Hash SHA256 của "admin123" = 240BE518FABD2724DDB6F04EEB1DA5967448D7E831C08C8FA822809F74C720A9
UPDATE Users
SET PasswordHash = '240BE518FABD2724DDB6F04EEB1DA5967448D7E831C08C8FA822809F74C720A9',
    IsActive = 1,
    IsDeleted = 0
WHERE Username = 'admin';
GO

-- Kiểm tra lại sau khi update
SELECT Id, Username, PasswordHash, IsActive, IsDeleted
FROM Users
WHERE Username = 'admin';
GO

PRINT 'Admin password updated successfully to: admin123';
GO
