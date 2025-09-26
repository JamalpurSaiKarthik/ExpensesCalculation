using System.ComponentModel.DataAnnotations;

namespace ExpensesCalculation.Models
{
    public class FileUploadModel
    {
        [Required(ErrorMessage = "Please select year")]
        public string? Year { get; set; }
        
        [Required(ErrorMessage = "Please select month")]
        public string? Month { get; set; }

        [Required(ErrorMessage ="Please select account")]
        public string? Account { get; set; }

        [Required(ErrorMessage = "Please select a file.")]
        //[DataType(DataType.Upload)]
        public IFormFile? File { get; set; }
        public List<YearModel>? YearList { get; set; }
        public List<MonthModel>? MonthList { get; set; }
        public List<UserAccountModel>? UserAccountList { get; set; }
    }
}
