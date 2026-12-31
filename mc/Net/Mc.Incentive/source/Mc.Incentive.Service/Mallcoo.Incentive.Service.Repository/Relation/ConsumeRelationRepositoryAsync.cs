using Mc.Incentive.Entity.Relation;
using Mc.Incentive.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.Repository.Relation
{
    /// <summary>
    /// 消费单关系 - 异步仓储
    /// </summary>
    public class ConsumeRelationRepositoryAsync : Ext_IncentiveBaseRepositoryAsync_Mongo<ConsumeRelation, string>
    {
        public async Task Add(ConsumeRelation entity)
        {
            if (entity == null)
            {
                return;
            }
            await InsertAsync(entity);
        }

        /// <summary>
        /// 根据交易单ID查询对应的关系数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="tradeID">交易ID</param>
        /// <returns></returns>
        public async Task<ConsumeRelation> GetByTradeID(long mallID,string tradeID)
        {
            return await GetAsync(x => x.MallID == mallID && x.TradeID == tradeID && !x.IsDel);
        }
        
        /// <summary>
        /// 根据交易单ID集合来查询对应的关系数据集合
        /// </summary>
        /// <param name="tradeIDs"></param>
        /// <param name="mallIDList">猫酷商场ID集合</param>
        /// <returns></returns>
        public async Task<List<ConsumeRelation>> GetListByTradeIDs(List<long> mallIDList,IEnumerable<string> tradeIDs)
        {
            return await GetListAsync(x => mallIDList.Contains(x.MallID) && tradeIDs.Contains(x.TradeID));
        }
    }
}
