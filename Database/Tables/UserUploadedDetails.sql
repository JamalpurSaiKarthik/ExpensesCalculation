USE [ExpensesCalc]
GO

/****** Object:  Table [dbo].[UserUploadedDetails]    Script Date: 13-02-2024 13:04:19 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

DROP TABLE IF EXISTS [dbo].[UserUploadedDetails]
GO

CREATE TABLE [dbo].[UserUploadedDetails](
	[UserId] [int] NULL,
	[AccountId] [int] NULL,
	[Month] [nvarchar](50) NULL,
	[Year] [int] NULL
) ON [PRIMARY]
GO


