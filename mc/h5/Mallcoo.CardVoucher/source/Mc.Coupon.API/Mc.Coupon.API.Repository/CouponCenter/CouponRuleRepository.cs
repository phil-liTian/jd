using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.Coupon.API.Repository
{
    /// <summary>
    /// 券中心 - 券模板配置映射表
    /// </summary>
    public class CouponRuleRepositoryAsync : CouponCenterRepositoryAsync_Mongo<CouponRule, long>
    {
        #region 获取对应券中心模板集合数据【发券接口专用】
        /// <summary>
        /// 获取对应券中心模板集合数据【发券接口专用】
        /// </summary>
        /// <param name="platformIDs">平台券模板ID集合</param>
        /// <param name="platformType">平台类别</param>
        /// <returns></returns>
        public async Task<List<CouponRule>> GetListForSend(IEnumerable<long> platformIDs, int platformType)
        {
            var filter = Filter.Where(x => platformIDs.Contains(x.PlatformID) && x.PlatformType == platformType);
            var projection = Projection
                .Include(x => x.ID)
                .Include(x => x.PlatformID)
                .Include(x => x.PlatformType)
                .Include(x => x.RuleNo);
            return await GetListAsync(filter, projection);
        }
        #endregion
    }
}
