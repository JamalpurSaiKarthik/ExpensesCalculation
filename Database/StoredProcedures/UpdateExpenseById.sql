USE [ExpensesCalc]
GO
/****** Object:  StoredProcedure [dbo].[UpdateExpenseById]    Script Date: 06-21-2024 23:11:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

DROP PROCEDURE IF EXISTS [dbo].[UpdateExpenseById];
GO

-- ==========================================================================
-- Author:		Karthik
-- Create date: 06-21-2024 
-- Description:	Sp to update the expenses of a user by Id
-- ==========================================================================
CREATE PROCEDURE [dbo].[UpdateExpenseById]
	@id int,
	@transactionRemarks nvarchar(500),
	@withdrawlAmount int,
	@categoryId int,
	@categoryName nvarchar(500),
	@subCategory nvarchar(500),
	@comments nvarchar(2000),
	@success bit OUTPUT

AS
BEGIN
	SET NOCOUNT ON;	
	BEGIN TRY
		BEGIN TRANSACTION
			UPDATE [dbo].[Expenses] 
			SET TransactionRemarks = @transactionRemarks, WithdrawlAmount = @withdrawlAmount, CategoryId = @categoryId, CategoryName = @categoryName, SubCategory = @subCategory, 
			Comments = @comments, ModifiedDate = GETDATE()
			WHERE Id = @id;
		COMMIT TRANSACTION
		SET @success = 1;
	END TRY
	BEGIN CATCH
		SET @success = 0;
		ROLLBACK TRANSACTION
	END CATCH

	SELECT @success;
END
