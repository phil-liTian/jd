using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 商户进件配置关联表仓储
    /// </summary>
    public interface IShopApplyConfigRelationRepository:IMongoRepository<ShopApplyConfigRelation, string>
    {
        /// <summary>
        /// 获取商户渠道支付账号配置列表
        /// </summary>
        /// <param name="mchId"></param>
        /// <returns></returns>
        Task<List<ShopApplyConfigRelation>> GetListByMchId(long mchId);


        /// <summary>
        /// 更新配置关联表
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        Task<bool> InsertOrUpdateShopApplyConfigRelation(ShopApplyConfigRelation entity);


        /// <summary>
        /// 根据ConfigId和类型获取关联关系
        /// </summary>
        /// <param name="configId"></param>
        /// <param name="categories"></param>
        /// <returns></returns>
        Task<List<ShopApplyConfigRelation>> GetListByConfigIdAndCategories(long configId, ApplyCategories categories);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<ShopApplyConfigRelation> GetOneById(string id);
    }
}
