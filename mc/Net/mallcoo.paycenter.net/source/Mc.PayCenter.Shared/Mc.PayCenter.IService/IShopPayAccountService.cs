using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Apply;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.PayAccount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.IService
{
    public interface IShopPayAccountService
    {
        /// <summary>
        /// 获取商户收款账号列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<ShopPayAccountQueryResult>> GetShopPayAccounts(ShopPayAccountQueryRequest request);
        /// <summary>
        /// 根据shopIds获取商户支付账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<PayPlatformShopPayAccountQueryResult>> GetShopPayAccountsByShopIds(PayPlatformShopPayAccountQueryRequest request);

        /// <summary>
        /// 同步获取进件账户信息
        /// </summary>
        /// <typeparam name="TAccount"></typeparam>
        /// <param name="shopAccount"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        TAccount GetApplyAccountInfoSync<TAccount>(ShopPayAccount shopAccount, int channel) where TAccount : SettleAccount;

        /// <summary>
        /// 获取商户支付账号
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        Task<ShopPayAccount> GetShopPayAccountById(long Id);

        #region 重构支付账号

        /// <summary>
        /// 更新或者插入
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        Task<bool> UpdateOneOrInsertShopAccount(ShopAccount entity);

        /// <summary>
        /// 获取商户支付账号
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        Task<ShopAccount> GetNormalShopAccountById(long Id);

        /// <summary>
        /// 根据ShopId获取商户账号
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        Task<ShopAccount> GetNormalShopAccountByShopId(long shopId);
        /// <summary>
        /// 获取商户进件记录表
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        Task<ShopApplyRecord> GetShopApplyRecordById(string Id);
        /// <summary>
        /// 获取进件记录列表
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        Task<List<ShopApplyRecord>> GetShopApplyRecordByMchId(long mchId);
        /// <summary>
        /// 更新进件记录
        /// </summary>
        /// <param name="recored"></param>
        /// <returns></returns>
        Task UpdateApplyRecord(ShopApplyRecord recored);

        /// <summary>
        /// 更新商户渠道支付账号配置表
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        Task<bool> UpdateShopChannelPayAccountConfig(ShopChannelPayAccountConfig config);
        /// <summary>
        /// 获取商户渠道支付账号配置列表
        /// </summary>
        /// <param name="mchId"></param>
        /// <returns></returns>
        Task<List<ShopChannelPayAccountConfig>> GetChannelPayAccountConfigsByMchId(long mchId);

        /// <summary>
        /// 更新进件账号配置
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        Task InsertOrUpdateApplyAccountConfig(ApplyAccountConfig config);

        /// <summary>
        /// 更新商户进件配置关联
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        Task InsertOrUpdateShopApplyConfigRelation(ShopApplyConfigRelation entity);
        /// <summary>
        /// 获取配置关联列表
        /// </summary>
        /// <param name="mchId"></param>
        /// <returns></returns>
        Task<List<ShopApplyConfigRelation>> GetApplyConfigRelationListByMchId(long mchId);

        /// <summary>
        /// 获取配置关联关系
        /// </summary>
        /// <param name="mchId"></param>
        /// <returns></returns>
       Task<ShopApplyConfigRelation> QueryApplyConfigRelationById(string id);
        /// <summary>
        /// 获取进件账号配置
        /// </summary>
        /// <param name="merchantNum"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        Task<ApplyAccountConfig> GetApplyAccountConfig(string merchantNum, ApplyCategories type);
        /// <summary>
        /// 进件成功，更改支付业务状态
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <returns></returns>
        Task<bool> SuccessDoSetShopAccount(long shopAccountId);

        /// <summary>
        /// 进件记录成功处理
        /// </summary>
        /// <param name="id"></param>
        /// <param name="channelMchId"></param>
        /// <returns></returns>
        Task<bool> SuccessDoSetApplyRecord(string id, string channelMchId);
        /// <summary>
        /// 查询商户收款账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<ShopAccount> QueryShopAccountByShopNum(int payChannel, string mchId, string shopNum,long shopId);

        /// <summary>
        /// 获取渠道支付账号
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<ShopChannelPayAccountConfig> GetChannelPayAccountConfigById(string id);

        /// <summary>
        /// 根据ConfigId和类型获取关联关系
        /// </summary>
        /// <param name="mchId"></param>
        /// <returns></returns>
        Task<List<ShopApplyConfigRelation>> GetListByConfigIdAndCategories(long configId, ApplyCategories categories);


        #region 支付账号重构

        /// <summary>
        /// 获取商户账号(不关心店铺状态)
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        Task<ShopAccount> QueryShopAccountById(long Id);

        /// <summary>
        /// 更新商户账号
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        Task<bool> UpdateOneShopAccount(ShopAccount entity);
        #endregion

        #endregion


        #region 进件记录相关


        /// <summary>
        /// 更新渠道进件记录
        /// </summary>
        /// <param name="record"></param>
        /// <param name="isUpsert"></param>
        /// <returns></returns>
        Task<bool> InsertOrUpdateChannelApplyRecord(ShopApplyRecord record);

        #endregion



        #region 获取进件材料

        /// <summary>
        /// 获取进件材料
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<ShopApplymentData> GetShopApplymentDataById(string id);
        #endregion


        /// <summary>
        /// 添加商户账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<AddShopAccountResponse>> AddShopAccount(AddShopAccountRequest request);

        /// <summary>
        /// 获取商户收款账号列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<PlatformMallPayAccountResult>> GetPlatformMallPayAccounts(PlatformMallPayAccountRequest request);

        /// <summary>
        /// 获取商场平台支付渠道
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<MallPlatformPayChannelResult>> GetMallPlatformPayChannel(MallPlatformPayChannelRequest request);
        /// <summary>
        /// 获取分账支付账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<GetSharePayAccountResponse>> GetSharePayAccount(GetSharePayAccountRequest request);
    }
}
