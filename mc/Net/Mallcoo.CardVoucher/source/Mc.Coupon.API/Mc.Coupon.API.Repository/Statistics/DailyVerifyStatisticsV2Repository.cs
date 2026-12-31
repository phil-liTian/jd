using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Entity.Statistics;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.Enum.Basic;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository.Statistics
{
    /// <summary>
    /// 每日核销统计-异步仓储
    /// </summary>
    public class DailyVerifyStatisticsV2RepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<DailyVerifyStatisticsV2, string>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        private const string TableName = nameof(DailyVerifyStatisticsV2);

        /// <summary>
        /// 日志记录-异步仓储
        /// </summary>
        private OperatingLogRepositoryAsync olra
        {
            get { return RepositoryContainer.Resolve<OperatingLogRepositoryAsync>(); }
        }

        #endregion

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
                dvs = await this.FindOneAndUpdateAsync(filter: filter, update: update, isUpsert: true,writeConcern:WriteConcern.Acknowledged);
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
            //finally   //会导致操作日志太多，此处不要也无妨
            //{
            //    string contentAfter = string.Format("商场ID为【{0}】，商户ID为【{1}】，券模板ID为【{2}】的统计数量+{3}，统计类别为【{4}】", mallID, shopID, cvrID, statisticCount, sType.ToString());
            //    //新增日志
            //    await olra.InsertAsync(new OperatingLog() { ContentAfter = contentAfter, ContentBefore = "", MallID = mallID, OperatingID = operatingID, OperatingName = operatingName, OperatingTime = DateTime.Now, TableName = TableName, Type = LogType.Statistics });
            //}

            return dvs;
        }

        #endregion

        #region 撤销核销统计

        /// <summary>
        /// 撤销核销统计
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
        public async Task<DailyVerifyStatisticsV2> CancelStatistics(long mallID, long shopID, long cvrID, long createTimeCount, long operatingID
            , string operatingName, StatisticsType sType, int statisticCount = 1)
        {
            DailyVerifyStatisticsV2 dvs = null;
            try
            {
                var filter = Filter.And(
                     Filter.Eq(nameof(DailyVerifyStatisticsV2.MallID), mallID),
                     Filter.Eq(nameof(DailyVerifyStatisticsV2.ShopID), shopID),
                     Filter.Eq(nameof(DailyVerifyStatisticsV2.CVRID), cvrID),
                     Filter.Eq(nameof(DailyVerifyStatisticsV2.StatisticsType), sType),
                     Filter.Eq(nameof(DailyVerifyStatisticsV2.CreateTimeCount), createTimeCount));
                var update = Update.Inc(nameof(DailyVerifyStatisticsV2.CancelCount), 1);
                dvs = await this.FindOneAndUpdateAsync(filter: filter, update: update);
            }
            catch (Exception)
            {
                return null;
            }
            //finally   //会导致操作日志太多，此处不要也无妨
            //{
            //    string contentAfter = string.Format("商场ID为【{0}】，商户ID为【{1}】，券模板ID为【{2}】的撤销统计数量+{3}，，统计类别为【{4}】", mallID, shopID, cvrID, statisticCount, sType.ToString());
            //    //新增日志
            //    await olra.InsertAsync(new OperatingLog() { ContentAfter = contentAfter, ContentBefore = "", MallID = mallID, OperatingID = operatingID, OperatingName = operatingName, OperatingTime = DateTime.Now, TableName = TableName, Type = LogType.Statistics });
            //}

            return dvs;
        }

        #endregion
    }
}
