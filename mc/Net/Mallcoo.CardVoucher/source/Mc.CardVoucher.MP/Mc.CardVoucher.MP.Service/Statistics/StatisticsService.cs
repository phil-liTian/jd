using Mc.CardVoucher.Entity.Statistics;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.Enum.Basic;
using Mc.CardVoucher.MP.Repository.Statistics;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service.Statistics
{
    ///// <summary>
    ///// 统计服务
    ///// </summary>
    //public class StatisticsService
    //{
    //    #region Init
    //    private static readonly Lazy<StatisticsService> _lazy = new Lazy<StatisticsService>(() => { return new StatisticsService(); });
    //    public static StatisticsService GetInstance
    //    {
    //        get
    //        {
    //            return _lazy.Value;
    //        }
    //    }
    //    private StatisticsService() { }
    //    #endregion

    //    #region 初始化

    //    /// <summary>
    //    /// 每日核销统计-异步仓储
    //    /// </summary>
    //    private DailyVerifyStatisticsV2RepositoryAsync dvsRepAsync => RepositoryContainer.Resolve<DailyVerifyStatisticsV2RepositoryAsync>();

    //    /// <summary>
    //    /// 累计核销统计-异步仓储
    //    /// </summary>
    //    private TotalVerifyStatisticsV2RepositoryAsync tvsRepAsync => RepositoryContainer.Resolve<TotalVerifyStatisticsV2RepositoryAsync>();

    //    #endregion

    //    #region 商场/商户 核销统计
    //    /// <summary>
    //    /// 商场/商户 核销/撤销核销 统计
    //    /// </summary>
    //    /// <param name="mallID">商场ID</param>
    //    /// <param name="shopID">商户ID</param>
    //    /// <param name="cvrID">券模板ID</param>
    //    /// <param name="verifyType">核销方</param>
    //    /// <param name="statisticCount">统计数量（默认+1）</param>
    //    /// <returns></returns>
    //    public async Task VerifyStatistics(long mallID, long shopID, long cvrID
    //        , OperationMethod verifyType, int statisticCount = 1, DateTime? time = null)
    //    {
    //        /*
    //         * 核销统计说明如下：
    //         * 统计类别 商场ID      商户ID      券模板ID      统计数量
    //         * 商场：1. MallID   +       0   +     CVRID   ->       +1
    //         *       2. MallID   +       0   +         0   ->       +1
    //         *       
    //         * 商户：1. MallID   +  ShopID   +     CVRID   ->       +1
    //         *       2. MallID   +  ShopID   +         0   ->       +1
    //         *       
    //         * 总和：1. MallID   +       0   +     CVRID   ->       +1
    //         *       2. MallID   +       0   +         0   ->       +1 
    //         * 注：
    //         * 1.若核销方是商场，则仅记录“商场”和“总和”
    //         * 2.若核销方是商户，则仅记录“商户”和“总和”
    //         * 3.“商场”和“商户”相互独立，“商户”核销时，不会在“商场”中操作统计数量
    //         */
    //        if (verifyType == OperationMethod.None)
    //        {
    //            return;
    //        }
    //        if (!time.HasValue)
    //        {
    //            time = DateTime.Now;
    //        }
    //        long createTimeCount = Mc.Util.TimeHelper.GetAppointDaysNumber(time.Value);

    //        if (verifyType == OperationMethod.Mall)  //商场统计
    //        {
    //            StatisticsType sType = StatisticsType.Mall;
    //            #region 每日核销统计
    //            //1. 商场每日 核销/撤销核销
    //            await dvsRepAsync.Statistics(mallID, 0, 0, createTimeCount, sType, statisticCount,time);
    //            //2. 商场下的券模板每日 核销/撤销核销
    //            await dvsRepAsync.Statistics(mallID, 0, cvrID, createTimeCount, sType, statisticCount,time);
    //            #endregion
    //            #region 累计核销统计（维度与统计方法与每日核销统计完全一致）
    //            await tvsRepAsync.Statistics(mallID, 0, 0, sType, statisticCount);
    //            await tvsRepAsync.Statistics(mallID, 0, cvrID, sType, statisticCount);
    //            #endregion
    //        }
    //        else if (verifyType == OperationMethod.Shop && shopID > 0)   //商户统计
    //        {
    //            StatisticsType sType = StatisticsType.Shop;
    //            #region 每日核销统计
    //            //1. 商场下的商户每日 核销/撤销核销
    //            await dvsRepAsync.Statistics(mallID, shopID, 0, createTimeCount, sType, statisticCount,time);
    //            //2. 商场下的商户下的券模板每日 核销/撤销核销
    //            await dvsRepAsync.Statistics(mallID, shopID, cvrID, createTimeCount, sType, statisticCount,time);
    //            #endregion
    //            #region 累计核销统计（维度与统计方法与每日核销统计完全一致）
    //            await tvsRepAsync.Statistics(mallID, shopID, 0, sType, statisticCount);
    //            await tvsRepAsync.Statistics(mallID, shopID, cvrID, sType, statisticCount);
    //            #endregion
    //        }
    //        StatisticsType sumType = StatisticsType.MallShopSum;
    //        #region 每日核销统计
    //        await dvsRepAsync.Statistics(mallID, 0, 0, createTimeCount, sumType, statisticCount,time);
    //        await dvsRepAsync.Statistics(mallID, 0, cvrID, createTimeCount, sumType, statisticCount,time);
    //        #endregion
    //        #region 累计核销统计（维度与统计方法与每日核销统计完全一致）
    //        await tvsRepAsync.Statistics(mallID, 0, 0, sumType, statisticCount);
    //        await tvsRepAsync.Statistics(mallID, 0, cvrID, sumType, statisticCount);
    //        #endregion
    //    }
    //    #endregion
    //}
}
