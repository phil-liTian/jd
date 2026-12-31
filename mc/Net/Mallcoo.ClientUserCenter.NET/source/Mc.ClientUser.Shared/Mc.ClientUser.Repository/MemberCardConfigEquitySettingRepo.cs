using Mallcoo.BzLog.AOP;
using Mc.ClientUser.Entity;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class MemberCardConfigEquitySettingRepo : ClientUserConsumeBase_OPLog_Repository_Mongo<MemberCardConfigEquitySetting, long>
    {
        public async Task<List<MemberCardConfigEquitySetting>> GetList(long mallID)
        {
            var filterList = new List<FilterDefinition<MemberCardConfigEquitySetting>>();
            filterList.Add(Filter.Eq(nameof(MemberCardConfigEquitySetting.MallID), mallID));
            filterList.Add(Filter.Eq(nameof(MemberCardConfigEquitySetting.Status), Status.Normal));

            var filter = Filter.And(filterList);
            //排序
            var sortBy = Sort.Ascending(x => x.MallID).Ascending(x => x.UpdateTime);

            var list = await GetListAsync(filter: filter, sort: sortBy);

            return list;
        }
        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter_Consume", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.Bonus.MemberCardConfigEquitySetting")]
        public override async Task UpdateAsync(Expression<Func<MemberCardConfigEquitySetting, bool>> filterExp, MemberCardConfigEquitySetting entity, BsonDocument entityold)
        {
            await base.UpdateAsync(filterExp, entity, entityold);
        }
    }
}
