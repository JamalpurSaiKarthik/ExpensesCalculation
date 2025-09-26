using System.Data;

namespace ExpensesCalculation.DAL.Interfaces
{
    public interface IFileUploadDAL
    {
        public bool uploadFileData(DataTable dt);
    }
}
