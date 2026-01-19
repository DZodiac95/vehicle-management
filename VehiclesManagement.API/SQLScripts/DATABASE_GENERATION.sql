GO
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'VehiclesManagement')
BEGIN
    CREATE DATABASE [VehiclesManagement]
END

GO
USE [VehiclesManagement]

GO
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND  TABLE_NAME = 'Persons')
BEGIN
CREATE TABLE [Persons](
    PersonId uniqueidentifier not null primary key,
    PersonName nvarchar(100)
)

INSERT INTO [Persons] (PersonId, PersonName) VALUES
('094d1395-49a1-4b97-bf1e-0e9624e52b65', 'Max Verstappen'),
('4d81386d-3217-4e58-aec2-3393ff5e0fe2', 'Lando Norris')

END

GO
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND  TABLE_NAME = 'VehicleTypes')
BEGIN
CREATE TABLE [VehicleTypes](
    VehicleTypeId uniqueidentifier not null primary key,
    VehicleTypeName nvarchar(50)
)

INSERT INTO [VehicleTypes] (VehicleTypeId, VehicleTypeName) VALUES
('f469eed6-29f9-47ac-9731-2fc696426f08', 'Mortocycle'),
('ba98c6f9-3403-43c9-ae5f-47dd0d5fafe4', 'Car')
END

GO
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND  TABLE_NAME = 'Vehicles')
BEGIN
CREATE TABLE [Vehicles](
    VehicleId uniqueidentifier not null primary key,
    PersonId uniqueidentifier foreign key references [Persons](PersonId),
    VehicleTypeId uniqueidentifier foreign key references [VehicleTypes](VehicleTypeId),
    VehicleLicensePlate nvarchar(50)
)

INSERT INTO [Vehicles] (VehicleId, PersonId, VehicleTypeId, VehicleLicensePlate) VALUES
('5d099f1e-2751-4080-97ba-c7a42a1f0329', '094d1395-49a1-4b97-bf1e-0e9624e52b65', 'f469eed6-29f9-47ac-9731-2fc696426f08', '1-AAAA'),
('3a88ea83-4382-4137-8791-b28d84d44f38', '094d1395-49a1-4b97-bf1e-0e9624e52b65', 'ba98c6f9-3403-43c9-ae5f-47dd0d5fafe4', '2-BBBB'),
('66f12e3b-ae53-44f8-9278-c4e4c1e48d8f', '4d81386d-3217-4e58-aec2-3393ff5e0fe2', 'f469eed6-29f9-47ac-9731-2fc696426f08', '3-CCCC'),
('9fd233e7-386e-4c41-92ac-d479be6b5f09', '4d81386d-3217-4e58-aec2-3393ff5e0fe2', 'ba98c6f9-3403-43c9-ae5f-47dd0d5fafe4', '4-DDDD')
END
