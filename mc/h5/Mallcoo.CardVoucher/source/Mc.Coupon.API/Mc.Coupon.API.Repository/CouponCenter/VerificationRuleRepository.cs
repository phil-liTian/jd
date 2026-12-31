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
    /// 核销规则表 仓储
    /// </summary>
    public class VerificationRuleRepositoryAsync : CouponCenterRepositoryAsync_Mongo<VerificationRule, long>
    {
        #region 根据版本ID获取其对应的核销商户信息【单条】【批量】
        /// <summary>
        /// 根据版本ID集合获取对应的核销商户信息
        /// </summary>
        /// <param name="versionIDs">版本ID集合</param>
        /// <returns></returns>
        public async Task<List<VerificationRule>> GetListByVersionIDs(IEnumerable<long> versionIDs)
        {
            return await GetListAsync(x => versionIDs.Contains(x.ID));
        }

        /// <summary>
        /// 根据版本ID获取对应的核销商户信息
        /// </summary>
        /// <param name="versionID">版本ID</param>
        /// <returns></returns>
        public async Task<VerificationRule> GetByVerisionID(long versionID)
        {
            return await GetAsync(x => x.ID == versionID);
        }
        #endregion
    }
}
