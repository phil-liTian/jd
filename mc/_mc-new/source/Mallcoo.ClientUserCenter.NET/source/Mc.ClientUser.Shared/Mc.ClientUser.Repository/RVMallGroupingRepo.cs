using Mc.ClientUser.BaseRepository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Entity.OutSourcing;
using MongoDB.Driver;
using Mallcoo.BzLog.AOP;
using MongoDB.Bson;
using System.Linq.Expressions;

namespace Mc.ClientUser.Repository
{
    public class RVMallGroupingRepo : ClientUserBase_OPLog_Repository_Mongo<RVMallGrouping, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<RVMallGrouping>> GetList( int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter();
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            var rlis = list.ToList();
            return rlis;
        }

        /// <summary>
        /// 获取数量
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetCount()
        {
            var filter = GetFilter();

            long count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 查询条件
        /// </summary>
        /// <returns></returns>
        private FilterDefinition<RVMallGrouping> GetFilter()
        {
            List<FilterDefinition<RVMallGrouping>> filterList = new List<FilterDefinition<RVMallGrouping>>();

            filterList.Add(Filter.Eq(x => x.Status, Mc.Mall.Enum.Status.Normal));
            var filter = Filter.And(filterList);

            return filter;
        }
        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.OutSourcing.RVMallGrouping")]
        public override async Task UpdateAsync(Expression<Func<RVMallGrouping, bool>> filterExp, RVMallGrouping entity, BsonDocument entityold)
        {
            await base.UpdateAsync(filterExp, entity, entityold);
        }
    }
}
