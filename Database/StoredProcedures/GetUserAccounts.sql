
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID('GetUserAccounts'))
BEGIN
    DROP PROCEDURE GetUserAccounts
END

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ==========================================================================
-- Author:		Karthik
-- Create date: 25-11-2023
-- Description:	Get User Accounts
-- ==========================================================================
CREATE PROCEDURE GetUserAccounts
@UserId INT
AS
BEGIN

	SET NOCOUNT ON;	
	SELECT * FROM [dbo].[Account] A WHERE A.AccountId IN ( SELECT UC.UserAccountId FROM [dbo].[UserAccount] UC WHERE UC.UserId = @UserId)
END
GO
