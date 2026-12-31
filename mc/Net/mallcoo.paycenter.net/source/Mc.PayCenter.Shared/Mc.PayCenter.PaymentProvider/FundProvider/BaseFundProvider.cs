using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.SDK;
using Mc.PayCenter.Util;
using MongoDB.Bson.Serialization;

namespace Mc.PayCenter.PaymentProvider.FundProvider
{
    /// <summary>
    /// 基类资金处理
    /// </summary>
    /// <typeparam name="TAccount"></typeparam>
    public abstract class BaseFundProvider<TAccount> : IFundProvider where TAccount : BasePayAccount
    {
        protected readonly IShopAccountRepository _shopAccountRepository;
        protected readonly IPlatformAccountService _platformAccountService;
        private readonly IPayDepositConfigRepository _payDepositConfigRepository;
        protected readonly IFundWithdrawRepository _fundWithdrawRepository;
        protected readonly IFundWithDrawTaskRepository _fundWithDrawTaskRepository;

        //商户支付账号相关
        private IShopApplyRecordRepository _shopApplyRecordRep;
        private IShopChannelPayAccountConfigRepository _channelPayAccountConfigRep;
        private IApplyAccountConfigRepository _applyAccountConfigRep;
        private IShopApplyConfigRelationRepository _shopApplyConfigRelationRep;
        //分账相关
        protected ISharingProfitOrderRepository _sharingProfitOrderRep;
        protected ISharingProfitReturnOrderRepository _sharingProfitReturnOrderRep;
        protected ISubsidyOrderRepository _subsidyOrderRepository;

        protected readonly IShopMallPayChannelConfigRepository _mallShopPayChannelConfigRep;

        public BaseFundProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _shopAccountRepository = ObjectFactory.GetInstance<IShopAccountRepository>(_services);
            _platformAccountService = ObjectFactory.GetInstance<IPlatformAccountService>(_services);
            _payDepositConfigRepository = ObjectFactory.GetInstance<IPayDepositConfigRepository>(_services);
            _fundWithdrawRepository = ObjectFactory.GetInstance<IFundWithdrawRepository>(_services);
            _fundWithDrawTaskRepository = ObjectFactory.GetInstance<IFundWithDrawTaskRepository>(_services);

            //商户支付账号相关
            _shopAccountRepository = ObjectFactory.GetInstance<IShopAccountRepository>(_services);
            _shopApplyRecordRep = ObjectFactory.GetInstance<IShopApplyRecordRepository>(_services);
            _channelPayAccountConfigRep = ObjectFactory.GetInstance<IShopChannelPayAccountConfigRepository>(_services);
            _applyAccountConfigRep = ObjectFactory.GetInstance<IApplyAccountConfigRepository>(_services);
            _shopApplyConfigRelationRep = ObjectFactory.GetInstance<IShopApplyConfigRelationRepository>(_services);

            //分账相关
            //分账单
            _sharingProfitOrderRep = ObjectFactory.GetInstance<ISharingProfitOrderRepository>(_services);
            _sharingProfitReturnOrderRep= ObjectFactory.GetInstance<ISharingProfitReturnOrderRepository>(_services);
            _subsidyOrderRepository = ObjectFactory.GetInstance<ISubsidyOrderRepository>(_services);
            _mallShopPayChannelConfigRep = ObjectFactory.GetInstance<IShopMallPayChannelConfigRepository>(_services);
        }

        /// <summary>
        /// 拿去支付账号
        /// </summary>
        /// <param name="MallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<TAccount> GetAccount(long mallId, int channel, long platformId = 0)
        {
            return await _platformAccountService.GetPlatfromAccount<TAccount>(mallId, channel, platformId);
        }


        /// <summary>
        /// 查询资金余额
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<FundBalance> FundBalanceQuery(long mchId, long shopId, long mallId, int channel)
        {
            FundBalance result = null;
            //获取商户
            var shopAccount = await _shopAccountRepository.GetAccountByShopId(mchId, shopId);

            if (shopAccount == null)//当前账户找不到
            {
                throw new McPayException(ResponseCode.FundAccountNotFound);
            }
            //获取聚合配置关联关系
            var applyCategories = GetApplyCategoriesByPayChannel(channel);

            string relationId = $"{shopAccount.ID}_{(int)applyCategories}";
            var applyConfigRelation = await _shopApplyConfigRelationRep.GetAsync(relationId);
            if (applyConfigRelation == null || applyConfigRelation.ApplyConfigId <= 0)
            {
                throw new McPayException(ResponseCode.ApplyConfigRelationNotExist);
            }
            //获取进件商户号账号配置
            var applyAccoutConfig = await _applyAccountConfigRep.GetAsync(applyConfigRelation.ApplyConfigId);
            if (applyAccoutConfig == null)//当前账户找不到
            {
                throw new McPayException(ResponseCode.ApplyAccoutConfigNotExist);
            }
            var account = await this.GetAccount(mallId, channel);
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            //注意所有获取商户号的地方，都要通过渠道去获取，后面进行扩展
            result = await ShopFundRelevantInfoQuery(applyAccoutConfig, shopAccount, account);
            result.DepositAmount = await GetDepositAmount(mallId, shopAccount, applyAccoutConfig);
            return result;
        }

