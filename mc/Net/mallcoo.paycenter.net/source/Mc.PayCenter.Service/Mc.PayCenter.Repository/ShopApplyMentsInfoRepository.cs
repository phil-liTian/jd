using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IShopApplyMentsInfoRepository))]
    public class ShopApplyMentsInfoRepository : PayCenterBaseRepository<ShopApplyMentsInfo, long>, IShopApplyMentsInfoRepository
    {
        /// <summary>
        /// 更新申请进件状态
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task UpdateApplyMentState(ShopApplyMentsInfo model)
        {
            //MerchantState
            var filter = Filter.Eq(nameof(ShopApplyMentsInfo.ID), model.ID);
            var update = Update.Set(l => l.ApplyMentStatus, model.ApplyMentStatus)
                .Set(l => l.UpdateTime, DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }


        public async Task<ShopApplyMentsInfo> GetShopApplyMentInfoByShopId(long shopId)
        {
            var filter = Filter.Where(x => x.ShopId == shopId && x.IsDel == false);
            return await GetAsync(filter);
        }
        /// <summary>
        /// 根据商户支付账号Id获取进件信息
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<ShopApplyMentsInfo> GetInfoByShopAccountId(long accountId)
        {
            var filter = Filter.Where(x => x.AccountId == accountId && x.IsDel == false);
            return await GetAsync(filter);
        }

        /// <summary>
        /// 更新进件信息中结算信息状态
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task UpdateSettleMentStatus(ShopApplyMentsInfo model)
        {
            //MerchantState
            var filter = Filter.Eq(nameof(ShopApplyMentsInfo.ID), model.ID);
            var update = Update.Set(l => l.SettleMentStatus, model.SettleMentStatus)
                .Set(l => l.SettleMentAuditDetail, model.SettleMentAuditDetail)
                .Set(l => l.ApplicationNo, model.ApplicationNo)
                .Set(l => l.UpdateTime, DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }


        /// <summary>
        /// 获取所有的进件信息列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<ShopApplyMentsInfo>> GetAllInfosList()
        {
            return await base.GetListAsync();
        }

        /// <summary>
        /// 重置进件刷数据(仅一次使用)
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task UpdateApplyMentInfoData(ShopApplyMentsInfo model)
        {
            //MerchantState
            var filter = Filter.Eq(nameof(ShopApplyMentsInfo.ID), model.ID);
            var update = Update.Set(l => l.IsDel, false)
                .Set(l => l.ApplyMentChannel, model.ApplyMentChannel)
                .Set(l => l.UpdateTime, DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 删除进件信息
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <returns></returns>
        public async Task<bool> DeleteShopApplyMentsInfo(long shopAccountId)
        {
            var update = Update.Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.IsDel, true);
            var result = await (UpdateManyAsync(filterExp: x => x.AccountId == shopAccountId && x.IsDel == false, update: update)) != null;
            return result;
        }

        /// <summary>
        /// 获取所有的进件信息
        /// </summary>
        /// <returns></returns>
        public async Task<List<ShopApplyMentsInfo>> QueryWxApplyInfoList()
        {
            var filter = Filter.Where(l => l.IsDel == false);
            return await base.GetListAsync(filter);
        }

    }
}
