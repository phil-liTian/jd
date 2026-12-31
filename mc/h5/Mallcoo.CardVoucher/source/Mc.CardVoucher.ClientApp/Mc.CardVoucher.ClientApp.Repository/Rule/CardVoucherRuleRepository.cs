using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.Repository
{
    /// <summary>
    /// 卡券规则信息-异步仓储
    /// </summary>
    public class CardVoucherRuleRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<CardVoucherRule, long>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        private const string TableName = nameof(CardVoucherRule);

        #endregion

        #region 获取卡券规则信息

        /// <summary>
        /// 获取卡券规则信息
        /// </summary>
        /// <param name="cvrIDList">卡券规则ID集合</param>
        /// <returns></returns>
        public Task<List<CardVoucherRule>> GetList(List<long> cvrIDList)
        {
            return this.GetListAsync(x => cvrIDList.Contains(x.ID));
        }

        /// <summary>
        /// 根据券规则ID获取其对应的卡券实体
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Task<CardVoucherRule> GetByID(long id)
        {
            return GetAsync(x => x.ID == id);
        }

        /// <summary>
        /// 根据券规则编号获取对应券规则信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="ruleNo">券规则编号</param>
        /// <returns></returns>
        public Task<CardVoucherRule> GetByRuleNo(long mallID, string ruleNo)
        {
            return GetAsync(x => x.MallID == mallID && x.RuleNo == ruleNo);
        }

        #endregion
    }
}
