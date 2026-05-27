using System;
using System.Collections.Generic;
using MySqlConnector;
using PetManagerApp.Models;

namespace PetManagerApp.DAL
{
    public class PurchaseDAL
    {
        // 记账：新增一条采购记录
        public bool AddPurchaseOrder(PurchaseOrder order)
        {
            using (MySqlConnection conn = new MySqlConnection(DBHelper.connectionString))
            {
                conn.Open();
                
                string sql = "INSERT INTO PurchaseOrders (PlatformOrderId, Platform, ItemName, Quantity, TotalCost, OrderStatus, OrderDate, Remark, CreatedByEmployeeId) " +
                             "VALUES (@POrderId, @Platform, @ItemName, @Quantity, @TotalCost, @Status, @OrderDate, @Remark, @EmpId)";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@POrderId", order.PlatformOrderId ?? "");
                    cmd.Parameters.AddWithValue("@Platform", order.Platform);
                    cmd.Parameters.AddWithValue("@ItemName", order.ItemName);
                    cmd.Parameters.AddWithValue("@Quantity", order.Quantity);
                    cmd.Parameters.AddWithValue("@TotalCost", order.TotalCost);
                    cmd.Parameters.AddWithValue("@Status", order.OrderStatus ?? "已下单");
                    cmd.Parameters.AddWithValue("@OrderDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@Remark", order.Remark ?? "");

                    // 🔴 核心追踪代码
                    cmd.Parameters.AddWithValue("@EmpId", UserSession.CurrentEmployeeId);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // 2. 查账：获取所有采购历史记录，按时间倒序（最新的在最上面）
        public List<PurchaseOrder> GetAllOrders()
        {
            List<PurchaseOrder> list = new List<PurchaseOrder>();
            using (MySqlConnection conn = new MySqlConnection(DBHelper.connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM PurchaseOrders ORDER BY OrderDate DESC";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            PurchaseOrder o = new PurchaseOrder();
                            o.OrderId = Convert.ToInt32(reader["OrderId"]);
                            o.Platform = reader["Platform"].ToString();
                            o.ItemName = reader["ItemName"].ToString();
                            o.Quantity = Convert.ToInt32(reader["Quantity"]);
                            o.TotalCost = Convert.ToDecimal(reader["TotalCost"]);
                            o.OrderStatus = reader["OrderStatus"].ToString();
                            o.OrderDate = Convert.ToDateTime(reader["OrderDate"]);
                            o.Remark = reader["Remark"].ToString();
                            // 在 while 循环读取数据时增加：
                            o.PlatformOrderId = reader["PlatformOrderId"].ToString();
                            list.Add(o);
                        }
                    }
                }
            }
            return list;
        }
    }
}