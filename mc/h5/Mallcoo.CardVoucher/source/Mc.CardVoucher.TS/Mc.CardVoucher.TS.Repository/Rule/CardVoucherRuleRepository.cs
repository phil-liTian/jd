using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Repository.Rule
{
    /// <summary>
    /// 卡券模板信息-异步仓储
    /// </summary>
    public class CardVoucherRuleRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<CardVoucherRule, long>
    {
        #region 根据卡券模板ID集合查询

        /// <summary>
        /// 根据卡券模板ID集合查询
        /// </summary>
        /// <param name="idList">卡券模板ID集合</param>
        /// <returns></returns>
        public Task<List<CardVoucherRule>> GetListByIDList(List<long> idList)
        {
            return this.GetListAsync(x => idList.Contains(x.ID));
        }

        #endregion

        /// <summary>
        /// 获取卡券模板信息
        /// </summary>
        /// <param name="cvrID">卡券模板ID</param>
        /// <returns></returns>
        public Task<CardVoucherRule> GetByID(long cvrID)
        {
            var filter = Filter.Where(x => x.ID == cvrID);
            return this.GetAsync(filter);
        }
    }
}
