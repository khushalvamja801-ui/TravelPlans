USE TravelPlansDB;
GO

-- Seed additional users if not exist
IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'james.wilson@gmail.com')
    INSERT INTO Users (RoleId, FirstName, LastName, Email, PhoneNumber, PasswordHash, Country, IsActive, JoinedAt)
    VALUES (1, 'James', 'Wilson', 'james.wilson@gmail.com', '+44 7911 123456', 'james@123', 'United Kingdom', 1, '2024-03-15');

IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'sarah.mitchell@outlook.com')
    INSERT INTO Users (RoleId, FirstName, LastName, Email, PhoneNumber, PasswordHash, Country, IsActive, JoinedAt)
    VALUES (1, 'Sarah', 'Mitchell', 'sarah.mitchell@outlook.com', '+1 555 234 5678', 'sarah@123', 'United States', 1, '2024-01-08');

IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'emma.clarke@gmail.com')
    INSERT INTO Users (RoleId, FirstName, LastName, Email, PhoneNumber, PasswordHash, Country, IsActive, JoinedAt)
    VALUES (1, 'Emma', 'Clarke', 'emma.clarke@gmail.com', '+61 400 123 456', 'emma@123', 'Australia', 1, '2023-11-22');

IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'michael.brown@yahoo.com')
    INSERT INTO Users (RoleId, FirstName, LastName, Email, PhoneNumber, PasswordHash, Country, IsActive, JoinedAt)
    VALUES (1, 'Michael', 'Brown', 'michael.brown@yahoo.com', '+49 151 23456789', 'michael@123', 'Germany', 0, '2024-05-10');

IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'jessica.taylor@gmail.com')
    INSERT INTO Users (RoleId, FirstName, LastName, Email, PhoneNumber, PasswordHash, Country, IsActive, JoinedAt)
    VALUES (1, 'Jessica', 'Taylor', 'jessica.taylor@gmail.com', '+1 416 555 0199', 'jessica@123', 'Canada', 1, '2024-02-28');

IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'david.chen@gmail.com')
    INSERT INTO Users (RoleId, FirstName, LastName, Email, PhoneNumber, PasswordHash, Country, IsActive, JoinedAt)
    VALUES (1, 'David', 'Chen', 'david.chen@gmail.com', '+65 9123 4567', 'david@123', 'Singapore', 1, '2023-09-14');

IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'sophie.anderson@outlook.com')
    INSERT INTO Users (RoleId, FirstName, LastName, Email, PhoneNumber, PasswordHash, Country, IsActive, JoinedAt)
    VALUES (1, 'Sophie', 'Anderson', 'sophie.anderson@outlook.com', '+46 70 123 4567', 'sophie@123', 'Sweden', 1, '2024-06-01');

IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'robert.martinez@gmail.com')
    INSERT INTO Users (RoleId, FirstName, LastName, Email, PhoneNumber, PasswordHash, Country, IsActive, JoinedAt)
    VALUES (1, 'Robert', 'Martinez', 'robert.martinez@gmail.com', '+34 600 123 456', 'robert@123', 'Spain', 1, '2024-04-17');

IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'olivia.thompson@email.com')
    INSERT INTO Users (RoleId, FirstName, LastName, Email, PhoneNumber, PasswordHash, Country, IsActive, JoinedAt)
    VALUES (1, 'Olivia', 'Thompson', 'olivia.thompson@email.com', '+1 212 555 0144', 'olivia@123', 'United States', 1, '2024-07-20');

IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'lucas.dubois@email.fr')
    INSERT INTO Users (RoleId, FirstName, LastName, Email, PhoneNumber, PasswordHash, Country, IsActive, JoinedAt)
    VALUES (1, 'Lucas', 'Dubois', 'lucas.dubois@email.fr', '+33 6 12 34 56 78', 'lucas@123', 'France', 1, '2024-08-01');
GO

-- Seed sample itineraries for packages
IF NOT EXISTS (SELECT 1 FROM TourItineraries WHERE PackageId = 1)
BEGIN
    INSERT INTO TourItineraries (PackageId, DayNumber, Title, Description) VALUES
    (1, 1, 'Arrival & Welcome', 'Arrive at Malé International Airport. Seaplane transfer to your private island resort. Welcome dinner on the beach under the stars.'),
    (1, 2, 'Island Exploration', 'Morning snorkelling at the house reef. Afternoon kayaking around the lagoon. Sunset cocktails on the deck.'),
    (1, 3, 'Coral Reef Dive', 'Guided scuba/snorkelling trip to a protected coral reef. Dolphin watching cruise in the afternoon.'),
    (1, 4, 'Spa & Leisure Day', 'Relaxation day with complimentary spa treatment. Optional fishing excursion. Candlelit overwater dinner.'),
    (1, 5, 'Island Hopping', 'Visit a local Maldivian island. Cultural experiences and authentic local cuisine. Final sunset cruise.'),
    (1, 6, 'Departure', 'Leisurely breakfast. Seaplane transfer back to Malé. Depart with memories to last a lifetime.');
END
GO

