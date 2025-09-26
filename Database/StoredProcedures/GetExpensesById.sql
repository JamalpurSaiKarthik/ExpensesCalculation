USE [ExpensesCalc]
GO
/****** Object:  StoredProcedure [dbo].[GetExpenses]    Script Date: 06-21-2024 23:11:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

DROP PROCEDURE IF EXISTS [dbo].[GetExpensesById];
GO
-- ==========================================================================
-- Author:		Karthik
-- Create date: 06-21-2024 
-- Description:	Sp to get the expenses of a user by Id
-- ==========================================================================
CREATE PROCEDURE [dbo].[GetExpensesById]
	@id int
AS
BEGIN

	SET NOCOUNT ON;
	
	SELECT * FROM [dbo].[Expenses] EX WHERE EX.Id = @id

END
