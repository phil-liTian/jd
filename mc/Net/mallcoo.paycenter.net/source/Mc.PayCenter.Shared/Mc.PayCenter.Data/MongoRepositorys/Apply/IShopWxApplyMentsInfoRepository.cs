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
    /// 微信进件信息仓储(商圈收付通)
    /// </summary>
    public interface IShopWxApplyMentsInfoRepository : IMongoRepository<ShopWxApplyMentsInfo, long>
    {
        /// <summary>
        /// 获取进件信息
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="applyCategories"></param>
        /// <returns></returns>
        Task<ShopWxApplyMentsInfo> GetInfoByAccountIdAndCategories(long accountId, ApplyCategories applyCategories);


        /// <summary>
        /// 更新进件信息中结算信息状态
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task UpdateSettleMentStatus(ShopWxApplyMentsInfo model);
    }
}
