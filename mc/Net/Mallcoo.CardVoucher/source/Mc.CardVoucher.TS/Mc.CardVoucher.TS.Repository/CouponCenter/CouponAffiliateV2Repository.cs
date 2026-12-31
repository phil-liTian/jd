using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.CardVoucher.TS.Repository.CouponCenter
{
    /// <summary>
    /// 券中心 - 券附属规则表V2 异步仓储
    /// </summary>
    public class CouponAffiliateV2RepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<CouponAffiliateV2, long>
    {
        /// <summary>
        /// 根据CAV2ID集合批量获取其对应的附属信息 - 【券节点变更通知专用】
        /// </summary>
        /// <param name="cav2IDs">CAV2ID集合（CardVoucherInfo.CAV2ID）</param>
        /// <returns></returns>
        public async Task<List<CouponAffiliateV2>> GetListForUseStateNotify(IEnumerable<long> cav2IDs)
        {
            var filter = Filter.Where(x => cav2IDs.Contains(x.ID));
            var projection = Projection.Include(x => x.ID)
                .Include(x => x.CouponCenterRuleNo)
                .Include(x => x.SingleCosts)
                .Include(x => x.Subsidy)
                .Include(x => x.ShowType)
                .Include(x => x.Remark1)
                .Include(x => x.Remark2)
                .Include(x => x.Remark3)
                .Include(x => x.Remark4);
            return await GetListAsync(filter, projection);
        }

        /// <summary>
        /// 根据CAV2ID集合获取其对应的附属信息 - 【券即将过期时间记录专用】
        /// </summary>
        /// <param name="cav2IDs">CAV2ID集合（CardVoucherInfo.CAV2ID）</param>
        /// <returns></returns>
        public async Task<List<CouponAffiliateV2>> GetListForBeToExpireRecord(IEnumerable<long> cav2IDs)
        {
            var filter = Filter.Where(x => cav2IDs.Contains(x.ID));
            var projection = Projection.Include(x => x.ID).Include(x => x.ExpireMsgTime);

            return await GetListAsync(filter, projection, readPreference: ReadPreference.PrimaryPreferred);
        }
    }
}