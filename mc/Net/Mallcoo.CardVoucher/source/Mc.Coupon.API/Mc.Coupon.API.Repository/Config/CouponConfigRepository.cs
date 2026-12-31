using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository
{
    /// <summary>
    /// 券系统配置-异步仓储
    /// </summary>
    public class CouponConfigRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<CouponConfig, string>
    {
        #region 获取商场关于券系统的配置信息

        /// <summary>
        /// 获取商场关于券系统的配置信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public Task<CouponConfig> Get(long mallID)
        {
            return this.GetAsync(p => p.MallID == mallID);
        }

        /// <summary>
        /// 获取商场关于券系统的配置信息列表
        /// </summary>
        /// <param name="mallIDs">商场ID集合</param>
        /// <returns></returns>
        public async Task<List<CouponConfig>> GetByMallIDs(IEnumerable<long> mallIDs)
        {
            return await base.GetListAsync(p => mallIDs.Contains(p.MallID));
        }

        #endregion
    }
}
