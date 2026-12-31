using Mallcoo.BzLog.AOP;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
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
    public class GradeChangeRuleV2Repo : ClientUserBase_OPLog_Repository_Mongo<GradeChangeRuleV2, long>
    {
        public async Task<List<GradeChangeRuleV2>> GetList(long? mallID, GradeType? gradeType)
        {
            List<FilterDefinition<GradeChangeRuleV2>> filterList = new List<FilterDefinition<GradeChangeRuleV2>>();

            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }
            if (gradeType.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.GradeType, gradeType.Value));
            }
            filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
            var filter = Filter.And(filterList);

            var list = await GetListAsync(filter, null, Sort.Ascending(x => x.ID));

            var rlis = list.ToList();
            return rlis;
        }


        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<GradeChangeRuleV2>> GetList(long? mallID, GradeType? gradetype, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallID, gradetype);
            var list = await GetListAsync(filter, null, Sort.Ascending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            var rlis = list.ToList();
            return rlis;
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallID, GradeType? gradetype)
        {
            var filter = GetFilter(mallID, gradetype);

            long count = await CountAsync(filter);
            return count;
        }

        private FilterDefinition<GradeChangeRuleV2> GetFilter(long? mallID, GradeType? gradetype)
        {
            List<FilterDefinition<GradeChangeRuleV2>> filterList = new List<FilterDefinition<GradeChangeRuleV2>>();
            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }
            if (gradetype.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.GradeType, gradetype.Value));
            }
            filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
            var filter = Filter.And(filterList);

            return filter;
        }
        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.GradeChangeRuleV2")]
        public override async Task UpdateAsync(Expression<Func<GradeChangeRuleV2, bool>> filterExp, GradeChangeRuleV2 entity, BsonDocument entityold)
        {
            await base.UpdateAsync(filterExp, entity, entityold);
        }
        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.GradeChangeRuleV2")]
        public override async Task<GradeChangeRuleV2> FindOneAndUpdateAsync(Expression<Func<GradeChangeRuleV2, bool>> filterExp, Func<UpdateDefinitionBuilder<GradeChangeRuleV2>, UpdateDefinition<GradeChangeRuleV2>> updateExp, long mallID, long UpdatorID, string Updator, bool isUpsert = false, SortDefinition<GradeChangeRuleV2> sort = null, WriteConcern writeConcern = null)
        {
            return await base.FindOneAndUpdateAsync(filterExp: filterExp, updateExp: updateExp,mallID: mallID,UpdatorID: UpdatorID,Updator: Updator,isUpsert: isUpsert,sort: sort,writeConcern: writeConcern);
        }
    }
}
