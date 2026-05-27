using System;
using System.Collections.Generic; // 用于 Dictionary
using MySqlConnector;

namespace PetManagerApp.DAL
{
    public class DashboardDAL
    {
        // 1. 获取本周总收入
        public decimal GetWeekIncome()
        {
            using (MySqlConnection conn = new MySqlConnection(DBHelper.connectionString))
            {
                conn.Open();

                // 如果没有数据，返回 0
                string sql = "SELECT IFNULL(SUM(Amount), 0) FROM BalanceLogs WHERE YEARWEEK(CreateTime, 1) = YEARWEEK(CURDATE(), 1)";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    // 获取单个统计结果
                    object result = cmd.ExecuteScalar();
                    return Convert.ToDecimal(result);
                }
            }
        }

        // 2. 获取本周总支出
        public decimal GetWeekExpense()
        {
            using (MySqlConnection conn = new MySqlConnection(DBHelper.connectionString))
            {
                conn.Open();

                string sql = "SELECT IFNULL(SUM(TotalCost), 0) FROM PurchaseOrders WHERE YEARWEEK(OrderDate, 1) = YEARWEEK(CURDATE(), 1)";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    object result = cmd.ExecuteScalar();
                    return Convert.ToDecimal(result);
                }
            }
        }

        // 3. 获取指定年份每月净利润
        public Dictionary<int, decimal> GetMonthlyProfits(int year)
        {
            Dictionary<int, decimal> profits = new Dictionary<int, decimal>();

            // 初始化 1~12 月为 0
            for (int i = 1; i <= 12; i++)
                profits[i] = 0;

            using (MySqlConnection conn = new MySqlConnection(DBHelper.connectionString))
            {
                string sql = @"
                    SELECT MonthIndex, SUM(MonthlyAmount) AS TotalProfit
                    FROM (
                        -- 收入（充值记录）
                        SELECT MONTH(CreateTime) AS MonthIndex, SUM(Amount) AS MonthlyAmount
                        FROM BalanceLogs
                        WHERE YEAR(CreateTime) = @Year AND LogType = '充值'
                        GROUP BY MONTH(CreateTime)

                        UNION ALL

                        -- 支出（采购记录，转为负数）
                        SELECT MONTH(OrderDate) AS MonthIndex, SUM(-TotalCost) AS MonthlyAmount
                        FROM PurchaseOrders
                        WHERE YEAR(OrderDate) = @Year
                        GROUP BY MONTH(OrderDate)
                    ) AS CombinedFinance
                    GROUP BY MonthIndex";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Year", year);
                    conn.Open();

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int month = Convert.ToInt32(reader["MonthIndex"]);
                            decimal profit = Convert.ToDecimal(reader["TotalProfit"]);

                            // 保存每个月的利润
                            profits[month] = profit;
                        }
                    }
                }
            }

            return profits;
        }
    }
}