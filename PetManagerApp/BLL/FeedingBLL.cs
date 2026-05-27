using System;
using System.Data;
using PetManagerApp.DAL;

namespace PetManagerApp.BLL
{
    public class FeedingBLL
    {
        private FeedingDAL dal = new FeedingDAL();
        public DataTable GetFeedingRecords(int petId) { return dal.GetFeedingRecords(petId); }
        public bool AddFeedingRecord(int petId, DateTime feedTime, string foodType, string amount, string reaction)
        {
            return dal.AddFeedingRecord(petId, feedTime, foodType, amount, reaction);
        }
    }
}