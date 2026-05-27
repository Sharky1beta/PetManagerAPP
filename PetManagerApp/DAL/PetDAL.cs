using System;
using System.Data;
using MySqlConnector;
using PetManagerApp.Models;

namespace PetManagerApp.DAL
{
    public class PetDAL
    {
        // 1. 获取所有宠物信息
        public DataTable GetAllPets()
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = new MySqlConnection(DBHelper.connectionString))
            {
                // 查询全部宠物信息，并按创建时间倒序排列
                string sql = "SELECT * FROM pets ORDER BY CreateTime DESC";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        // 2. 获取宠物成长记录
        public DataTable GetGrowthRecords(int petId)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = new MySqlConnection(DBHelper.connectionString))
            {
                string sql = "SELECT RecordDate, Weight, Length FROM GrowthRecords WHERE PetId = @PetId ORDER BY RecordDate ASC LIMIT 10";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@PetId", petId);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        // 3. 添加宠物档案
        public string AddPet(Pet pet)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(DBHelper.connectionString))
                {
                    string sql = @"
                INSERT INTO pets 
                (PetName, Species, Breed, BirthDate, Gender, CreateTime, OwnerName, Phone, MemberId) 
                VALUES 
                (@PetName, @Species, @Breed, @BirthDate, @Gender, @CreateTime, @OwnerName, @Phone, @MemberId)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        // 绑定参数，防止空值报错
                        cmd.Parameters.AddWithValue("@PetName", pet.PetName);
                        cmd.Parameters.AddWithValue("@Species", pet.Species ?? "");
                        cmd.Parameters.AddWithValue("@Breed", pet.Breed ?? "");
                        cmd.Parameters.AddWithValue("@BirthDate", pet.BirthDate);
                        cmd.Parameters.AddWithValue("@Gender", pet.Gender ?? "");
                        cmd.Parameters.AddWithValue("@CreateTime", DateTime.Now);
                        cmd.Parameters.AddWithValue("@OwnerName", pet.OwnerName ?? "");
                        cmd.Parameters.AddWithValue("@Phone", pet.Phone ?? "");
                        cmd.Parameters.AddWithValue("@MemberId", pet.MemberId);

                        conn.Open();
                        int rows = cmd.ExecuteNonQuery();
                        return rows > 0 ? "建档成功！" : "建档失败。";
                    }
                }
            }
            catch (Exception ex)
            {
                return "系统错误：" + ex.Message;
            }
        }

        // 4. 添加成长记录
        public bool AddGrowthRecord(int petId, DateTime recordDate, decimal weight, decimal length)
        {
            using (MySqlConnection conn = new MySqlConnection(DBHelper.connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO GrowthRecords (PetId, RecordDate, Weight, Length) VALUES (@PetId, @Date, @Weight, @Length)";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@PetId", petId);
                    cmd.Parameters.AddWithValue("@Date", recordDate.Date);
                    cmd.Parameters.AddWithValue("@Weight", weight);
                    cmd.Parameters.AddWithValue("@Length", length);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // 5. 删除宠物档案
        public bool DeletePet(int petId)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(DBHelper.connectionString))
                {
                    // 根据宠物 ID 删除对应记录
                    string sql = "DELETE FROM pets WHERE PetId = @PetId";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@PetId", petId);
                        conn.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        // 6. 修改宠物档案
        public bool UpdatePet(Pet pet)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(DBHelper.connectionString))
                {
                    // 编写 UPDATE 语句，根据 PetId 更新对应字段
                    string sql = @"
                UPDATE pets 
                SET PetName = @PetName, 
                    Species = @Species, 
                    Breed = @Breed, 
                    BirthDate = @BirthDate, 
                    Gender = @Gender, 
                    OwnerName = @OwnerName, 
                    Phone = @Phone
                WHERE PetId = @PetId";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@PetId", pet.PetId);
                        cmd.Parameters.AddWithValue("@PetName", pet.PetName);
                        cmd.Parameters.AddWithValue("@Species", pet.Species ?? "");
                        cmd.Parameters.AddWithValue("@Breed", pet.Breed ?? "");
                        cmd.Parameters.AddWithValue("@BirthDate", pet.BirthDate);
                        cmd.Parameters.AddWithValue("@Gender", pet.Gender ?? "");
                        cmd.Parameters.AddWithValue("@OwnerName", pet.OwnerName ?? "");
                        cmd.Parameters.AddWithValue("@Phone", pet.Phone ?? "");

                        conn.Open();
                        int rows = cmd.ExecuteNonQuery();
                        return rows > 0; // 如果受影响的行数大于0，说明修改成功
                    }
                }
            }
            catch (Exception ex)
            {
                // 实际开发中可以在这里记录日志，比如 Console.WriteLine(ex.Message);
                return false;
            }
        }
    }
}