using Mc.Content.BaseRepository.Mongo;
using Mc.Content.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.MP.Repository
{
    /// <summary>
    /// 页面位置配置仓储
    /// </summary>
    public class PageLocationRepo : ContentBaseRepository_Mongo<PageLocation, long>
    {
        /// <summary>
        /// 获取对象
        /// </summary>
        /// <returns></returns>
        public async Task<PageLocation> GetAsync(long id)
        {
            var result = await base.GetAsync(id);

            return result;
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<List<PageLocation>, long>> GetListAsync(string pageName, Status? status, string sortBy, string sortDirection, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Where(x => x.Status != Mall.Enum.Status.Deleted);
            if (!string.IsNullOrEmpty(pageName))
            {
                filter = Filter.And(filter, Filter.Where(x => x.PageName.Contains(pageName)));
            }
            if (status.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.Status == status));
            }
            var sort = Sort.Descending(x => x.Rank).Ascending(x => x.ID);
            long count = await base.CountAsync(filter);
            var list = await base.GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);

            return new Tuple<List<PageLocation>, long>(list, count);
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <returns></returns>
        public async Task<bool> InsertAsync(PageLocation model)
        {
            await base.InsertAsync(model);

            return model.ID > 0 ? true : false;
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(PageLocation model)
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
        public async Task<bool> ChangeStatusAsync(long id, Mall.Enum.Status status)
        {
            var filter = Filter.Eq(nameof(PageLocation.ID), id);
            var update = Update.Set(nameof(PageLocation.Status), status);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<PageLocation>> GetAllListAsync()
        {
            var filter = Filter.Where(x => x.Status == Mall.Enum.Status.Normal);
           
            var sort = Sort.Descending(x => x.Rank).Ascending(x => x.ID);
            var list = await base.GetListAsync(filter, null, sort);

            return list;
        }
        /// <summary>
        /// 页面  遮罩广告
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<PageLocation>> GetList()
        {
            var filter = Filter.Where(c => c.Status == Status.Normal);

            var list = await GetListAsync(filter);

            return list;
        }
    }
}
