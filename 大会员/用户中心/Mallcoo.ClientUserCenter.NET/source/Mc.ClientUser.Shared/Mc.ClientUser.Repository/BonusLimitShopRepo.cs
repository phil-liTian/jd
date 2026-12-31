using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Mallcoo.BzLog.AOP;
using Mc.ClientUser.Entity.Bonus;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    public class BonusLimitShopRepo : ClientUserConsumeBase_OPLog_Repository_Mongo<BonusLimitShop, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<BonusLimitShop>> GetBonusLimitList(IEnumerable<long> ids)
        {
            List<FilterDefinition<BonusLimitShop>> fieldlist = new List<FilterDefinition<BonusLimitShop>>();
            if (ids != null)
            {
                fieldlist.Add(Filter.In(x => x.MallID, ids));
            }
            fieldlist.Add(Filter.Eq(x => x.Status, Status.Normal));
            var filter = Filter.And(fieldlist);
            var list = await GetListAsync(filter, null, Sort.Ascending(t => t.ID));
            return list;
        }

        public async Task<List<BonusLimitShop>> GetBonusListByMallID(long mallid)
        {
            var list = await GetListAsync(x => x.MallID == mallid);
            return list;
        }
        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter_Consume", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.Bonus.BonusLimitShop")]
        public override async Task UpdateAsync(Expression<Func<BonusLimitShop, bool>> filterExp, BonusLimitShop entity, BsonDocument entityold)
        {
            await base.UpdateAsync(filterExp, entity, entityold);
        }
    }
}