        /// <summary>
        /// 查询账号资金相关信息
        /// </summary>
        /// <param name="config"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public abstract Task<FundBalance> ShopFundRelevantInfoQuery(ApplyAccountConfig config, ShopAccount shopAccount, TAccount account);

        /// <summary>
        /// 查询余额相关信息
        /// </summary>
        /// <param name="mchNo"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public abstract Task<FundBalance> FundBalanceQuery(string mchNo, TAccount account);

        /// <summary>
        /// 临时写一个方法来取冻结金额，未来会换另外一种取的方法
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        private async Task<decimal> GetDepositAmount(long mallId, ShopAccount shopAccount, ApplyAccountConfig accountConfig)
        {
            if (shopAccount.PayBusinessStatus == PayBusinessStatus.Stoped)
            {
                return 0;
            }
            if (accountConfig.ShopDepositType == ShopDepositType.Shop)
            {
                return accountConfig.ShopDepositAmount > 0 ? accountConfig.ShopDepositAmount : 0;
            }
            else
            {
                var depositConfig = await _payDepositConfigRepository.GetAsync(mallId);

                if (depositConfig != null && depositConfig.ID > 0)
                {
                    return depositConfig.DepositAmount > 0 ? depositConfig.DepositAmount : 0;
                }
                else
                {
                    return GlobalConfigContainerUtil.DepositAmount;
                }
            }
        }

        /// <summary>
        /// 查询服务商实时余额
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<string> MerchantFundBalanceQuery(long mallId, int channel)
        {
            var account = await this.GetAccount(mallId, channel);
            return await MerchantFundBalanceQuery(account);
        }

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="mchNo"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public abstract Task<string> MerchantFundBalanceQuery(TAccount account);


        /// <summary>
        /// 微信商户提现
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="mallId"></param>
        /// <param name="WithdrawAmount"></param>
        /// <returns></returns>
        public virtual async Task<Protocol.FundWithdrawResult> FundWithdraw(FundWithdraw withdraw)
        {
            Protocol.FundWithdrawResult result = new Protocol.FundWithdrawResult();
            //相关冗余数据
            var shopAccount = await _shopAccountRepository.GetAccountByShopId(withdraw.ShopId);
            if (shopAccount == null)//当前账户找不到
            {
                throw new McPayException(ResponseCode.FundAccountNotFound);
            }
            var accountId = $"{shopAccount.ID}_{(int)PayChannel.WxPayNew}";
            var channelPayAccount = await _channelPayAccountConfigRep.GetAsync(accountId);
            if (channelPayAccount == null)//当前账户找不到
            {
                throw new McPayException(ResponseCode.ShopPayAccountIsNotExist);
            }
            //获取聚合配置关联关系
            string relationId = $"{shopAccount.ID}_{(int)ApplyCategories.WxBusiness}";
            var applyConfigRelation = await _shopApplyConfigRelationRep.GetAsync(relationId);
            if (applyConfigRelation == null || applyConfigRelation.ApplyConfigId <= 0)
            {
                throw new McPayException(ResponseCode.ApplyConfigRelationNotExist);
            }
            //获取进件商户号账号配置
            var wxApplyAccoutConfig = await _applyAccountConfigRep.GetAsync(applyConfigRelation.ApplyConfigId);
            if (wxApplyAccoutConfig == null)//当前账户找不到
            {
                throw new McPayException(ResponseCode.ApplyAccoutConfigNotExist);
            }
            //获取微信账号扩展信息
            var wxBusinessAccount = BsonSerializer.Deserialize<WxBusineseAccountExtend>(wxApplyAccoutConfig.ApplyAccountExtend);
            if (wxBusinessAccount == null || string.IsNullOrEmpty(wxBusinessAccount.BankAccountNum))
            {
                throw new McPayException(ResponseCode.CurrentShopAccountNotFoundOrComplete);
            }

            withdraw.MchNo = channelPayAccount.MchNum;
            withdraw.BankCardNo = wxBusinessAccount.BankAccountNum;
            withdraw.BankType = wxBusinessAccount.AccountBank;
            withdraw.MchNo = channelPayAccount.MchNum;
            withdraw.State = FundWithdrawStatus.None;
            withdraw.WithdrawDate = DateTime.Now;

            var account = await this.GetAccount(withdraw.MallId, (int)withdraw.Channel);
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            //先查询当前账户余额
            var balanceResult = await FundBalanceQuery(withdraw.MchNo, account);

            if (balanceResult.available_amount < await GetDepositAmount(withdraw.MallId, shopAccount, wxApplyAccoutConfig) + withdraw.Amount)
            {
                throw new McPayException(ResponseCode.FundAmountOverFlow);
            }

            var response = await FundWithdraw(withdraw, account);
            //插入数据中
            withdraw.WithdrawNo = response.WithdrawNo;
            withdraw.State = FundWithdrawStatus.CREATE_SUCCESS;
            withdraw.UpdateTime = DateTime.Now;
            await _fundWithdrawRepository.Add(withdraw);

            result.WithdrawNo = withdraw.WithdrawNo;
            result.WithdrawOutNo = withdraw.ID;
            //创建查询记录
            FundWithDrawTask task = new FundWithDrawTask()
            {
                Channel = withdraw.Channel,
                ID = withdraw.ID,
                Interval = 200,
                MallId = withdraw.MallId,
                ShopId = withdraw.ShopId,
            };
            await _fundWithDrawTaskRepository.Add(task);
            return result;

        }

