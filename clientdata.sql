USE [BankSystemManagement]
GO

INSERT INTO [dbo].[Clients]
           ([FirstName]
           ,[LastName]
           ,[Gender]
           ,[Email]
           ,[Phone]
           ,[City]
           ,[Country]
           ,[DateOfBirth]
           ,[CreateDate]
           ,[Image])
     VALUES
           (<FirstName, nvarchar(50),>
           ,<LastName, nvarchar(50),>
           ,<Gender, char(10),>
           ,<Email, nvarchar(50),>
           ,<Phone, nvarchar(50),>
           ,<City, nvarchar(50),>
           ,<Country, nvarchar(50),>
           ,<DateOfBirth, date,>
           ,<CreateDate, datetime,>
           ,<Image, nvarchar(250),>)
GO

