using ClosedXML.Excel;
using ExpensesCalculation.DAL.Interfaces;
using ExpensesCalculation.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Security.Claims;

namespace ExpensesCalculation.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class CategoryController : Controller
    {
        private readonly ILogger<CategoryController> _logger;
        private readonly ICategoryDAL _categoryDAL;
        private readonly IUserDAL _userDAL;

        public CategoryController(ILogger<CategoryController> logger, ICategoryDAL categoryDAL, IUserDAL userDAL)
        {
            _logger = logger;
            _categoryDAL = categoryDAL;
            _userDAL = userDAL;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var categories = await Task.Run(() => _userDAL.GetCategories());
                return View(categories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading category index");
                return RedirectToAction("Error", "Home", new { message = "Error loading categories. Please try again." });
            }
        }

        private async Task<OptionsModel> GetOptionsModelAsync()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                {
                    throw new UnauthorizedAccessException("User not authenticated");
                }

                var model = new OptionsModel
                {
                    YearList = await Task.Run(() => _userDAL.GetYears()),
                    MonthList = await Task.Run(() => _userDAL.GetMonths()),
                    UserAccountList = await Task.Run(() => _userDAL.GetUserAccounts(int.Parse(userId))),
                    CategoryList = await Task.Run(() => _userDAL.GetCategories())
                };
                return model;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving options model");
                throw;
            }
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search()
        {
            var optionsModel = await GetOptionsModelAsync();
            var model = new ExpensesCustomModel { OptionsModel = optionsModel };
            return View(model);
        }

        [HttpPost("search/list")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GetExpensesByCategory([FromBody] OptionsModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
                }

                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { message = "User not authenticated" });
                }

                if (!int.TryParse(model.Year, out int year) ||
                    !int.TryParse(model.Month, out int month) ||
                    !int.TryParse(model.Account, out int account) ||
                    !int.TryParse(model.Category, out int category))
                {
                    return BadRequest(new { message = "Invalid input parameters" });
                }

                var expenses = await Task.Run(() => _categoryDAL.GetExpensesByCategory(year, month, account, category, int.Parse(userId)));
                return Json(new { data = expenses });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving expenses by category");
                return StatusCode(500, new { message = "An error occurred while retrieving expenses by category" });
            }
        }

        [HttpGet("expenses")]
        public async Task<IActionResult> Expenses()
        {
            var optionsModel = await GetOptionsModelAsync();
            var model = new ExpensesCustomModel { OptionsModel = optionsModel };
            return View(model);
        }

        //[HttpPost("expenses/list")]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> GetExpensesCategoryWise([FromBody] OptionsModel model)
        //{
        //    try
        //    {
        //        if (!ModelState.IsValid)
        //        {
        //            return BadRequest(new { errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
        //        }

        //        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        //        if (string.IsNullOrEmpty(userId))
        //        {
        //            return Unauthorized(new { message = "User not authenticated" });
        //        }

        //        if (!int.TryParse(model.Year, out int year) ||
        //            !int.TryParse(model.Month, out int month) ||
        //            !int.TryParse(model.Account, out int account))
        //        {
        //            return BadRequest(new { message = "Invalid input parameters" });
        //        }

        //        int category = 0;
        //        if (!string.IsNullOrEmpty(model.Category) && int.TryParse(model.Category, out int catVal))
        //        {
        //            category = catVal;
        //        }

        //        var categoryExpenses = await Task.Run(() => _categoryDAL.GetExpenseCategoryWise(year, month, account, category, int.Parse(userId)));
        //        return Json(new { data = categoryExpenses });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error retrieving expenses category wise");
        //        return StatusCode(500, new { message = "An error occurred while retrieving expenses category wise" });
        //    }
        //}

        [HttpPost("GetExpensesCategoryWise")]
        public async Task<IActionResult> GetExpensesCategoryWise([FromBody] OptionsModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized();
                }

                var expenses = await _categoryDAL.GetExpensesByCategoryAsync(model, int.Parse(userId));
                return Json(new { Data = expenses });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting expenses by category");
                return StatusCode(500, "An error occurred while processing your request");
            }
        }



        [HttpPost("export")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExportToExcel()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var year = int.Parse(TempData.Peek("Year")?.ToString() ?? DateTime.Now.Year.ToString());
                var account = int.Parse(TempData.Peek("Account")?.ToString() ?? "0");
                var month = int.Parse(TempData.Peek("Month")?.ToString() ?? "0");
                var category = int.Parse(TempData.Peek("Category")?.ToString() ?? "0");

                var categoryExpenses = await Task.Run(() => _categoryDAL.GetExpenseCategoryWise(year, month, account, category, userId));

                using var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add("Expenses");
                worksheet.Cell(1, 1).Value = "Category";
                worksheet.Cell(1, 2).Value = "Expense";

                var currentRow = 2;
                foreach (var exp in categoryExpenses)
                {
                    worksheet.Cell(currentRow, 1).Value = exp.Category;
                    worksheet.Cell(currentRow, 2).Value = exp.Expense;
                    currentRow++;
                }

                using var stream = new MemoryStream();
                workbook.SaveAs(stream);
                var content = stream.ToArray();

                return File(
                    content,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "ExpensesByCategory.xlsx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting expenses by category to Excel");
                return RedirectToAction("Error", "Home", new { message = "Error exporting expenses by category. Please try again." });
            }
        }
    }
}
