using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 券中心 - 渠道配置仓储
    /// </summary>
    public class PlatformConfigRepositoryAsync : CouponCenterRepositoryAsync_Mongo<PlatformConfig, string>
    {
        /// <summary>
        /// 获取指定商场所有可用的券渠道
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<List<PlatformConfig>> GetListByMall(long mallID)
        {
            //标准渠道 或者 定制但是可以被此商场使用的渠道
            var filter = Filter.Where(x => x.StandardType == Enum.StandardType.Standard || (x.StandardType == Enum.StandardType.Custom && x.MallIDList.Contains(mallID)));
            return await GetListAsync(filter);
        }
    }
}
