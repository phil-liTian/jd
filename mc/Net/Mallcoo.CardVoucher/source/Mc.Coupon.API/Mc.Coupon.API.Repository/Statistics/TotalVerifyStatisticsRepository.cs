using Mc.CardVoucher.Entity;
using MongoDB.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.CardVoucher.Repository.Mongo;
using Mc.CardVoucher.Enum;

namespace Mc.Coupon.API.Repository
{
    ///// <summary>
    ///// 累计核销统计-异步仓储
    ///// </summary>
    //[Obsolete("即将废弃，改为TotalVerifyStatisticsV2表")]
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
    //    /// <param name="statisticCount">统计数量（默认+1）</param>
    //    /// <returns></returns>
    //    public async Task<TotalVerifyStatistics> Statistics(long mallID, long shopID, long userID, string userName, long operatingID, int statisticCount = 1)
    //    {
    //        TotalVerifyStatistics tvs;
    //        try
    //        {
    //            var filter = Filter.And(Filter.Eq(nameof(TotalVerifyStatistics.MallID), mallID), Filter.Eq(nameof(TotalVerifyStatistics.ShopID), shopID), Filter.Eq(nameof(TotalVerifyStatistics.UserID), userID));
    //            var update = Update.Inc(nameof(TotalVerifyStatistics.Count), statisticCount);
    //            tvs = await this.FindOneAndUpdateAsync(filter: filter, update: update, isUpsert: true);
    //        }
    //        catch (Exception)
    //        {
    //            return null;
    //        }
    //        finally
    //        {
    //            string contentAfter = string.Format("商场ID为【{0}】，商户ID为【{1}】，用户ID为【{2}】的统计数量+{3}", mallID, shopID, userID, statisticCount);
    //            //新增日志
    //            await olra.InsertAsync(new OperatingLog() { ContentAfter = contentAfter, ContentBefore = "", MallID = mallID, OperatingID = operatingID, OperatingName = userName, OperatingTime = DateTime.Now, TableName = TableName, Type = LogType.Statistics });
    //        }

    //        return tvs;
    //    }

    //    #endregion
    //}
}
