USE HahuEventsDb;

INSERT INTO Users
    (FullName, Username, PasswordHash, Role, IsActive, CreatedAt)
VALUES
    ('Test Organizer', 'testorganizer', 'temporary-test-hash',
     'Organizer', 1, GETUTCDATE());

SELECT Id, FullName, Username, Role, IsActive
FROM Users
WHERE Username = 'testorganizer';