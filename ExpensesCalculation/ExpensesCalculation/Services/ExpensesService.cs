using ClosedXML.Excel;
using ExpensesCalculation.DAL.Interfaces;
using ExpensesCalculation.Models;
using ExpensesCalculation.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace ExpensesCalculation.Services
{
    public class ExpensesService : IExpensesService
    {
        private readonly IExpensesDAL _expensesDAL;
        private readonly IUserDAL _userDAL;
        private readonly IMemoryCache _cache;
        private readonly ILogger<ExpensesService> _logger;

        public ExpensesService(
            IExpensesDAL expensesDAL,
            IUserDAL userDAL,
            IMemoryCache cache,
            ILogger<ExpensesService> logger)
        {
            _expensesDAL = expensesDAL;
            _userDAL = userDAL;
            _cache = cache;
            _logger = logger;
        }

        public async Task<ExpensesCustomModel> GetExpensesAsync(int year, int month, int account, int userId)
        {
            var cacheKey = $"Expenses_{userId}_{year}_{month}_{account}";
            if (!_cache.TryGetValue(cacheKey, out ExpensesCustomModel expenses))
            {
                expenses = await _expensesDAL.GetExpensesAsync(year, month, account, userId);
                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(5))
                    .SetAbsoluteExpiration(TimeSpan.FromHours(1));
                _cache.Set(cacheKey, expenses, cacheOptions);
            }
            return expenses;
        }

        public async Task<ExpensesModel> GetExpenseByIdAsync(int id)
        {
            return await _expensesDAL.GetExpensesByIdAsync(id);
        }

        public async Task<bool> UpdateExpenseAsync(ExpensesModel model)
        {
            var result = await _expensesDAL.UpdateExpenseAsync(model);
            if (result)
            {
                var cacheKey = $"Expenses_{model.UserId}_{model.Year}_{model.Month}_{model.UserAccountId}";
                _cache.Remove(cacheKey);
            }
            return result;
        }

        public async Task<bool> AddCashExpenseAsync(ExpensesModel model)
        {
            var result = await _expensesDAL.AddCashExpenseAsync(model);
            if (result)
            {
                var cacheKey = $"Expenses_{model.UserId}_{model.Year}_{model.Month}_{model.UserAccountId}";
                _cache.Remove(cacheKey);
            }
            return result;
        }

        public async Task<OptionsModel> GetOptionsModelAsync(string userId)
        {
            var cacheKey = $"Options_{userId}";
            if (!_cache.TryGetValue(cacheKey, out OptionsModel model))
            {
                model = new OptionsModel
                {
                    YearList = await _userDAL.GetYearsAsync(),
                    MonthList = await _userDAL.GetMonthsAsync(),
                    UserAccountList = await _userDAL.GetUserAccountsAsync(int.Parse(userId)),
                    CategoryList = await _userDAL.GetCategoriesAsync()
                };
                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(10));
                _cache.Set(cacheKey, model, cacheOptions);
            }
            return model;
        }

        public async Task<byte[]> ExportToExcelAsync(int year, int month, int account, int userId)
        {
            var expenses = await GetExpensesAsync(year, month, account, userId);
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Expenses");
            var headers = new[] {
                "ValueDate", "TransactionDate", "ChequeNumber", "TransactionRemarks",
                "WithdrawlAmount", "DepositAmount", "Balance", "CategoryId",
                "CategoryName", "SubCategory", "Comments", "UserId",
                "UserAccountId", "Month", "Year", "IsActive"
            };
            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cell(1, i + 1).Value = headers[i];
            }
            var currentRow = 2;
            foreach (var exp in expenses.ExpensesListModel)
            {
                worksheet.Cell(currentRow, 1).Value = exp.ValueDate;
                worksheet.Cell(currentRow, 2).Value = exp.TransactionDate;
                worksheet.Cell(currentRow, 3).Value = exp.ChequeNumber;
                worksheet.Cell(currentRow, 4).Value = exp.TransactionRemarks;
                worksheet.Cell(currentRow, 5).Value = exp.WithdrawlAmount;
                worksheet.Cell(currentRow, 6).Value = exp.DepositAmount;
                worksheet.Cell(currentRow, 7).Value = exp.Balance;
                worksheet.Cell(currentRow, 8).Value = exp.CategoryId;
                worksheet.Cell(currentRow, 9).Value = exp.CategoryName;
                worksheet.Cell(currentRow, 10).Value = exp.SubCategory;
                worksheet.Cell(currentRow, 11).Value = exp.Comments;
                worksheet.Cell(currentRow, 12).Value = exp.UserId;
                worksheet.Cell(currentRow, 13).Value = exp.UserAccountId;
                worksheet.Cell(currentRow, 14).Value = exp.Month;
                worksheet.Cell(currentRow, 15).Value = exp.Year;
                worksheet.Cell(currentRow, 16).Value = exp.IsActive != null && exp.IsActive == true ? 1 : 0;
                currentRow++;
            }
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }
}