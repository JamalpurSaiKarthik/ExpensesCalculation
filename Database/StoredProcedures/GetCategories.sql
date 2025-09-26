
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID('GetCategories'))
BEGIN
    DROP PROCEDURE GetCategories
END

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ==========================================================================
-- Author:		Karthik
-- Create date: 25-11-2023
-- Description:	Get Categories
-- ==========================================================================
CREATE PROCEDURE GetCategories
AS
BEGIN

	SET NOCOUNT ON;	
	SELECT * FROM [dbo].[Category]
END
GO
