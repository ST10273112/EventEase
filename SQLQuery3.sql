USE EventEaseDb;
GO

-- Insert venues if none exist
IF NOT EXISTS (SELECT 1 FROM Venues)
BEGIN
    INSERT INTO Venues (Name, Location, Capacity, ImageUrl)
    VALUES 
        ('Grand Ballroom', '123 Main St', 500, 'https://placehold.co/600x400'),
        ('Garden Pavilion', '456 Park Ave', 200, 'https://placehold.co/600x400');
END

-- Insert events if none exist
IF NOT EXISTS (SELECT 1 FROM Events)
BEGIN
    INSERT INTO Events (Name, StartDate, EndDate, ImageUrl)
    VALUES 
        ('Wedding Expo', '2026-06-15 10:00', '2026-06-15 18:00', 'https://placehold.co/600x400'),
        ('Tech Conference', '2026-07-20 09:00', '2026-07-22 17:00', 'https://placehold.co/600x400');
END