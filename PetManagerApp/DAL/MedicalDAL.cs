using System;
using System.Data;
using MySqlConnector;

namespace PetManagerApp.DAL
{
    public class MedicalDAL
    {
        // 1. 获取某只宠物的医疗/体检历史 (按时间倒序)
        public DataTable GetMedicalRecords(int petId)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = new MySqlConnection(DBHelper.connectionString))
            {
                string sql = "SELECT RecordId, PetId, RecordDate AS '就诊日期', Symptom AS '症状/项目', Diagnosis AS '诊断结果', Treatment AS '处方/建议' FROM MedicalRecords WHERE PetId = @PetId ORDER BY RecordDate DESC";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@PetId", petId);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        //// 2. 🌟 获取近期提醒 (7天内需要疫苗或体检的宠物)
        //public DataTable GetUpcomingReminders()
        //{
        //    DataTable dt = new DataTable();
        //    using (MySqlConnection conn = new MySqlConnection(DBHelper.connectionString))
        //    {
        //        // 用极其优雅的 SQL 查出未来 7 天内有安排的宠物
        //        string sql = @"
        //            SELECT PetName AS '宠物昵称', 
        //                   NextVaccineDate AS '疫苗到期日', 
        //                   NextCheckupDate AS '体检到期日' 
        //            FROM Pets 
        //            WHERE (NextVaccineDate BETWEEN CURDATE() AND DATE_ADD(CURDATE(), INTERVAL 7 DAY))
        //               OR (NextCheckupDate BETWEEN CURDATE() AND DATE_ADD(CURDATE(), INTERVAL 7 DAY))";
        //        using (MySqlCommand cmd = new MySqlCommand(sql, conn))
        //        {
        //            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
        //            adapter.Fill(dt);
        //        }
        //    }
        //    return dt;
        //}

        // 3. 录入新的病历记录
        public bool AddMedicalRecord(int petId, DateTime recordDate, string symptom, string diagnosis, string treatment)
        {
            using (MySqlConnection conn = new MySqlConnection(DBHelper.connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO MedicalRecords (PetId, RecordDate, Symptom, Diagnosis, Treatment) VALUES (@PetId, @Date, @Symptom, @Diagnosis, @Treatment)";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@PetId", petId);
                    cmd.Parameters.AddWithValue("@Date", recordDate);
                    cmd.Parameters.AddWithValue("@Symptom", symptom);
                    cmd.Parameters.AddWithValue("@Diagnosis", diagnosis);
                    cmd.Parameters.AddWithValue("@Treatment", treatment);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
