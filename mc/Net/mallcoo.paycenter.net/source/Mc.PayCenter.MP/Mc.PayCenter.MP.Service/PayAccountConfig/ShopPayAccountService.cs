using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Repository;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace Mc.PayCenter.Service.PayAccountConfig
{
    /// <summary>
    /// 商户支付账号Service
    /// </summary>
    [DependencyIoc(typeof(ShopPayAccountService))]
    public class ShopPayAccountService
    {

        static ShopAccountRepository _shopAccountRep = GlobalAppContext.ServiceProvider.GetRequiredService<ShopAccountRepository>();

        static ShopApplyRecordRepository _applyRecordRep = GlobalAppContext.ServiceProvider.GetRequiredService<ShopApplyRecordRepository>();

        static ShopApplyConfigRelationRepository _shopApplyConfigRelationRep = GlobalAppContext.ServiceProvider.GetRequiredService<ShopApplyConfigRelationRepository>();

        static ApplyAccountConfigRepository _applyAccountConfigRep = GlobalAppContext.ServiceProvider.GetRequiredService<ApplyAccountConfigRepository>();

        static ShopChannelPayAccountConfigRepository _channelPayAccountConfigRep = GlobalAppContext.ServiceProvider.GetRequiredService<ShopChannelPayAccountConfigRepository>();

        static ShopMallPayChannelConfigRepository _mallShopPayChannelConfigRep = GlobalAppContext.ServiceProvider.GetRequiredService<ShopMallPayChannelConfigRepository>();
        //static ShopPayAccountService _instance;

        //public static ShopPayAccountService Instance
        //{
        //    get
        //    {
        //        if (_instance == null)
        //        {
        //            lock (typeof(ShopPayAccountService))
        //                _instance = new ShopPayAccountService();
        //        }
        //        return _instance;
        //    }
        //}


        #region 重构后

        #region 商户账号表
        /// <summary>
        /// 根据ids查询商户账号
        /// </summary>
        /// <param name="mchIds"></param>
        /// <returns></returns>
        public async Task<List<ShopAccount>> GetShopAccountByIds(List<long> mchIds)
        {
            if (mchIds != null && mchIds.Count > 0)
            {
                return await _shopAccountRep.GetShopAccountByIds(mchIds);
            }
            return null;
        }

        /// <summary>
        /// 获取正常状态的商户
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public async Task<ShopAccount> MallGetNormalShopAccountByShopId(long shopId)
        {
            return await _shopAccountRep.GetNormalShopAccountByShopId(shopId);
        }
        /// <summary>
        /// 获取正常状态的商户
        /// </summary>
        /// <param name="mchId"></param>
        /// <returns></returns>
        public async Task<ShopAccount> MallGetNormalShopAccountById(long mchId)
        {
            return await _shopAccountRep.GetNormalShopAccountById(mchId);
        }
        /// <summary>
        /// 关联商户
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="realteMchId"></param>
        /// <returns></returns>
        public async Task<bool> DoRelateShopAccount(long mchId, long realteMchId)
        {
            return await _shopAccountRep.DoRelateShopAccount(mchId, realteMchId);
        }

        /// <summary>
        /// 保存商户账号
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        public async Task SaveShopAccount(ShopAccount account)
        {
            var origin = await _shopAccountRep.GetAsync(account.ID);
            if (origin != null)
            {
                account.Version = ++origin.Version;
            }
            await _shopAccountRep.UpdateOneAsync(x => x.ID == account.ID, account, true);
        }

        /// <summary>
        /// 更新手续费相关信息
        /// </summary>
        /// <param name="shopAccount"></param>
        /// <returns></returns>
        public async Task<bool> ChangeChargeInfo(ShopAccount shopAccount)
        {
            return await  _shopAccountRep.ChangeChargeInfo(shopAccount);
        }


        /// <summary>
        /// 进件成功，更改支付业务状态
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <returns></returns>
        public async Task<bool> SuccessDoSetShopAccount(long shopAccountId)
        {
            UpdateDefinitionBuilder<ShopAccount> Update = new UpdateDefinitionBuilder<ShopAccount>();
            var update = Update.Set(x => x.PayBusinessStatus, Enum.PayBusinessStatus.Normal)
                               .Set(x => x.UpdateTime, DateTime.Now)
                               .Inc(x => x.Version, 1);
            return (await _shopAccountRep.UpdateOneAsync(filterExp: x => x.ID == shopAccountId, update: update)) != null;
        }


        #endregion

        #region 进件记录相关

        public async Task<List<ShopApplyRecord>> GetApplyRecordByAccountId(long mchId)
        {
            return await _applyRecordRep.GetApplyRecordByAccountId(mchId);
        }

        /// <summary>
        /// 根据商户Id和进件渠道获取进件记录
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="applyChannels"></param>
        /// <returns></returns>
        public async Task<List<ShopApplyRecord>> GetApplyRecordByAccountIdAndChannels(long mchId, ApplyChannelType[] applyChannels)
        {
            return await _applyRecordRep.GetApplyRecordByAccountIdAndChannels(mchId, applyChannels);
        }
        /// <summary>
        /// 获取进件记录
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ShopApplyRecord> GetApplyRecordById(string id)
        {
            return await _applyRecordRep.GetAsync(id);
        }

        /// <summary>
        /// 获取渠道进件记录
        /// </summary>
        /// <param name="records"></param>
        /// <param name="applyChannel"></param>
        /// <returns></returns>
        public ShopApplyRecord GetChannelApplyRecord(List<ShopApplyRecord> records, ApplyChannelType applyChannel)
        {

            //目前的解决方案有问题，后续通过其他的手段解决 TODO
            switch (applyChannel)
            {
                case ApplyChannelType.WxPayNew:
                    return records.Where(it => it.ApplyChannel == ApplyChannelType.WxPayNew).FirstOrDefault();
                case ApplyChannelType.JdaWhiteBill:
                    return records.Where(it => it.ApplyChannel == ApplyChannelType.JdaWhiteBill).FirstOrDefault();
                case ApplyChannelType.JdaHeLiQrPay:
                    return records.Where(it => it.ApplyChannel == ApplyChannelType.JdaHeLiQrPay).FirstOrDefault();
                case ApplyChannelType.JdaHeLiPosPay:
                    return records.Where(it => it.ApplyChannel == ApplyChannelType.JdaHeLiPosPay).FirstOrDefault();
                case ApplyChannelType.WxBusinessCirclePay:
                    return records.Where(it => it.ApplyChannel == ApplyChannelType.WxBusinessCirclePay).FirstOrDefault();
                case ApplyChannelType.AllInSharing:
                    return records.Where(it => it.ApplyChannel == ApplyChannelType.AllInSharing).FirstOrDefault();
                default: return null;
            }
        }

        /// <summary>
        /// 更新渠道进件记录
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        public async Task<bool> UpdateChannelApplyRecord(ShopApplyRecord record)
        {
            return await _applyRecordRep.UpdateChannelApplyRecord(record);
        }

        /// <summary>
        /// 根据进件渠道和账号类型获取进件记录
        /// </summary>
        /// <param name="applyChannel"></param>
        /// <param name="accountType"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<ShopApplyRecord>> GetRecordByChannelAndType(ApplyChannelType applyChannel, MerchantAccountType accountType, long mallId = 0)
        {
            return await _applyRecordRep.GetRecordByChannelAndType(applyChannel,accountType,mallId);
        }

        #endregion

        #region 进件账号配置关联信息

        /// <summary>
        /// 根据商户账号Id获取商户进件账号配置关联信息
        /// </summary>
        /// <param name="mchId"></param>
        /// <returns></returns>
        public async Task<List<ShopApplyConfigRelation>> GetApplyConfigRelationsByMchId(long mchId)
        {
            return await _shopApplyConfigRelationRep.GetListByMchId(mchId);
        }

        /// <summary>
        /// 获取进件账号配置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ShopApplyConfigRelation> GetApplyConfigRelationsById(string  id)
        {
            return await _shopApplyConfigRelationRep.GetOneById(id);
        }



        public async Task<bool> EditShopApplyConfigRelation(ShopApplyConfigRelation relation, bool isUpsert = true)
        {
            return await _shopApplyConfigRelationRep.EditShopApplyConfigRelation(relation,isUpsert);
        }

        #endregion

        #region 进件账号配置表相关

        /// <summary>
        /// 获取进件账号配置列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<ApplyAccountConfig>> GetApplyAccountConfigList(IEnumerable<long> ids)
        {
            return await _applyAccountConfigRep.GetApplyAccountConfigList(ids);
        }
        /// <summary>
        /// 获取进件账号配置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ApplyAccountConfig> GetApplyAccountConfigById(long id)
        {
            return await _applyAccountConfigRep.GetAsync(id);
        }
        /// <summary>
        /// 更新保证金
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public async Task<bool> EditShopDepositInfo(ApplyAccountConfig config)
        {
            return await _applyAccountConfigRep.EditShopDepositInfo(config);
        }

        /// <summary>
        /// 更新进件账号配置表
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public async Task<bool> UpdateApplyAccountConfig(ApplyAccountConfig config)
        {
            return await _applyAccountConfigRep.UpdateApplyAccountConfig(config);
        }

        #endregion

        #region 获取商户渠道支付账号


        /// <summary>
        /// 获取渠道支付账号
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ShopChannelPayAccountConfig> GetChannelPayAccountConfigById(string id)
        {
            return await _channelPayAccountConfigRep.GetAsync(id);
        }


        /// <summary>
        /// 更新手续费相关信息
        /// </summary>
        /// <param name="shopAccount"></param>
        /// <returns></returns>
        public async Task<bool> UpdateChannelPayAccountConfigExt(ShopChannelPayAccountConfig config)
        {
            return await _channelPayAccountConfigRep.ChangeChargeInfo(config);
        }

        /// <summary>
        /// 根据商户账号Ids获取商户渠道支付账号列表
        /// </summary>
        /// <param name="mchIds"></param>
        /// <returns></returns>
        public async Task<List<ShopChannelPayAccountConfig>> GetConfigListByAccountIds(List<long> mchIds)
        {
            return await _channelPayAccountConfigRep.GetConfigListByAccountIds(mchIds);
        }


        public async Task EditShopChannelPayAccountConfig(ShopChannelPayAccountConfig config)
        {
            await _channelPayAccountConfigRep.EditShopChannelPayAccountConfig(config, true);
        }




        #endregion

        #endregion

        /// <summary>
        /// 根据mallId获取商场商户支付渠道配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<ShopMallPayChannelConfig>> GetConfigByMallId(long mallId)
        {
            return await _mallShopPayChannelConfigRep.GetConfigByMallId(mallId);
        }




        public async Task<ShopMallPayChannelConfig> GetEnabledConfigByMallIdAndCategories(long mallId, ApplyCategories applyCategories)
        {
            return await _mallShopPayChannelConfigRep.GetEnabledConfigByMallIdAndCategories(mallId, applyCategories);
        }

        /// <summary>
        /// 获取已启用商场支付渠道配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<ShopMallPayChannelConfig>> GetEnabledConfigByMallId(long mallId)
        {
            return await _mallShopPayChannelConfigRep.GetEnabledConfigByMallId(mallId);
        }

        /// <summary>
        /// 设置开启或关闭
        /// </summary>
        /// <param name="id"></param>
        /// <param name="isEnabled"></param>
        /// <param name="updatorId"></param>
        /// <param name="updator"></param>
        /// <returns></returns>
        public async Task<bool> DoEditEnabled(string id, bool isEnabled, long updatorId, string updator)
        {
            return await _mallShopPayChannelConfigRep.DoEditEnabled(id,isEnabled,updatorId,updator);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public async Task EditShopMallPayChannelConfig(ShopMallPayChannelConfig config)
        {
            await _mallShopPayChannelConfigRep.EditShopMallPayChannelConfig(config,true);
        }

        /// <summary>
        /// 获取开启的配置列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<ShopMallPayChannelConfig>> GetEnabledShopMallPayChannelConfigList()
        {
            return await _mallShopPayChannelConfigRep.GetListAsync(p => p.Enabled == true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="config"></param>
        /// <param name="isUpsert"></param>
        /// <returns></returns>
        public async Task<bool> EditShopMallPayChannelConfig(ShopMallPayChannelConfig config, bool isUpsert = true)
        {
           return await _mallShopPayChannelConfigRep.EditShopMallPayChannelConfig(config, isUpsert);
        }


        /// <summary>
        /// 获取所有得配置列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<ShopMallPayChannelConfig>> GetAllShopMallPayChannelConfigList()
        {
            return await _mallShopPayChannelConfigRep.GetListAsync(null);
        }


        #region 进件工单相关





        #endregion

        #region 进件信息相关





        #endregion
    }
}
