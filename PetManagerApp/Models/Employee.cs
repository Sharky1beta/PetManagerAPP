using System;

namespace PetManagerApp.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string LoginName { get; set; }
        public string Password { get; set; }
        public string RealName { get; set; }
        public string Role { get; set; }
    }
}