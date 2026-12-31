using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.CardVoucher.Enum;

namespace Mc.Coupon.API.Repository
{
    /// <summary>
    /// 券转赠记录表 - 异步仓储
    /// </summary>
    public class CouponDonationInfoRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<CouponDonationInfo, string>
    {
        #region 新增一条转赠记录【创建转赠接口专用】
        /// <summary>
        /// 新增一条转赠记录
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> Add(CouponDonationInfo entity)
        {
            try
            {
                entity.ID = string.Empty;
                entity.DonationNo = Guid.NewGuid().ToString("N");
                entity.DonationState = DonationState.UnReceive;
                entity.UpdateTime = entity.CreateTime = DateTime.Now;
                entity.State = State.Normal;
                await InsertAsync(entity, writeConcern: WriteConcern.Acknowledged);
                return true;
            }
            catch
            {
                //报错是因为触发了“DonationNo”字段的唯一索引
                return false;
            }
        }
        #endregion

        #region 获取要领取的转赠信息
        /// <summary>
        /// 获取要领取的转赠信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="donationNo">转赠标识号</param>
        /// <returns></returns>
        public async Task<CouponDonationInfo> GetByDonationNo(long mallID, string donationNo)
        {
            var filter = Filter.Where(x => x.DonationNo == donationNo && x.MallID == mallID && x.State == State.Normal);

            return await GetAsync(filter);
        }
        #endregion

        #region 获取用户指定券的处于转赠中的记录
        /// <summary>
        /// 获取用户指定券的处于转赠中的记录
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="couponID">券ID</param>
        /// <returns></returns>
        public async Task<CouponDonationInfo> GetProcessingByCouponID(long mallID, long userID, long couponID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.BestowUserID == userID && x.CVIID == couponID
            && x.DonationState == DonationState.UnReceive && x.State == State.Normal);
            return await GetAsync(filter);

        }
        #endregion

        #region 续期处于转赠中的记录【创建转赠接口专用】
        /// <summary>
        /// 续期处于转赠中的记录：转赠有效期自最近一次发起时间起算1个月，复用旧单号时将有效期起点刷新为当前时间
        /// </summary>
        /// <param name="donationNo">转赠标识号</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task Renew(string donationNo, long mallID)
        {
            var nowTime = DateTime.Now;

            var filter = Filter.Where(x => x.DonationNo == donationNo && x.MallID == mallID && x.State == State.Normal
            && x.DonationState == DonationState.UnReceive);
            var update = Update
                .Set(x => x.CreateTime, nowTime)
                .Set(x => x.UpdateTime, nowTime);

            await UpdateOneAsync(filter, update);
        }
        #endregion

        #region 获取用户指定券的已转赠的记录总数量
        /// <summary>
        /// 获取用户指定券的已转赠的记录总数量
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="couponID">券ID</param>
        /// <returns></returns>
        public async Task<long> GetReceiveCountByCouponID(long mallID, long userID, long couponID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.BestowUserID == userID && x.CVIID == couponID
            && x.DonationState == DonationState.Receive && x.State == State.Normal);
            return await CountAsync(filter);
        }
        #endregion

        #region 领取转赠【领取转赠接口专用】
        /// <summary>
        /// 领取转赠
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="donationNo">转赠标识号</param>
        /// <param name="acceptUserID">受赠用户ID</param>
        /// <returns></returns>
        public async Task<CouponDonationInfo> Receive(long mallID, string donationNo, long acceptUserID)
        {
            var nowTime = DateTime.Now;

            var filter = Filter.Where(x => x.DonationNo == donationNo && x.MallID == mallID && x.State == State.Normal
            && x.DonationState == DonationState.UnReceive);
            var update = Update
                .Set(x => x.AcceptUserID, acceptUserID)
                .Set(x => x.AcceptTime, nowTime)
                .Set(x => x.DonationState, DonationState.Receive)
                .Set(x => x.UpdateTime, nowTime);

            return await FindOneAndUpdateAsync(filter, update);
        }
        #endregion

        #region 领取转赠回滚【内部使用】
        /// <summary>
        /// 领取转赠回滚【内部使用】
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <returns></returns>
        public async Task ReceiveRollBack(string id)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update
                .Set(x => x.AcceptUserID, 0)
                .Set(x => x.AcceptName, null)
                .Set(x => x.AcceptMobile, null)
                .Set(x => x.AcceptTime, DateTime.MinValue)
                .Set(x => x.DonationState, DonationState.UnReceive)
                .Set(x => x.UpdateTime, DateTime.Now);

            await UpdateOneAsync(filter, update);
        }
        #endregion
    }
}
