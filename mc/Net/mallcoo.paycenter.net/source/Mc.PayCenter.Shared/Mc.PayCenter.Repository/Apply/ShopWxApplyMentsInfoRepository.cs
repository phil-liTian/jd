using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 微信商户进件仓储（商圈收付通）
    /// </summary>
    [DependencyIoc(typeof(ShopWxApplyMentsInfoRepository))]
    public class ShopWxApplyMentsInfoRepository : BaseRepositoryAsync<ShopWxApplyMentsInfo, long>
    {
        /// <summary>
        /// 获取进件信息
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="applyCategories"></param>
        /// <returns></returns>
        public async Task<ShopWxApplyMentsInfo> GetInfoByAccountIdAndCategories(long accountId, ApplyCategories applyCategories)
        {
            var filter = Filter.Where(l => l.AccountId == accountId && l.IsDel == false && l.ApplyCategories == applyCategories);
            return await base.GetAsync(filter);
        }

        /// <summary>
        /// 获取进件信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="applyCategories"></param>
        /// <returns></returns>
        public async Task<ShopWxApplyMentsInfo> GetInfoByIdAndCategories(long id, ApplyCategories applyCategories)
        {
            var filter = Filter.Where(l => l.ID == id && l.IsDel == false && l.ApplyCategories == applyCategories);
            return await base.GetAsync(filter);
        }

        /// <summary>
        /// 修改结算信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> UpdateSettleMentInfo(ShopWxApplyMentsInfo model)
        {
            var filter = Filter.Eq(nameof(ShopWxApplyMentsInfo.ID), model.ID);
            var update = Update.Set(l => l.AccountBank, model.AccountBank)
                .Set(l => l.AccountNumber, model.AccountNumber)
                .Set(l => l.BankAccountType, model.BankAccountType)
                .Set(l => l.AccountBank, model.AccountBank)
                .Set(l => l.BankAddressCode, model.BankAddressCode)
                .Set(l => l.AccountName, model.AccountName)
                .Set(l => l.BankBranchId, model.BankBranchId)
                .Set(l => l.BankInfoType, model.BankInfoType)
                .Set(l => l.BankName, model.BankName);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }
        /// <summary>
        /// 删除进件信息
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <param name="applyCategories"></param>
        /// <returns></returns>
        public async Task<bool> DeleteShopWxApplyMentsInfo(long shopAccountId, ApplyCategories applyCategories)
        {
            UpdateDefinitionBuilder<ShopWxApplyMentsInfo> Update = new UpdateDefinitionBuilder<ShopWxApplyMentsInfo>();
            var update = Update.Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.IsDel, true);
            var result = await (UpdateManyAsync(filterExp: x => x.AccountId == shopAccountId && x.IsDel == false && x.ApplyCategories== applyCategories, update: update)) != null;
            return result;
        }

    }
}
