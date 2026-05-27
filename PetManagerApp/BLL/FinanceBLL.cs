using System;
using System.Data;
using PetManagerApp.DAL;

namespace PetManagerApp.BLL
{
    public class FinanceBLL
    {
        private FinanceDAL dal = new FinanceDAL();

        // 获取财务流水大表
        public DataTable GetFinancialFlow(DateTime startDate, DateTime endDate)
        {
            return dal.GetFinancialFlow(startDate, endDate);
        }
    }
}