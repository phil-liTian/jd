using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 商户进件配置关联表仓储
    /// </summary>
    [DependencyIoc(typeof(IShopApplyConfigRelationRepository))]
    public class ShopApplyConfigRelationRepository : PayCenterBaseRepository<ShopApplyConfigRelation, string>, IShopApplyConfigRelationRepository
    {
        /// <summary>
        /// 获取配置关联列表
        /// </summary>
        /// <param name="mchId"></param>
        /// <returns></returns>
        public async Task<List<ShopApplyConfigRelation>> GetListByMchId(long mchId)
        {
            var filter = Filter.Where(x => x.ShopAccountId == mchId);
            return await GetListAsync(filter);
        }

        /// <summary>
        /// 更新配置关联表
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> InsertOrUpdateShopApplyConfigRelation(ShopApplyConfigRelation entity)
        {
            return await (UpdateOneAsync(filterExp: x => x.ID == entity.ID, entity, true)) != null;
        }

        /// <summary>
        /// 根据ConfigId和类型获取关联关系
        /// </summary>
        /// <param name="configId"></param>
        /// <param name="categories"></param>
        /// <returns></returns>
        public async Task<List<ShopApplyConfigRelation>> GetListByConfigIdAndCategories(long configId, ApplyCategories categories)
        {
            var filter = Filter.Where(x => x.ApplyConfigId == configId && x.ApplyCategories== categories);
            return await GetListAsync(filter);
        }


        public async Task<ShopApplyConfigRelation> GetOneById(string id)
        {
            var filter = Filter.Where(x => x.ID == id && x.IsDel == false);
            return await GetAsync(filter);
        }
    }
}
