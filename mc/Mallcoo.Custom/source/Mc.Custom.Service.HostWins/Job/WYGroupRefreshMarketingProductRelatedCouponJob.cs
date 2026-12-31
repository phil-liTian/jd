using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.XC;
using Mc.Custom.Service.HostWins.Job.Service;
using MongoDB.Driver;
using MongoDB.Repository;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Service.HostWins.Job
{
    [DisallowConcurrentExecution]
    public class WYGroupRefreshMarketingProductRelatedCouponJob : IJob
    {
        MLong_CustomRepostory<MarketingProductRelatedCoupon> marketingProductRelatedCouponRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<MarketingProductRelatedCoupon>>();
        MLong_CustomRepostory<UserCouponSyncLog> userCouponSyncLogRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<UserCouponSyncLog>>();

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
            var syncLogs =await userCouponSyncLogRepostory.GetListAsync(e=>e.State == ClientUser.Enum.SyncState.Processing,sortExp:e=>e.CreateTime,limit:20);
            if(syncLogs!=null&& syncLogs.Count>0)
            {
                var groupids  = syncLogs.Where(e => !string.IsNullOrEmpty(e.GroupID)).Select(e => e.GroupID).ToList();
                var rcids = syncLogs.Where(e => e.RCID > 0).Select(e => e.RCID).ToList();
                // 分组ids
                if (groupids.Count > 0 || rcids.Count > 0)
                {
                    var filter = Builders<MarketingProductRelatedCoupon>.Filter.Where(e => e.IsDel == false && e.Status != Mall.Enum.Status.Deleted);
                    if (groupids.Count > 0 && rcids.Count > 0)
                    {
                        filter = Builders<MarketingProductRelatedCoupon>.Filter.And(filter,
                            Builders<MarketingProductRelatedCoupon>.Filter.Where(e => groupids.Contains(e.GroupID) || rcids.Contains(e.ID)));
                    }
                    else if (groupids.Count > 0)
                    {
                        filter = Builders<MarketingProductRelatedCoupon>.Filter.And(filter, Builders<MarketingProductRelatedCoupon>.Filter.Where(e => groupids.Contains(e.GroupID)));
                    }
                    else if (rcids.Count > 0)
                    {
                        filter = Builders<MarketingProductRelatedCoupon>.Filter.And(filter, Builders<MarketingProductRelatedCoupon>.Filter.Where(e => rcids.Contains(e.ID)));
                    }
                    var releateList = await marketingProductRelatedCouponRepostory.GetListAsync(filter);
                    if (releateList != null && releateList.Count > 0)
                    {
                        foreach (var releate in releateList)
                        {
                            await WYGroupMarketingProductRelatedCouponService.ReSyncCouponListByMPRC(releate);
                        }
                        // 清除log
                        var logids = syncLogs.Select(e => e.ID).ToList();
                        await userCouponSyncLogRepostory.UpdateManyAsync(e=> logids.Contains(e.ID),
                            Builders<UserCouponSyncLog>.Update.Set(e=>e.State, ClientUser.Enum.SyncState.Success)
                            .Set(e=>e.OperatorTime,DateTime.Now));
                    }
                }
            }
            
        }
    }
}
