using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 每日领券记录-异步仓储
    /// </summary>
    public class EDGetCouponRecordRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<EDGetCouponRecord, string>
    {
        //#region 新增

        ///// <summary>
        ///// 新增
        ///// </summary>
        ///// <param name="edgcr"></param>
        ///// <returns></returns>
        //public Task Add(EDGetCouponRecord edgcr)
        //{
        //    return this.InsertAsync(edgcr, writeConcern: WriteConcern.Acknowledged);
        //}

        //#endregion

        #region 查询指定天的领取记录

        /// <summary>
        /// 查询指定天的领取记录
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="picmID">投放ID</param>
        /// <param name="getTimeCount">领取日期</param>
        /// <returns></returns>
        public Task<EDGetCouponRecord> Get(long mallID,long picmID, long getTimeCount)
        {
            var filter = Filter.And(
                  Filter.Eq(nameof(EDGetCouponRecord.MallID), mallID),
                  Filter.Eq(nameof(EDGetCouponRecord.GetTimeCount), getTimeCount),
                  Filter.Eq(nameof(EDGetCouponRecord.PICMID), picmID));
            return this.GetAsync(filter);
        }

        #endregion

        #region 查询指定天的领取记录

        /// <summary>
        /// 查询指定天的领取记录
        /// </summary>
        /// <param name="picmIDList">投放ID集合</param>
        /// <param name="getTimeCount"></param>
        /// <returns></returns>
        public Task<List<EDGetCouponRecord>> GetList(long mallID, List<long> picmIDList, long getTimeCount)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(EDGetCouponRecord.MallID), mallID),
                Filter.Eq(nameof(EDGetCouponRecord.GetTimeCount), getTimeCount),
                Filter.In(nameof(EDGetCouponRecord.PICMID),picmIDList));
            return this.GetListAsync(filter);
        }

        #endregion

        #region 更新当日领取数量

        /// <summary>
        /// 更新当日领取数量
        /// </summary>
        /// <param name="picmID">投放ID</param>
        /// <param name="maxCount">当日最大领取数量</param>
        /// <param name="getTimeCount">当日日期的天数</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="isEDMaxGetInfinite">是否开启每日无限领取</param>
        /// <returns></returns>
        public async Task<EDGetCouponRecord> UpdateGetCount(long picmID, int maxCount, long getTimeCount, long mallID, bool isEDMaxGetInfinite)
        {
            var filter = Filter.Eq(nameof(EDGetCouponRecord.PICMID), picmID)
                 & Filter.Eq(nameof(EDGetCouponRecord.MallID), mallID)
                 & Filter.Eq(nameof(EDGetCouponRecord.GetTimeCount), getTimeCount);

            var data = await this.GetAsync(filter);
            if (data != null)
            {
                if (!isEDMaxGetInfinite && data.Count + 1 > maxCount)
                {
                    return null;
                }
                else
                {
                    filter = Filter.And(filter, Filter.Lt(nameof(EDGetCouponRecord.Count), maxCount));
                }
                var update = Update.Inc(nameof(EDGetCouponRecord.Count), 1);
                return await this.FindOneAndUpdateAsync(filter, update);
            }
            else if (data == null)
            {
                var edgcr = new EDGetCouponRecord();
                edgcr.MallID = mallID;
                edgcr.PICMID = picmID;
                edgcr.GetTimeCount = getTimeCount;
                edgcr.Count = 1;
                await this.InsertAsync(edgcr);
                return edgcr;
            }
            return null;
        }

        #endregion

        #region 重置每日统计数量(-1操作)

        /// <summary>
        /// 重置每日统计数量(-1操作)
        /// </summary>
        /// <param name="picmID">投放ID</param>
        /// <param name="getTimeCount">当日日期的天数</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public Task<EDGetCouponRecord> RestoreCount(long picmID, long getTimeCount, long mallID)
        {
            var filter = Filter.Eq(nameof(EDGetCouponRecord.PICMID), picmID)
                 & Filter.Eq(nameof(EDGetCouponRecord.MallID), mallID)
                 & Filter.Eq(nameof(EDGetCouponRecord.GetTimeCount), getTimeCount);
            var update = Update.Inc(nameof(EDGetCouponRecord.Count), -1);
            return this.FindOneAndUpdateAsync(filter, update);
        }

        #endregion

        #region 更新当日领取数量[撤销]

        /// <summary>
        /// 更新当日领取数量[撤销]
        /// </summary>
        /// <param name="picmID">投放ID</param>
        /// <param name="getTimeCount">当日日期的天数</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<EDGetCouponRecord> UpdateGetCountCancel(long picmID, long getTimeCount, long mallID)
        {
            var filter = Filter.Eq(nameof(EDGetCouponRecord.PICMID), picmID)
             & Filter.Eq(nameof(EDGetCouponRecord.MallID), mallID)
             & Filter.Eq(nameof(EDGetCouponRecord.GetTimeCount), getTimeCount)
             & Filter.Gte(nameof(EDGetCouponRecord.Count), 1);
            var update = Update.Inc(nameof(EDGetCouponRecord.Count), -1);
            return await this.FindOneAndUpdateAsync(filter, update);
        }

        #endregion

        #region 更新当日领取数量[撤销回滚]

        /// <summary>
        /// 更新当日领取数量[撤销回滚]
        /// </summary>
        /// <param name="picmID">投放ID</param>
        /// <param name="getTimeCount">当日日期的天数</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<EDGetCouponRecord> UpdateGetCountRollback(long picmID, long getTimeCount, long mallID)
        {
            var filter = Filter.Eq(nameof(EDGetCouponRecord.PICMID), picmID)
             & Filter.Eq(nameof(EDGetCouponRecord.MallID), mallID)
             & Filter.Eq(nameof(EDGetCouponRecord.GetTimeCount), getTimeCount);

            var update = Update.Inc(nameof(EDGetCouponRecord.Count), 1);
            return await this.FindOneAndUpdateAsync(filter, update);
        }

        #endregion
    }
}
