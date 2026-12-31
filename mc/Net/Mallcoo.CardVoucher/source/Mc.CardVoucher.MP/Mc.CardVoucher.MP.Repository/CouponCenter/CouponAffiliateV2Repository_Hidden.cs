using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.MongoHidden;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 券中心 - 券附属规则表V2 异步仓储 - 隐藏节点
    /// </summary>
    public class CouponAffiliateV2RepositoryAsync_Hidden : Ext_CardVoucherBaseRepositoryAsync_Mongo_Hidden<CouponAffiliateV2, long>
    {
        /// <summary>
        /// 获取基础列的券附属模板信息列表【导出使用】
        /// </summary>
        /// <param name="cav2IDList">CAV2ID集合</param>
        /// <returns></returns>
        public async Task<List<CouponAffiliateV2>> GetExportList(List<long> cav2IDList)
        {
            var filter = Filter.Where(x => cav2IDList.Contains(x.ID));
            var projection = Projection.Include(x => x.ID).Include(x => x.CouponCenterRuleID).Include(x => x.CouponCenterRuleNo)
                .Include(x => x.GroupRuleNo).Include(x => x.SingleCosts).Include(x => x.Subsidy).Include(x => x.Subtitle)
                .Include(x => x.DiscountAmount).Include(x => x.InsteadMoney).Include(x => x.InsteadTime).Include(x => x.Deductible)
                .Include(x => x.ReduceMoney).Include(x => x.ExchangeInfo).Include(x => x.YouHuiInfo).Include(x => x.Desc)
                .Include(x => x.PartTimeList).Include(x => x.DPTList).Include(x => x.IsAllApplyBusiness).Include(x => x.ApplyChannelList);
            return await GetListAsync(filter: filter, projection: projection);
        }
    }
}