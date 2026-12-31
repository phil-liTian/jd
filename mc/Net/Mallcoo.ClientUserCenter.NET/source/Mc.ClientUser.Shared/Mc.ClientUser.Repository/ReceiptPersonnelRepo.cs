using Mc.ClientUser.BaseRepository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Entity.OutSourcing;
using MongoDB.Driver;
using Mallcoo.BzLog.AOP;
using System.Linq.Expressions;
using MongoDB.Bson;

namespace Mc.ClientUser.Repository
{
    public class ReceiptPersonnelRepo : ClientUserBase_OPLog_Repository_Mongo<ReceiptPersonnel, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<ReceiptPersonnel>> GetList(int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter();
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            var rlis = list.ToList();
            return rlis;
        }

        /// <summary>
        /// 获取数量
        /// </summary>
        /// <param name="mallID"></param>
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
        private FilterDefinition<ReceiptPersonnel> GetFilter()
        {
            List<FilterDefinition<ReceiptPersonnel>> filterList = new List<FilterDefinition<ReceiptPersonnel>>();

            filterList.Add(Filter.Eq(x => x.Status, Mc.Mall.Enum.Status.Normal));
            var filter = Filter.And(filterList);

            return filter;
        }
        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.OutSourcing.ReceiptPersonnel")]
        public override async Task UpdateAsync(Expression<Func<ReceiptPersonnel, bool>> filterExp, ReceiptPersonnel entity, BsonDocument entityold)
        {
            await base.UpdateAsync(filterExp, entity, entityold);
        }
    }
}
