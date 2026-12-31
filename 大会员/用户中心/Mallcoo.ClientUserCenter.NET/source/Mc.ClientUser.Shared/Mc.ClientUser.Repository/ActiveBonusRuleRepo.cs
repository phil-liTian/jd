
using Mallcoo.BzLog.AOP;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class ActiveBonusRuleRepo : ClientUserConsumeBase_OPLog_Repository_Mongo<ActiveBonusRule, long>
    {
        /// <summary>
        /// 消费积分历史列表（pager）
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallId"></param>
        /// <param name="bonusStartTime"></param>
        /// <param name="bonusEndTime"></param>
        /// <param name="status"></param>
        /// <param name="key"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<ActiveBonusRule>> GetList(long? mallID, BonusAction? bonusAction, DateTime? expTimeStart, DateTime? expTimeEnd, long? cardConfig, long? id, Status? status, int pageIndex = 1, int pageSize = 20)
        {
            var filter = GetFilter(mallID, bonusAction, expTimeStart, expTimeEnd, cardConfig, id, status);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }
        /// <summary>
        /// 获取历史Count
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallID, BonusAction? bonusAction, DateTime? expTimeStart, DateTime? expTimeEnd, long? cardConfig, long? id, Status? status)
        {
            var filter = GetFilter(mallID, bonusAction, expTimeStart, expTimeEnd, cardConfig, id, status);
            long count = await CountAsync(filter);
            return count;
        }

        public FilterDefinition<ActiveBonusRule> GetFilter(long? mallID, BonusAction? bonusAction, DateTime? expTimeStart, DateTime? expTimeEnd, long? cardConfig, long? id, Status? status)
        {
            List<FilterDefinition<ActiveBonusRule>> filterList = new List<FilterDefinition<ActiveBonusRule>>();
            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }
            if (bonusAction.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.BonusAction, bonusAction.Value));
            }
            if (expTimeStart.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.ExpTimeStart, expTimeStart.Value));
            }
            if (expTimeEnd.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.ExpTimeEnd, expTimeEnd.Value));
            }
            if (cardConfig.HasValue)
            {
                filterList.Add(Filter.ElemMatch("MemberCardMBonusRuleList", (new FilterDefinitionBuilder<MemberCardMBonusRule>()).In("MemberCardConfigID", new BsonArray(new List<long> { cardConfig.Value }))));
            }
            if (id.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ID, id.Value));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Status, status.Value));
            }
            else
            {
                filterList.Add(Filter.Ne(x => x.Status, Status.Deleted));
            }
            var filter = Filter.And(filterList);
            return filter;
        }
        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter_Consume", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.ActiveBonusRule")]
        public override async Task UpdateAsync(Expression<Func<ActiveBonusRule, bool>> filterExp, ActiveBonusRule entity, BsonDocument entityold)
        {
            await base.UpdateAsync(filterExp, entity, entityold);
        }
        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.ActiveBonusRule")]
        public override async Task<ActiveBonusRule> FindOneAndUpdateAsync(Expression<Func<ActiveBonusRule, bool>> filterExp, Func<UpdateDefinitionBuilder<ActiveBonusRule>, UpdateDefinition<ActiveBonusRule>> updateExp, long mallID, long UpdatorID, string Updator, bool isUpsert = false, SortDefinition<ActiveBonusRule> sort = null, WriteConcern writeConcern = null)
        {
            return await base.FindOneAndUpdateAsync(filterExp: filterExp, updateExp: updateExp, mallID: mallID, UpdatorID:UpdatorID,Updator: Updator,isUpsert: isUpsert,sort: sort,writeConcern: writeConcern);
        }
        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.ActiveBonusRule")]
        public override async Task<ActiveBonusRule> FindOneAndUpdateAsync(Expression<Func<ActiveBonusRule, bool>> filterExp, UpdateDefinition<ActiveBonusRule> update, long mallID, long UpdatorID, string Updator, bool isUpsert = false, Expression<Func<ActiveBonusRule, object>> sortExp = null, SortType sortType = SortType.Ascending, WriteConcern writeConcern = null)
        {
            return await base.FindOneAndUpdateAsync(filterExp: filterExp, update: update,mallID: mallID,UpdatorID: UpdatorID,Updator: Updator,isUpsert: isUpsert,sortExp: sortExp,sortType: sortType,writeConcern: writeConcern);
        }
    }
}
