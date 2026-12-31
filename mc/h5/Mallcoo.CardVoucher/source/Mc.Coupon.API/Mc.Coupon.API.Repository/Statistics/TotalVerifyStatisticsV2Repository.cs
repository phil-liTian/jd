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
    /// 累计核销统计-异步仓储
    /// </summary>
    public class TotalVerifyStatisticsV2RepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<TotalVerifyStatisticsV2, string>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        private const string TableName = nameof(TotalVerifyStatisticsV2);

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
            //finally   //会导致操作日志太多，此处不要也无妨
            //{
            //    string contentAfter = string.Format("商场ID为【{0}】，商户ID为【{1}】，券模板ID为【{2}】的统计数量+{3}，统计类别为【{4}】", mallID, shopID, cvrID, statisticCount, sType.ToString());
            //    //新增日志
            //    await olra.InsertAsync(new OperatingLog() { ContentAfter = contentAfter, ContentBefore = "", MallID = mallID, OperatingID = operatingID, OperatingName = operatingName, OperatingTime = DateTime.Now, TableName = TableName, Type = LogType.Statistics });
            //}

            return tvs;
        }

        #endregion

        #region 撤销核销统计

        /// <summary>
        /// 撤销核销统计
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="cvrID">券模板ID</param>
        /// <param name="operatingID">操作人ID</param>
        /// <param name="operatingName">操作人名称</param>
        /// <param name="sType">统计类别</param>
        /// <param name="statisticCount">统计数量（默认+1）</param>
        /// <returns></returns>
        public async Task<TotalVerifyStatisticsV2> CancelStatistics(long mallID, long shopID, long cvrID, long operatingID
            , string operatingName, StatisticsType sType, int statisticCount = 1)
        {
            TotalVerifyStatisticsV2 tvs;
            try
            {
                var filter = Filter.And(Filter.Eq(nameof(TotalVerifyStatisticsV2.MallID), mallID)
                    , Filter.Eq(nameof(TotalVerifyStatisticsV2.ShopID), shopID)
                    , Filter.Eq(nameof(TotalVerifyStatisticsV2.CVRID), cvrID)
                    , Filter.Eq(nameof(TotalVerifyStatisticsV2.StatisticsType), sType));
                var update = Update.Inc(nameof(TotalVerifyStatisticsV2.CancelCount), statisticCount);
                tvs = await this.FindOneAndUpdateAsync(filter: filter, update: update);
            }
            catch (Exception)
            {
                return null;
            }
            //finally //会导致操作日志太多，此处不要也无妨
            //{
            //    string contentAfter = string.Format("商场ID为【{0}】，商户ID为【{1}】，券模板ID为【{2}】的撤销统计数量+{3}", mallID, shopID, cvrID, statisticCount);
            //    //新增日志
            //    await olra.InsertAsync(new OperatingLog() { ContentAfter = contentAfter, ContentBefore = "", MallID = mallID, OperatingID = operatingID, OperatingName = operatingName, OperatingTime = DateTime.Now, TableName = TableName, Type = LogType.Statistics });
            //}

            return tvs;
        }

        #endregion
    }
}
