using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.ChannelPay;
using Mc.PayCenter.Util;
using System.Data;

namespace Mc.PayCenter.PaymentProvider.FundProvider
{
    /// <summary>
    /// 通联支付分账
    /// </summary>
    [DependencyIoc(typeof(IFundProvider), (int)PayChannel.AllInSharing)]
    public class AllInBusinessFundProvider : BaseFundProvider<AllInSharingAccount>
    {
        private IShopChannelPayAccountConfigRepository _channelPayAccountConfigRep;

        private IShopApplyConfigRelationRepository _shopApplyConfigRelationRep;

        private IApplyAccountConfigRepository _applyAccountConfigRep;
        private IHttpLogService _httpLogService;


        public AllInBusinessFundProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
            _channelPayAccountConfigRep = ObjectFactory.GetInstance<IShopChannelPayAccountConfigRepository>(_services);
            _applyAccountConfigRep = ObjectFactory.GetInstance<IApplyAccountConfigRepository>(_services);
            _shopApplyConfigRelationRep = ObjectFactory.GetInstance<IShopApplyConfigRelationRepository>(_services);
            _httpLogService = ObjectFactory.GetInstance<IHttpLogService>(_services);
        }
        public override async Task<FundBalance> FundBalanceQuery(string mchNo, AllInSharingAccount account)
        {
            FundBalance result = new FundBalance();
            var response = await ChannelPayService.Instance.GetAllInPayBalance(mchNo, account.OrgId,PayChannel.AllInSharing.ToString());
            if (response.Code != 1 || response.Data == null)
            {
                throw new McPayException(ResponseCode.FundBalanceQueryFail, response.Message);
            }
            long balance = response.Data?.WithdrawBalance ?? 0;
            long frozenBalance = response.Data?.FrozenBalance ?? 0;
            result.available_amount = Convert.ToDecimal(balance / 100.0);
            result.pending_amount = Convert.ToDecimal(frozenBalance / 100.0);
            result.CanWithdrawal = response.Data.WithdrawBalance > 0;
            result.CanGetAmount = true;
            result.CanGetFundDetail = false;
            result.Remark = string.Empty;
            result.CanGetPaymentDetail = false;
            result.ReceivedAmount = 0;
            return result;
        }

