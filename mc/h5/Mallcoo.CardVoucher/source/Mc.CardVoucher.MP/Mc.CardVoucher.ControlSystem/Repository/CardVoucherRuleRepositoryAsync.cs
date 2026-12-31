using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.CardVoucher.ControlSystem.Repository
{
    /// <summary>
    /// 猫酷券模板仓储
    /// </summary>
    public class CardVoucherRuleRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<CardVoucherRule, long>
    {
        /// <summary>
        /// 根据ID集合获取一批对应的数据集合
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<CardVoucherRule>> GetListByIds(IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var projection = Projection.Include(x => x.ID).Include(x => x.RuleNo).Include(x => x.IndateType);

            return await GetListAsync(filter, projection);
        }
    }
}
