select * from dbo.Expenses  --170
--select * from dbo.Category

--Alter table dbo.Expenses ADD IsActive bit

--Update dbo.Expenses set IsActive = 1
--Update dbo.Expenses set IsActive = 0 where Id IN (1,2,4,17,59,71,78,82,169)
--Update dbo.Expenses set WithdrawlAmount = 3000 where Id IN (16)

select SUM(WithdrawlAmount) As Expenses from dbo.Expenses where IsActive = 1 AND (CategoryId <> 20 OR CategoryName <> 'Loan')
--declare loanAmt 
--set loanAmt = (select WithdrawlAmount from dbo.Expenses where IsActive = 1 AND CategoryId = 20 AND CategoryName = 'Loan')
--138460 - 33201 = 1,05,259

select SUM(EX.WithdrawlAmount) As Expenses, EX.CategoryId AS CategoryId, EX.CategoryName AS Name
from dbo.Expenses EX where IsActive = 1 AND EX.CategoryId IS NOT NULL AND EX.CategoryId > 0
group by EX.CategoryId, EX.CategoryName
order by EX.CategoryId asc

select SUM(EX.WithdrawlAmount) As Expenses, EX.CategoryId AS CategoryId, EX.CategoryName AS Name, EX.SubCategory AS SubCategory
from dbo.Expenses EX where IsActive = 1 AND EX.CategoryId IS NOT NULL AND EX.CategoryId > 0
group by EX.CategoryId, EX.CategoryName, EX.SubCategory
order by EX.CategoryId asc