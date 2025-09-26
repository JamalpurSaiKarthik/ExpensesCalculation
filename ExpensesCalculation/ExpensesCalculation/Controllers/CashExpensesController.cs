using ExpensesCalculation.DAL.Interfaces;
using ExpensesCalculation.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ExpensesCalculation.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class CashExpensesController : Controller
    {
        private readonly ILogger<CashExpensesController> _logger;
        private readonly IExpensesDAL _expensesDAL;
        private readonly IUserDAL _userDAL;

        public CashExpensesController(ILogger<CashExpensesController> logger, IExpensesDAL expensesDAL, IUserDAL userDAL)
        {
            _logger = logger;
            _expensesDAL = expensesDAL;
            _userDAL = userDAL;
        }

        private async Task<OptionsModel> GetOptionsModelAsync()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                throw new UnauthorizedAccessException("User not authenticated");
            }

            var years = await Task.Run(() => _userDAL.GetYears());
            var months = await Task.Run(() => _userDAL.GetMonths());
            var userAccounts = await Task.Run(() => _userDAL.GetUserAccounts(int.Parse(userId)));
            userAccounts = userAccounts.FindAll(u => u.AccountId == 3); // Only add Cash Account

            var model = new OptionsModel
            {
                YearList = years,
                MonthList = months,
                UserAccountList = userAccounts
            };
            return model;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var optionsModel = await GetOptionsModelAsync();
                var model = new ExpensesCustomModel { OptionsModel = optionsModel };
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading cash expenses index");
                return RedirectToAction("Error", "Home", new { message = "Error loading cash expenses. Please try again." });
            }
        }

        [HttpPost("list")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GetExpensesList([FromBody] OptionsModel model)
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
                    !int.TryParse(model.Account, out int account))
                {
                    return BadRequest(new { message = "Invalid input parameters" });
                }

                var ecmodel = await Task.Run(() => _expensesDAL.GetExpenses(year, month, account, int.Parse(userId)));
                return Json(new { data = ecmodel.ExpensesListModel, totalExpense = ecmodel.TotalExpense });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving cash expenses list");
                return StatusCode(500, new { message = "An error occurred while retrieving cash expenses" });
            }
        }

        [HttpPost("insert")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Insert([FromBody] ExpensesModel model)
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

                model.UserId = int.Parse(userId);
                model.Month = int.Parse(TempData.Peek("Month")?.ToString() ?? "0");
                model.Year = int.Parse(TempData.Peek("Year")?.ToString() ?? "0");
                model.UserAccountId = int.Parse(TempData.Peek("Account")?.ToString() ?? "0");

                var isInserted = await Task.Run(() => _expensesDAL.AddCashExpense(model));
                if (isInserted)
                {
                    return Ok(new { message = "Expense Details Saved" });
                }
                else
                {
                    return BadRequest(new { message = "Save Failed" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inserting cash expense");
                return StatusCode(500, new { message = "An error occurred while saving cash expense" });
            }
        }

        [HttpGet("edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var expense = await Task.Run(() => _expensesDAL.GetExpensesById(id));
                if (expense == null)
                {
                    return NotFound(new { message = "Expense not found" });
                }

                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (expense.UserId != int.Parse(userId ?? "0"))
                {
                    return Forbid();
                }

                return Json(new { data = expense });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving cash expense for editing");
                return StatusCode(500, new { message = "Error retrieving cash expense details" });
            }
        }

        [HttpPost("update")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update([FromBody] ExpensesModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
                }

                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (model.UserId != int.Parse(userId ?? "0"))
                {
                    return Forbid();
                }

                var isSuccess = await Task.Run(() => _expensesDAL.UpdateExpense(model));
                if (isSuccess)
                {
                    return Ok(new { message = "Updated Successfully" });
                }
                else
                {
                    return BadRequest(new { message = "Updation failed" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating cash expense");
                return StatusCode(500, new { message = "An error occurred while updating cash expense" });
            }
        }
    }
}
