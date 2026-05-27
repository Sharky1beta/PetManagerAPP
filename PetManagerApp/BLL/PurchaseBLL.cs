using System;
using System.Collections.Generic;
using PetManagerApp.DAL;
using PetManagerApp.Models;

namespace PetManagerApp.BLL
{
    public class PurchaseBLL
    {
        private PurchaseDAL dal = new PurchaseDAL();

        // 获取所有采购历史
        public List<PurchaseOrder> GetAllOrders()
        {
            return dal.GetAllOrders();
        }

        // 添加新采购账单
        public string AddPurchaseOrder(PurchaseOrder order)
        {
            // 严谨校验
            if (string.IsNullOrWhiteSpace(order.Platform)) return "请选择采购平台！";
            if (string.IsNullOrWhiteSpace(order.ItemName)) return "请输入商品名称！";
            if (order.Quantity <= 0) return "采购数量至少为 1！";
            if (order.TotalCost <= 0) return "花费金额必须大于 0！";

            bool isSuccess = dal.AddPurchaseOrder(order);
            return isSuccess ? "账单记录成功！" : "记录失败，请重试数据库连接。";
        }
    }
}