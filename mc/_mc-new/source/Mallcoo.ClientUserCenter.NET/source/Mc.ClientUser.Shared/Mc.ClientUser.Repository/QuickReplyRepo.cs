using Mallcoo.BzLog.AOP;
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
    public class QuickReplyRepo : ClientUserBase_OPLog_Repository_Mongo<QuickReply, long>
    {
        public async Task<List<QuickReply>> GetList(long? mallid,int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetFilter(mallid);

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);

            var rlis = list.ToList();
            return rlis;
        }

        public async Task<long> GetCount(long? mallid)
        {
            var filter = GetFilter(mallid);

            long count = await CountAsync(filter);
            return count;
        }

        private FilterDefinition<QuickReply> GetFilter(long? mallid)
        {
            List<FilterDefinition<QuickReply>> filterList = new List<FilterDefinition<QuickReply>>();
            if (mallid.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallid.Value));
            }
            filterList.Add(Filter.Eq(x => x.IsDel,false));
            var filter = Filter.And(filterList);
            return filter;
        }
        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.QuickReply")]
        public override async Task UpdateAsync(Expression<Func<QuickReply, bool>> filterExp, QuickReply entity, BsonDocument entityold)
        {
            await base.UpdateAsync(filterExp, entity, entityold);
        }
    }
}
