using ExpensesCalculation.DAL.Interfaces;
using ExpensesCalculation.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ExpensesCalculation.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IFileUploadDAL _fileUploadDAL;
        private readonly IExpensesDAL _expensesDAL;
        private readonly IUserDAL _userDAL;

        public HomeController(ILogger<HomeController> logger, IFileUploadDAL fileUploadDAL, IExpensesDAL expensesDAL, IUserDAL userDAL)
        {
            _logger = logger;
            _fileUploadDAL = fileUploadDAL;
            _expensesDAL = expensesDAL;
            _userDAL = userDAL;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var optionsModel = await GetOptionsModelAsync();
                return View(optionsModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading home index");
                return RedirectToAction("Error", new { message = "Error loading home page. Please try again." });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(OptionsModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var optionsModel = await GetOptionsModelAsync();
                    return View(optionsModel);
                }

                TempData["Year"] = model.Year;
                TempData["Month"] = model.Month;
                TempData["Account"] = model.Account;
                return RedirectToAction("Index", "Expenses");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing home index post");
                return RedirectToAction("Error", new { message = "Error processing request. Please try again." });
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
                    UserAccountList = await Task.Run(() => _userDAL.GetUserAccounts(int.Parse(userId)))
                };
                return model;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving options model");
                throw;
            }
        }

        [HttpGet("error")]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(string message = null)
        {
            ViewBag.ErrorMessage = message;
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}