using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Apply;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.JdAggregate;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.PaymentProvider.ApplyProvider
{
    /// <summary>
    /// 基类进件处理
    /// </summary>
    /// <typeparam name="TAccount"></typeparam>
    public abstract class BaseApplyProvider<TAccount> : IApplyProvider where TAccount : BaseApplyAccount
    {
        protected readonly IPlatformAccountService _platformAccountService;
        protected readonly IShopPayAccountService _shopPayAccountService;
        protected readonly IShopApplyMentsInfoRepository _wxApplyMentInfoRep;

        protected readonly IMallService _mallService;

        public BaseApplyProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _platformAccountService = ObjectFactory.GetInstance<IPlatformAccountService>(_services);
            _shopPayAccountService = ObjectFactory.GetInstance<IShopPayAccountService>(_services);
            _wxApplyMentInfoRep = ObjectFactory.GetInstance<IShopApplyMentsInfoRepository>(_services);
            _mallService = ObjectFactory.GetInstance<IMallService>(_services);
        }

        /// <summary>
        /// 获取平台支付账号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <param name="platformId"></param>
        /// <returns></returns>
        public async Task<TAccount> GetAccount(long mallId, ApplyChannelType channel, long platformId = 0)
        {
            return await _platformAccountService.GetPlatfromAccountByApplyChannel<TAccount>(mallId, channel, platformId);
        }

        /// <summary>
        /// 修改结算信息
        /// </summary>
        /// <param name="x509"></param>
        /// <param name="request"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public async Task<ChannelRspResult> ModifySettlement(long accountId, long mallId, ApplyChannelType channel, string body)
        {
            //获取支付账号
            var shopAccount = await _shopPayAccountService.GetNormalShopAccountById(accountId);
            if (shopAccount == null)
                throw new McPayException(ResponseCode.ShopPayAccountIsError);
            var account = await this.GetAccount(mallId, channel);
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            var result = await ModifySettlement(accountId, account, body);
            return result;
        }
        /// <summary>
        /// 修改结算信息
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="account"></param>
        /// <param name="body"></param>
        /// <returns></returns>
        public abstract Task<ChannelRspResult> ModifySettlement(long accountId, TAccount account, string body);

        /// <summary>
        /// 查询结算信息
        /// </summary>
        /// <param name="customerNum"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public async Task<ChannelRspResult> QuerySettlementInfo(long accountId, long mallId, ApplyChannelType channel)
        {
            //获取支付账号
            var shopAccount = await _shopPayAccountService.GetNormalShopAccountById(accountId);
            if (shopAccount == null)
                throw new McPayException(ResponseCode.ShopPayAccountIsError);
            var account = await this.GetAccount(mallId, channel);
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            var result = await QuerySettlementInfo(accountId, account);
            return result;
        }
        /// <summary>
        /// 查询结算信息
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="account"></param>
        /// <param name="body"></param>
        /// <returns></returns>
        public abstract Task<ChannelRspResult> QuerySettlementInfo(long accountId, TAccount account);


        /// <summary>
        /// 获取进件工单状态
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<QueryApplyMentStateResult> QueryApplyState(long accountId, long mallId, ApplyChannelType channel)
        {
            var shopAccount = await _shopPayAccountService.GetNormalShopAccountById(accountId);
            if (shopAccount == null)
                throw new McPayException(ResponseCode.ShopPayAccountIsError);
            var account = await this.GetAccount(mallId, channel);
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            var result = await QueryApplyState(shopAccount, account);
            return result;
        }
        /// <summary>
        /// 获取进件工单状态
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public abstract Task<QueryApplyMentStateResult> QueryApplyState(ShopAccount shopAccount, TAccount account);

        /// <summary>
        /// 附件上传
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <param name="body"></param>
        /// <returns></returns>
        public async Task<ChannelRspResult> AttachUpload(long accountId, long mallId, ApplyChannelType channel, string body)
        {
            ShopAccount shopAccount = new ShopAccount();
            long platformAccountId = 0;
            if (accountId > 0)
            {
                shopAccount = await _shopPayAccountService.GetNormalShopAccountById(accountId);
                if (shopAccount == null)
                {
                    throw new McPayException(ResponseCode.ShopPayAccountIsError);
                }
                platformAccountId = shopAccount.PlatformAccountID;
            }
            var account = await this.GetAccount(mallId, channel, platformAccountId);
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            var result = await AttachUpload(shopAccount, account, body);
            return result;
        }
        /// <summary>
        /// 附件上传
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="account"></param>
        /// <param name="body"></param>
        /// <returns></returns>
        public abstract Task<ChannelRspResult> AttachUpload(ShopAccount shopAccount, TAccount account, string body);

        /// <summary>
        /// 进件工单提交
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<ChannelRspResult> SubmitApplyMentOrder(long accountId, long mallId, ApplyChannelType channel)
        {
            //获取商户账号
            var shopAccount = await _shopPayAccountService.GetNormalShopAccountById(accountId);
            if (shopAccount == null)
                throw new McPayException(ResponseCode.ShopPayAccountIsError);
            var account = await this.GetPlatfromAccount(mallId, channel);
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            var result = await ApplyMentOrderSubmit(shopAccount, account);
            return result;
        }
        /// <summary>
        /// 进件工单提交
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="shopAccount"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public abstract Task<ChannelRspResult> ApplyMentOrderSubmit(ShopAccount shopAccount, TAccount account);


        /// <summary>
        /// 查询二级商户号
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<ChannelRspResult> QuerySubMchId(long accountId, long mallId, ApplyChannelType channel)
        {
            var shopAccount = await _shopPayAccountService.GetNormalShopAccountById(accountId);
            if (shopAccount == null)
                throw new McPayException(ResponseCode.ShopPayAccountIsError);

            var account = await this.GetAccount(mallId, channel);
            if (account == null)
            {
                throw new McPayException(ResponseCode.PlatformAccountIsNotBindShopPayAccount);
            }
            var result = await QuerySubMchId(accountId, account);
            return result;
        }

        /// <summary>
        /// 查询二级商户号
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public abstract Task<ChannelRspResult> QuerySubMchId(long accountId, TAccount account);



        /// <summary>
        /// 白条申请签约
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<ChannelRspResult> ApplyWhiteBillSign(long accountId, long mallId, ApplyChannelType channel)
        {
            var shopAccount = await _shopPayAccountService.GetNormalShopAccountById(accountId);
            if (shopAccount == null)
                throw new McPayException(ResponseCode.ShopPayAccountIsError);

            var account = await this.GetAccount(mallId, channel);
            if (account == null)
            {
                throw new McPayException(ResponseCode.PlatformAccountIsNotBindShopPayAccount);
            }
            var result = await ApplyWhiteBillSign(accountId, account);
            return result;
        }
        /// <summary>
        /// 白条申请签约
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public abstract Task<ChannelRspResult> ApplyWhiteBillSign(long accountId, TAccount account);


        /// <summary>
        /// 查询签约信息
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<ChannelRspResult> QuerySignInfo(long accountId, long mallId, ApplyChannelType channel)
        {
            var shopAccount = await _shopPayAccountService.GetNormalShopAccountById(accountId);
            if (shopAccount == null)
                throw new McPayException(ResponseCode.ShopPayAccountIsError);

            var account = await this.GetAccount(mallId, channel);
            if (account == null)
            {
                throw new McPayException(ResponseCode.PlatformAccountIsNotBindShopPayAccount);
            }
            var result = await QuerySignInfo(accountId, account);
            return result;
        }

        /// <summary>
        /// 查询二级商户号
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public abstract Task<ChannelRspResult> QuerySignInfo(long accountId, TAccount account);


        /// <summary>
        /// 进件工单提交
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<ChannelRspResult> SubmitVerifyAmount(long accountId, long mallId, ApplyChannelType channel, string body)
        {
            var shopAccount = await _shopPayAccountService.GetNormalShopAccountById(accountId);
            if (shopAccount == null)
                throw new McPayException(ResponseCode.ShopPayAccountIsError);

            var account = await this.GetAccount(mallId, channel);
            if (account == null)
            {
                throw new McPayException(ResponseCode.PlatformAccountIsNotBindShopPayAccount);
            }
            var result = await SubmitVerifyAmount(accountId, account, body);
            return result;
        }
        /// <summary>
        /// 验证打款金额
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="shopAccount"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public abstract Task<ChannelRspResult> SubmitVerifyAmount(long accountId, TAccount account, string body);

        /// <summary>
        /// 增开进件渠道
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<ChannelRspResult> SubmitAddtionalApplyMentOrder(long accountId, long mallId, ApplyChannelType channel)
        {
            var shopAccount = await _shopPayAccountService.GetNormalShopAccountById(accountId);
            if (shopAccount == null)
                throw new McPayException(ResponseCode.ShopPayAccountIsError);
            var account = await this.GetAccount(mallId, channel);
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            var result = await SubmitAddtionalProduct(shopAccount, account);
            return result;
        }
        /// <summary>
        /// 增开进件渠道
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="shopAccount"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public abstract Task<ChannelRspResult> SubmitAddtionalProduct(ShopAccount shopAccount, TAccount account);



        /// <summary>
        /// 增开进件渠道
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task QueryAddtionalProductApplyState(long accountId, long mallId, ApplyChannelType channel)
        {
            var shopAccount = await _shopPayAccountService.GetNormalShopAccountById(accountId);
            if (shopAccount == null)
                throw new McPayException(ResponseCode.ShopPayAccountIsError);
            var account = await this.GetAccount(mallId, channel);
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            await QueryAddtionalProductApplyState(shopAccount, account);
        }
        /// <summary>
        /// 查询增开产品申请状态
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="shopAccount"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public abstract Task QueryAddtionalProductApplyState(ShopAccount shopAccount, TAccount account);


        /// <summary>
        /// 获取平台账号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <param name="platformId"></param>
        /// <returns></returns>
        public async Task<TAccount> GetPlatfromAccount(long mallId, ApplyChannelType applyChannel, long platformId = 0)
        {
            return await _platformAccountService.GetPlatfromAccountByApplyChannel<TAccount>(mallId, applyChannel, platformId);
        }

        /// <summary>
        /// 根据产品类型查询二级商户
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="mallId"></param>
        /// <param name="productType"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<ChannelRspResult> QuerySubMchIdByProductType(long accountId, long mallId, string productType, ApplyChannelType channel)
        {
            var shopAccount = await _shopPayAccountService.QueryShopAccountById(accountId);
            if (shopAccount == null)
                throw new McPayException(ResponseCode.ShopPayAccountIsError);

            var account = await this.GetAccount(mallId, channel);
            if (account == null)
            {
                throw new McPayException(ResponseCode.PlatformAccountIsNotBindShopPayAccount);
            }
            var result = await QuerySubMchIdByProductType(accountId, productType, account);
            return result;
        }

        /// <summary>
        /// 根据产品类型查询二级商户
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public abstract Task<ChannelRspResult> QuerySubMchIdByProductType(long accountId, string productType, TAccount account);



        /// <summary>
        /// 同步增开进件工单
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel">同步渠道</param>
        /// <returns></returns>
        public async Task<ChannelRspResult> SyncAddtionalOpenOrder(long accountId, ApplyChannelType channel)
        {
            var shopAccount = await _shopPayAccountService.GetNormalShopAccountById(accountId);
            if (shopAccount == null)
                throw new McPayException(ResponseCode.ShopPayAccountIsError);

            var result = await SyncAddtionalOpenOrder(accountId);
            return result;
        }
        /// <summary>
        /// 同步增开进件工单
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public abstract Task<ChannelRspResult> SyncAddtionalOpenOrder(long accountId);

        /// <summary>
        /// 添加分账接收方
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="mallId"></param>
        /// <param name="body"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<ChannelRspResult> SubmitAddShareProfitReceiver(long accountId, long mallId, string body, ApplyChannelType channel)
        {

            var shopAccount = await _shopPayAccountService.QueryShopAccountById(accountId);
            if (shopAccount == null)
                throw new McPayException(ResponseCode.ShopPayAccountIsError);

            var account = await this.GetAccount(mallId, channel);
            if (account == null)
            {
                throw new McPayException(ResponseCode.PlatformAccountIsNotBindShopPayAccount);
            }
            var result = await AddShareProfitReceiver(shopAccount, body, account);
            return result;
        }
        /// <summary>
        /// 添加分账接收方
        /// </summary>
        /// <param name="shopAccount"></param>
        /// <param name="account"></param>
        /// <param name="body"></param>
        /// <returns></returns>
        public abstract Task<ChannelRspResult> AddShareProfitReceiver(ShopAccount shopAccount, string body, TAccount account);
    }
}
