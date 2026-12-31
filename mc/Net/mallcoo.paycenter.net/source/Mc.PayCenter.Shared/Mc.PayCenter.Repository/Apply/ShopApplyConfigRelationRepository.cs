using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 商户进件账号配置关联表仓储
    /// </summary>
    [DependencyIoc(typeof(ShopApplyConfigRelationRepository))]
    public class ShopApplyConfigRelationRepository : BaseRepositoryAsync<ShopApplyConfigRelation, string>
    {
        /// <summary>
        /// 商户账号Id
        /// </summary>
        /// <param name="mchId"></param>
        /// <returns></returns>
        public async Task<List<ShopApplyConfigRelation>> GetListByMchId(long mchId)
        {
            var filter = Filter.Where(x => x.ShopAccountId== mchId);
            return await GetListAsync(filter);
        }

        /// <summary>
        /// 根据Id获取关联表
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ShopApplyConfigRelation> GetOneById(string id)
        {
            var filter = Filter.Where(x => x.ID == id && x.IsDel==false);
            return await GetAsync(filter);
        }

        public async Task<List<ShopApplyConfigRelation>> GetListByMchIdList(List<long> mchIds)
        {
            var filter = Filter.Where(x => mchIds.Contains(x.ShopAccountId));
            return await GetListAsync(filter);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="mchIds"></param>
        /// <param name="categories"></param>
        /// <returns></returns>
        public async Task<List<ShopApplyConfigRelation>> GetListByMchIdsAndCategories(List<long> mchIds, ApplyCategories categories)
        {
            var filter = Filter.Where(x => mchIds.Contains(x.ShopAccountId) && x.ApplyCategories==categories );
            return await GetListAsync(filter);
        }


        /// <summary>
        /// 编辑商场支付渠道配置
        /// </summary>
        /// <param name="config"></param>
        /// <param name="isUpsert"></param>
        /// <returns></returns>
        public async Task<bool> EditShopApplyConfigRelation(ShopApplyConfigRelation relation, bool isUpsert = true)
        {
            return await (UpdateOneAsync(filterExp: x => x.ID == relation.ID, relation, isUpsert, WriteConcern.Acknowledged)) != null;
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
    }
}
