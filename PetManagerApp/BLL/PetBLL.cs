using System;
using System.Data;
using PetManagerApp.DAL;
using PetManagerApp.Models; // 引入 Pet 实体类

namespace PetManagerApp.BLL
{
    public class PetBLL
    {
        private PetDAL dal = new PetDAL();

        // 1. 获取所有宠物信息
        public DataTable GetAllPets()
        {
            return dal.GetAllPets();
        }

        // 2. 获取成长记录
        public DataTable GetGrowthRecords(int petId)
        {
            return dal.GetGrowthRecords(petId);
        }

        // 3. 新增宠物档案
        public string AddPet(Pet pet)
        {
            // 出生日期不能晚于当前日期
            if (pet.BirthDate > DateTime.Now)
            {
                return "建档失败：出生日期不能晚于今天！";
            }

            return dal.AddPet(pet);
        }

        // 4. 添加成长记录
        public bool AddGrowthRecord(int petId, DateTime recordDate, decimal weight, decimal length)
        {
            return dal.AddGrowthRecord(petId, recordDate, weight, length);
        }

        // 5. 修改宠物信息
        public string UpdatePet(Pet updatedPet)
        {
            // 1. 防止把名字改成了空
            if (string.IsNullOrWhiteSpace(updatedPet.PetName))
            {
                return "修改失败：宠物昵称不能为空！";
            }

            // 2. 调用 DAL 层去执行 SQL
            bool isSuccess = dal.UpdatePet(updatedPet);

            // 3. 返回最终结果给 UI 界面
            return isSuccess ? "宠物信息修改成功！" : "修改失败，请检查数据异常。";
        }

        // 6. 删除宠物档案
        public string DeletePet(int petId)
        {
            bool isSuccess = dal.DeletePet(petId);

            return isSuccess ? "宠物档案已删除" : "删除失败，请检查相关记录";
        }
    }
}