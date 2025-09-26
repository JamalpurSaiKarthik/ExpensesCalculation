using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace ExpensesCalculation.Models
{
    public class ExpensesCustomModel
    {
        public ExpensesCustomModel() { }

        // Model for Edit PopUp
        public ExpensesModel? ExpensesModel { get; set; }

        // Model for Master (Year, Month, Account, Category) data - dropdowns
        public OptionsModel? OptionsModel { get; set; }

        // List Model for Grid
        public List<ExpensesModel>? ExpensesListModel { get; set; }

        // To hold the total expense
        [Range(0, int.MaxValue, ErrorMessage = "Total expense must be non-negative.")]
        public int? TotalExpense { get; set; }
    }
}
