using System;

namespace PetManagerApp.Models
{
    // 这个类就是对应数据库里的 Pets 表
    public class Pet
    {
        public int PetId { get; set; }          // 宠物编号
        public string PetName { get; set; }     // 宠物昵称
        public string Species { get; set; }     // 物种
        public string Breed { get; set; }       // 品种

        // DateTime? 后面的问号，代表这个时间可以为空 (因为有的主人可能不知道宠物的具体生日)
        public DateTime? BirthDate { get; set; }

        public string Gender { get; set; }      // 性别

        public DateTime CreateTime { get; set; } // 建档时间

        public string OwnerName { get; set; }   // 家长姓名
        public string Phone { get; set; }       // 联系电话
        public int MemberId { get; set; }
    }
}