using System;
using System.Data;
using MySqlConnector;

namespace PetManagerApp.DAL
{
    public class FeedingDAL
    {
        // 1. 获取某只宠物的喂养历史 (按时间倒序，最新的在最上面)
        public DataTable GetFeedingRecords(int petId)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = new MySqlConnection(DBHelper.connectionString))
            {
                string sql = "SELECT RecordId, PetId, FeedTime AS '喂食时间', FoodType AS '食物/品牌', Amount AS '分量', Reaction AS '宠物反应' FROM FeedingRecords WHERE PetId = @PetId ORDER BY FeedTime DESC";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@PetId", petId);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        // 2. 添加一条喂养记录
        public bool AddFeedingRecord(int petId, DateTime feedTime, string foodType, string amount, string reaction)
        {
            using (MySqlConnection conn = new MySqlConnection(DBHelper.connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO FeedingRecords (PetId, FeedTime, FoodType, Amount, Reaction) VALUES (@PetId, @Time, @Food, @Amount, @Reaction)";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@PetId", petId);
                    cmd.Parameters.AddWithValue("@Time", feedTime); // 这里包含具体到几点几分
                    cmd.Parameters.AddWithValue("@Food", foodType);
                    cmd.Parameters.AddWithValue("@Amount", amount);
                    cmd.Parameters.AddWithValue("@Reaction", reaction);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}