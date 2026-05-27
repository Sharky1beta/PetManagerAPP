using System;
using MySqlConnector;
using PetManagerApp.Models;

namespace PetManagerApp.DAL
{
    public class BalanceDAL
    {
        // 处理资金变动（充值或消费）
        // memberId：会员编号
        // amount：金额（正数为充值，负数为消费）
        // logType：类型（充值/消费）
        // remark：备注
        public bool ProcessTransaction(int memberId, decimal amount, string logType, string remark)
        {
            using (MySqlConnection conn = new MySqlConnection(DBHelper.connectionString))
            {
                conn.Open();

                // 开启事务
                using (MySqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. 更新会员余额
                        string sqlUpdate = "UPDATE Members SET Balance = Balance + @Amount WHERE MemberId = @MemberId";
                        using (MySqlCommand cmd1 = new MySqlCommand(sqlUpdate, conn, trans))
                        {
                            cmd1.Parameters.AddWithValue("@Amount", amount);
                            cmd1.Parameters.AddWithValue("@MemberId", memberId);
                            cmd1.ExecuteNonQuery();
                        }

                        // 2. 写入余额流水记录
                        string sqlInsert = "INSERT INTO BalanceLogs (MemberId, Amount, LogType, Remark, CreateTime, CreatedByEmployeeId) " +
                                           "VALUES (@MemberId, @Amount, @LogType, @Remark, @Time, @EmpId)";

                        using (MySqlCommand cmd2 = new MySqlCommand(sqlInsert, conn, trans))
                        {
                            cmd2.Parameters.AddWithValue("@MemberId", memberId);
                            cmd2.Parameters.AddWithValue("@Amount", amount);
                            cmd2.Parameters.AddWithValue("@LogType", logType);
                            cmd2.Parameters.AddWithValue("@Remark", remark ?? "");
                            cmd2.Parameters.AddWithValue("@Time", DateTime.Now);

                            // 记录操作员工编号
                            cmd2.Parameters.AddWithValue("@EmpId", UserSession.CurrentEmployeeId);

                            cmd2.ExecuteNonQuery();
                        }

                        // 提交事务
                        trans.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        // 回滚事务
                        trans.Rollback();
                        throw new Exception("交易失败，数据已回滚：" + ex.Message);
                    }
                }
            }
        }
    }
}