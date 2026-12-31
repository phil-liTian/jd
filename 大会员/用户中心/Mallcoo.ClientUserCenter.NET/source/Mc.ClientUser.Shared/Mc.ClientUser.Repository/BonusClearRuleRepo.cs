using Mc.ClientUser.Entity.Bonus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.Mall.Enum;
using Mallcoo.BzLog.AOP;
using Mc.ClientUser.Entity.OutSourcing;
using MongoDB.Bson;
using System.Linq.Expressions;

namespace Mc.ClientUser.Repository
{
    public class BonusClearRuleRepo : ClientUserConsumeBase_OPLog_Repository_Mongo<BonusClearRule, long>
    {
        public async Task<List<BonusClearRule>> GetList()
        {
            var filterList = new List<FilterDefinition<BonusClearRule>>();
            filterList.Add(Filter.Eq(nameof(BonusClearRule.Status),Status.Normal));

            var filter = Filter.And(filterList);
            //排序
            var sortBy = Sort.Ascending(x => x.MallID).Ascending(x=>x.ClearTime);

            var list = await GetListAsync(filter: filter,sort:sortBy);

            return list;
        }
        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter_Consume", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.Bonus.BonusClearRule")]
        public override async Task UpdateAsync(Expression<Func<BonusClearRule, bool>> filterExp, BonusClearRule entity, BsonDocument entityold)
        {
            await base.UpdateAsync(filterExp, entity, entityold);
        }
    }
}
