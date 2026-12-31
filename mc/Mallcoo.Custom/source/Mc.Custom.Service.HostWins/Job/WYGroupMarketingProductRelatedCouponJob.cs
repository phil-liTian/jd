using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.XC;
using Mc.Custom.Service.HostWins.Job.Service;
using MongoDB.Repository;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Service.HostWins.Job
{
    public class WYGroupMarketingProductRelatedCouponJob : IJob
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
            // 分页操作
            var pageIndex = 1;
            var pageSize = 50;
            ReListLog:
            var releateList = await marketingProductRelatedCouponRepostory.GetListAsync(e => e.IsDel == false && e.Status != Mall.Enum.Status.Deleted,sortExp:e=>e.ID, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            if (releateList != null && releateList.Count > 0)
            {
                foreach (var releate in releateList)
                {
                    var log = new UserCouponSyncLog
                    {
                        MallID = releate.MallID,
                        Creator = "自动刷新",
                        CreatorID = 0,
                        CreateTime = DateTime.Now,
                        RCID = releate.ID,
                        SyncType = 1,
                        State = ClientUser.Enum.SyncState.Processing
                    };
                    await userCouponSyncLogRepostory.FindOneAndUpdateAsync(e => e.MallID == log.MallID && e.RCID == log.RCID && e.SyncType == 1, log, isUpsert: true);
                    // await WYGroupMarketingProductRelatedCouponService.ReSyncCouponListByMPRC(releate);
                }
                if (releateList.Count == pageSize)
                {
                    pageIndex += 1;
                    goto ReListLog;
                }
            }
        }
    }
}
