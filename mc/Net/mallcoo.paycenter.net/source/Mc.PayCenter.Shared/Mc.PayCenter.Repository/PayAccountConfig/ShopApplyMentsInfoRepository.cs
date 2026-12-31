using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository.PayAccountConfig
{
    /// <summary>
    /// 微信进件信息仓储
    /// </summary>
    [DependencyIoc(typeof(ShopApplyMentsInfoRepository))]
    public class ShopApplyMentsInfoRepository : BaseRepositoryAsync<ShopApplyMentsInfo, long>
    {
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
        /// 修改结算信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> UpdateSettleMentInfo(ShopApplyMentsInfo model)
        {
            //JdaMerchantState
            var filter = Filter.Eq(nameof(ShopApplyMentsInfo.ID), model.ID);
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
        /// 更新进件信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="Keys"></param>
        /// <returns></returns>
        public async Task<bool> UpdateApplyMentInfo(ShopApplyMentsInfo model, List<string> Keys)
        {
            var filter = Filter.Eq(nameof(ShopApplyMentsInfo.ID), model.ID);
            var update = Update.Set(l => l.UpdateTime, DateTime.Now)
                .Set(l => l.UpdatorId, model.UpdatorId)
                .Set(l => l.UpdatorId, model.UpdatorId)
                .Set(l => l.Updator, model.Updator)
                .Set(l => l.ShopId, model.ShopId);

            var properties = model.GetType().GetProperties();
            foreach (var propName in Keys)
            {
                var value = properties.First(l => l.Name == propName).GetValue(model);
                if (propName == nameof(ShopApplyMentsInfo.BusinessAdditionPics) || propName ==nameof(ShopApplyMentsInfo.Qualifications))
                {
                    List<MultiplePictureInfo> entityValue = value as List<MultiplePictureInfo>;
                    update = update.Set(propName, entityValue);
                }
                else
                {
                    update = update.Set(propName, value);
                }
            }
            var result = await base.FindOneAndUpdateAsync(filter, update);
            return result != null;
        }


        /// <summary>
        /// 删除进件信息
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <returns></returns>
        public async Task<bool> DeleteShopApplyMentsInfo(long shopAccountId)
        {
            UpdateDefinitionBuilder<ShopApplyMentsInfo> Update = new UpdateDefinitionBuilder<ShopApplyMentsInfo>();
            var update = Update.Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.IsDel, true);
            var result = await (UpdateManyAsync(filterExp: x => x.AccountId == shopAccountId && x.IsDel == false, update: update)) != null;
            return result;
        }
    }
}
