using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;
using PetManagerApp.Models;

namespace PetManagerApp.DAL
{
    public class MemberDAL
    {
        // 1. 获取所有会员列表 (查)
        public List<Member> GetAllMembers()
        {
            List<Member> list = new List<Member>();
            using (MySqlConnection conn = new MySqlConnection(DBHelper.connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Members ORDER BY RegisterTime DESC";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Member m = new Member();
                            m.MemberId = Convert.ToInt32(reader["MemberId"]);
                            m.RealName = reader["RealName"].ToString();
                            m.Phone = reader["Phone"].ToString();
                            m.Balance = Convert.ToDecimal(reader["Balance"]);
                            m.RegisterTime = Convert.ToDateTime(reader["RegisterTime"]);
                            list.Add(m);
                        }
                    }
                }
            }
            return list;
        }

        // 2. 添加会员 (增)
        public bool AddMember(Member member)
        {
            using (MySqlConnection conn = new MySqlConnection(DBHelper.connectionString))
            {
                conn.Open();
                
                string sql = "INSERT INTO Members (RealName, Phone, Balance, RegisterTime, CreatedByEmployeeId) " +
                             "VALUES (@Name, @Phone, @Balance, @Time, @EmpId)";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", member.RealName);
                    cmd.Parameters.AddWithValue("@Phone", member.Phone);
                    cmd.Parameters.AddWithValue("@Balance", member.Balance);
                    cmd.Parameters.AddWithValue("@Time", DateTime.Now);

                    // 🔴 核心追踪代码
                    cmd.Parameters.AddWithValue("@EmpId", UserSession.CurrentEmployeeId);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // 3. 修改会员 (改)
        public bool UpdateMember(Member member)
        {
            using (MySqlConnection conn = new MySqlConnection(DBHelper.connectionString))
            {
                conn.Open();
                string sql = "UPDATE Members SET RealName=@Name, Phone=@Phone, Balance=@Balance WHERE MemberId=@Id";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", member.RealName);
                    cmd.Parameters.AddWithValue("@Phone", member.Phone);
                    cmd.Parameters.AddWithValue("@Balance", member.Balance);
                    cmd.Parameters.AddWithValue("@Id", member.MemberId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // 4. 删除会员 (删)
        public bool DeleteMember(int memberId)
        {
            using (MySqlConnection conn = new MySqlConnection(DBHelper.connectionString))
            {
                conn.Open();
                string sql = "DELETE FROM Members WHERE MemberId=@Id";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", memberId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // 根据手机号查找会员
        public Member GetMemberByPhone(string phone)
        {
            using (MySqlConnection conn = new MySqlConnection(DBHelper.connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Members WHERE Phone = @Phone";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Member m = new Member();
                            m.MemberId = Convert.ToInt32(reader["MemberId"]);
                            m.RealName = reader["RealName"].ToString();
                            m.Phone = reader["Phone"].ToString();
                            m.Balance = Convert.ToDecimal(reader["Balance"]);
                            return m; // 找到了，把会员资料交出去
                        }
                    }
                }
            }
            return null; // 没找到，返回空
        }
    }
}