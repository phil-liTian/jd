using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Content.BaseRepository.Mongo;
using Mc.Content.Entity.Sales;

namespace Mc.Content.MP.Repository.Sales
{
    /// <summary>
    /// 商户组别配置
    /// </summary>
    public class SalesShopGroupRepo: ContentBaseRepository_Mongo<SalesShopGroup, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<SalesShopGroup>> GetListAsync(long mallID, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Where(x => x.Status == Mc.Content.Enum.Common.Status.Normal && x.MallID == mallID && x.IsDel==false);

            var sort = Sort.Ascending(x => x.ID);
            var list = await base.GetListAsync(filter, limit: pageSize, skip: (pageIndex - 1) * pageSize, sort: sort);

            return list;
        }

        /// <summary>
        /// 获取数量
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetCountAsync(long mallID)
        {
            var count = await CountAsync(x => x.MallID == mallID && x.Status == Mc.Content.Enum.Common.Status.Normal && x.IsDel == false);

            return count;
        }

        /// <summary>
        /// 获取所有已经选择的商户名单
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<SalesShopGroup>> GetAllListAsync(long mallID)
        {
            var list = await GetListAsync(x => x.MallID == mallID && x.Status == Mc.Content.Enum.Common.Status.Normal && x.IsDel == false);

            return list;
        }

        /// <summary>
        /// 通过名称获取商户组别
        /// </summary>
        /// <returns></returns>
        public async Task<SalesShopGroup> GetByNameAsync(long mallID, string name)
        {
            return await base.GetAsync(x => x.MallID == mallID && x.Name == name && x.Status == Mc.Content.Enum.Common.Status.Normal && x.IsDel == false);
        }

        /// <summary>
        /// 通过ID获取商户组别
        /// </summary>
        /// <returns></returns>
        public async Task<SalesShopGroup> GetByIDAsync(long id)
        {
            var result = await base.GetAsync(id);

            return result;
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <returns></returns>
        public async Task<bool> InsertAsync(SalesShopGroup model)
        {
            await base.InsertAsync(model);

            return model.ID > 0 ? true : false;
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(SalesShopGroup model)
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
        public async Task<bool> ChangeStatusAsync(long id, Mc.Content.Enum.Common.Status status)
        {
            var filter = Filter.Eq(nameof(SalesShopGroup.ID), id);
            var update = Update.Set(nameof(SalesShopGroup.Status), status);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id"></param>
        /// <param name="tuanCount"></param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(long id)
        {
            var filter = Filter.Eq(nameof(SalesShopGroup.ID), id);
            var update = Update.Set(nameof(SalesShopGroup.IsDel), true);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }
    }
}
