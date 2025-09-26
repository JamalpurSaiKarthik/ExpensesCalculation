
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID('GetMonths'))
BEGIN
    DROP PROCEDURE GetMonths
END

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ==========================================================================
-- Author:		Karthik
-- Create date: 25-11-2023
-- Description:	Get Months
-- ==========================================================================
CREATE PROCEDURE GetMonths
AS
BEGIN

	SET NOCOUNT ON;	
	SELECT * FROM [dbo].[Month]
END
GO