-- Seed sample bookings if empty
IF NOT EXISTS (SELECT 1 FROM Bookings)
BEGIN
    DECLARE @Uid_Khushal INT = (SELECT TOP 1 UserId FROM Users WHERE Email = 'vamja801@gmail.com');
    DECLARE @Uid_Sarah INT = (SELECT TOP 1 UserId FROM Users WHERE Email = 'sarah.mitchell@outlook.com');
    DECLARE @Uid_James INT = (SELECT TOP 1 UserId FROM Users WHERE Email = 'james.wilson@gmail.com');
    DECLARE @Uid_David INT = (SELECT TOP 1 UserId FROM Users WHERE Email = 'david.chen@gmail.com');
    DECLARE @Uid_Jessica INT = (SELECT TOP 1 UserId FROM Users WHERE Email = 'jessica.taylor@gmail.com');
    DECLARE @Uid_Emma INT = (SELECT TOP 1 UserId FROM Users WHERE Email = 'emma.clarke@gmail.com');
    DECLARE @Uid_Michael INT = (SELECT TOP 1 UserId FROM Users WHERE Email = 'michael.brown@yahoo.com');
    DECLARE @Uid_Robert INT = (SELECT TOP 1 UserId FROM Users WHERE Email = 'robert.martinez@gmail.com');

    -- BK001 (Assigned to Khushal for user dashboard, or Sarah)
    INSERT INTO Bookings (BookingRef, UserId, PackageId, RoomTypeId, TravelDate, ReturnDate, NumAdults, NumChildren, BaseAmount, GSTAmount, TotalAmount, Status)
    VALUES ('BK001', @Uid_Khushal, 1, 1, '2025-11-05', '2025-11-11', 2, 0, 170000.00, 8500.00, 178500.00, 'Confirmed');

    -- BK002 (Assigned to Khushal)
    INSERT INTO Bookings (BookingRef, UserId, PackageId, RoomTypeId, TravelDate, ReturnDate, NumAdults, NumChildren, BaseAmount, GSTAmount, TotalAmount, Status)
    VALUES ('BK002', @Uid_Khushal, 3, 1, '2025-10-15', '2025-10-22', 4, 0, 180000.00, 9000.00, 189000.00, 'Confirmed');

    -- BK003 (Assigned to Khushal)
    INSERT INTO Bookings (BookingRef, UserId, PackageId, RoomTypeId, TravelDate, ReturnDate, NumAdults, NumChildren, BaseAmount, GSTAmount, TotalAmount, Status)
    VALUES ('BK003', @Uid_Khushal, 2, 1, '2025-09-20', '2025-09-28', 2, 0, 240000.00, 12000.00, 252000.00, 'Completed');

    -- BK004
    INSERT INTO Bookings (BookingRef, UserId, PackageId, RoomTypeId, TravelDate, ReturnDate, NumAdults, NumChildren, BaseAmount, GSTAmount, TotalAmount, Status)
    VALUES ('BK004', ISNULL(@Uid_Jessica, @Uid_Khushal), 6, 1, '2025-12-10', '2025-12-15', 3, 0, 204000.00, 10200.00, 214200.00, 'Pending');

    -- BK005
    INSERT INTO Bookings (BookingRef, UserId, PackageId, RoomTypeId, TravelDate, ReturnDate, NumAdults, NumChildren, BaseAmount, GSTAmount, TotalAmount, Status)
    VALUES ('BK005', ISNULL(@Uid_Emma, @Uid_Khushal), 5, 1, '2025-11-20', '2025-11-29', 2, 0, 190000.00, 9500.00, 199500.00, 'Confirmed');

    -- BK006
    INSERT INTO Bookings (BookingRef, UserId, PackageId, RoomTypeId, TravelDate, ReturnDate, NumAdults, NumChildren, BaseAmount, GSTAmount, TotalAmount, Status)
    VALUES ('BK006', ISNULL(@Uid_Michael, @Uid_Khushal), 4, 1, '2025-09-05', '2025-09-11', 2, 0, 280000.00, 14000.00, 294000.00, 'Confirmed');

    -- BK007
    INSERT INTO Bookings (BookingRef, UserId, PackageId, RoomTypeId, TravelDate, ReturnDate, NumAdults, NumChildren, BaseAmount, GSTAmount, TotalAmount, Status)
    VALUES ('BK007', ISNULL(@Uid_Robert, @Uid_Khushal), 3, 1, '2025-10-01', '2025-10-08', 4, 0, 208000.00, 10400.00, 218400.00, 'Pending');

    -- BK008
    INSERT INTO Bookings (BookingRef, UserId, PackageId, RoomTypeId, TravelDate, ReturnDate, NumAdults, NumChildren, BaseAmount, GSTAmount, TotalAmount, Status)
    VALUES ('BK008', ISNULL(@Uid_Sarah, @Uid_Khushal), 7, 1, '2026-01-15', '2026-01-23', 2, 0, 500000.00, 25000.00, 525000.00, 'Cancelled');
END
GO

-- Seed saved tours for Khushal if empty
IF NOT EXISTS (SELECT 1 FROM SavedTours)
BEGIN
    DECLARE @Uid_K INT = (SELECT TOP 1 UserId FROM Users WHERE Email = 'vamja801@gmail.com');
    IF @Uid_K IS NOT NULL
    BEGIN
        INSERT INTO SavedTours (UserId, PackageId) VALUES
        (@Uid_K, 1),
        (@Uid_K, 3),
        (@Uid_K, 2);
    END
END
GO
