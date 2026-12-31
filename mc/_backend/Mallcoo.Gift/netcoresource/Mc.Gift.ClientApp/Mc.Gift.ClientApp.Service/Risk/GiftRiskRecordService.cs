using System;
using System.Threading.Tasks;
using Mc.Gift.Entity;
using Mc.Gift.Repository;
using NLog;

namespace Mc.Gift.ClientApp.Service.Risk
{
    public class GiftRiskRecordService
    {
        private static readonly Logger Log = LogManager.GetCurrentClassLogger();
        private readonly GiftRiskRecordRepo records;
        public GiftRiskRecordService(GiftRiskRecordRepo records)
        {
            this.records = records;
        }

        public Task AssociateOrderAsync(GiftOrder order) => UpdateAsync(order, "关联订单", () => records.AssociateOrderAsync(order.RiskEventID, order.ID, order.OrderNo));
        public Task SetPaidBonusAsync(GiftOrder order)
        {
            return order.RealFee > 0 ? UpdateAsync(order, "实付积分", () => records.SetPaidBonusAsync(order.RiskEventID, (decimal)order.RealFee)) : Task.CompletedTask;
        }

        public Task SetPaidMoneyAsync(GiftOrder order, double amount)
        {
            return amount > 0 ? UpdateAsync(order, "实付金额", () => records.SetPaidMoneyAsync(order.RiskEventID, (decimal)amount)) : Task.CompletedTask;
        }

        private async Task UpdateAsync(GiftOrder order, string operation, Func<Task<bool>> update)
        {
            if (string.IsNullOrEmpty(order.RiskEventID))
            {
                return;
            }

            try
            {
                if (await update())
                {
                    Log.Info("风控记录更新 eventID={0} orderID={1} operation={2}", order.RiskEventID, order.ID, operation);
                }
                else
                {
                    Log.Warn("风控记录未匹配 eventID={0} orderID={1} operation={2}", order.RiskEventID, order.ID, operation);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "风控记录更新失败 eventID={0} orderID={1} operation={2}", order.RiskEventID, order.ID, operation);
            }
        }
    }
}
