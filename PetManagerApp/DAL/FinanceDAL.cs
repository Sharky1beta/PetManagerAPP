using System;
using System.Data;
using MySqlConnector;

namespace PetManagerApp.DAL
{
    public class FinanceDAL
    {
        // 获取指定时间段内的统一财务流水
        public DataTable GetFinancialFlow(DateTime startDate, DateTime endDate)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = new MySqlConnection(DBHelper.connectionString))
            {
                conn.Open();
                // UNION ALL 把上下两段截然不同的查询结果，硬生生拼成一张表
                string sql = @"
                    -- 第一部分：查收入 (从余额流水表里捞，只要金额大于0的充值)
                    SELECT 
                        CreateTime AS '交易时间',
                        '收入' AS '收支类型',
                        CONCAT('会员', LogType) AS '业务明细',
                        Amount AS '交易金额',
                        Remark AS '备注说明'
                    FROM BalanceLogs
                    WHERE CreateTime BETWEEN @StartDate AND @EndDate AND Amount > 0

                    UNION ALL

                    -- 第二部分：查支出 (从采购订单表里捞)
                    SELECT 
                        OrderDate AS '交易时间',
                        '支出' AS '收支类型',
                        CONCAT('进货采购：', ItemName) AS '业务明细',
                        (TotalCost * -1) AS '交易金额', -- 乘以 -1 变成负数，看起来更直观
                        Remark AS '备注说明'
                    FROM PurchaseOrders
                    WHERE OrderDate BETWEEN @StartDate AND @EndDate
                    
                    -- 最后，把拼好的大表按时间倒序排列 (最新的账在最上面)
                    ORDER BY 交易时间 DESC";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    // 把界面的时间传给 SQL（EndDate 加了一天，为了包含选中当天的 23:59:59）
                    cmd.Parameters.AddWithValue("@StartDate", startDate.Date);
                    cmd.Parameters.AddWithValue("@EndDate", endDate.Date.AddDays(1));

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            return dt;
        }
    }
}