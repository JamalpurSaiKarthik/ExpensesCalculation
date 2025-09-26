
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID('GetIsUserValid'))
BEGIN
    DROP PROCEDURE GetIsUserValid
END

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ==========================================================================
-- Author:		Karthik
-- Create date: 25-11-2023
-- Description:	Sp to validate User Credentials and return is valid or not
-- ==========================================================================
CREATE PROCEDURE GetIsUserValid
	@Username nvarchar(100),
	@Password nvarchar(100)
AS
BEGIN

	SET NOCOUNT ON;
	
	IF EXISTS (SELECT * FROM [dbo].[User] WHERE UserName = @Username AND Password = @Password)
		SELECT (SELECT UserId FROM [dbo].[User] WHERE UserName = @Username AND Password = @Password) AS UserId
	ELSE
		SELECT NULL AS UserId

END
GO
