using Mc.Content.BaseRepository.Mongo;
using Mc.Content.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.MP.Repository
{
    /// <summary>
    /// 服务仓储
    /// </summary>
    public class ServiceModuleRepo : ContentBaseRepository_Mongo<ServiceModule, long>
    {
        /// <summary>
        /// 获取对象
        /// </summary>
        /// <returns></returns>
        public async Task<Entity.ServiceModule> GetAsync(long id)
        {
            var result = await base.GetAsync(id);

            return result;
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<ServiceModule>> GetListAsync(long mallID)
        {
            MongoDB.Driver.FilterDefinition<ServiceModule> filter = Filter.Where(x => x.MallID == mallID && x.Status != Mall.Enum.Status.Deleted);
            MongoDB.Driver.SortDefinition<ServiceModule> sort = Sort.Descending(x => x.ID);
            var result = await base.GetListAsync(filter, null, sort);

            return result;
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        public async Task<bool> InsertAsync(Entity.ServiceModule model)
        {
            await base.InsertAsync(model);

            return model.ID > 0 ? true : false;
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(ServiceModule model)
        {
            await base.UpdateOneAsync(x => x.ID == model.ID, model);
            return true;
        }

        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="tuanCount"></param>
        /// <returns></returns>
        public async Task<bool> ChangeStatus(long id, Mall.Enum.Status status)
        {
            var filter = Filter.Eq(nameof(ServiceModule.ID), id);
            var update = Update.Set(nameof(ServiceModule.Status), status);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }
        /// <summary>
        /// 更改模板排序
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        public async Task ChangeSort(long id, long mallId, int sort, string name = "")
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, id),
                                Filter.Eq(x => x.MallID, mallId)
                );
            var update = Update.Set(x => x.Sort, sort);
            if (!string.IsNullOrEmpty(name))
            {
                update = update.Set(x => x.Title, name);
            }
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
    }
}
