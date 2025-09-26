USE [ExpensesCalc]
GO
/****** Object:  StoredProcedure [dbo].[GetExpenseCategoryWise]    Script Date: 02-02-2024 23:11:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

DROP PROCEDURE IF EXISTS [dbo].[GetExpenseCategoryWise];
GO
-- ==========================================================================
-- Author:		Karthik
-- Create date: 02-02-2024
-- Description:	Sp to get the expenses category wise
-- EXEC [dbo].[GetExpenseCategoryWise] 4,0,1,0,1
-- EXEC [dbo].[GetExpenseCategoryWise] 4,11,1,0,1
-- EXEC [dbo].[GetExpenseCategoryWise] 4,11,1,1,1
-- ==========================================================================
CREATE PROCEDURE [dbo].[GetExpenseCategoryWise]
	@year int,
	@month int,
	@account int,
	@categoryId int,
	@userId int
AS
BEGIN

	SET NOCOUNT ON;

	IF @month = 0 
	BEGIN
		SELECT SUM(EX.WithdrawlAmount) As Expense, EX.CategoryId AS Id, EX.CategoryName AS Category
		FROM dbo.Expenses EX WHERE EX.Year = @year AND EX.UserAccountId = @account AND EX.UserId = @userId AND IsActive = 1
		AND EX.CategoryId IS NOT NULL AND EX.CategoryId > 0
		GROUP BY EX.CategoryId, EX.CategoryName
		ORDER BY EX.CategoryId ASC
	END
	ELSE IF @categoryId = 0
	BEGIN
		SELECT SUM(EX.WithdrawlAmount) As Expense, EX.CategoryId AS Id, EX.CategoryName AS Category
		FROM dbo.Expenses EX WHERE EX.Year = @year AND Ex.Month = @month AND EX.UserAccountId = @account AND EX.UserId = @userId AND IsActive = 1
		AND EX.CategoryId IS NOT NULL AND EX.CategoryId > 0
		GROUP BY EX.CategoryId, EX.CategoryName
		ORDER BY EX.CategoryId ASC
	END
	ELSE IF @categoryId > 0
	BEGIN
		SELECT SUM(EX.WithdrawlAmount) As Expense, EX.CategoryId AS Id, EX.SubCategory AS Category
		FROM dbo.Expenses EX where EX.CategoryId IS NOT NULL AND EX.CategoryId = @categoryId AND EX.Year = @year 
		AND Ex.Month = @month AND EX.UserAccountId = @account AND EX.UserId = @userId AND IsActive = 1
		GROUP BY EX.CategoryId, EX.CategoryName, EX.SubCategory
		ORDER BY EX.SubCategory asc
	END

END
