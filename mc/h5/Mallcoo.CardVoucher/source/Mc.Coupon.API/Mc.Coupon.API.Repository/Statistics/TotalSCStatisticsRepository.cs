using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Entity.Statistics;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.Enum.Basic;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.Coupon.API.Repository.Statistics
{
    /// <summary>
    /// 发券统计（累计）-异步仓储
    /// </summary>
    public class TotalSCStatisticsRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<TotalSendCouponStatistics, string>
    {
        //#region 初始化

        ///// <summary>
        ///// 表名
        ///// </summary>
        //private const string TableName = nameof(TotalSendCouponStatistics);

        ///// <summary>
        ///// 日志记录-异步仓储
        ///// </summary>
        //private OperatingLogRepositoryAsync olra
        //{
        //    get { return RepositoryContainer.Resolve<OperatingLogRepositoryAsync>(); }
        //}

        //#endregion

        //#region 统计

        ///// <summary>
        ///// 统计
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="shopID">商户ID</param>
        ///// <param name="cvrID">券模板ID</param>
        ///// <param name="operatingID">操作人ID</param>
        ///// <param name="operatingName">操作人名称</param>
        ///// <param name="sType">统计类别</param>
        ///// <param name="statisticCount">统计数量（默认+1）</param>
        ///// <returns></returns>
        //public async Task<TotalSendCouponStatistics> Statistics(long mallID, long shopID, long cvrID, long operatingID, string operatingName
        //    , StatisticsType sType, int statisticCount = 1)
        //{
        //    TotalSendCouponStatistics tvs = null;

        //    string only = string.Format("{0}_{1}_{2}_{3}", mallID, shopID, cvrID, (int)sType);
        //    var filter = Filter.And(Filter.Eq(nameof(TotalSendCouponStatistics.MallID), mallID)
        //            , Filter.Eq(nameof(TotalSendCouponStatistics.ShopID), shopID)
        //            , Filter.Eq(nameof(TotalSendCouponStatistics.CVRID), cvrID)
        //            , Filter.Eq(nameof(TotalSendCouponStatistics.StatisticsType), sType)
        //            , Filter.Eq(nameof(TotalSendCouponStatistics.Only), only)
        //            );
        //    var update = Update.Inc(nameof(TotalSendCouponStatistics.Count), statisticCount)
        //        .Set(nameof(TotalSendCouponStatistics.UpdateTime), DateTime.Now);
        //    try
        //    {
        //        tvs = await this.FindOneAndUpdateAsync(filter: filter, update: update, isUpsert: true, writeConcern: WriteConcern.Acknowledged);
        //    }
        //    catch (Exception)
        //    {
        //        #region 多线程时会导致重复报错，报错后表示有数据了，所以直接修改一次就行
        //        try
        //        {
        //            tvs = await this.FindOneAndUpdateAsync(filter: filter, update: update);
        //        }
        //        catch { }
        //        #endregion
        //    }
        //    //finally   //会导致操作日志太多，此处不要也无妨
        //    //{
        //    //    string contentAfter = string.Format("商场ID为【{0}】，商户ID为【{1}】，券模板ID为【{2}】的统计数量+{3}，统计类别为【{4}】", mallID, shopID, cvrID, statisticCount, sType.ToString());
        //    //    //新增日志
        //    //    await olra.InsertAsync(new OperatingLog() { ContentAfter = contentAfter, ContentBefore = "", MallID = mallID, OperatingID = operatingID, OperatingName = operatingName, OperatingTime = DateTime.Now, TableName = TableName, Type = LogType.Statistics });
        //    //}

        //    return tvs;
        //}

        //#endregion
    }
}
