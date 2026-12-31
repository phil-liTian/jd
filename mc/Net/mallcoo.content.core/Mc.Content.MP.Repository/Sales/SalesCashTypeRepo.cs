using Mc.Content.BaseRepository.Mongo;
using Mc.Content.Entity.Sales;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.MP.Repository.Sales
{
    /// <summary>
    /// 页面位置配置仓储
    /// </summary>
    public class SalesCashTypeRepo : ContentBaseRepository_Mongo<SalesCashType, long>
    {
        /// <summary>
        /// 获取对象
        /// </summary>
        /// <returns></returns>
        public async Task<SalesCashType> GetAsync(long id)
        {
            var result = await base.GetAsync(id);

            return result;
        }

        /// <summary>
        /// 获取数量
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetCountAsync(long mallID)
        {
            var count = await CountAsync(x => x.MallID == mallID && x.Status != Status.Deleted);
            return count;
        }

        /// <summary>
        /// 获取对象
        /// </summary>
        /// <returns></returns>
        public async Task<SalesCashType> GetByNameAsync(long mallID, string name)
        {
            return await base.GetAsync(x => x.MallID == mallID && x.Name == name && x.Status != Status.Deleted);
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<List<SalesCashType>, long>> GetListAsync(string name, Status? status, string sortBy, string sortDirection, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Where(x => x.Status != Mall.Enum.Status.Deleted);
            if (!string.IsNullOrEmpty(name))
            {
                filter = Filter.And(filter, Filter.Where(x => x.Name.Contains(name)));
            }
            if (status.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.Status == status));
            }
            var sort = Sort.Descending(x => x.ID);
            long count = await base.CountAsync(filter);
            var list = await base.GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);

            return new Tuple<List<SalesCashType>, long>(list, count);
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <returns></returns>
        public async Task<bool> InsertAsync(SalesCashType model)
        {
            await base.InsertAsync(model);

            return model.ID > 0 ? true : false;
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(SalesCashType model)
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
            var filter = Filter.Eq(nameof(SalesCashType.ID), id);
            var update = Update.Set(nameof(SalesCashType.Status), status);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        /// <summary>
        /// 修改默认
        /// </summary>
        /// <param name="id"></param>
        /// <param name="tuanCount"></param>
        /// <returns></returns>
        public async Task<bool> SetDefaultAsync(long id, bool isdefault)
        {
            var filter = Filter.Eq(nameof(SalesCashType.ID), id);
            var update = Update.Set(nameof(SalesCashType.IsDefault), isdefault);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<SalesCashType>> GetAllListAsync(long mallID)
        {
            var filter = Filter.Where(x => x.Status == Mall.Enum.Status.Normal && x.MallID == mallID);

            var sort = Sort.Ascending(x => x.ID);
            var list = await base.GetListAsync(filter, null, sort);
            return list;
        }
    }
}
