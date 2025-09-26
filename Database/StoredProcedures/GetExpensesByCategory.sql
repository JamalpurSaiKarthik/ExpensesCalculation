USE [ExpensesCalc]
GO
/****** Object:  StoredProcedure [dbo].[GetExpensesByCategory]    Script Date: 02-02-2024 23:11:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

DROP PROCEDURE IF EXISTS [dbo].[GetExpensesByCategory];
GO
-- ==========================================================================
-- Author:		Karthik
-- Create date: 02-02-2024
-- Description:	Sp to get the expenses of a user by category
-- ==========================================================================
CREATE PROCEDURE [dbo].[GetExpensesByCategory]
	@year int,
	@month int,
	@account int,
	@categoryId int,
	@userId int
AS
BEGIN

	SET NOCOUNT ON;
	
	SELECT * FROM [dbo].[Expenses] EX WHERE EX.Year = @year AND Ex.Month = @month AND EX.UserAccountId = @account AND  EX.CategoryId = @categoryId AND EX.UserId = @userId AND IsActive = 1
	ORDER BY EX.Id

END
