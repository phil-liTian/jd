using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Repository
{
    /// <summary>
    /// 权限表--异步仓储
    /// </summary>
    public class AuthorityRepositoryAsync : OpenPlatformBaseRepositoryAsync_Mongo<Authority, long>
    {
        #region 查询[接口名称]

        /// <summary>
        /// 查询[接口名称]
        /// </summary>
        /// <param name="APIName">接口名称(例：/coupon/getCoupon)</param>
        /// <returns></returns>
        public Task<Authority> GetByAPIName(string APIName)
        {
            var filter = Filter.Eq(nameof(Authority.APIName), APIName.ToLower());
            return this.GetAsync(filter);
        }

        #endregion
    }
}
