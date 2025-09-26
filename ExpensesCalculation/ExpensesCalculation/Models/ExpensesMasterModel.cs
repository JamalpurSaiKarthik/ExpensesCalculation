namespace ExpensesCalculation.Models
{
    public class ExpensesMasterModel
    {
        public ExpensesMasterModel() { }
        public List<ExpensesModel>? ExpensesModel { get; set; }
        public OptionsModel? OptionsModel { get; set; }
        public int? TotalExpense { get; set; }
    }
}
