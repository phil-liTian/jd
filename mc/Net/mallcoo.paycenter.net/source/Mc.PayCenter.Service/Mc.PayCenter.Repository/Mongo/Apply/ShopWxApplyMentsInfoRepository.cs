using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo
{
    /// <summary>
    /// 微信商户进件信息仓储（商圈收付通）
    /// </summary>
    [DependencyIoc(typeof(IShopWxApplyMentsInfoRepository))]
    public class ShopWxApplyMentsInfoRepository : PayCenterBaseRepository<ShopWxApplyMentsInfo, long>, IShopWxApplyMentsInfoRepository
    {
        /// <summary>
        /// 获取进件信息
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="applyCategories"></param>
        /// <returns></returns>
        public async Task<ShopWxApplyMentsInfo> GetInfoByAccountIdAndCategories(long accountId, ApplyCategories applyCategories)
        {
            var filter = Filter.Where(l => l.AccountId == accountId && l.IsDel == false && l.ApplyCategories==applyCategories);
            return await base.GetAsync(filter);
        }

        /// <summary>
        /// 更新进件信息中结算信息状态
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task UpdateSettleMentStatus(ShopWxApplyMentsInfo model)
        {
            //MerchantState
            var filter = Filter.Eq(nameof(ShopWxApplyMentsInfo.ID), model.ID);
            var update = Update.Set(l => l.SettleMentStatus, model.SettleMentStatus)
                .Set(l => l.SettleMentAuditDetail, model.SettleMentAuditDetail)
                .Set(l => l.UpdateTime, DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }
    }
}
