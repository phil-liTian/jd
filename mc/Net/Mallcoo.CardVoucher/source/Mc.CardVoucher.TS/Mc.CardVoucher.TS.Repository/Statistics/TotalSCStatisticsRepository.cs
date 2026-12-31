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
    /// 发券统计（累计）-异步仓储
    /// </summary>
    public class TotalSCStatisticsRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<TotalSendCouponStatistics, string>
    {
        #region 统计

        /// <summary>
        /// 统计
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="cvrID">券模板ID</param>
        /// <param name="sType">统计类别</param>
        /// <param name="statisticCount">统计数量（默认+1）</param>
        /// <returns></returns>
        public async Task<TotalSendCouponStatistics> Statistics(long mallID, long shopID, long cvrID
            , StatisticsType sType, int statisticCount = 1)
        {
            TotalSendCouponStatistics tvs = null;

            string only = string.Format("{0}_{1}_{2}_{3}", mallID, shopID, cvrID, (int)sType);
            var filter = Filter.And(Filter.Eq(nameof(TotalSendCouponStatistics.MallID), mallID)
                    , Filter.Eq(nameof(TotalSendCouponStatistics.ShopID), shopID)
                    , Filter.Eq(nameof(TotalSendCouponStatistics.CVRID), cvrID)
                    , Filter.Eq(nameof(TotalSendCouponStatistics.StatisticsType), sType)
                    , Filter.Eq(nameof(TotalSendCouponStatistics.Only), only)
                    );
            var update = Update.Inc(nameof(TotalSendCouponStatistics.Count), statisticCount)
                .Set(nameof(TotalSendCouponStatistics.UpdateTime), DateTime.Now);
            try
            {
                tvs = await this.FindOneAndUpdateAsync(filter: filter, update: update, isUpsert: true, writeConcern: WriteConcern.Acknowledged);
            }
            catch (Exception)
            {
                #region 多线程时会导致重复报错，报错后表示有数据了，所以直接修改一次就行
                try
                {
                    tvs = await this.FindOneAndUpdateAsync(filter: filter, update: update);
                }
                catch { }
                #endregion
            }

            return tvs;
        }

        #endregion
    }
}
