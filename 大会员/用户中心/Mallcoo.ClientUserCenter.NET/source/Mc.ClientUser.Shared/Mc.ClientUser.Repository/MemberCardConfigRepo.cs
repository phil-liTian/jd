using Mallcoo.BzLog.AOP;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using Mc.Mall.Entity;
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
    public class MemberCardConfigRepo : ClientUserBase_OPLog_Repository_Mongo<MemberCardConfig, long>
    {
        public async Task<string> GetNormalTitleAsync(long mallId, long? cardTypeId)
        {
            if (mallId <= 0 || cardTypeId.GetValueOrDefault() <= 0) return null;
            var config = await GetAsync(t => t.MallID == mallId && t.ID == cardTypeId.Value
                && t.Status == Status.Normal, includeFieldExp: t => new { t.Title },
                readPreference: ReadPreference.Primary);
            return config?.Title;
        }

        /// <summary>
        /// 获取
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<MemberCardConfig>> GetList(long? mallID)
        {
            List<FilterDefinition<MemberCardConfig>> filterList = new List<FilterDefinition<MemberCardConfig>>();

            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }
            filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
            var filter = Filter.And(filterList);

            var list = await GetListAsync(filter, null, Sort.Ascending(x => x.CardLevel));
            
            var rlis = list.ToList();
            return rlis;
        }

        public async Task<List<MemberCardConfig>> GetListByIdList(List<long> ids,long? mallID)
        {
            List<FilterDefinition<MemberCardConfig>> filterList = new List<FilterDefinition<MemberCardConfig>>();
            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }
            if (ids!=null &&ids.Count>0)
            {
                filterList.Add(Filter.In(x => x.ID, ids));
            }
            var filter = Filter.And(filterList);

            var list = await GetListAsync(filter, null, Sort.Ascending(x => x.ID));

            var rlis = list.ToList();
            return rlis;
        }

        public async Task<List<MemberCardConfig>> GetListByIds(IEnumerable<long> ids)
        {
            var list = await GetListAsync(x => ids.Contains(x.ID));
            return list.ToList();
        }
        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.MemberCardConfig")]
        public override async Task UpdateAsync(Expression<Func<MemberCardConfig, bool>> filterExp, MemberCardConfig entity, BsonDocument entityold)
        {
            await base.UpdateAsync(filterExp, entity, entityold);
        }
    }
}
