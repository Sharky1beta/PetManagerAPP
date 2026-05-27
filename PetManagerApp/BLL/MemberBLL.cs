using System;
using System.Collections.Generic;
using PetManagerApp.Models;
using PetManagerApp.DAL;

namespace PetManagerApp.BLL
{
    public class MemberBLL
    {
        private MemberDAL dal = new MemberDAL();

        public List<Member> GetAllMembers()
        {
            return dal.GetAllMembers();
        }

        public string AddMember(Member member)
        {
            if (string.IsNullOrWhiteSpace(member.RealName) || string.IsNullOrWhiteSpace(member.Phone))
            {
                return "操作失败：姓名和手机号都必须填写！";
            }

            // 手机号长度不对（这里只是简单示范，实际可做正则校验）
            if (member.Phone.Length < 8)
            {
                return "操作失败：请输入正确的手机号码！";
            }

            try
            {
                bool isSuccess = dal.AddMember(member);
                return isSuccess ? "恭喜，新会员开卡成功！" : "系统繁忙，开卡失败。";
            }
            catch (Exception ex)
            {
                // 如果手机号在数据库里重复了，MySQL 会报错（因为我们建表时设置了 UNIQUE）
                if (ex.Message.Contains("Duplicate entry"))
                {
                    return "操作失败：该手机号已经注册过会员了！";
                }
                return "系统异常：" + ex.Message;
            }
        }

        public string UpdateMember(Member member)
        {
            if (member.MemberId <= 0) return "请先选择要修改的会员！";
            if (string.IsNullOrWhiteSpace(member.RealName)) return "姓名不能为空！";

            bool isSuccess = dal.UpdateMember(member);
            return isSuccess ? "会员资料更新成功！" : "更新失败。";
        }

        public string DeleteMember(int memberId)
        {
            return dal.DeleteMember(memberId) ? "会员已彻底删除！" : "删除失败。";
        }

        public Member GetMemberByPhone(string phone)
        {
            return dal.GetMemberByPhone(phone);
        }
    }
}