using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository.Record
{
    /// <summary>
    /// 每人每日领取记录 - 异步仓储
    /// </summary>
    public class UserEDGetCouponRecordRepository : Ext_CardVoucherBaseRepositoryAsync_Mongo<UserEDGetCouponRecord, string>
    {
        #region 更新用户领取数量（+1 操作）
        /// <summary>
        /// 更新用户领取数量（+1 操作）
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="picmID">投放ID</param>
        /// <param name="uid">用户ID</param>
        /// <param name="getTimeCount">当日日期的天数</param>
        /// <param name="maxCount">该用户当日最大领取数量</param>
        /// <param name="isEPEDMaxGetInfinite">是否开启了每人每日无限领取（true：开启了）</param>
        /// <returns></returns>
        public async Task<UserEDGetCouponRecord> AddGetCount(long mallID, long picmID, long uid, long getTimeCount, int maxCount, bool isEPEDMaxGetInfinite)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(UserEDGetCouponRecord.PICMID), picmID),
                Filter.Eq(nameof(UserEDGetCouponRecord.MallID), mallID),
                Filter.Eq(nameof(UserEDGetCouponRecord.UID), uid),
                Filter.Eq(nameof(UserEDGetCouponRecord.GetTimeCount), getTimeCount));
            var data = await GetAsync(filter);

            #region 当前没有时，新增一条领取记录
            if (data == null)
            {
                data = new UserEDGetCouponRecord
                {
                    MallID = mallID,
                    PICMID = picmID,
                    UID = uid,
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

            #region 当前有时，更新这条领取记录的数量
            if (!isEPEDMaxGetInfinite && data.Count >= maxCount)
            {
                return null;
            }
            //没有开启无限领取时，才需要maxCount当作查询条件
            if (!isEPEDMaxGetInfinite)
            {
                filter = Filter.And(filter, Filter.Lt(nameof(UserEDGetCouponRecord.Count), maxCount));
            }
            var update = Update.Inc(nameof(UserEDGetCouponRecord.Count), 1);
            return await FindOneAndUpdateAsync(filter, update);
            #endregion
        }
        #endregion

        #region 重置每日统计数量(-1操作)
        /// <summary>
        /// 重置每日统计数量(-1操作)
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="picmID">投放ID</param>
        /// <param name="uid">用户ID</param>
        /// <param name="getTimeCount">当日日期的天数</param>
        /// <param name="count">领取数量</param>
        /// <returns></returns>
        public async Task<UserEDGetCouponRecord> ReduceGetCount(long mallID, long picmID, long uid, long getTimeCount, int count = 1)
        {
            var filter = Filter.Eq(nameof(UserEDGetCouponRecord.PICMID), picmID)
                 & Filter.Eq(nameof(UserEDGetCouponRecord.MallID), mallID)
                 & Filter.Eq(nameof(UserEDGetCouponRecord.UID), uid)
                 & Filter.Eq(nameof(UserEDGetCouponRecord.GetTimeCount), getTimeCount);
            var update = Update.Inc(nameof(UserEDGetCouponRecord.Count), -Math.Abs(count));
            return await this.FindOneAndUpdateAsync(filter, update);
        }
        #endregion
    }
}
