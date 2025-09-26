USE [ExpensesCalc]
GO

/****** Object:  Table [dbo].[UserAccount]    Script Date: 13-02-2024 13:03:02 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

DROP TABLE IF EXISTS [dbo].[UserAccount]
GO 

CREATE TABLE [dbo].[UserAccount](
	[UserId] [int] NOT NULL,
	[UserAccountId] [int] NOT NULL
) ON [PRIMARY]
GO


