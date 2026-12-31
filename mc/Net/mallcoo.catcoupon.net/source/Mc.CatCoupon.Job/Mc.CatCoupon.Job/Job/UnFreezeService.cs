using Mc.CatCoupon.Enum;
using Mc.CatCoupon.Job.Repository;
using Mc.CatCoupon.Job.Service;
using Mc.CatCoupon.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.CatCoupon.Job
{
    public class UnFreezeService
    {
        #region 初始化

        /// <summary>
        /// 卡券信息服务
        /// </summary>
        private static CatOptCouponService cocsService = new CatOptCouponService();

        /// <summary>
        /// 猫管家投放券管理仓储 针对冻结
        /// </summary>
        private CatPutInCouponManageRespository picmRepAsync
        {
            get
            {
                return GlobalAppContext.ServiceProvider.GetRequiredService<CatPutInCouponManageRespository>();
            }
        }

        /// <summary>
        /// 券冻结
        /// </summary>
        private CatOptCouponRespository catOptRes
        {
            get
            {
                return GlobalAppContext.ServiceProvider.GetRequiredService<CatOptCouponRespository>();
            }
        }

        /// <summary>
        /// 每日发放数量记录表仓储
        /// </summary>
        private EDSendCountRecordRepository edSendRecordRep => GlobalAppContext.ServiceProvider.GetRequiredService<EDSendCountRecordRepository>();

        #endregion

        #region 启动

        /// <summary>
        /// 启动
        /// </summary>
        /// <returns></returns>
        public async Task Start()
        {
            try
            {
                //await cocsService.ModifyStatusTiming().ConfigureAwait(false);
                await ResetStoreCount().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Util.Log.Info("UnFreezeService Error，Message：{0}", ex.ToString());
            }
        }

        #endregion

        #region 回滚库存
        /// <summary>
        /// 回滚库存
        /// </summary>
        /// <returns></returns>
        private async Task ResetStoreCount()
        {
            var frezeCount = await cocsService.GetListCount();
            if (frezeCount > 0)
            {
                var findEn = await cocsService.GetResetData();
                if (findEn != null)
                {
                    long dailyInt = GetDailyInt(findEn.OperatTime);
                    #region 返还库存
                    foreach (var item in findEn.OptCouponList)
                    {
                        //回滚库存
                        await picmRepAsync.ReceiveCoupon(mallId: item.MallID, picmid: item.PutID, storeCount: item.OptCount, isReset: true);

                        //回滚每日发券数量
                        await edSendRecordRep.RestoreCount(item.MallID, item.CatSendID, dailyInt, item.OptCount);
                    }
                    #endregion

                    await catOptRes.ModifyStatus(mallId: findEn.MallID, id: findEn.ID, beforeStatus: GrantStatus.Thawing, afterStatus: GrantStatus.Normal);
                }
            }
        }

        #endregion 

        /// <summary>
        /// 获取当天年月日，格式：20240913
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static long GetDailyInt(DateTime date)
        {
            return long.Parse(date.ToString("yyyyMMdd"));
        }

    }
}
