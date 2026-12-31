using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.CardVoucher.TS.Repository.Coupon
{
    /// <summary>
    /// 券转赠记录表 - 异步仓储
    /// </summary>
    public class CouponDonationInfoRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<CouponDonationInfo, string>
    {
        #region 根据ID获取对应的券转赠信息
        /// <summary>
        /// 根据ID获取对应的券转赠信息
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<CouponDonationInfo> GetByID(string id)
        {
            var filter = Filter.Where(x => x.ID == id);
            var projection = Projection.Exclude(x => x.CreateTime).Exclude(x => x.UpdateTime).Exclude(x => x.State);

            return await GetAsync(filter, projection, readPreference: ReadPreference.PrimaryPreferred);
        }
        #endregion

        #region 用户信息补全
        /// <summary>
        /// 用户信息补全
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userName"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public async Task UserInfoCompletion(string id, string userName, string mobile)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update
                .Set(x => x.AcceptName, userName)
                .Set(x => x.AcceptMobile, mobile)
                .Set(x => x.UpdateTime, DateTime.Now);

            await UpdateOneAsync(filter, update);
        }
        #endregion
    }
}
