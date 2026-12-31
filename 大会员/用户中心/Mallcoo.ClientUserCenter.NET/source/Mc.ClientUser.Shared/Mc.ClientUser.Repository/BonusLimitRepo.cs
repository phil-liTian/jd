using Mallcoo.BzLog.AOP;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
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
    public class BonusLimitRepo : ClientUserConsumeBase_OPLog_Repository_Mongo<BonusLimit, long>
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
        public async Task<List<BonusLimit>> GetBonusLimitList(IEnumerable<long> ids)
        {
            List<FilterDefinition<BonusLimit>> fieldlist = new List<FilterDefinition<BonusLimit>>();
            if (ids != null)
            {
                fieldlist.Add(Filter.In(x => x.MallID, ids));
            }
            fieldlist.Add(Filter.Eq(x => x.Status, Mall.Enum.Status.Normal));
            var filter = Filter.And(fieldlist);
            var list = await GetListAsync(filter, null, Sort.Ascending(t => t.ID));
            return list;
        }

        public async Task<List<BonusLimit>> GetBonusListByMallID(long mallid)
        {
            var list = await GetListAsync(x => x.MallID == mallid);
            return list;
        }
        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter_Consume", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.BonusLimit")]
        public override async Task UpdateAsync(Expression<Func<BonusLimit, bool>> filterExp, BonusLimit entity, BsonDocument entityold)
        {
            await base.UpdateAsync(filterExp, entity, entityold);
        }
    }
}
