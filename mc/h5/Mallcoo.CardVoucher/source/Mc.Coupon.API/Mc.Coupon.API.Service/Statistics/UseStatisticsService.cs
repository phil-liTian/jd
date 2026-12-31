using Mc.Coupon.API.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Service
{
    ///// <summary>
    ///// 核销统计服务
    ///// </summary>
    //[Obsolete]
    //public class UseStatisticsService
    //{
    //    #region 初始化

    //    /// <summary>
    //    /// 每日核销统计-异步仓储
    //    /// </summary>
    //    private DailyVerifyStatisticsRepositoryAsync dvsRepAsync => RepositoryContainer.Resolve<DailyVerifyStatisticsRepositoryAsync>();

    //    /// <summary>
    //    /// 累计核销统计-异步仓储
    //    /// </summary>
    //    private TotalVerifyStatisticsRepositoryAsync tvsRepAsync => RepositoryContainer.Resolve<TotalVerifyStatisticsRepositoryAsync>();

    //    #endregion

    //    #region 商场口令核销统计

    //    /// <summary>
    //    /// 商场口令核销统计
    //    /// </summary>
    //    /// <param name="mallID">商场ID</param>
    //    /// <param name="statisticCount">统计数量（默认+1）</param>
    //    /// <returns></returns>
    //    public async Task MallPasswordUseStatistics(long mallID, int statisticCount = 1)
    //    {
    //        #region 每日核销统计

    //        await dvsRepAsync.Statistics(mallID, 0, 0, null, Mc.Util.TimeHelper.GetDaysNumber(), 0, statisticCount);

    //        #endregion

    //        #region 累计核销统计

    //        await tvsRepAsync.Statistics(mallID, 0, 0, null, 0, statisticCount);

    //        #endregion
    //    }

    //    #endregion

    //    #region 商户口令核销统计

    //    /// <summary>
    //    /// 商户口令核销统计
    //    /// </summary>
    //    /// <param name="mallID">商场ID</param>
    //    /// <param name="shopID">商户ID</param>
    //    /// <param name="statisticCount">统计数量（默认+1）</param>
    //    /// <returns></returns>
    //    public async Task ShopPasswordUseStatistics(long mallID, long shopID, int statisticCount = 1)
    //    {
    //        #region 每日核销统计

    //        await dvsRepAsync.Statistics(mallID, 0, 0, null, Mc.Util.TimeHelper.GetDaysNumber(), 0, statisticCount);
    //        await dvsRepAsync.Statistics(mallID, shopID, 0, null, Mc.Util.TimeHelper.GetDaysNumber(), 0, statisticCount);

    //        #endregion

    //        #region 累计核销统计

    //        await tvsRepAsync.Statistics(mallID, 0, 0, null, 0, statisticCount);
    //        await tvsRepAsync.Statistics(mallID, shopID, 0, null, 0, statisticCount);

    //        #endregion
    //    }

    //    #endregion

    //    #region 商场核销统计

    //    /// <summary>
    //    /// 商场核销统计
    //    /// </summary>
    //    /// <param name="mallID">商场ID</param>
    //    /// <param name="userID">用户ID</param>
    //    /// <param name="userName">用户姓名</param>
    //    /// <param name="statisticCount">统计数量（默认+1）</param>
    //    /// <returns></returns>
    //    public async Task MallUseStatistics(long mallID, long userID, string userName, int statisticCount = 1)
    //    {
    //        #region 每日核销统计

    //        await dvsRepAsync.Statistics(mallID, 0, 0, userName, Mc.Util.TimeHelper.GetDaysNumber(), userID, statisticCount);

    //        await dvsRepAsync.Statistics(mallID, 0, userID, userName, Mc.Util.TimeHelper.GetDaysNumber(), userID, statisticCount);

    //        #endregion

    //        #region 累计核销统计

    //        await tvsRepAsync.Statistics(mallID, 0, userID, userName, userID, statisticCount);

    //        await tvsRepAsync.Statistics(mallID, 0, 0, userName, userID, statisticCount);

    //        #endregion
    //    }

    //    #endregion

    //    #region 商户核销统计

    //    /// <summary>
    //    /// 商户核销统计
    //    /// </summary>
    //    /// <param name="mallID">商场ID</param>
    //    /// <param name="shopID">商户ID</param>
    //    /// <param name="userID">用户ID</param>
    //    /// <param name="userName">用户姓名</param>
    //    /// <param name="statisticCount">统计数量（默认+1）</param>
    //    /// <returns></returns>
    //    public async Task ShopUseStatistics(long mallID, long shopID, long userID, string userName, int statisticCount = 1)
    //    {
    //        #region 每日核销统计

    //        //商场每日核销
    //        await dvsRepAsync.Statistics(mallID, 0, 0, null, Mc.Util.TimeHelper.GetDaysNumber(), 0, statisticCount);

    //        //商户每日核销
    //        await dvsRepAsync.Statistics(mallID, shopID, 0, null, Mc.Util.TimeHelper.GetDaysNumber(), 0, statisticCount);

    //        //商场下用户每日核销
    //        await dvsRepAsync.Statistics(mallID, 0, userID, userName, Mc.Util.TimeHelper.GetDaysNumber(), userID, statisticCount);

    //        //商户下用户每日核销
    //        await dvsRepAsync.Statistics(mallID, shopID, userID, userName, Mc.Util.TimeHelper.GetDaysNumber(), userID, statisticCount);

    //        #endregion

    //        #region 累计核销统计

    //        await tvsRepAsync.Statistics(mallID, 0, 0, userName, userID, statisticCount);

    //        await tvsRepAsync.Statistics(mallID, shopID, 0, userName, userID, statisticCount);

    //        await tvsRepAsync.Statistics(mallID, 0, userID, userName, userID, statisticCount);

    //        await tvsRepAsync.Statistics(mallID, shopID, userID, userName, userID, statisticCount);

    //        #endregion
    //    }

    //    #endregion
    //}
}
