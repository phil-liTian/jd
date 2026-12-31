using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Job.Repository;
using Mc.CatCoupon.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.CatCoupon.Job.Service
{
    /// <summary>
    /// 选择券
    /// </summary>
    public class CatOptCouponService
    {
        #region 仓储
        /// <summary>
        /// 券冻结
        /// </summary>
        private CatOptCouponRespository catOptRes
        {
            get
            {
                return GlobalAppContext.ServiceProvider.GetRequiredService<CatOptCouponRespository>();
            }
        }

        #endregion

        #region 查找需要回滚库存的数据
        /// <summary>
        /// 获取需要回滚库存的数据
        /// </summary>
        /// <returns></returns>
        public async Task<CatOptCoupon> GetResetData()
        {
            return await catOptRes.GetResetData();
        }
        #endregion

        #region 查询是否需要解冻的数据
        /// <summary>
        /// 查询是否有需要解冻的数据
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetListCount()
        {
            return await catOptRes.GetListCount();
        }
        #endregion
    }
}
