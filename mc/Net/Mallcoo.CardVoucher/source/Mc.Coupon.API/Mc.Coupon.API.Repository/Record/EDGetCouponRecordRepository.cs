using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository
{
    /// <summary>
    /// 每日领券记录-异步仓储
    /// </summary>
    public class EDGetCouponRecordRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<EDGetCouponRecord, string>
    {
        //#region 查询指定天的领取记录

        ///// <summary>
        ///// 查询指定天的领取记录
        ///// </summary>
        ///// <param name="picmID">投放ID</param>
        ///// <param name="getTimeCount">领取日期</param>
        ///// <returns></returns>
        //public Task<EDGetCouponRecord> Get(long picmID, long getTimeCount)
        //{
        //    var filter = Filter.Eq(nameof(EDGetCouponRecord.GetTimeCount), getTimeCount) & Filter.Eq(nameof(EDGetCouponRecord.PICMID), picmID);
        //    return this.GetAsync(filter);
        //}

        //#endregion

        //#region 查询指定天的领取记录

        ///// <summary>
        ///// 查询指定天的领取记录
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="picmID">投放ID</param>
        ///// <param name="getTimeCount">领取日期</param>
        ///// <returns></returns>
        //public Task<EDGetCouponRecord> Get(long mallID, long picmID, long getTimeCount)
        //{
        //    var filter = Filter.And(
        //          Filter.Eq(nameof(EDGetCouponRecord.MallID), mallID),
        //          Filter.Eq(nameof(EDGetCouponRecord.GetTimeCount), getTimeCount),
        //          Filter.Eq(nameof(EDGetCouponRecord.PICMID), picmID));
        //    return this.GetAsync(filter);
        //}

        //#endregion
        
        #region 更新当日领取数量（+1操作）

        /// <summary>
        /// 更新当日领取数量（+1操作）
        /// </summary>
        /// <param name="picmID">投放ID</param>
        /// <param name="maxCount">当日最大领取数量</param>
        /// <param name="getTimeCount">当日日期的天数</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="isEDMaxGetInfinite">是否开启每日无限领取</param>
        /// <returns></returns>
        public async Task<EDGetCouponRecord> UpdateGetCount(long picmID, int maxCount, long getTimeCount, long mallID, bool isEDMaxGetInfinite)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(EDGetCouponRecord.PICMID), picmID),
                Filter.Eq(nameof(EDGetCouponRecord.MallID), mallID),
                Filter.Eq(nameof(EDGetCouponRecord.GetTimeCount), getTimeCount));
            var data = await GetAsync(filter);

            #region 当前没有时，新增一条记录
            if (data == null)
            {
                data = new EDGetCouponRecord
                {
                    MallID = mallID,
                    PICMID = picmID,
                    GetTimeCount = getTimeCount,
                    Count = 1
                };
                try
                {
                    await InsertAsync(data, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                    return data;
                }
                catch
                {
                    //一般是因为并发触发了唯一索引报错，所以此处再获取一次
                    data = await GetAsync(filter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }
            }
            if (data == null) { return null; }
            #endregion

            if (!isEDMaxGetInfinite && data.Count >= maxCount)
            {
                return null;
            }
            //没有开启无限领取时，才需要maxCount当作查询条件
            if (!isEDMaxGetInfinite)
            {
                filter = Filter.And(filter, Filter.Lt(nameof(EDGetCouponRecord.Count), maxCount));
            }
            var update = Update.Inc(nameof(EDGetCouponRecord.Count), 1);
            return await FindOneAndUpdateAsync(filter, update);
        }

        ///// <summary>
        ///// 更新当日领取数量（+1操作）【有并发问题，废弃】
        ///// </summary>
        ///// <param name="picmID">投放ID</param>
        ///// <param name="maxCount">当日最大领取数量</param>
        ///// <param name="getTimeCount">当日日期的天数</param>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="isEDMaxGetInfinite">是否开启每日无限领取</param>
        ///// <returns></returns>
        //public async Task<EDGetCouponRecord> UpdateGetCount(long picmID, int maxCount, long getTimeCount, long mallID, bool isEDMaxGetInfinite)
        //{
        //    var filter = Filter.And(
        //        Filter.Eq(nameof(EDGetCouponRecord.PICMID), picmID),
        //        Filter.Eq(nameof(EDGetCouponRecord.MallID), mallID),
        //        Filter.Eq(nameof(EDGetCouponRecord.GetTimeCount), getTimeCount));
        //    var data = await GetAsync(filter);
        //    if (data != null)
        //    {
        //        if (!isEDMaxGetInfinite && data.Count >= maxCount)
        //        {
        //            return null;
        //        }
        //        //没有开启无限领取时，才需要maxCount当作查询条件
        //        if (!isEDMaxGetInfinite)
        //        {
        //            filter = Filter.And(filter, Filter.Lt(nameof(EDGetCouponRecord.Count), maxCount));
        //        }
        //        var update = Update.Inc(nameof(EDGetCouponRecord.Count), 1);
        //        return await FindOneAndUpdateAsync(filter, update);
        //    }
        //    else
        //    {
        //        var edgcr = new EDGetCouponRecord();
        //        edgcr.MallID = mallID;
        //        edgcr.PICMID = picmID;
        //        edgcr.GetTimeCount = getTimeCount;
        //        edgcr.Count = 1;
        //        try
        //        {
        //            await InsertAsync(edgcr, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
        //            return edgcr;
        //        }
        //        catch { return null; }
        //    }
        //}

        #endregion

        #region 重置每日统计数量(-1操作)

        /// <summary>
        /// 重置每日统计数量(-1操作)
        /// </summary>
        /// <param name="picmID">投放ID</param>
        /// <param name="getTimeCount">当日日期的天数</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="count">领取数量</param>
        /// <returns></returns>
        public Task<EDGetCouponRecord> RestoreCount(long picmID, long getTimeCount, long mallID, int count = 1)
        {
            var filter = Filter.Eq(nameof(EDGetCouponRecord.PICMID), picmID)
                 & Filter.Eq(nameof(EDGetCouponRecord.MallID), mallID)
                 & Filter.Eq(nameof(EDGetCouponRecord.GetTimeCount), getTimeCount);
            var update = Update.Inc(nameof(EDGetCouponRecord.Count), -Math.Abs(count));
            return this.FindOneAndUpdateAsync(filter, update);
        }

        #endregion

        //#region 查询指定天的领取记录

        ///// <summary>
        ///// 查询指定天的领取记录
        ///// </summary>
        ///// <param name="picmIDList">投放ID集合</param>
        ///// <param name="getTimeCount"></param>
        ///// <returns></returns>
        //public Task<List<EDGetCouponRecord>> GetList(long mallID, List<long> picmIDList, long getTimeCount)
        //{
        //    var filter = Filter.And(
        //        Filter.Eq(nameof(EDGetCouponRecord.MallID), mallID),
        //        Filter.Eq(nameof(EDGetCouponRecord.GetTimeCount), getTimeCount),
        //        Filter.In(nameof(EDGetCouponRecord.PICMID), picmIDList));
        //    return this.GetListAsync(filter);
        //}

        //#endregion

    }
}
