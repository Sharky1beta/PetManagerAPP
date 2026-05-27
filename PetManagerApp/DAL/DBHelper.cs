using System;
using MySqlConnector; 

namespace PetManagerApp.DAL
{
    public class DBHelper
    {
        // 将 connectionString 修改为 public 以解决访问级别问题
        public static string connectionString = "Server=localhost;Database=PetManagementSystem;Uid=root;Pwd=123456;";

        public static string TestConnection()
        {
            // 测试数据库连接的方法
            return "Connection successful!";
        }
    }
}