        public abstract Task<Protocol.FundWithdrawResult> FundWithdraw(FundWithdraw withdraw, TAccount account);

        /// <summary>
        /// 查询提现记录的状态
        /// </summary>
        /// <param name="task"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public async Task<bool> FundWithdrawStateQuery(FundWithDrawTask task)
        {
            var withdraw = await _fundWithdrawRepository.GetFundWithdraw(task.ShopId, task.MallId, task.ID);
            var account = await this.GetAccount(task.MallId, task.Channel) as TAccount;
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            var response = await FundWithdrawStateQuery(withdraw, account);
            if (response.Status != FundWithdrawStatus.None && response.Status != FundWithdrawStatus.CREATE_SUCCESS)
            {
                //更新数据
                withdraw.FailDescription = response.FailReason;
                withdraw.State = response.Status;
                withdraw.Fee = Convert.ToDecimal(response.Fee / 100.0);
                withdraw.UpdateTime = response.UpdateTime;
                await _fundWithdrawRepository.UpdateFundWithdraw(withdraw);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 查询提现数据的状态
        /// </summary>
        /// <returns></returns>
        public abstract Task<SDK.FundWithdrawStateQueryResult> FundWithdrawStateQuery(FundWithdraw withdraw, TAccount account);


        /// <summary>
        /// 根据支付渠道获取进件大类
        /// </summary>
        /// <param name="channel"></param>
        /// <returns></returns>
        private ApplyCategories GetApplyCategoriesByPayChannel(int channel)
        {
            ApplyCategories applyCategories = ApplyCategories.None;

            switch (channel)
            {
                case (int)PayChannel.WxPayNew:
                    applyCategories = ApplyCategories.WxBusiness;
                    break;
                case (int)PayChannel.WxBusinessCirclePay:
                    applyCategories = ApplyCategories.WxBusinessCircle;
                    break;
                case (int)PayChannel.JdaWhiteBill:
                case (int)PayChannel.JdaHeLiQrPay:
                case (int)PayChannel.JdaHeLiPosPay:
                case (int)PayChannel.JdaWxPay:
                case (int)PayChannel.JdaAliPay:
                case (int)PayChannel.JdaWxMinPay:
                case (int)PayChannel.JdaUmsPay:
                case (int)PayChannel.JdAggregate:
                    applyCategories = ApplyCategories.JdAggregate;
                    break;
                case (int)PayChannel.AllInSharing:
                    applyCategories = ApplyCategories.AllInSharing;
                    break;
                default:
                    applyCategories = ApplyCategories.None;
                    break;
            }
            return applyCategories;
        }

        /// <summary>
        /// 查询商户账户资金余额
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="shopId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<ShopAccountFundBalance> GetShopAccountFundBalance(long mchId, long shopId, long mallId, int channel)
        {
            ShopAccountFundBalance result = null;
            //获取商户
            var shopAccount = await _shopAccountRepository.GetAccountByShopId(mchId, shopId);

            if (shopAccount == null)//当前账户找不到
            {
                throw new McPayException(ResponseCode.FundAccountNotFound);
            }
            //获取聚合配置关联关系
            var applyCategories = GetApplyCategoriesByPayChannel(channel);

            string relationId = $"{shopAccount.ID}_{(int)applyCategories}";
            var applyConfigRelation = await _shopApplyConfigRelationRep.GetAsync(relationId);
            if (applyConfigRelation == null || applyConfigRelation.ApplyConfigId <= 0)
            {
                throw new McPayException(ResponseCode.ApplyConfigRelationNotExist);
            }
            //获取进件商户号账号配置
            var applyAccoutConfig = await _applyAccountConfigRep.GetAsync(applyConfigRelation.ApplyConfigId);
            if (applyAccoutConfig == null)//当前账户找不到
            {
                throw new McPayException(ResponseCode.ApplyAccoutConfigNotExist);
            }
            var account = await this.GetAccount(mallId, channel);
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            //注意所有获取商户号的地方，都要通过渠道去获取，后面进行扩展
            result = await GetShopAccountFundBalance(applyAccoutConfig,shopAccount,account);
            return result;
        }
        /// <summary>
        /// 查询余额相关信息
        /// </summary>
        /// <param name="mchNo"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public abstract Task<ShopAccountFundBalance> GetShopAccountFundBalance(ApplyAccountConfig config, ShopAccount shopAccount, TAccount account);
    }
}
