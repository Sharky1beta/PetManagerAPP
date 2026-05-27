using System;

namespace PetManagerApp.Models
{
    public class MedicalRecord
    {
        public int RecordId { get; set; }
        public int PetId { get; set; }
        public string RecordType { get; set; }
        public string Description { get; set; }
        public DateTime VisitDate { get; set; }
        public DateTime? NextReminderDate { get; set; }
    }
}