        /// <summary>
        /// 微信商户提现
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="mallId"></param>
        /// <param name="WithdrawAmount"></param>
        /// <returns></returns>
        public override async Task<Protocol.FundWithdrawResult> FundWithdraw(FundWithdraw withdraw)
        {
            Protocol.FundWithdrawResult result = new Protocol.FundWithdrawResult();
            //相关冗余数据
            var shopAccount = await _shopAccountRepository.GetAccountByShopId(withdraw.ShopId);
            if (shopAccount == null)//当前账户找不到
            {
                throw new McPayException(ResponseCode.FundAccountNotFound);
            }
            var accountId = $"{shopAccount.ID}_{(int)PayChannel.AllInSharing}";
            var channelPayAccount = await _channelPayAccountConfigRep.GetAsync(accountId);
            if (channelPayAccount == null)//当前账户找不到
            {
                throw new McPayException(ResponseCode.ShopPayAccountIsNotExist);
            }
            //获取聚合配置关联关系
            string relationId = $"{shopAccount.ID}_{(int)ApplyCategories.AllInSharing}";
            var applyConfigRelation = await _shopApplyConfigRelationRep.GetAsync(relationId);
            if (applyConfigRelation == null || applyConfigRelation.ApplyConfigId <= 0)
            {
                throw new McPayException(ResponseCode.ApplyConfigRelationNotExist);
            }
            //获取进件商户号账号配置
            var allInAccoutConfig = await _applyAccountConfigRep.GetAsync(applyConfigRelation.ApplyConfigId);
            if (allInAccoutConfig == null)//当前账户找不到
            {
                throw new McPayException(ResponseCode.ApplyAccoutConfigNotExist);
            }
            ////获取微信账号扩展信息
            //var wxBusinessAccount = BsonSerializer.Deserialize<WxBusineseAccountExtend>(allInAccoutConfig.ApplyAccountExtend);
            //if (wxBusinessAccount == null || string.IsNullOrEmpty(wxBusinessAccount.BankAccountNum))
            //{
            //    throw new McPayException(ResponseCode.CurrentShopAccountNotFoundOrComplete);
            //}

            withdraw.MchNo = channelPayAccount.MchNum;
            //withdraw.BankCardNo = wxBusinessAccount.BankAccountNum;
            //withdraw.BankType = wxBusinessAccount.AccountBank;
            withdraw.MchNo = channelPayAccount.MchNum;
            withdraw.State = FundWithdrawStatus.None;
            withdraw.WithdrawDate = DateTime.Now;

            var account = await this.GetAccount(withdraw.MallId, (int)withdraw.Channel);
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            //先查询当前账户余额
            //var balanceResult = await FundBalanceQuery(withdraw.MchNo, account);

            //if (balanceResult.available_amount < await GetDepositAmount(withdraw.MallId, shopAccount, wxApplyAccoutConfig) + withdraw.Amount)
            //{
            //    throw new McPayException(ResponseCode.FundAmountOverFlow);
            //}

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

        public override async Task<FundWithdrawResult> FundWithdraw(FundWithdraw withdraw, AllInSharingAccount account)
        {
            var result = new FundWithdrawResult();
            var tupleResponse = await ChannelPayService.Instance.FundWithdraw(withdraw, account);
            var response = tupleResponse.Item2;
            await _httpLogService.AddCreateLog(withdraw.ID, HttpType.Withdraw, tupleResponse.Item1, response);
            if (response.Code != 1 || response.Data == null)
            {
                throw new McPayException(ResponseCode.FundWithdrawFail, response.Message + "(" + response.Code + ")");
            }
            //提现失败
            if (response.Data.WithdrawStatus == 3)
            {
                throw new McPayException(ResponseCode.FundWithdrawFail, "提现失败" + response.Message + "(" + response.Code + ")");
            }

            result.WithdrawNo = response.Data.WithdrawTId;
            result.WithdrawOutNo = withdraw.ID;
            return result;
        }

        public override async Task<FundWithdrawStateQueryResult> FundWithdrawStateQuery(FundWithdraw withdraw, AllInSharingAccount account)
        {
            SDK.FundWithdrawStateQueryResult result = new SDK.FundWithdrawStateQueryResult();
            var tupleResponse = await ChannelPayService.Instance.FundWithDrawQuery(withdraw, account);
            var response = tupleResponse.Item2;
            await _httpLogService.AddCreateLog(withdraw.ID, HttpType.WithdrawQuery, tupleResponse.Item1, response);
            if (response.Code != 1 || response.Data == null)
            {
                return result;
            }
            //装换状态
            FundWithdrawStatus status = FundWithdrawStatus.SUCCESS;
            if (response.Data.WithdrawStatus == 3)
            {
                status = FundWithdrawStatus.FAIL;
            }
            else if (response.Data.WithdrawStatus == 1)
            {
                status = FundWithdrawStatus.CREATE_SUCCESS;
            }

            result.Status = status;
            result.Fee = response.Data.Fee;
            result.FailReason = response.Data.WithdrawStatusDesc;
            result.UpdateTime = withdraw.WithdrawDate==default(DateTime)?withdraw.UpdateTime:withdraw.WithdrawDate;
            return result;
        }

        public override Task<ShopAccountFundBalance> GetShopAccountFundBalance(ApplyAccountConfig config, ShopAccount shopAccount, AllInSharingAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<string> MerchantFundBalanceQuery(AllInSharingAccount account)
        {
            throw new NotImplementedException();
        }

        public override async Task<FundBalance> ShopFundRelevantInfoQuery(ApplyAccountConfig config, ShopAccount shopAccount, AllInSharingAccount account)
        {
            FundBalance result = new FundBalance();
            result.Remark = "";

            result.CanGetFundOverseaDetail = false;
            //计算可出境金额
            result.FundOverseaAmount = 0;
            var res=await ChannelPayService.Instance.GetAllInPayBalance(config.ChannelMerchantNum, account.OrgId, PayChannel.AllInSharing.ToString());
            if (res.Code != 1 || res.Data == null) {
                return result;
            }
            //获取分账完成的分账单
            var sharingOrders = await _sharingProfitOrderRep.GetSharingOrdersByMchIdAndChannel(shopAccount.ID, PayChannel.AllInSharing);
            //获取回退成功的分账回退单
            var shareReturnOrders = await _sharingProfitReturnOrderRep.GetSharingReturnOrdersByMchIdAndChannel(shopAccount.ID, PayChannel.AllInSharing);
            var receiptAmount = sharingOrders != null && sharingOrders.Count > 0 ? sharingOrders.Where(a=> a.ShareStatus == SharingProfitStatus.Finished && a.ShareType != ProfitShareType.TradeCharge).Sum(p => p.Amount) : 0;
            var expenseAmount = shareReturnOrders != null && shareReturnOrders.Count > 0 ? shareReturnOrders.Sum(p => p.ReturnAmount) : 0;
            //到账金额，以分为单位
            var receiveAmount = receiptAmount - expenseAmount;
            //待分账金额，以分为单位
            var sharingAmount = sharingOrders != null && sharingOrders.Count > 0 ? sharingOrders.Where(a => a.ShareStatus != SharingProfitStatus.Finished && a.ShareType == ProfitShareType.ShopPayment).Sum(p => p.RefundableAmonut) : 0;
            //待补差金额，以分为单位
            var subsidyOrders = await _subsidyOrderRepository.GetSubsidyOrdersByMchIdAndChannel(shopAccount.ID, PayChannel.AllInSharing);
            var subsidyAmount = subsidyOrders != null && subsidyOrders.Count > 0 ? subsidyOrders.Sum(p => p.CanReturnSubsidyAmount) : 0;
            result.BankCardNo = "";
            result.BankType = 0;
            result.MchNo = config.ChannelMerchantNum;
            long frozenBalance = (res.Data?.Balance ?? 0) - (res.Data?.WithdrawBalance ?? 0) + sharingAmount + subsidyAmount;//冻结资金
            long balance = res.Data?.Balance ?? 0;//账户余额
            result.available_amount = Convert.ToDecimal(balance / 100.0);
            result.pending_amount = Convert.ToDecimal(frozenBalance / 100.0);
            result.ReceivedAmount = receiveAmount > 0 ? Convert.ToDecimal(receiveAmount / 100.0) : 0;
            result.CanWithdrawal = res.Data?.WithdrawBalance > 0;
            result.CanGetAmount = true;
            result.CanGetFundDetail = true;
            result.Remark = string.Empty;
            result.CanGetPaymentDetail = false;
            return result;
        }
    }
}
