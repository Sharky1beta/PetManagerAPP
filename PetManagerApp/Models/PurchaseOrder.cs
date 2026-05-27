using System;

public class PurchaseOrder
{
    public int OrderId { get; set; }
    // 新增：平台订单号
    public string PlatformOrderId { get; set; }
    public string Platform { get; set; }
    public string ItemName { get; set; }
    public int Quantity { get; set; }
    public decimal TotalCost { get; set; }
    public string OrderStatus { get; set; }
    public DateTime OrderDate { get; set; }
    public string Remark { get; set; }
}