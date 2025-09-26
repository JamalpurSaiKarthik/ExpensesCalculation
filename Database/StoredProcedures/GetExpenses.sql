USE [ExpensesCalc]
GO
/****** Object:  StoredProcedure [dbo].[GetExpenses]    Script Date: 02-02-2024 23:11:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

DROP PROCEDURE IF EXISTS [dbo].[GetExpenses];
GO
-- ==========================================================================
-- Author:		Karthik
-- Create date: 02-02-2024
-- Description:	Sp to get the expenses of a user
-- TEST EXEC [dbo].[GetExpenses] 4,11,3,1
-- ==========================================================================
CREATE PROCEDURE [dbo].[GetExpenses]
	@year int,
	@month int,
	@account int,
	@userId int
AS
BEGIN

	SET NOCOUNT ON;
	
	declare @totalexpense bigint;
	set @totalexpense = (select SUM(WithdrawlAmount) As Expenses from dbo.Expenses EX where EX.Year = @year AND Ex.Month = @month AND EX.UserAccountId = @account AND EX.UserId = @userId AND IsActive = 1
	AND (CategoryId <> 20 OR CategoryName <> 'Loan'))
	SELECT * FROM [dbo].[Expenses] EX WHERE EX.Year = @year AND Ex.Month = @month AND EX.UserAccountId = @account AND EX.UserId = @userId AND IsActive = 1
	ORDER BY EX.Id

	SELECT @totalexpense AS TotalExpense

END
