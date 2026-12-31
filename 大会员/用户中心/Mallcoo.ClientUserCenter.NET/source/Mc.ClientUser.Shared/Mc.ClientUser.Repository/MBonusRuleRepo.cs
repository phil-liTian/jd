
using Mallcoo.BzLog.AOP;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class MBonusRuleRepo : ClientUserConsumeBase_OPLog_Repository_Mongo<MBonusRule, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<MBonusRule>> GetList(long mallID, MBonusRuleLevel RuleLevel)
        {
            var list = await base.GetListAsync(x => x.MallID == mallID && x.RuleLevel == RuleLevel && x.Status != Status.Deleted, null, t => t.ID, SortType.Ascending);
            return list;
        }

        /// <summary>
        /// 消费积分规则列表（pager）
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
        public async Task<List<MBonusRule>> GetList(long? mallID, MBonusRuleLevel? RuleLevel, long? divCategory, long? shopID, long? cardConfig, string RuleName, long? id, Status? status, int pageIndex = 1, int pageSize = 20)
        {
            var filter = GetFilter(mallID, RuleLevel, divCategory, shopID, cardConfig, RuleName, id, status);
            var list = await GetListAsync(filter, null, Sort.Ascending(x => (int)x.RuleLevel).Descending(x => x.ID));
            //var list = await GetListAsync(filter, null, Sort.Ascending(x => (int)x.RuleLevel).Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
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
        public async Task<long> GetCount(long? mallID, MBonusRuleLevel? RuleLevel, long? divCategory, long? shopID, long? cardConfig, string RuleName, long? id, Status? status)
        {
            var filter = GetFilter(mallID, RuleLevel, divCategory, shopID, cardConfig, RuleName, id, status);
            long count = await CountAsync(filter);
            return count;
        }

        public FilterDefinition<MBonusRule> GetFilter(long? mallID, MBonusRuleLevel? RuleLevel, long? divCategory, long? shopID, long? cardConfig, string RuleName, long? id, Status? status)
        {
            List<FilterDefinition<MBonusRule>> filterList = new List<FilterDefinition<MBonusRule>>();
            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }
            if (RuleLevel.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.RuleLevel, RuleLevel.Value));
            }
            if (divCategory.HasValue)
            {
                filterList.Add(Filter.Where(x => x.MallCategoryIDList.Contains(divCategory.Value)));
            }
            if (shopID.HasValue)
            {
                filterList.Add(Filter.Where(x => x.ShopIDList.Contains(shopID.Value)));
            }
            if (cardConfig.HasValue)
            {
                filterList.Add(Filter.ElemMatch("MemberCardMBonusRuleList", (new FilterDefinitionBuilder<MemberCardMBonusRule>()).In("MemberCardConfigID", new BsonArray(new List<long> { cardConfig.Value }))));
            }
            if (!string.IsNullOrEmpty(RuleName))
            {
                filterList.Add(Filter.Eq(x => x.RuleName, RuleName));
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

        /// <summary>
        /// 根据会员卡类型获取规则列表
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<List<MBonusRule>> GetListByCards(long mallID, List<long> cardIDs)
        {
            if (cardIDs == null || cardIDs.Count < 0)
                return new List<MBonusRule>();
            List<FilterDefinition<MBonusRule>> filterList = new List<FilterDefinition<MBonusRule>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.ElemMatch("MemberCardMBonusRuleList", (new FilterDefinitionBuilder<MemberCardMBonusRule>()).In("MemberCardConfigID", new BsonArray(cardIDs))));
            filterList.Add(Filter.Ne(x => x.Status, Status.Deleted));
            var filter = Filter.And(filterList);
            var list =await base.GetListAsync(filter);
            return list;

        }
        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.MBonusRule")]
        public override async Task<MBonusRule> FindOneAndUpdateAsync(Expression<Func<MBonusRule, bool>> filterExp, Func<UpdateDefinitionBuilder<MBonusRule>, UpdateDefinition<MBonusRule>> updateExp, long mallID, long UpdatorID, string Updator, bool isUpsert = false, SortDefinition<MBonusRule> sort = null, WriteConcern writeConcern = null)
        {
            return await base.FindOneAndUpdateAsync(filterExp: filterExp, updateExp: updateExp,mallID: mallID,UpdatorID: UpdatorID,Updator: Updator,isUpsert: isUpsert,sort: sort,writeConcern: writeConcern);
        }
        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.MBonusRule")]
        public override async Task<MBonusRule> FindOneAndUpdateAsync(Expression<Func<MBonusRule, bool>> filterExp, UpdateDefinition<MBonusRule> update, long mallID, long UpdatorID, string Updator, bool isUpsert = false, Expression<Func<MBonusRule, object>> sortExp = null, SortType sortType = SortType.Ascending, WriteConcern writeConcern = null)
        {
            return await base.FindOneAndUpdateAsync(filterExp: filterExp, update: update,mallID: mallID,UpdatorID: UpdatorID,Updator: Updator,isUpsert: isUpsert,sortExp: sortExp,sortType: sortType,writeConcern: writeConcern);
        }
    }
}
