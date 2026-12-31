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

namespace Mc.CardVoucher.MP.Repository.Statistics
{
    /// <summary>
    /// 卡券渠道投放统计
    /// </summary>
    public class CouponChannelStatisticsRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<CouponChannelStatistics, string>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        private const string TableName = nameof(CouponChannelStatistics);

        /// <summary>
        /// 日志记录-异步仓储
        /// </summary>
        private OperatingLogRepositoryAsync olra
        {
            get { return RepositoryContainer.Resolve<OperatingLogRepositoryAsync>(); }
        }

        #endregion

        #region 统计

        /// <summary>
        /// 统计
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="cvrID">卡券ID</param>
        /// <param name="putInChannelID">投放渠道ID</param>
        /// <param name="count">投放卡券库存数</param>
        /// <param name="operatingID">操作人ID</param>
        /// <param name="OperatingName">操作人用户姓名</param>
        /// <returns></returns>
        public async Task<bool> Statistics(long mallID, long cvrID, string putInChannelID, int count, long operatingID, string OperatingName)
        {
            CouponChannelStatistics gcs;
            try
            {
               var filter = Filter.And(
                    Filter.Eq(nameof(DailyVerifyStatistics.MallID), mallID),
                    Filter.Eq(nameof(CouponChannelStatistics.CardVoucherRuleID), cvrID),
                    Filter.Eq(nameof(CouponChannelStatistics.PutInChannelID), putInChannelID));
                var update = Update.Inc(nameof(CouponChannelStatistics.Count), count).Set(nameof(CouponChannelStatistics.CreateTime), DateTime.Now);
                gcs = await this.FindOneAndUpdateAsync(filter: filter, update: update, isUpsert: true);
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                string contentAfter = string.Format("商场ID为【{0}】，卡券ID为【{1}】，投放渠道ID为【{2}】的统计数量+{3}", mallID, cvrID, putInChannelID, count);
                //新增日志
                await olra.Add(new OperatingLog() { ContentAfter = contentAfter, ContentBefore = "", MallID = mallID, OperatingID = operatingID, OperatingName = OperatingName, OperatingTime = DateTime.Now, TableName = TableName, Type = Enum.LogType.Statistics });
            }

            return gcs == null ? false : true;
        }

        #endregion
    }
}
