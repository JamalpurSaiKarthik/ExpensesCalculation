using ExcelDataReader;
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
    public class FileUploadController : Controller
    {
        private readonly ILogger<FileUploadController> _logger;
        private readonly IFileUploadDAL _fileUploadDAL;
        private readonly IUserDAL _userDAL;

        public FileUploadController(ILogger<FileUploadController> logger, IFileUploadDAL fileUploadDAL, IUserDAL userDAL)
        {
            _logger = logger;
            _fileUploadDAL = fileUploadDAL;
            _userDAL = userDAL;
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
                TempData["UserId"] = userId;
                var model = await GetFileUploadModelAsync(int.Parse(userId));
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading file upload index");
                return RedirectToAction("Error", "Home", new { message = "Error loading file upload page. Please try again." });
            }
        }

        private async Task<FileUploadModel> GetFileUploadModelAsync(int userId)
        {
            var model = new FileUploadModel
            {
                YearList = await Task.Run(() => _userDAL.GetYears()),
                MonthList = await Task.Run(() => _userDAL.GetMonths()),
                UserAccountList = await Task.Run(() => _userDAL.GetUserAccounts(userId))
            };
            return model;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(FileUploadModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                var formFile = model.File;
                if (formFile == null || formFile.Length == 0)
                {
                    ModelState.AddModelError("", "Uploaded file is empty or null.");
                    return View(model);
                }

                using (var stream = formFile.OpenReadStream())
                {
                    IExcelDataReader reader;
                    var file = new FileInfo(formFile.FileName);

                    if (file.Extension.Equals(".xls"))
                    {
                        reader = ExcelDataReader.ExcelReaderFactory.CreateBinaryReader(stream);
                    }
                    else if (file.Extension.Equals(".xlsx"))
                    {
                        reader = ExcelDataReader.ExcelReaderFactory.CreateOpenXmlReader(stream);
                    }
                    else
                    {
                        ModelState.AddModelError("File", "This file format is not supported");
                        return View(model);
                    }

                    var conf = new ExcelDataSetConfiguration
                    {
                        ConfigureDataTable = _ => new ExcelDataTableConfiguration
                        {
                            UseHeaderRow = true
                        }
                    };

                    var dataSet = reader.AsDataSet(conf);
                    var dataTable = dataSet.Tables[0];
                    reader.Close();

                    var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                    // Add Columns with default values
                    dataTable.Columns.Add(new System.Data.DataColumn("CategoryId") { DefaultValue = null });
                    dataTable.Columns.Add(new System.Data.DataColumn("CategoryName") { DefaultValue = "" });
                    dataTable.Columns.Add(new System.Data.DataColumn("SubCategory") { DefaultValue = "" });
                    dataTable.Columns.Add(new System.Data.DataColumn("UserId") { DefaultValue = userId });
                    dataTable.Columns.Add(new System.Data.DataColumn("UserAccountId") { DefaultValue = model.Account });
                    dataTable.Columns.Add(new System.Data.DataColumn("Month") { DefaultValue = model.Month });
                    dataTable.Columns.Add(new System.Data.DataColumn("Year") { DefaultValue = model.Year });
                    dataTable.Columns.Add(new System.Data.DataColumn("CreatedDate") { DefaultValue = DateTime.Now });
                    dataTable.Columns.Add(new System.Data.DataColumn("ModifiedDate") { DefaultValue = null });
                    dataTable.Columns.Add(new System.Data.DataColumn("IsActive", typeof(System.Boolean)) { DefaultValue = 1 });

                    // Upload File Data
                    var isSuccess = await Task.Run(() => _fileUploadDAL.uploadFileData(dataTable));

                    var fileUploadModel = await GetFileUploadModelAsync(userId);

                    if (isSuccess)
                    {
                        ModelState.Remove("UploadError");
                        ModelState.AddModelError("SuccessMsg", "Data Saved Successfully.");
                        return View(fileUploadModel);
                    }
                    else
                    {
                        ModelState.Remove("SuccessMsg");
                        ModelState.AddModelError("UploadError", "Error in saving file data.");
                        return View(fileUploadModel);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading file");
                ModelState.AddModelError("UploadError", "Error uploading file. Please try again.");
                return View(model);
            }
        }
    }
}
