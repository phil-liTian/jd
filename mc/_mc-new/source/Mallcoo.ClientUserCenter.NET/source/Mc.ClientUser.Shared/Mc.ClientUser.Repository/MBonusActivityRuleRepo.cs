using System;﻿
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Driver;
using Mallcoo.BzLog.AOP;
using System.Linq.Expressions;
using MongoDB.Repository;
using MallCoo.Framework.MongoDB;

namespace Mc.ClientUser.Repository
{
    public class MBonusActivityRuleRepo : ClientUserConsumeBase_OPLog_Repository_Mongo<MBonusActivityRule, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<MBonusActivityRule>> GetList(long mallID, MBonusRuleLevel RuleLevel)
        {
            var list =await base.GetListAsync(x => x.MallID == mallID && x.RuleLevel == RuleLevel &&x.Status!=Status.Deleted, null, t => t.ID, SortType.Ascending);
            var rlis = list.ToList();
            return rlis;
        }


        /// <summary>
        /// 消费积分活动规则列表（pager）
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
        public async Task<List<MBonusActivityRule>> GetList(long? mallID, MBonusRuleLevel? RuleLevel, long? divCategory, long? shopID, long? cardConfig, string RuleName, long? id, Status? status, int pageIndex = 1, int pageSize = 20)
        {
            var filter = GetFilter(mallID, RuleLevel, divCategory, shopID, cardConfig, RuleName, id, status);
            var list = await GetListAsync(filter, null, Sort.Ascending(x => (int)x.RuleLevel).Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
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

        public FilterDefinition<MBonusActivityRule> GetFilter(long? mallID, MBonusRuleLevel? RuleLevel, long? divCategory, long? shopID, long? cardConfig, string RuleName, long? id, Status? status)
        {
            List<FilterDefinition<MBonusActivityRule>> filterList = new List<FilterDefinition<MBonusActivityRule>>();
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
                filterList.Add(Filter.Where(x => x.MemberCardConfigIDList.Contains(cardConfig.Value)));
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
        public async Task<List<MBonusActivityRule>> GetListByCards(long mallID, List<long> cardIDs)
        {
            if (cardIDs == null || cardIDs.Count < 0)
                return new List<MBonusActivityRule>();
            List<FilterDefinition<MBonusActivityRule>> filterList = new List<FilterDefinition<MBonusActivityRule>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.AnyIn(x => x.MemberCardConfigIDList, cardIDs));
            filterList.Add(Filter.Ne(x => x.Status, Status.Deleted));
            var filter = Filter.And(filterList);
            var list =await base.GetListAsync(filter);
            return list;

        }
        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.MBonusActivityRule")]
        public override async Task<MBonusActivityRule> FindOneAndUpdateAsync(Expression<Func<MBonusActivityRule, bool>> filterExp, Func<UpdateDefinitionBuilder<MBonusActivityRule>, UpdateDefinition<MBonusActivityRule>> updateExp, long mallID, long UpdatorID, string Updator, bool isUpsert = false, SortDefinition<MBonusActivityRule> sort = null, WriteConcern writeConcern = null)
        {
            return await base.FindOneAndUpdateAsync(filterExp: filterExp, updateExp: updateExp,mallID: mallID,UpdatorID: UpdatorID,Updator: Updator, isUpsert: isUpsert,sort: sort,writeConcern: writeConcern);
        }
        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.MBonusActivityRule")]
        public override async Task<MBonusActivityRule> FindOneAndUpdateAsync(Expression<Func<MBonusActivityRule, bool>> filterExp, UpdateDefinition<MBonusActivityRule> update, long mallID, long UpdatorID, string Updator, bool isUpsert = false, Expression<Func<MBonusActivityRule, object>> sortExp = null, SortType sortType = SortType.Ascending, WriteConcern writeConcern = null)
        {
            return await base.FindOneAndUpdateAsync(filterExp: filterExp, update: update,mallID: mallID,UpdatorID: UpdatorID,Updator: Updator,isUpsert: isUpsert,sortExp: sortExp,sortType: sortType,writeConcern: writeConcern);
        }
    }
}
