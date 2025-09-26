USE [ExpensesCalc]
GO

/****** Object:  Table [dbo].[Expenses]    Script Date: 30-01-2024 23:10:20 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('[dbo].[Expenses]', 'U') IS NOT NULL 
DROP TABLE [dbo].[Expenses]; 

CREATE TABLE [dbo].[Expenses](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ValueDate] [nvarchar](50)  NULL,
	[TransactionDate] [nvarchar](50) NULL,
	[ChequeNumber] [nvarchar](50) NULL,
	[TransactionRemarks] [nvarchar](max)  NULL,
	[WithdrawlAmount] [int] NULL,
	[DepositAmount] [int] NULL,
	[Balance] [int] NULL,
	[Category] [nvarchar](50) NULL,
	[SubCategory] [nvarchar](100) NULL,
	[Comments] [nvarchar](max) NULL,
	[UserId] [int] NULL,
	[UserAccountId] [int] NULL,
	[Month] [int] NULL,
	[Year] [int] NULL,
 CONSTRAINT [PK_Expenses] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


