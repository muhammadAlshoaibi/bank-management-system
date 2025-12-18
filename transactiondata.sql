USE [BankSystemManagement]
GO

INSERT INTO [dbo].[Transactions]
           ([TransactionDate]
           ,[Amount]
           ,[TransactionType]
           ,[TransferFrom]
           ,[TransferTo]
           ,[UserID])
     VALUES
           (<TransactionDate, datetime,>
           ,<Amount, decimal(10,2),>
           ,<TransactionType, nvarchar(50),>
           ,<TransferFrom, nvarchar(50),>
           ,<TransferTo, nvarchar(50),>
           ,<UserID, int,>)
GO

