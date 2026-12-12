INSERT INTO Members (Name, Email, Phone, DateOfBirth, Gender, Address_BuildingNumber, Address_Street, Address_City)
VALUES ('Ahmed Hassan', 'ahmed@example.com', '01012345678', '1999-03-14', 0, 12, 'Street 9', 'Cairo'),
       ('Sara Ali',     'sara@example.com',  '01112345678', '2000-07-01', 1, 5,  'Nile Street', 'Giza'),
       ('Omar Khaled',  'omar@example.com',  '01212345678', '1997-11-23', 0, 30, 'Tahrir Street', 'Cairo');
INSERT INTO Memberships (MemberId, PlanId, StartDate, EndDate)
SELECT m.Id, p.Id, DATEADD(day, -5, GETDATE()), DATEADD(day, 25, GETDATE())
FROM Members m CROSS JOIN Plans p WHERE m.Email = 'ahmed@example.com' AND p.Name = 'Basic Plan';
INSERT INTO Memberships (MemberId, PlanId, StartDate, EndDate)
SELECT m.Id, p.Id, DATEADD(day, 3, GETDATE()), DATEADD(day, 93, GETDATE())
FROM Members m CROSS JOIN Plans p WHERE m.Email = 'sara@example.com' AND p.Name = 'Premium Plan';
