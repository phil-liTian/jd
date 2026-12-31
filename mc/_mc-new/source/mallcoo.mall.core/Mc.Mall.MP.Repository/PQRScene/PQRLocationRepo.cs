using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    /// <summary>
    /// 投放点变更记录仓储
    /// </summary>
    public class PQRLocationRepo : MallSPBaseRepository_Mongo<PQRLocation, long>
    {
        public async Task<List<PQRLocation>> GetList(long mallID, string sceneID)
        {
            return await base.GetListAsync(x => x.MallID == mallID && x.SceneID == sceneID);
        }

        /// <summary>
        /// 获取场景列表
        /// </summary>
        /// <returns>场景列表</returns>
        public async Task<IEnumerable<PQRLocation>> GetList(long mallID, string sceneID, string location, int pageIndex, int pageSize)
        {
            var filter = GetFilter(mallID, sceneID, location);

            return await GetListAsync(filter, null, Sort.Descending(t => t.ID), pageSize, (pageIndex - 1) * pageSize);
        }

        /// <summary>
        /// 获取查询总数
        /// </summary>
        /// <returns>查询结果数据总量</returns>
        public async Task<long> GetCount(long mallID, string sceneID, string location)
        {
            var filter = GetFilter(mallID, sceneID, location);

            var count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 根据参数组合查询条件
        /// </summary>
        /// <returns>查询条件</returns>
        private FilterDefinition<PQRLocation> GetFilter(long mallID, string sceneID, string location)
        {
            var list = new List<FilterDefinition<PQRLocation>>();

            list.Add(Filter.Eq(x => x.MallID, mallID));
            list.Add(Filter.Eq(x => x.SceneID, sceneID));
            if (!string.IsNullOrEmpty(location))
            {
                list.Add(Filter.Where(x => x.Location.Contains(location)));
            }
            return Filter.And(list);
        }
        public async Task<List<PQRLocation>> GetList(long mallID, List<string> sceneIds)
        {
            return await base.GetListAsync(x => x.MallID == mallID && sceneIds.Contains(x.SceneID), null, x => x.SceneID);
        }

        public async Task Update(PQRLocation entity)
        {
            await base.UpdateOneAsync(x => x.ID == entity.ID, entity);
        }

        public async Task UpdateUrl(PQRLocation entity)
        {
            await base.UpdateOneAsync(x => x.ID == entity.ID, y => y.Set(j => j.TransferUrl, entity.TransferUrl));
        }
    }
}
