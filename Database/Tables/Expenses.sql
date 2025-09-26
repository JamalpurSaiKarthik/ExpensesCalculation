USE [ExpensesCalc]
GO

/****** Object:  Table [dbo].[Expenses]    Script Date: 13-02-2024 13:00:49 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

DROP TABLE IF EXISTS [dbo].[Expenses] 
GO

CREATE TABLE [dbo].[Expenses](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ValueDate] [nvarchar](200) NULL,
	[TransactionDate] [nvarchar](200) NULL,
	[ChequeNumber] [nvarchar](200) NULL,
	[TransactionRemarks] [nvarchar](max) NULL,
	[WithdrawlAmount] [int] NULL,
	[DepositAmount] [int] NULL,
	[Balance] [int] NULL,
	[CategoryId] [int] NULL,
	[CategoryName] [nvarchar](200) NULL,
	[SubCategory] [nvarchar](200) NULL,
	[Comments] [nvarchar](max) NULL,
	[UserId] [int] NULL,
	[UserAccountId] [int] NULL,
	[Month] [int] NULL,
	[Year] [int] NULL,
	[IsActive] [bit] NULL,
	[CreatedDate] [datetime] NULL,
	[ModifiedDate] [datetime] NULL
 CONSTRAINT [PK_Expenses] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


