using Mc.OpenPlatform.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.OpenPlatform.MP.Repository.Shared
{
    /// <summary>
    /// 商场信息-异步仓储
    /// </summary>
    public class MallRepositoryAsync : SPMallBaseRepositoryAsync_Mongo<Mc.Mall.Entity.Mall, long>
    {
        /// <summary>
        /// 获取所有商场
        /// </summary>
        /// <returns></returns>
        public Task<List<Mc.Mall.Entity.Mall>> GetAll()
        {
            var filter = Filter.Empty;
            var projection = Projection.Include(x => x.ID).Include(x => x.Name).Include(x => x.GroupID);
            var sort = Sort.Descending(x => x.ID);
            return this.GetListAsync(filter,projection, sort);
        }

        /// <summary>
        /// 根据IDList查询
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public Task<List<Mc.Mall.Entity.Mall>> GetByIDList(List<long> idList)
        {
            var filter = Filter.In(nameof(Mc.Mall.Entity.Mall.ID), idList);
            var projection = Projection.Include(x => x.ID).Include(x => x.Name);
            var sort = Sort.Descending(x => x.ID);
            return this.GetListAsync(filter, projection, sort);
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public Task<Mc.Mall.Entity.Mall> GetByID(long Id)
        {
            var filter = Filter.Eq(nameof(Mc.Mall.Entity.Mall.ID), Id);
            var projection = Projection.Include(x => x.ID).Include(x => x.Name);
            return this.GetAsync(filter, projection);
        }

    }
}
