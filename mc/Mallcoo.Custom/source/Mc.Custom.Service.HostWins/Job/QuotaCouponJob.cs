using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.MP.Repository.Lease;
using Mc.Custom.Enum.Lease;
using Mc.Custom.Entity.Lease;
using MongoDB.Repository;
using Mc.PayCenter.Protocol;
using Mc.Custom.MP.Repository;
using Mc.Custom.Enum.Deposit;
using Mc.Custom.Entity.Deposit;

namespace Mc.Custom.Service.HostWins.Job
{
    public class QuotaCouponJob : IJob
    {
        //private string updator = "定制站点服务";
        //private long updatorID = 0;
        XYTGHGiftCouponQuotaRepository quotaRepository => RepositoryContainer.Resolve<XYTGHGiftCouponQuotaRepository>();
        public void Execute(IJobExecutionContext context)
        {
            Action ac = async () =>
            {
                try
                {
                    await ExecuteAsync(context);
                }
                catch (Exception ex)
                {
                    Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
                }
            };
            ac.Invoke();
        }

        private async Task ExecuteAsync(IJobExecutionContext context)
        {
            await UpdateReceivedCount();
        }

        private async Task UpdateReceivedCount()
        {
            var tagTime = DateTime.Now.AddMinutes(-15);
            var orders = await quotaRepository.GetListAsync(o => o.MallID > 0 && o.RewardCount > 0 && !o.IsDel);
            foreach (var order in orders)
            {
                order.ReceivedCount = 0;//每月限额 领取数量 更新
                await quotaRepository.FindOneAndUpdateAsync(XYTGHGiftCouponQuotaRepository.Filter.Where(o => o.ID == order.ID), order);
            }
        }
    }
}
