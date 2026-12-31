using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository.Log;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    ///// <summary>
    ///// 每日核销统计-异步仓储
    ///// </summary>
    //public class DailyVerifyStatisticsRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<DailyVerifyStatistics, string>
    //{
    //    #region 初始化

    //    /// <summary>
    //    /// 表名
    //    /// </summary>
    //    private const string TableName = nameof(DailyVerifyStatistics);

    //    /// <summary>
    //    /// 日志记录-异步仓储
    //    /// </summary>
    //    private OperatingLogRepositoryAsync olra
    //    {
    //        get { return RepositoryContainer.Resolve<OperatingLogRepositoryAsync>(); }
    //    }

    //    #endregion       

    //    #region 统计

    //    /// <summary>
    //    /// 统计
    //    /// </summary>
    //    /// <param name="mallID">商场ID</param>
    //    /// <param name="shopID">商户ID</param>
    //    /// <param name="userID">用户ID</param>
    //    /// <param name="userName">用户姓名</param>
    //    /// <param name="createTimeCount">日期的天数</param>
    //    /// <param name="operatingID">操作人ID</param>
    //    /// <returns></returns>
    //    public async Task<bool> Statistics(long mallID, long shopID, long userID, string userName, long createTimeCount, long operatingID)
    //    {
    //        DailyVerifyStatistics dvs;
    //        try
    //        {
    //           var filter = Filter.And(
    //                Filter.Eq(nameof(DailyVerifyStatistics.MallID), mallID),
    //                Filter.Eq(nameof(DailyVerifyStatistics.ShopID), shopID),
    //                Filter.Eq(nameof(DailyVerifyStatistics.UserID), userID),
    //                Filter.Eq(nameof(DailyVerifyStatistics.CreateTimeCount), createTimeCount));
    //            var update = Update.Inc(nameof(DailyVerifyStatistics.Count), 1).Set(nameof(DailyVerifyStatistics.CreateTime), DateTime.Now);
    //            dvs = await this.FindOneAndUpdateAsync(filter: filter, update: update, isUpsert: true);
    //        }
    //        catch (Exception)
    //        {
    //            return false;
    //        }
    //        finally
    //        {
    //            string contentAfter = string.Format("商场ID为【{0}】，商户ID为【{1}】，用户ID为【{2}】的统计数量+1", mallID, shopID, userID);
    //            //新增日志
    //            await olra.Add(new OperatingLog() { ContentAfter = contentAfter, ContentBefore = "", MallID = mallID, OperatingID = operatingID, OperatingName = userName, OperatingTime = DateTime.Now, TableName = TableName, Type = Enum.LogType.Statistics });
    //        }

    //        return dvs == null ? false : true;
    //    }

    //    #endregion

    //    #region 统计撤销核销

    //    /// <summary>
    //    /// 统计撤销核销
    //    /// </summary>
    //    /// <param name="mallID">商场ID</param>
    //    /// <param name="shopID">商户ID</param>
    //    /// <param name="userID">用户ID</param>
    //    /// <param name="userName">用户姓名</param>
    //    /// <param name="createTimeCount">日期的天数</param>
    //    /// <param name="operatingID">操作人ID</param>
    //    /// <returns></returns>
    //    public async Task<bool> CancelStatistics(long mallID, long shopID, long userID, string userName, long createTimeCount, long operatingID)
    //    {
    //        DailyVerifyStatistics dvs;
    //        try
    //        {
    //            var filter = Filter.And(
    //                 Filter.Eq(nameof(DailyVerifyStatistics.MallID), mallID),
    //                 Filter.Eq(nameof(DailyVerifyStatistics.ShopID), shopID),
    //                 Filter.Eq(nameof(DailyVerifyStatistics.UserID), userID),
    //                 Filter.Eq(nameof(DailyVerifyStatistics.CreateTimeCount), createTimeCount));
    //            var update = Update.Inc(nameof(DailyVerifyStatistics.CancelCount), 1).Set(nameof(DailyVerifyStatistics.CreateTime), DateTime.Now);
    //            dvs = await this.FindOneAndUpdateAsync(filter: filter, update: update, isUpsert: true);
    //        }
    //        catch (Exception)
    //        {
    //            return false;
    //        }
    //        finally
    //        {
    //            string contentAfter = string.Format("商场ID为【{0}】，商户ID为【{1}】，用户ID为【{2}】的撤销统计数量+1", mallID, shopID, userID);
    //            //新增日志
    //            await olra.Add(new OperatingLog() { ContentAfter = contentAfter, ContentBefore = "", MallID = mallID, OperatingID = operatingID, OperatingName = userName, OperatingTime = DateTime.Now, TableName = TableName, Type = Enum.LogType.Statistics });
    //        }

    //        return dvs == null ? false : true;
    //    }

    //    #endregion

    //    #region 查询用户在商场的每日核销统计数据

    //    /// <summary>
    //    /// 查询用户在商场的每日核销统计数据
    //    /// </summary>
    //    /// <param name="mallID">商场ID</param>
    //    /// <param name="userID">用户ID</param>
    //    /// <param name="createTimeCount">日期的天数</param>
    //    /// <returns></returns>
    //    public async Task<List<DailyVerifyStatistics>> GetDailyUserToMallVerifyStatistics(long mallID, long userID, long createTimeCount)
    //    {
    //       var filter = Filter.And(
    //            Filter.Eq(nameof(DailyVerifyStatistics.MallID), mallID),
    //            Filter.Eq(nameof(DailyVerifyStatistics.UserID), userID),
    //            Filter.Eq(nameof(DailyVerifyStatistics.ShopID), 0),
    //            Filter.Eq(nameof(DailyVerifyStatistics.CreateTimeCount), createTimeCount));
    //        return await this.GetListAsync(filter, limit: 10000);
    //    }

    //    #endregion

    //    #region 查询用户在商户的每日核销统计数据

    //    /// <summary>
    //    /// 查询用户在商户的每日核销统计数据
    //    /// </summary>
    //    /// <param name="mallID">商场ID</param>
    //    /// <param name="userID">用户ID</param>
    //    /// <param name="shopID">商户ID</param>
    //    /// <param name="createTimeCount">日期的天数</param>
    //    /// <returns></returns>
    //    public async Task<DailyVerifyStatistics> GetDailyUserToShopVerifyStatistics(long mallID, long userID, long shopID, long createTimeCount)
    //    {
    //       var filter = Filter.And(
    //            Filter.Eq(nameof(DailyVerifyStatistics.MallID), mallID),
    //            Filter.Eq(nameof(DailyVerifyStatistics.UserID), userID),
    //            Filter.Eq(nameof(DailyVerifyStatistics.ShopID), shopID),
    //            Filter.Eq(nameof(DailyVerifyStatistics.CreateTimeCount), createTimeCount));
    //        return await this.GetAsync(filter);
    //    } 

    //    #endregion
    //}
}
