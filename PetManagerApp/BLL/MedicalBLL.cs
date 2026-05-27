using System;
using System.Data;
using PetManagerApp.DAL;

namespace PetManagerApp.BLL
{
    public class MedicalBLL
    {
        private MedicalDAL dal = new MedicalDAL();

        public DataTable GetMedicalRecords(int petId)
        {
            return dal.GetMedicalRecords(petId);
        }

        // 供界面调用的新增病历方法
        public bool AddMedicalRecord(int petId, DateTime recordDate, string symptom, string diagnosis, string treatment)
        {
            return dal.AddMedicalRecord(petId, recordDate, symptom, diagnosis, treatment);
        }
    }
}
//using System;
//using System.Collections.Generic;
//using PetManagerApp.DAL;
//using PetManagerApp.Models;
//using System.Data;

//namespace PetManagerApp.BLL
//{
//    public class MedicalBLL
//    {
//        private MedicalDAL dal = new MedicalDAL();

//        // 获取某只宠物的所有历史记录
//        public List<MedicalRecord> GetRecordsByPetId(int petId)
//        {
//            if (petId <= 0) return new List<MedicalRecord>();
//            return dal.GetRecordsByPetId(petId);
//        }

//        // 添加新记录
//        public string AddRecord(MedicalRecord record)
//        {
//            if (record.PetId <= 0) return "未指定宠物！";
//            if (string.IsNullOrWhiteSpace(record.RecordType)) return "请选择记录类型（如疫苗、驱虫等）！";

//            // 逻辑防呆：如果设置了提醒时间，提醒时间不能早于就诊时间
//            if (record.NextReminderDate.HasValue && record.NextReminderDate.Value <= record.VisitDate)
//            {
//                return "下次提醒时间不能早于或等于就诊时间！";
//            }

//            bool isSuccess = dal.AddRecord(record);
//            return isSuccess ? "添加记录成功！" : "添加失败，请重试。";
//        }
//        // 获取近期提醒名单（默认查未来 7 天的）
//        public System.Data.DataTable GetUpcomingReminders(int days = 7)
//        {
//            return dal.GetUpcomingReminders(days);
//        }
//    }
//}
