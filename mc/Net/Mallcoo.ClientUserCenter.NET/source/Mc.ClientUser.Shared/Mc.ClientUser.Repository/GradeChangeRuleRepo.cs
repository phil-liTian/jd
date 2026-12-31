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
    public class GradeChangeRuleRepo : ClientUserBase_OPLog_Repository_Mongo<GradeChangeRule, long>
    {
        public async Task<List<GradeChangeRule>> GetList(long? mallID, GradeType? gradeType)
        {
            List<FilterDefinition<GradeChangeRule>> filterList = new List<FilterDefinition<GradeChangeRule>>();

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
        public async Task<List<GradeChangeRule>> GetList(long? mallID, GradeType? gradetype, int pageIndex = 1, int pageSize = 10)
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

        private FilterDefinition<GradeChangeRule> GetFilter(long? mallID, GradeType? gradetype)
        {
            List<FilterDefinition<GradeChangeRule>> filterList = new List<FilterDefinition<GradeChangeRule>>();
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
        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.GradeChangeRule")]
        public override async Task UpdateAsync(Expression<Func<GradeChangeRule, bool>> filterExp, GradeChangeRule entity, BsonDocument entityold)
        {
            await base.UpdateAsync(filterExp, entity, entityold);
        }
        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.GradeChangeRule")]
        public override async Task<GradeChangeRule> FindOneAndUpdateAsync(Expression<Func<GradeChangeRule, bool>> filterExp, Func<UpdateDefinitionBuilder<GradeChangeRule>, UpdateDefinition<GradeChangeRule>> updateExp, long mallID, long UpdatorID, string Updator, bool isUpsert = false, SortDefinition<GradeChangeRule> sort = null, WriteConcern writeConcern = null)
        {
            return await base.FindOneAndUpdateAsync(filterExp: filterExp, updateExp: updateExp,mallID: mallID,UpdatorID: UpdatorID,Updator: Updator,isUpsert: isUpsert,sort: sort,writeConcern: writeConcern);
        }
    }
}
