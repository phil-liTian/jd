using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 京东聚合支付商户进件信息仓储
    /// </summary>
    [DependencyIoc(typeof(JdaShopApplyMentsInfoRepository))]
    public class JdaShopApplyMentsInfoRepository : BaseRepositoryAsync<JdaShopApplyMentsInfo, long>
    {
        public async Task<JdaShopApplyMentsInfo> GetInfoByShopId(long shopId)
        {
            var filter = Filter.Where(x => x.ShopId == shopId && x.IsDel == false);
            return await GetAsync(filter);
        }

        /// <summary>
        /// 根据商户支付账号Id获取进件信息
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<JdaShopApplyMentsInfo> GetInfoByAccountId(long accountId)
        {
            var filter = Filter.Where(x => x.AccountId == accountId && x.IsDel == false);
            return await GetAsync(filter);
        }
        /// <summary>
        /// 修改结算信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        //public async Task<bool> UpdateSettleMentInfo(JdaShopApplyMentsInfo model)
        //{
        //    //JdaMerchantState
        //    var filter = Filter.Eq(nameof(JdaShopApplyMentsInfo.ID), model.ID);
        //    var update = Update.Set(l => l.AccountBank, model.AccountBank)
        //        .Set(l => l.AccountNumber, model.AccountNumber)
        //        .Set(l => l.BankAccountType, model.BankAccountType)
        //        .Set(l => l.AccountBank, model.AccountBank)
        //        .Set(l => l.BankAddressCode, model.BankAddressCode)
        //        .Set(l => l.AccountName, model.AccountName)
        //        .Set(l => l.BankBranchId, model.BankBranchId)
        //        .Set(l => l.BankInfoType, model.BankInfoType)
        //        .Set(l => l.BankName, model.BankName);

        //    return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        //}

        /// <summary>
        /// 更新进件信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="Keys"></param>
        /// <returns></returns>
        public async Task<bool> UpdateJdaApplyMentInfo(JdaShopApplyMentsInfo model, List<string> Keys)
        {
            var filter = Filter.Eq(nameof(JdaShopApplyMentsInfo.ID), model.ID);
            var update = Update.Set(l => l.UpdateTime, DateTime.Now)
                .Set(l => l.UpdatorId, model.UpdatorId)
                .Set(l => l.Updator, model.Updator)
                .Set(l => l.ShopId, model.ShopId);

            var properties = model.GetType().GetProperties();
            foreach (var propName in Keys)
            {
                var value = properties.First(l => l.Name == propName).GetValue(model);
                if (propName == nameof(JdaShopApplyMentsInfo.BusinessAdditionPics) || propName == nameof(JdaShopApplyMentsInfo.Qualifications))
                {
                    List<JdaMultiplePictureInfo> entityValue = value as List<JdaMultiplePictureInfo>;
                    update = update.Set(propName, entityValue);
                }
                else if (propName == nameof(JdaShopApplyMentsInfo.PayBankList))
                {
                    List<JdAPayBankInfo> entityValue = value as List<JdAPayBankInfo>;
                    update = update.Set(propName, entityValue);
                }
                else if (propName == nameof(JdaShopApplyMentsInfo.ApplyChannels))
                {
                    List<PayChannel> entityValue = value as List<PayChannel>;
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
        public async Task<bool> DeleteInfoById(long shopAccountId)
        {
            UpdateDefinitionBuilder<JdaShopApplyMentsInfo> Update = new UpdateDefinitionBuilder<JdaShopApplyMentsInfo>();
            var update = Update.Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.IsDel, true);
            var result = await (UpdateManyAsync(filterExp: x => x.AccountId == shopAccountId && x.IsDel == false, update: update)) != null;
            return result;
        }

        /// <summary>
        /// 更新京东聚合进件渠道
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> UpdateJdaApplyChannels(JdaShopApplyMentsInfo model)
        {
            var filter = Filter.Eq(nameof(JdaShopApplyMentsInfo.ID), model.ID);
            var update = Update.Set(l => l.UpdateTime, DateTime.Now)
                .Set(l => l.UpdatorId, model.UpdatorId)
                .Set(l => l.Updator, model.Updator);
            var propName = nameof(JdaShopApplyMentsInfo.ApplyChannelList);
            if (model.ApplyChannelList != null && model.ApplyChannelList.Count>0)
            {
                List<ApplyChannelType> entityValue = model.ApplyChannelList as List<ApplyChannelType>;
                update = update.Set(propName, entityValue);
            }
            var result = await base.FindOneAndUpdateAsync(filter, update);
            return result != null;
        }
        /// <summary>
        /// 恢复进件信息
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <returns></returns>
        public async Task<bool> RecoveryInfoById(long shopAccountId)
        {
            UpdateDefinitionBuilder<JdaShopApplyMentsInfo> Update = new UpdateDefinitionBuilder<JdaShopApplyMentsInfo>();
            var update = Update.Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.IsDel, false);
            var result = await (UpdateManyAsync(filterExp: x => x.AccountId == shopAccountId && x.IsDel == true, update: update)) != null;
            return result;
        }
    }
}
