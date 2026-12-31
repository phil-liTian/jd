using Mc.CardVoucher.Entity.Statistics;
using Mc.CardVoucher.Enum.Basic;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Repository.Statistics
{
    /// <summary>
    /// 发券统计（每日）-异步仓储
    /// </summary>
    public class DailySCStatisticsRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<DailySendCouponStatistics, string>
    {
        #region 统计
        /// <summary>
        /// 统计
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="cvrID">券模板ID</param>
        /// <param name="userName">用户姓名</param>
        /// <param name="createTimeCount">日期的天数</param>
        /// <param name="sType">统计类别</param>
        /// <param name="statisticCount">统计数量（默认+1）</param>
        /// <returns></returns>
        public async Task<DailySendCouponStatistics> Statistics(long mallID, long shopID, long cvrID, long createTimeCount
            , StatisticsType sType, int statisticCount = 1)
        {
            DailySendCouponStatistics dvs = null;

            string only = string.Format("{0}_{1}_{2}_{3}_{4}", mallID, shopID, cvrID, (int)sType, createTimeCount);
            var filter = Filter.And(
                     Filter.Eq(nameof(DailySendCouponStatistics.MallID), mallID),
                     Filter.Eq(nameof(DailySendCouponStatistics.ShopID), shopID),
                     Filter.Eq(nameof(DailySendCouponStatistics.CVRID), cvrID),
                     Filter.Eq(nameof(DailySendCouponStatistics.StatisticsType), sType),
                     Filter.Eq(nameof(DailySendCouponStatistics.CreateTimeCount), createTimeCount),
                     Filter.Eq(nameof(DailySendCouponStatistics.Only), only)
                     );
            var update = Update
                .Inc(nameof(DailySendCouponStatistics.Count), statisticCount)
                .Set(nameof(DailySendCouponStatistics.CreateTime), DateTime.Now);
            try
            {
                dvs = await base.FindOneAndUpdateAsync(filter: filter, update: update, isUpsert: true, writeConcern: WriteConcern.Acknowledged);
            }
            catch (Exception)
            {
                #region 多线程时会导致重复报错，报错后表示有数据了，所以直接修改一次就行
                try
                {
                    dvs = await base.FindOneAndUpdateAsync(filter: filter, update: update);
                }
                catch { }
                #endregion
            }

            return dvs;
        }

        #endregion

    }
}
