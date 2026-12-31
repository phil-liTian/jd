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
    /// 累计核销统计-异步仓储
    /// </summary>
    public class TotalVerifyStatisticsV2RepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<TotalVerifyStatisticsV2, string>
    {
        #region 核销统计
        /// <summary>
        /// 核销统计
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="cvrID">券模板ID</param>
        /// <param name="operatingID">操作人ID</param>
        /// <param name="operatingName">操作人名称</param>
        /// <param name="sType">统计类别</param>
        /// <param name="statisticCount">统计数量（默认+1）</param>
        /// <returns></returns>
        public async Task<TotalVerifyStatisticsV2> Statistics(long mallID, long shopID, long cvrID, long operatingID, string operatingName
            , StatisticsType sType, int statisticCount = 1)
        {
            TotalVerifyStatisticsV2 tvs = null;

            string only = string.Format("{0}_{1}_{2}_{3}", mallID, shopID, cvrID, (int)sType);
            var filter = Filter.And(Filter.Eq(nameof(TotalVerifyStatisticsV2.MallID), mallID)
                    , Filter.Eq(nameof(TotalVerifyStatisticsV2.ShopID), shopID)
                    , Filter.Eq(nameof(TotalVerifyStatisticsV2.CVRID), cvrID)
                    , Filter.Eq(nameof(TotalVerifyStatisticsV2.StatisticsType), sType)
                    , Filter.Eq(nameof(TotalVerifyStatisticsV2.Only), only)
                    );
            var update = Update.Inc(nameof(TotalVerifyStatisticsV2.Count), statisticCount)
                .Set(nameof(TotalVerifyStatisticsV2.UpdateTime), DateTime.Now);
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
