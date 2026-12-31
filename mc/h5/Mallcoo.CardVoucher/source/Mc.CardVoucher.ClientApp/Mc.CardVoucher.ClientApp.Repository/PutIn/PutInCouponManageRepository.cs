using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.CardVoucher.ClientApp.Repository
{
    /// <summary>
    /// 投放券管理-异步仓储
    /// </summary>
    public class PutInCouponManageRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<PutInCouponManage, long>
    {
        /// <summary>
        /// 根据投放ID获取其对应的券规则ID
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="picmID">投放ID</param>
        /// <returns></returns>
        public async Task<long> GetRuleIDByID(long mallID, long picmID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ID == picmID);
            var projection = Projection.Include(x => x.ID).Include(x => x.CardVoucherRuleID);

            PutInCouponManage picm = await base.GetAsync(filter: filter, projection: projection);
            if (picm != null) { return picm.CardVoucherRuleID; }

            return 0;
        }

        /// <summary>
        /// 根据投放ID集合获取其对应的券规则ID集合
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="picmIDs">投放ID集合</param>
        /// <returns></returns>
        public async Task<List<PutInCouponManage>> GetRuleIDByIDs(long mallID, IEnumerable<long> picmIDs)
        {
            var filter = Filter.Where(x => x.MallID == mallID && picmIDs.Contains(x.ID));
            var projection = Projection.Include(x => x.ID).Include(x => x.CardVoucherRuleID);

            return await base.GetListAsync(filter: filter, projection: projection);
        }
    }
}
