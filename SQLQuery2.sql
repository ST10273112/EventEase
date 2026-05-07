USE EventEaseDb;
GO

-- Add missing columns to Bookings table
ALTER TABLE Bookings ADD 
    CustomerName NVARCHAR(100) NOT NULL DEFAULT '',
    CustomerEmail NVARCHAR(100) NOT NULL DEFAULT '',
    StartDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    EndDate DATETIME2 NOT NULL DEFAULT DATEADD(day, 1, GETDATE());
GO

-- Verify columns exist
SELECT * FROM Bookings;
GO