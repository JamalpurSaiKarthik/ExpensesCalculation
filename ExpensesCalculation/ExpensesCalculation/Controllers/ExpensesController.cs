using ExpensesCalculation.Models;
using ExpensesCalculation.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ExpensesCalculation.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class ExpensesController : Controller
    {
        private readonly ILogger<ExpensesController> _logger;
        private readonly IExpensesService _expensesService;

        public ExpensesController(
            ILogger<ExpensesController> logger,
            IExpensesService expensesService)
        {
            _logger = logger;
            _expensesService = expensesService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                {
                    _logger.LogWarning("User not authenticated");
                    return RedirectToAction("Index", "Login");
                }

                var optionsModel = await _expensesService.GetOptionsModelAsync(userId);
                var model = new ExpensesCustomModel { OptionsModel = optionsModel };
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading expenses index");
                return RedirectToAction("Error", "Home", new { message = "Error loading expenses. Please try again." });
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

                var expenses = await _expensesService.GetExpensesAsync(
                    year, month, account, int.Parse(userId));

                return Json(new { 
                    data = expenses.ExpensesListModel,
                    totalExpense = expenses.TotalExpense
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving expenses list");
                return StatusCode(500, new { message = "An error occurred while retrieving expenses" });
            }
        }

        [HttpGet("edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var expense = await _expensesService.GetExpenseByIdAsync(id);
                if (expense == null)
                {
                    return NotFound(new { message = "Expense not found" });
                }

                if (expense.UserId != int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0"))
                {
                    return Forbid();
                }

                return Json(new { data = expense });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving expense for editing");
                return StatusCode(500, new { message = "Error retrieving expense details" });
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

                if (model.UserId != int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0"))
                {
                    return Forbid();
                }

                var result = await _expensesService.UpdateExpenseAsync(model);
                if (result)
                {
                    return Ok(new { message = "Expense updated successfully" });
                }
                
                return BadRequest(new { message = "Failed to update expense" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating expense");
                return StatusCode(500, new { message = "An error occurred while updating the expense" });
            }
        }

        [HttpPost("export")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExportToExcel()
        {
            try
            {
                var year = int.Parse(TempData.Peek("Year")?.ToString() ?? DateTime.Now.Year.ToString());
                var month = int.Parse(TempData.Peek("Month")?.ToString() ?? DateTime.Now.Month.ToString());
                var account = int.Parse(TempData.Peek("Account")?.ToString() ?? "0");
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                var excelContent = await _expensesService.ExportToExcelAsync(year, month, account, userId);

                return File(
                    excelContent,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"Expenses_{year}_{month}.xlsx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting expenses to Excel");
                return RedirectToAction("Error", "Home", new { message = "Error exporting expenses. Please try again." });
            }
        }
    }
}
