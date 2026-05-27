using System;
using MySqlConnector;
using PetManagerApp.Models;

namespace PetManagerApp.DAL
{
    public class EmployeeDAL
    {
        // 登录核对方法
        public Employee Login(string loginName, string password)
        {
            using (MySqlConnection conn = new MySqlConnection(DBHelper.connectionString))
            {
                conn.Open();
                // 去数据库查有没有这个账号和密码
                string sql = "SELECT * FROM Employees WHERE LoginName=@LoginName AND Password=@Password";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@LoginName", loginName);
                    cmd.Parameters.AddWithValue("@Password", password);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read()) // 如果查到了（读取到了一行）
                        {
                            Employee emp = new Employee();
                            emp.EmployeeId = Convert.ToInt32(reader["EmployeeId"]);
                            emp.LoginName = reader["LoginName"].ToString();
                            emp.Password = reader["Password"].ToString();
                            emp.RealName = reader["RealName"].ToString();
                            emp.Role = reader["Role"].ToString();
                            return emp; // 把查到的员工资料交出去
                        }
                    }
                }
            }
            return null; // 没查到就返回空（说明密码错了或没这人）
        }

        public bool RegisterEmployee(string loginName, string password, string realName, string role = "员工")
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(DBHelper.connectionString))
                {
                    string sql = @"INSERT INTO employees (LoginName, Password, RealName, Role) 
                           VALUES (@LoginName, @Password, @RealName, @Role)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@LoginName", loginName);
                        cmd.Parameters.AddWithValue("@Password", password);
                        cmd.Parameters.AddWithValue("@RealName", realName);
                        cmd.Parameters.AddWithValue("@Role", role); // 默认给“员工”权限

                        conn.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                // 报错时，方便调试
                Console.WriteLine("注册失败：" + ex.Message);
                return false;
            }
        }
    }
}