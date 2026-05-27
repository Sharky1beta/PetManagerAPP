using System;
using PetManagerApp.DAL;
using PetManagerApp.Models;

namespace PetManagerApp.BLL
{
    public class EmployeeBLL
    {
        private EmployeeDAL dal = new EmployeeDAL();

        public Employee Login(string loginName, string password)
        {
            // 如果啥都没填，直接返回失败
            if (string.IsNullOrWhiteSpace(loginName) || string.IsNullOrWhiteSpace(password))
            {
                return null;
            }
            return dal.Login(loginName, password);
        }
        public string Register(string loginName, string password, string realName)
        {
            if (string.IsNullOrWhiteSpace(loginName) || string.IsNullOrWhiteSpace(password))
                return "工号（登录名）和密码都不能空着哦！";

            // 在这里默认新注册的都是“员工”角色
            bool isOk = dal.RegisterEmployee(loginName, password, realName, "员工");

            return isOk ? "新员工入职登记成功！✨" : "登记失败，请检查工号是否已存在。";
        }
    }
}