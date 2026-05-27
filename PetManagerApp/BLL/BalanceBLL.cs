using System;
using PetManagerApp.DAL;

namespace PetManagerApp.BLL
{
    public class BalanceBLL
    {
        private BalanceDAL dal = new BalanceDAL();

        // 核心处理逻辑：输入绝对金额，由 isRecharge 决定加钱还是扣钱
        public string Process(int memberId, decimal amount, bool isRecharge, string remark)
        {
            if (memberId <= 0) return "未指定会员！";
            if (amount <= 0) return "操作失败：金额必须大于 0！";

            // 如果是消费（扣费），就把金额变成负数，底层 SQL 的加法就会变成减法
            if (!isRecharge)
            {
                amount = -amount;
            }

            string logType = isRecharge ? "充值" : "消费";

            try
            {
                // 呼叫底层的“事务处理”方法
                bool success = dal.ProcessTransaction(memberId, amount, logType, remark);
                return success ? $"交易成功！已为您{logType} {Math.Abs(amount)} 元。" : "交易失败，请重试。";
            }
            catch (Exception ex)
            {
                // 如果底层抛出异常（比如断网回滚了），会在这里被捕获并提示
                return ex.Message;
            }
        }
    }
}