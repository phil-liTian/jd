using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Repository;
using Mc.PayCenter.Repository.PayAccountConfig;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.PayCenter.Service.WxBusiness
{

    [DependencyIoc(typeof(MallWxBusinessService))]
    public class MallWxBusinessService
    {
        static ShopApplyMentsInfoRepository _applyMentsInfoRep = GlobalAppContext.ServiceProvider.GetRequiredService<ShopApplyMentsInfoRepository>();
        //static MallWxBusinessService _instance;
        static ShopApplyMentOrderStateRepository _stateRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ShopApplyMentOrderStateRepository>();
        static ShopPayAccountRepository _shopPayAccountRep = GlobalAppContext.ServiceProvider.GetRequiredService<ShopPayAccountRepository>();

        static ShopApplyMentOrderRepository _applyMentOrderRep = GlobalAppContext.ServiceProvider.GetRequiredService<ShopApplyMentOrderRepository>();

        static ShopAccountRepository _shopAccountRep = GlobalAppContext.ServiceProvider.GetRequiredService<ShopAccountRepository>();

        static ShopApplyRecordRepository _applyRecordRep = GlobalAppContext.ServiceProvider.GetRequiredService<ShopApplyRecordRepository>();

        static ShopMallPayChannelConfigRepository _mallShopPayChannelConfigRep = GlobalAppContext.ServiceProvider.GetRequiredService<ShopMallPayChannelConfigRepository>();

        //public static MallWxBusinessService Instance
        //{
        //    get
        //    {
        //        if (_instance == null)
        //        {
        //            lock (typeof(MallWxBusinessService))
        //                _instance = new MallWxBusinessService();
        //        }
        //        return _instance;
        //    }
        //}
        /// <summary>
        /// 获取
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<ShopApplyMentsInfo> GetApplyMentInfoById(long accountId)
        {
            return await _applyMentsInfoRep.GetInfoByShopAccountId(accountId);
        }


        /// <summary>
        /// 获取正常状态的商户
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public async Task<ShopPayAccount> MallGetNormalShopPayAccountByShopId(long shopId)
        {
            return await _shopPayAccountRep.GetNormalShopPayAccountByShopId(shopId);
        }

        /// <summary>
        /// 获取进件工单
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<ShopApplyMentOrder> GetApplyMentOrderById(long accountId)
        {
            return await _applyMentOrderRep.GetOrderByShopAccountId(accountId);
        }

        /// <summary>
        /// 获取进件工单状态
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<ShopApplyMentOrderState> GetApplyMentOrderState(string applyMentOrderId)
        {
            return await _stateRepository.GetAsync(applyMentOrderId);
        }

        /// <summary>
        /// 保存进件信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> SaveApplyMentInfo(ShopApplyMentsInfo model, List<string> changeKeys)
        {

            return await _applyMentsInfoRep.UpdateApplyMentInfo(model, changeKeys);
        }

        /// <returns></returns>
        public async Task InsertApplyMentInfo(ShopApplyMentsInfo model)
        {
            await _applyMentsInfoRep.InsertAsync(model);
        }



        public async Task<ShopPayAccount> MallGetShopPayAccountById(long accountId)
        {
            return await _shopPayAccountRep.GetAsync(accountId);
        }

        /// <summary>
        ///猫管家获取商户支付账号
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public async Task<ShopPayAccount> MallGetShopPayAccountByShopId(long shopId)
        {
            return await _shopPayAccountRep.GetShopPayAccountByShopId(shopId);
        }



        #region 重构后

        /// <summary>
        /// 获取商户账号
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public async Task<ShopAccount> MallGetNormalShopAccountByShopId(long shopId)
        {
            return await _shopAccountRep.GetNormalShopAccountByShopId(shopId);
        }

        /// <summary>
        /// 根据Id获取进件记录
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ShopApplyRecord> GetApplyRecordById(string id)
        {
            return await _applyRecordRep.GetAsync(id);
        }

        #endregion


        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="applyCategories"></param>
        /// <returns></returns>
        public async Task<ShopMallPayChannelConfig> GetEnabledConfigByMallIdAndCategories(long mallId, ApplyCategories applyCategories)
        {
            return await _mallShopPayChannelConfigRep.GetEnabledConfigByMallIdAndCategories(mallId, applyCategories);
        }

    }
}
