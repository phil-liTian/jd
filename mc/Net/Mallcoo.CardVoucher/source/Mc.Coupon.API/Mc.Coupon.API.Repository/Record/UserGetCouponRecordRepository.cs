using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository
{
    /// <summary>
    /// 用户领取券记录-异步仓储
    /// </summary>
    public class UserGetCouponRecordRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<UserGetCouponRecord, string>
    {
        #region 更新用户领取数量(+1操作)

        /// <summary>
        /// 更新用户领取数量(+1操作)
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <param name="picmID">投放ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="maxCount">用户最多领取数量</param>
        /// <param name="isEPMaxGetInfinite">是否开启每人无限领取</param>
        /// <returns></returns>
        public async Task<UserGetCouponRecord> UpdateUserGetCount(long uid, long picmID, long mallID, int maxCount, bool isEPMaxGetInfinite)
        {
            var filter = Filter.And(Filter.Eq(nameof(UserGetCouponRecord.UID), uid),
                  Filter.Eq(nameof(UserGetCouponRecord.PICMID), picmID),
                  Filter.Eq(nameof(UserGetCouponRecord.MallID), mallID));
            var data = await this.GetAsync(filter);

            #region 当前没有时，新增一条领取记录
            if (data == null)
            {
                data = new UserGetCouponRecord
                {
                    UID = uid,
                    PICMID = picmID,
                    MallID = mallID,
                    Count = 1
                };
                try
                {
                    await this.InsertAsync(data, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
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

            if (!isEPMaxGetInfinite && data.Count >= maxCount)
            {
                return null;
            }
            //没有开启无限领取时，才需要maxCount当作查询条件
            if (!isEPMaxGetInfinite)
            {
                filter = Filter.And(filter, Filter.Lt(nameof(UserGetCouponRecord.Count), maxCount));
            }
            var update = Update.Inc(nameof(UserGetCouponRecord.Count), 1);
            return await this.FindOneAndUpdateAsync(filter, update);
        }

        ///// <summary>
        ///// 更新用户领取数量(+1操作)【废弃，会有并发问题】
        ///// </summary>
        ///// <param name="uid">用户ID</param>
        ///// <param name="picmID">投放ID</param>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="maxCount">用户最多领取数量</param>
        ///// <param name="isEPMaxGetInfinite">是否开启每人无限领取</param>
        ///// <returns></returns>
        //public async Task<UserGetCouponRecord> UpdateUserGetCount(long uid, long picmID, long mallID, int maxCount, bool isEPMaxGetInfinite)
        //{
        //    var filter = Filter.And(Filter.Eq(nameof(UserGetCouponRecord.UID), uid),
        //          Filter.Eq(nameof(UserGetCouponRecord.PICMID), picmID),
        //          Filter.Eq(nameof(UserGetCouponRecord.MallID), mallID));
        //    var data = await this.GetAsync(filter);

        //    if (data != null)
        //    {
        //        if (!isEPMaxGetInfinite && data.Count >= maxCount)
        //        {
        //            return null;
        //        }
        //        //没有开启无限领取时，才需要maxCount当作查询条件
        //        if (!isEPMaxGetInfinite)
        //        {
        //            filter = Filter.And(filter, Filter.Lt(nameof(UserGetCouponRecord.Count), maxCount));
        //        }
        //        var update = Update.Inc(nameof(UserGetCouponRecord.Count), 1);
        //        return await this.FindOneAndUpdateAsync(filter, update);
        //    }
        //    else
        //    {
        //        var ugcr = new UserGetCouponRecord();
        //        ugcr.UID = uid;
        //        ugcr.PICMID = picmID;
        //        ugcr.MallID = mallID;
        //        ugcr.Count = 1;
        //        try
        //        {
        //            await this.InsertAsync(ugcr, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
        //            return ugcr;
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
        /// <param name="uid">用户ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="count">领取数量</param>
        /// <returns></returns>
        public Task<UserGetCouponRecord> RestoreCount(long picmID, long uid, long mallID, int count = 1)
        {
            var filter = Filter.Eq(nameof(UserGetCouponRecord.UID), uid)
                 & Filter.Eq(nameof(UserGetCouponRecord.PICMID), picmID)
                 & Filter.Eq(nameof(UserGetCouponRecord.MallID), mallID);
            var update = Update.Inc(nameof(UserGetCouponRecord.Count), -Math.Abs(count));
            return this.FindOneAndUpdateAsync(filter, update);
        }

        #endregion
    }
}
