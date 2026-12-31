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
    public class MemberTagRepo : ClientUserBase_OPLog_Repository_Mongo<MemberTag, long>
    {
        public async Task<List<MemberTag>> GetList(long? mallid, string s_tagname, string s_content, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetFilter(mallid, s_tagname, s_content);

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);

            var rlis = list.ToList();
            return rlis;
        }

        public async Task<long> GetCount(long? mallid, string s_tagname, string s_content)
        {
            var filter = GetFilter(mallid, s_tagname, s_content);

            long count = await CountAsync(filter);
            return count;
        }

        private FilterDefinition<MemberTag> GetFilter(long? mallid, string s_tagname, string s_content)
        {
            List<FilterDefinition<MemberTag>> filterList = new List<FilterDefinition<MemberTag>>();
            if (mallid.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallid.Value));
            }
            if (!string.IsNullOrEmpty(s_tagname))
            {
                filterList.Add(Filter.Eq(x => x.TagName, s_tagname));
            }
            if (!string.IsNullOrEmpty(s_content))
            {
                filterList.Add(Filter.Where(x=>x.Content.Contains(s_content)));
            }

            filterList.Add(Filter.Eq(x => x.IsDel, false));
            var filter = Filter.And(filterList);
            return filter;
        }
        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.MemberTag")]
        public override async Task UpdateAsync(Expression<Func<MemberTag, bool>> filterExp, MemberTag entity, BsonDocument entityold)
        {
            await base.UpdateAsync(filterExp, entity, entityold);
        }
    }
}
