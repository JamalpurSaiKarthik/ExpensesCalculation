USE [ExpensesCalc]
GO
/****** Object:  StoredProcedure [dbo].[AddExpense]    Script Date: 06-21-2024 23:11:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

DROP PROCEDURE IF EXISTS [dbo].[AddExpense];
GO

-- ==========================================================================
-- Author:		Karthik
-- Create date: 06-21-2024 
-- Description:	Sp to add the cash expenses of a user by Id
-- ==========================================================================
CREATE PROCEDURE [dbo].[AddExpense]
	@transactionDate nvarchar(20),
	@transactionRemarks nvarchar(500),
	@withdrawlAmount int,	
	@subCategory nvarchar(100),
	@comments nvarchar(500),
	@userId INT,
	@userAccountId INT,
	@month INT,
	@year INT,
	@success bit OUTPUT

AS
BEGIN
	SET NOCOUNT ON;	
	BEGIN TRY
		declare @categoryId int, @categoryName nvarchar(50);
		set @categoryId = (select Id from dbo.Category where Category = 'Cash')
		set @categoryName = 'Cash';
		BEGIN TRANSACTION
			INSERT INTO [dbo].[Expenses] ([ValueDate], [TransactionDate], [TransactionRemarks], [WithdrawlAmount], [CategoryId], [CategoryName], [SubCategory], [Comments], [UserId], [UserAccountId], [Month], [Year], [CreatedDate],[IsActive]) 
			VALUES ( @transactionDate, @transactionDate, @transactionRemarks, @withdrawlAmount, @categoryId, @categoryName, @subCategory, @comments, @userId,@userAccountId,@month,@year,GETDATE(),1)
		COMMIT TRANSACTION
		SET @success = 1;
	END TRY
	BEGIN CATCH
		SET @success = 0;
		ROLLBACK TRANSACTION
	END CATCH

	SELECT @success;
END
