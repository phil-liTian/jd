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
    /// 每日核销统计-异步仓储
    /// </summary>
    public class DailyVerifyStatisticsV2RepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<DailyVerifyStatisticsV2, string>
    {
        #region 核销统计
        /// <summary>
        /// 核销统计
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="cvrID">券模板ID</param>
        /// <param name="createTimeCount">日期的天数</param>
        /// <param name="operatingID">操作人ID</param>
        /// <param name="operatingName">操作人名称</param>
        /// <param name="sType">统计类别</param>
        /// <param name="statisticCount">统计数量（默认+1）</param>
        /// <returns></returns>
        public async Task<DailyVerifyStatisticsV2> Statistics(long mallID, long shopID, long cvrID, long createTimeCount, long operatingID
            , string operatingName, StatisticsType sType, int statisticCount = 1)
        {
            DailyVerifyStatisticsV2 dvs = null;

            string only = string.Format("{0}_{1}_{2}_{3}_{4}", mallID, shopID, cvrID, (int)sType, createTimeCount);
            var filter = Filter.And(
                     Filter.Eq(nameof(DailyVerifyStatisticsV2.MallID), mallID),
                     Filter.Eq(nameof(DailyVerifyStatisticsV2.ShopID), shopID),
                     Filter.Eq(nameof(DailyVerifyStatisticsV2.CVRID), cvrID),
                     Filter.Eq(nameof(DailyVerifyStatisticsV2.StatisticsType), sType),
                     Filter.Eq(nameof(DailyVerifyStatisticsV2.CreateTimeCount), createTimeCount),
                     Filter.Eq(nameof(DailyVerifyStatisticsV2.Only), only)
                     );
            var update = Update
                .Inc(nameof(DailyVerifyStatisticsV2.Count), statisticCount)
                .Set(nameof(DailyVerifyStatisticsV2.CreateTime), DateTime.Now);
            try
            {
                dvs = await this.FindOneAndUpdateAsync(filter: filter, update: update, isUpsert: true, writeConcern: WriteConcern.Acknowledged);
            }
            catch (Exception)
            {
                #region 多线程时会导致重复报错，报错后表示有数据了，所以直接修改一次就行
                try
                {
                    dvs = await this.FindOneAndUpdateAsync(filter: filter, update: update);
                }
                catch { }
                #endregion
            }
            return dvs;
        }
        #endregion

    }
}
