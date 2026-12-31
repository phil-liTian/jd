using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service
{
    ///// <summary>
    ///// 核销统计服务
    ///// </summary>
    //public class VerifyStatisticsService
    //{
    //    #region 初始化

    //    /// <summary>
    //    /// 每日核销统计-异步仓储
    //    /// </summary>
    //    private DailyVerifyStatisticsRepositoryAsync dvsRepAsync
    //    {
    //        get
    //        {
    //            return RepositoryContainer.Resolve<DailyVerifyStatisticsRepositoryAsync>();
    //        }
    //    }

    //    /// <summary>
    //    /// 累计核销统计-异步仓储
    //    /// </summary>
    //    private TotalVerifyStatisticsRepositoryAsync tvsRepAsync
    //    {
    //        get
    //        {
    //            return RepositoryContainer.Resolve<TotalVerifyStatisticsRepositoryAsync>();
    //        }
    //    }

    //    #endregion

    //    #region 商场口令核销统计

    //    /// <summary>
    //    /// 商场口令核销统计
    //    /// </summary>
    //    /// <param name="mallID">商场ID</param>
    //    /// <returns></returns>
    //    public async Task<bool> MallPasswordVerifyStatistics(long mallID)
    //    {
    //        bool isSuccess = true;

    //        #region 每日核销统计

    //        if (!await dvsRepAsync.Statistics(mallID, 0, 0, null, Entity.Util.GetDaysNumber(), 0))
    //        {
    //            isSuccess = false;
    //        }

    //        #endregion

    //        #region 累计核销统计

    //        if (!await tvsRepAsync.Statistics(mallID, 0, 0, null, 0))
    //        {
    //            isSuccess = false;
    //        }

    //        #endregion

    //        return isSuccess;
    //    }

    //    #endregion

    //    #region 商户口令核销统计

    //    /// <summary>
    //    /// 商户口令核销统计
    //    /// </summary>
    //    /// <param name="mallID">商场ID</param>
    //    /// <param name="shopID">商户ID</param>
    //    /// <returns></returns>
    //    public async Task<bool> ShopPasswordVerifyStatistics(long mallID, long shopID)
    //    {
    //        bool isSuccess = true;

    //        #region 每日核销统计

    //        if (!await dvsRepAsync.Statistics(mallID, 0, 0, null, Entity.Util.GetDaysNumber(), 0))
    //        {
    //            isSuccess = false;
    //        }

    //        if (!await dvsRepAsync.Statistics(mallID, shopID, 0, null, Entity.Util.GetDaysNumber(), 0))
    //        {
    //            isSuccess = false;
    //        }

    //        #endregion

    //        #region 累计核销统计

    //        if (!await tvsRepAsync.Statistics(mallID, 0, 0, null, 0))
    //        {
    //            isSuccess = false;
    //        }

    //        if (!await tvsRepAsync.Statistics(mallID, shopID, 0, null, 0))
    //        {
    //            isSuccess = false;
    //        }

    //        #endregion

    //        return isSuccess;
    //    } 

    //    #endregion

    //    #region 商场核销统计

    //    /// <summary>
    //    /// 商场核销统计
    //    /// </summary>
    //    /// <param name="mallID">商场ID</param>
    //    /// <param name="userID">用户ID</param>
    //    /// <param name="userName">用户姓名</param>
    //    /// <returns></returns>
    //    public async Task<bool> MallVerifyStatistics(long mallID, long userID, string userName)
    //    {
    //        bool isSuccess = true;

    //        #region 每日核销统计

    //        if (!await dvsRepAsync.Statistics(mallID, 0, 0, userName, Entity.Util.GetDaysNumber(), userID))
    //        {
    //            isSuccess = false;
    //        }

    //        if (!await dvsRepAsync.Statistics(mallID, 0, userID, userName, Entity.Util.GetDaysNumber(), userID))
    //        {
    //            isSuccess = false;
    //        }

    //        ///20170631 多了被注释
    //        //if (!await dvsRepAsync.Statistics(mallID, 0, 0, null, Entity.Util.GetDaysNumber(), 0))
    //        //{
    //        //    isSuccess = false;
    //        //}

    //        #endregion

    //        #region 累计核销统计

    //        if (!await tvsRepAsync.Statistics(mallID, 0, userID, userName, userID))
    //        {
    //            isSuccess = false;
    //        }

    //        if (!await tvsRepAsync.Statistics(mallID, 0, 0, userName, userID))
    //        {
    //            isSuccess = false;
    //        }

    //        ///20170631 多了被注释
    //        //if (!await tvsRepAsync.Statistics(mallID, 0, 0, null, 0))
    //        //{
    //        //    isSuccess = false;
    //        //}

    //        #endregion

    //        return isSuccess;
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
    //    public async Task<bool> ShopVerifyStatistics(long mallID, long shopID, long userID, string userName)
    //    {
    //        bool isSuccess = true;

    //        #region 每日核销统计

    //        if (!await dvsRepAsync.Statistics(mallID, 0, 0, null, Entity.Util.GetDaysNumber(), 0))
    //        {
    //            isSuccess = false;
    //        }

    //        //if (!await dvsRepAsync.Statistics(mallID, 0, 0, userName, Entity.Util.GetDaysNumber(), userID))
    //        //{
    //        //    isSuccess = false;
    //        //}

    //        if (!await dvsRepAsync.Statistics(mallID, shopID, 0, null, Entity.Util.GetDaysNumber(), 0))
    //        {
    //            isSuccess = false;
    //        }

    //        //if (!await dvsRepAsync.Statistics(mallID, shopID, 0, userName, Entity.Util.GetDaysNumber(), userID))
    //        //{
    //        //    isSuccess = false;
    //        //}

    //        if (!await dvsRepAsync.Statistics(mallID, 0, userID, userName, Entity.Util.GetDaysNumber(), userID))
    //        {
    //            isSuccess = false;
    //        }

    //        if (!await dvsRepAsync.Statistics(mallID, shopID, userID, userName, Entity.Util.GetDaysNumber(), userID))
    //        {
    //            isSuccess = false;
    //        }

    //        #endregion

    //        #region 累计核销统计

    //        if (!await tvsRepAsync.Statistics(mallID, 0, 0, userName, userID))
    //        {
    //            isSuccess = false;
    //        }

    //        if (!await tvsRepAsync.Statistics(mallID, shopID, 0, userName, userID))
    //        {
    //            isSuccess = false;
    //        }

    //        if (!await tvsRepAsync.Statistics(mallID, 0, userID, userName, userID))
    //        {
    //            isSuccess = false;
    //        }

    //        if (!await tvsRepAsync.Statistics(mallID, shopID, userID, userName, userID))
    //        {
    //            isSuccess = false;
    //        }

    //        #endregion

    //        return isSuccess;
    //    }

    //    #endregion

    //    #region 获取用户在商场的核销统计数据

    //    /// <summary>
    //    /// 获取用户在商场的核销统计数据
    //    /// </summary>
    //    /// <param name="mallID">商场ID</param>
    //    /// <param name="userID">用户ID</param>
    //    /// <returns></returns>
    //    public async Task<VerifyStatisticsModels> GetUserToMallVerifyStatistics(long mallID, long userID)
    //    {
    //        VerifyStatisticsModels vsm = new VerifyStatisticsModels();

    //        //查询用户在商场的每日核销统计数据
    //        var dailyList = await dvsRepAsync.GetDailyUserToMallVerifyStatistics(mallID, userID, Entity.Util.GetDaysNumber());
    //        //取得今日核销数量
    //        vsm.DailyCount = dailyList == null ? 0 : dailyList.Select(x => x.Count).Sum();
    //        //查询用户在商场的累计核销统计数据
    //        var totalList = await tvsRepAsync.GetUserToMallTotalVerifyStatistics(mallID, userID);
    //        //取得累计核销数量
    //        vsm.TotalCount = totalList == null ? 0 : totalList.Select(x => x.Count).Sum();

    //        return vsm;
    //    }

    //    #endregion

    //    #region 查询用户在商户的每日核销统计数据

    //    /// <summary>
    //    /// 查询用户在商户的每日核销统计数据
    //    /// </summary>
    //    /// <param name="mallID">商场ID</param>
    //    /// <param name="userID">用户ID</param>
    //    /// <param name="shopID">商户ID</param>
    //    /// <returns></returns>
    //    public async Task<VerifyStatisticsModels> GetDailyUserToShopVerifyStatistics(long mallID, long userID, long shopID)
    //    {
    //        VerifyStatisticsModels vsm = new VerifyStatisticsModels();
    //        //查询用户在商场的每日核销统计数据
    //        var dvs = await dvsRepAsync.GetDailyUserToShopVerifyStatistics(mallID, userID, shopID, Entity.Util.GetDaysNumber());
    //        //取得今日核销数量
    //        vsm.DailyCount = dvs == null ? 0 : dvs.Count;
    //        //查询用户在商场的累计核销统计数据
    //        var tvs = await tvsRepAsync.GetUserToShopTotalVerifyStatistics(mallID, userID, shopID);
    //        //取得累计核销数量
    //        vsm.TotalCount = tvs == null ? 0 : tvs.Count;
    //        return vsm;
    //    }

    //    #endregion
    //}
}
