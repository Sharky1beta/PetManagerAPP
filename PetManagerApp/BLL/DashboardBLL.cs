using System;
using System.Collections.Generic;
using PetManagerApp.DAL;

namespace PetManagerApp.BLL
{
    public class DashboardBLL
    {
        private DashboardDAL dal = new DashboardDAL();

        // 获取本周收入
        public decimal GetWeekIncome()
        {
            return dal.GetWeekIncome();
        }

        // 获取本周支出
        public decimal GetWeekExpense()
        {
            return dal.GetWeekExpense();
        }

        public Dictionary<int, decimal> GetMonthlyProfits(int year)
        {
            // 调用 DAL 层去查数据
            return dal.GetMonthlyProfits(year);
        }
    }
}