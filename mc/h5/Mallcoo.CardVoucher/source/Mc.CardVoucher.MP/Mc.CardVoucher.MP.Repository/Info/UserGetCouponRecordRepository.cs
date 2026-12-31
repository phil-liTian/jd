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
    #region 用户领取券记录-异步仓储

    /// <summary>
    /// 用户领取券记录仓储
    /// </summary>
    public class UserGetCouponRecordRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<UserGetCouponRecord, string>
    {
        #region 新增

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="ugcr"></param>
        /// <returns></returns>
        public System.Threading.Tasks.Task Add(UserGetCouponRecord ugcr)
        {
            return this.InsertAsync(ugcr);
        }

        #endregion

        #region 查询用户领取券的记录

        /// <summary>
        /// 查询用户领取券的记录
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <param name="picmID">投放ID</param>
        /// <returns></returns>
        public Task<UserGetCouponRecord> Get(long uid, long picmID)
        {
            var filter = Filter.Eq(nameof(UserGetCouponRecord.UID), uid) & Filter.Eq(nameof(UserGetCouponRecord.PICMID), picmID);
            return this.GetAsync(filter);
        }

        #endregion

        #region 更新用户领取数量

        /// <summary>
        /// 更新用户领取数量
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <param name="picmID">投放ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="maxCount">用户最多领取数量</param>
        /// <param name="isEPMaxGetInfinite">是否开启每人无限领取</param>
        /// <returns></returns>
        public async Task<UserGetCouponRecord> UpdateUserGetCount(long uid, long picmID, long mallID, int maxCount, bool isEPMaxGetInfinite)
        {
            var filter = Filter.Eq(nameof(UserGetCouponRecord.UID), uid)
                 & Filter.Eq(nameof(UserGetCouponRecord.PICMID), picmID)
                 & Filter.Eq(nameof(UserGetCouponRecord.MallID), mallID);
            var data = await this.GetAsync(filter);
            if (data != null)
            {
                if (!isEPMaxGetInfinite && data.Count + 1 > maxCount)
                {
                    return null;
                }
                else
                {
                    filter = Filter.And(filter, Filter.Lt(nameof(UserGetCouponRecord.Count), maxCount));
                }
                var update = Update.Inc(nameof(UserGetCouponRecord.Count), 1);
                return await this.FindOneAndUpdateAsync(filter, update);
            }
            else if (data == null)
            {
                var ugcr = new UserGetCouponRecord();
                ugcr.UID = uid;
                ugcr.PICMID = picmID;
                ugcr.MallID = mallID;
                ugcr.Count = 1;
                await this.InsertAsync(ugcr);
                return ugcr;
            }
            return null;
        }

        #endregion

        #region 重置每日统计数量(-1操作)

        /// <summary>
        /// 重置每日统计数量(-1操作)
        /// </summary>
        /// <param name="picmID">投放ID</param>
        /// <param name="uid">用户ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public Task<UserGetCouponRecord> RestoreCount(long picmID, long uid, long mallID)
        {
            var filter = Filter.Eq(nameof(UserGetCouponRecord.UID), uid)
                 & Filter.Eq(nameof(UserGetCouponRecord.PICMID), picmID)
                 & Filter.Eq(nameof(UserGetCouponRecord.MallID), mallID);
            var update = Update.Inc(nameof(UserGetCouponRecord.Count), -1);
            return this.FindOneAndUpdateAsync(filter, update);
        }

        #endregion

        #region 更新用户领取数量[撤销]

        /// <summary>
        /// 更新用户领取数量[撤销]
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <param name="picmID">投放ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<UserGetCouponRecord> UpdateUserGetCountCancel(long uid, long picmID, long mallID)
        {
            var filter = Filter.Eq(nameof(UserGetCouponRecord.UID), uid)
                 & Filter.Eq(nameof(UserGetCouponRecord.PICMID), picmID)
                 & Filter.Eq(nameof(UserGetCouponRecord.MallID), mallID)
                 & Filter.Gte(nameof(UserGetCouponRecord.Count), 1);
            var update = Update.Inc(nameof(UserGetCouponRecord.Count), -1);
            return await this.FindOneAndUpdateAsync(filter, update);

        }

        #endregion

        #region 更新用户领取数量[撤销回滚]

        /// <summary>
        /// 更新用户领取数量[撤销]
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <param name="picmID">投放ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<UserGetCouponRecord> UpdateUserGetCountRollback(long uid, long picmID, long mallID)
        {
            var filter = Filter.Eq(nameof(UserGetCouponRecord.UID), uid)
                 & Filter.Eq(nameof(UserGetCouponRecord.PICMID), picmID)
                 & Filter.Eq(nameof(UserGetCouponRecord.MallID), mallID);
            var update = Update.Inc(nameof(UserGetCouponRecord.Count), 1);
            return await this.FindOneAndUpdateAsync(filter, update);

        }

        #endregion
    }

    #endregion
}
