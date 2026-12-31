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
    ///// 累计核销统计-异步仓储
    ///// </summary>
    //public class TotalVerifyStatisticsRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<TotalVerifyStatistics, string>
    //{
    //    #region 初始化

    //    /// <summary>
    //    /// 表名
    //    /// </summary>
    //    private const string TableName = nameof(TotalVerifyStatistics);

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
    //    /// <param name="operatingID">操作人ID</param>
    //    /// <returns></returns>
    //    public async Task<bool> Statistics(long mallID, long shopID, long userID, string userName, long operatingID)
    //    {
    //        TotalVerifyStatistics tvs;
    //        try
    //        {
    //           var filter = Filter.And(Filter.Eq(nameof(TotalVerifyStatistics.MallID), mallID), Filter.Eq(nameof(TotalVerifyStatistics.ShopID), shopID), Filter.Eq(nameof(TotalVerifyStatistics.UserID), userID));
    //            var update = Update.Inc(nameof(TotalVerifyStatistics.Count), 1);
    //            tvs = await this.FindOneAndUpdateAsync(filter: filter, update: update, isUpsert: true);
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

    //        return tvs == null ? false : true;
    //    }

    //    #endregion

    //    #region 查询用户在商场的累计核销统计数据

    //    /// <summary>
    //    /// 查询用户在商场的累计核销统计数据
    //    /// </summary>
    //    /// <param name="mallID">商场ID</param>
    //    /// <param name="userID">用户ID</param>
    //    /// <returns></returns>
    //    public async Task<List<TotalVerifyStatistics>> GetUserToMallTotalVerifyStatistics(long mallID, long userID)
    //    {
    //       var filter = Filter.And(
    //            Filter.Eq(nameof(TotalVerifyStatistics.MallID), mallID), 
    //            Filter.Eq(nameof(TotalVerifyStatistics.UserID), userID),
    //            Filter.Eq(nameof(TotalVerifyStatistics.ShopID), 0));
    //        return await this.GetListAsync(filter, limit: 10000);
    //    }

    //    #endregion

    //    #region 查询用户在商户的累计核销统计数据

    //    /// <summary>
    //    /// 查询用户在商户的累计核销统计数据
    //    /// </summary>
    //    /// <param name="mallID">商场ID</param>
    //    /// <param name="userID">用户ID</param>
    //    /// <param name="shopID">商户ID</param>
    //    /// <returns></returns>
    //    public async Task<TotalVerifyStatistics> GetUserToShopTotalVerifyStatistics(long mallID, long userID, long shopID)
    //    {
    //       var filter = Filter.And(
    //            Filter.Eq(nameof(TotalVerifyStatistics.MallID), mallID),
    //            Filter.Eq(nameof(TotalVerifyStatistics.UserID), userID),
    //            Filter.Eq(nameof(TotalVerifyStatistics.ShopID), shopID));
    //        return await this.GetAsync(filter);
    //    } 

    //    #endregion
    //}
}
