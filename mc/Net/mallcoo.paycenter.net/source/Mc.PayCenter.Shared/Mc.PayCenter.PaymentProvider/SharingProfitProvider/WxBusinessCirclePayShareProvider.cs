using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.Sharing;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.SDK.WxBusinessCirclePay;
using Mc.PayCenter.Util;
using MongoDB.Bson.Serialization;

namespace Mc.PayCenter.PaymentProvider.SharingProfitProvider
{
    /// <summary>
    /// 微信商圈收付通分账
    /// </summary>
    [DependencyIoc(typeof(ISharingProfitProvider), (int)PayChannel.WxBusinessCirclePay)]
    public class WxBusinessCirclePayShareProvider : BaseSharingProfitProvider<WxPayNewAccount>
    {

        public WxBusinessCirclePayShareProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {

        }

        /// <summary>
        /// 创建分账单
        /// </summary>
        /// <param name="orderExtends"></param>
        /// <param name="combineOrder"></param>
        /// <returns></returns>
        public override async Task<CommonRspResult> CreateSharingProfitOrderInfo(List<PayOrderExtend> orderExtends, CombinePaymentOrder combineOrder)
        {
            CommonRspResult result = new CommonRspResult()
            {
                IsSuccess = true,
                Message = "成功"
            };
            //微信商圈支付账号
            WxbCirclePayBaseExt wxCircleMallChannelConfig;

            //支付单列表
            var orderList = combineOrder.PaymentOrderList;

            try
            {
                string wxbCircleConfigId = $"{combineOrder.MallId}_{(int)ApplyCategories.WxBusinessCircle}";
                //获取商圈支付账号
                var circlePayAccount = await _shopMallPayChannelConfigRep.GetAsync(wxbCircleConfigId);

                wxCircleMallChannelConfig = BsonSerializer.Deserialize<WxbCirclePayBaseExt>(circlePayAccount.Extend);
                if (wxCircleMallChannelConfig.ChargeMchId <= 0)
                {
                    result.Message = "商场商圈手续费支付账号未配置";
                    result.IsSuccess = false;
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Message = "商场商圈基础支付账号配置异常：" + ex.Message;
                result.IsSuccess = false;
                return result;
            }

            //分账基础订单列表
            List<SharingProfitBaseOrder> sharingBaseOrders = new List<SharingProfitBaseOrder>();
            //分账单列表
            List<SharingProfitOrder> shareProfitOrders = new List<SharingProfitOrder>();
            //分账订单任务列表
            List<SharingProfitOrderTask> sharingOrderTaskList = new List<SharingProfitOrderTask>();

            var app = await _accountService.GetAccount(orderList.FirstOrDefault().PayTarget);
            string appName = app?.IdPre ?? "";
            foreach (var orderExtend in orderExtends)
            {
                #region 分账单相关信息
                var paymentOrder = orderList.FirstOrDefault(l => l.Id == orderExtend.ID);

                //账号id
                List<long> mchIds = new List<long>();
                //添加分账手续费商户账号
                mchIds.Add(wxCircleMallChannelConfig.ChargeMchId);
                //添加商户收款账号
                mchIds.Add(orderExtend.SharingExtend.MchId);

                if (orderExtend.SharingExtend != null && orderExtend.SharingExtend.SharingData != null && orderExtend.SharingExtend.SharingData.Count > 0)
                {
                    var shareMchIds = orderExtend.SharingExtend.SharingData.Select(p => p.MchId).Distinct().ToList();
                    mchIds.AddRange(shareMchIds);
                }

                //获取商户账号
                List<ShopAccount> shopAccountList = await _ShopAccountRepository.GetShopAccountByIds(mchIds);
                if (orderExtend.SharingExtend != null && orderExtend.SharingExtend.SharingData != null && orderExtend.SharingExtend.SharingData.Count > 0)
                {
                    //暂定只包含抽佣分账
                    foreach (var shareData in orderExtend.SharingExtend.SharingData.Where(p => p.Type == ProfitShareType.Commission))
                    {
                        var shopAccount = shopAccountList.Where(p => p.ID == shareData.MchId).FirstOrDefault();
                        //佣金分账单
                        SharingProfitBaseOrder commissionBaseOrder = new SharingProfitBaseOrder()
                        {
                            Amount = shareData.Amount,
                            Channel = paymentOrder.Channel,
                            CreateTime = DateTime.Now,
                            Description = shareData.Description,
                            PayOrderId = paymentOrder.Id,
                            UpdateTime = DateTime.Now,
                            MallId = paymentOrder.MallId,
                            TransactionId = paymentOrder.TransactionId,
                            ShareActionType = SharingActionType.Commission,
                            MchId = shareData.MchId,
                            CombineOrderId = paymentOrder.CombineOrderId,
                            BelongMchId = orderExtend.SharingExtend.MchId,
                        };

                        sharingBaseOrders.Add(commissionBaseOrder);

                        //抽佣
                        SharingProfitOrder profitCommissionOrder = new SharingProfitOrder()
                        {
                            ID = StringUtils.GenerateId(PayCenterConst.ShareProfitOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey)),
                            MallId = paymentOrder.MallId,
                            Channel = paymentOrder.Channel,
                            PayOrderId = paymentOrder.Id,
                            TransactionId = paymentOrder.TransactionId,
                            ShareType = shareData.Type,
                            Amount = shareData.Amount,
                            RefundableAmonut = shareData.Amount,
                            CreateTime = DateTime.Now,
                            Description = string.IsNullOrEmpty(shareData.Description) ? "第三方抽佣" : shareData.Description,

                            PayTarget = paymentOrder.PayTarget,
                            BelongMchId = orderExtend.SharingExtend.MchId,
                            UpdateTime = DateTime.Now,
                            MchId = shareData.MchId,
                            MchNo = "",
                            FinancedMchId = wxCircleMallChannelConfig.MchId,  //添加分账方商户号（分账出资方）
                            AccountType = shopAccount.AccountType,
                            MerchantName = shopAccount.AccountType == Enum.MerchantAccountType.Shop ? shopAccount.ShopName : shopAccount.AccountType.Description(),
                            CombineOrderId = paymentOrder.CombineOrderId,
                            ShareStatus = SharingProfitStatus.WaitShare,
                            PayTime = paymentOrder.PaymentTime,
                        };
                        shareProfitOrders.Add(profitCommissionOrder);
                    }

                }

                //如果需要异步分账，其他类型分账结束
                if (orderExtend.SharingExtend != null && orderExtend.SharingExtend.NeedAsyncShare)
                {
                    continue;
                }

                #region 生成手续费分账订单

                //手续费
                long charge = 0;

                //获取收款商户账号
                var paymentShopAccount = shopAccountList.Where(p => p.ID == orderExtend.SharingExtend.MchId).FirstOrDefault();
                //获取手续费费率
                double chargeRate = GetChargeRate(paymentShopAccount, wxCircleMallChannelConfig.ChargeRate);

                //UNDO计算手续费，这里先这样写，后续放到Util工具类中
                if (chargeRate > 0)
                {
                    //手续费四舍五入，取分
                    long.TryParse((paymentOrder.Amount * (Convert.ToDecimal(chargeRate)) * Convert.ToDecimal("0.1")).ToString("0"), out charge);
                }
                //分账商户手续费
                SharingProfitBaseOrder baseChargeOrder = new SharingProfitBaseOrder()
                {
                    Amount = 0,
                    Channel = paymentOrder.Channel,
                    CreateTime = DateTime.Now,
                    Description = paymentOrder.OrderDes,
                    PayOrderId = paymentOrder.Id,
                    UpdateTime = DateTime.Now,
                    MallId = paymentOrder.MallId,
                    TransactionId = paymentOrder.TransactionId,
                    ShareActionType = Enum.SharingActionType.MerchantCharge,
                    MchId = orderExtend.SharingExtend.MchId,
                    CombineOrderId = paymentOrder.CombineOrderId,
                    BelongMchId = orderExtend.SharingExtend.MchId,
                };
                //手续费大于等于1有效
                if (charge >= 1)
                {
                    baseChargeOrder.Amount = charge;
                }
                sharingBaseOrders.Add(baseChargeOrder);

                //分账：平台手续费订单
                SharingProfitBaseOrder basePlatChargeOrder = new SharingProfitBaseOrder()
                {
                    Amount = 0,
                    Channel = paymentOrder.Channel,
                    CreateTime = DateTime.Now,
                    Description = paymentOrder.OrderDes,
                    PayOrderId = paymentOrder.Id,
                    UpdateTime = DateTime.Now,
                    MallId = paymentOrder.MallId,
                    TransactionId = paymentOrder.TransactionId,
                    ShareActionType = Enum.SharingActionType.PlatformCharge,
                    MchId = wxCircleMallChannelConfig.ChargeMchId,
                    CombineOrderId = paymentOrder.CombineOrderId,
                    BelongMchId = orderExtend.SharingExtend.MchId,
                };
                //手续费大于等于1有效
                if (charge >= 1)
                {
                    basePlatChargeOrder.Amount = charge;
                }
                //添加平台手续费
                sharingBaseOrders.Add(basePlatChargeOrder);

                #region  手续费分账订单
                if (charge >= 1)
                {
                    var shopChargeAccount = shopAccountList.Where(p => p.ID == wxCircleMallChannelConfig.ChargeMchId).FirstOrDefault();

                    //手续费
                    SharingProfitOrder profitChargeMentOrder = new SharingProfitOrder()
                    {
                        ID = StringUtils.GenerateId(PayCenterConst.ShareProfitOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey)),
                        MallId = paymentOrder.MallId,
                        Channel = paymentOrder.Channel,
                        PayOrderId = paymentOrder.Id,
                        TransactionId = paymentOrder.TransactionId,
                        ShareType = ProfitShareType.TradeCharge,
                        Amount = charge,
                        RefundableAmonut = charge,
                        CreateTime = DateTime.Now,
                        Description = "平台手续费",

                        PayTarget = paymentOrder.PayTarget,
                        BelongMchId = orderExtend.SharingExtend.MchId,
                        UpdateTime = DateTime.Now,
                        MchId = wxCircleMallChannelConfig.ChargeMchId,
                        MchNo = "",
                        FinancedMchId = wxCircleMallChannelConfig.MchId,  //添加分账方商户号（分账出资方）
                        AccountType = shopChargeAccount.AccountType,
                        MerchantName = shopChargeAccount.AccountType == Enum.MerchantAccountType.Shop ? shopChargeAccount.ShopName : shopChargeAccount.AccountType.Description(),
                        CombineOrderId = paymentOrder.CombineOrderId,
                        ShareStatus = SharingProfitStatus.WaitShare,
                        PayTime = paymentOrder.PaymentTime,
                    };
                    shareProfitOrders.Add(profitChargeMentOrder);
                }


                #endregion

                #endregion


                //商户收款

                //收款账号收款记录
                SharingProfitBaseOrder basePaymentOrder = new SharingProfitBaseOrder()
                {
                    Amount = Convert.ToInt64(paymentOrder.Amount * 100),
                    Channel = paymentOrder.Channel,
                    CreateTime = DateTime.Now,
                    Description = paymentOrder.OrderDes,
                    PayOrderId = paymentOrder.Id,
                    UpdateTime = DateTime.Now,
                    MallId = paymentOrder.MallId,
                    TransactionId = paymentOrder.TransactionId,
                    ShareActionType = Enum.SharingActionType.ShopPayment,
                    MchId = orderExtend.SharingExtend.MchId,
                    CombineOrderId = paymentOrder.CombineOrderId,
                    BelongMchId = orderExtend.SharingExtend.MchId,
                };
                sharingBaseOrders.Add(basePaymentOrder);

                //补差分账基础订单

                SharingProfitBaseOrder baseSubsidyOrder = new SharingProfitBaseOrder()
                {
                    Amount = 0,
                    Channel = paymentOrder.Channel,
                    CreateTime = DateTime.Now,
                    Description = paymentOrder.OrderDes,
                    PayOrderId = paymentOrder.Id,
                    UpdateTime = DateTime.Now,
                    MallId = paymentOrder.MallId,
                    TransactionId = paymentOrder.TransactionId,
                    ShareActionType = Enum.SharingActionType.Subsidy,
                    MchId = orderExtend.SharingExtend.MchId,
                    CombineOrderId = paymentOrder.CombineOrderId,
                    BelongMchId = orderExtend.SharingExtend.MchId,
                };
                //补差金额
                if (orderExtend.SubsidyExtend != null && orderExtend.SubsidyExtend.NeedSubsidy && orderExtend.SubsidyExtend.SubsidyAmount > 0)
                {
                    baseSubsidyOrder.Amount = orderExtend.SubsidyExtend.SubsidyAmount;
                }

                sharingBaseOrders.Add(baseSubsidyOrder);


                var shopPaymentAccount = shopAccountList.Where(p => p.ID == orderExtend.SharingExtend.MchId).FirstOrDefault();

                //商户收款分账单
                SharingProfitOrder profitShopPayMentOrder = new SharingProfitOrder()
                {
                    ID = StringUtils.GenerateId(PayCenterConst.ShareProfitOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey)),
                    MallId = paymentOrder.MallId,
                    Channel = paymentOrder.Channel,
                    PayOrderId = paymentOrder.Id,
                    TransactionId = paymentOrder.TransactionId,
                    ShareType = ProfitShareType.ShopPayment,
                    CreateTime = DateTime.Now,
                    Description = "商户收款",

                    PayTarget = paymentOrder.PayTarget,
                    BelongMchId = orderExtend.SharingExtend.MchId,
                    UpdateTime = DateTime.Now,
                    MchId = orderExtend.SharingExtend.MchId,
                    MchNo = "",
                    FinancedMchId = wxCircleMallChannelConfig.MchId,  //添加分账方商户号（分账出资方）
                    AccountType = shopPaymentAccount.AccountType,
                    MerchantName = shopPaymentAccount.AccountType == Enum.MerchantAccountType.Shop ? shopPaymentAccount.ShopName : shopPaymentAccount.AccountType.Description(),
                    CombineOrderId = paymentOrder.CombineOrderId,
                    ShareStatus = SharingProfitStatus.WaitShare,
                    PayTime = paymentOrder.PaymentTime,
                };

                //该笔订单总收款
                var mallTotalPaymentAmount = baseSubsidyOrder.Amount + basePaymentOrder.Amount;
                //抽佣总价
                var commissionAmount = sharingBaseOrders.Where(p => p.ShareActionType == SharingActionType.Commission).Select(t => t.Amount).Sum();

                profitShopPayMentOrder.Amount = mallTotalPaymentAmount - commissionAmount - charge;
                profitShopPayMentOrder.RefundableAmonut = profitShopPayMentOrder.Amount;
                shareProfitOrders.Add(profitShopPayMentOrder);


                #endregion
            }
            //有实际的分账订单的时候
            if (sharingBaseOrders.Count > 0)
            {
                await _sharingProfitBaseOrderRep.InsertManyAsync(sharingBaseOrders);
                await _sharingProfitOrderRep.InsertManyAsync(shareProfitOrders);


                foreach (var shareOrder in shareProfitOrders)
                {
                    #region  分账任务

                    SharingProfitOrderTask shareOrderTask = new SharingProfitOrderTask()
                    {
                        ID = Guid.NewGuid().ToString("N"),
                        NextExeTime = DateTime.Now.AddSeconds(60),
                        Channel = shareOrder.Channel,
                        SharingOrderId = shareOrder.ID,
                        PaymentOrderId = shareOrder.PayOrderId,
                        MallId = shareOrder.MallId,
                        Interval = 10,
                        CreateTime = DateTime.Now,
                        UpdateTime = DateTime.Now,
                        ShareProfitFlowId = StringUtils.GenerateId(PayCenterConst.ShareProfitFlowOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey)),
                    };
                    sharingOrderTaskList.Add(shareOrderTask);
                    #endregion
                }

                await _sharingProfitOrderTaskRep.InsertManyAsync(sharingOrderTaskList);
            }
            return result;
        }

        #region 请求分账相关

        /// <summary>
        /// 执行分账
        /// </summary>
        /// <param name="shareOrder"></param>
        /// <param name="shopPayAccountConfig"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<SharingResult> OrderSharingExcute(ShopAccount shopAccount, SharingProfitOrder shareOrder, WxPayNewAccount account, string shareFlowId = "")
        {

            SharingResult shareCreateResult = new SharingResult() { Status = CommonResultState.Waiting };

            //获取分帐方支付账号
            string congfigId = $"{shareOrder.FinancedMchId}_{(int)shareOrder.Channel}";
            var mallChannelPayAccountConfig = await _shopChannelPayAccountConfigRep.GetAsync(congfigId);
            if (mallChannelPayAccountConfig == null || string.IsNullOrEmpty(mallChannelPayAccountConfig.MchNum))
            {
                throw new McPayException(ResponseCode.ShopPayAccountIsError);
            }

            //获取分帐方接收方支付账号
            string mchCongfigId = $"{shareOrder.MchId}_{(int)shareOrder.Channel}";
            var mchChannelPayAccountConfig = await _shopChannelPayAccountConfigRep.GetAsync(mchCongfigId);
            if (mchChannelPayAccountConfig == null || string.IsNullOrEmpty(mchChannelPayAccountConfig.MchNum))
            {
                throw new McPayException(ResponseCode.ShareReceiverAccountIsNotExist);
            }
            //添加分账接收方账号
            shareOrder.MchNo = mchChannelPayAccountConfig.MchNum;

            //执行分账
            var shareResponse = await WxBusinessCirclePayUtil.OrderSharingExcute(shareOrder, account, mallChannelPayAccountConfig.MchNum,
                mchChannelPayAccountConfig.MchNum, shareFlowId);

            if (!shareResponse.IsSuccess)
            {
                shareCreateResult.ErrCode = shareResponse.code;
                shareCreateResult.ErrMsg = shareResponse.message;

                //允许重试列表
                var allowRetryList = new string[] { "订单正在处理中" };
                if (shareResponse.code == "INVALID_REQUEST" && shareResponse.message.Contains("订单正在处理中"))
                {
                    return shareCreateResult;
                }

                shareCreateResult.IsNeedRetryShare = true;
                if (ShareResultConst.shareResultDict.ContainsKey(shareResponse.code))
                {
                    shareCreateResult.Status = CommonResultState.Failed;
                    ShareResultEntityConst faileDetail = null;
                    if (ShareResultConst.shareResultDict.TryGetValue(shareResponse.code, out faileDetail))
                    {
                        if (string.IsNullOrEmpty(faileDetail.ErrMsg))
                        {
                            shareCreateResult.FailReason = shareResponse.code + ":" + shareResponse.message;
                        }
                        else
                        {
                            shareCreateResult.FailReason = shareResponse.code + ":" + faileDetail.ErrMsg;
                        }
                        if (faileDetail.Type == 2)
                        {
                            shareCreateResult.RetryType = RetryShareType.Auto;
                        }
                        else
                        {
                            shareCreateResult.RetryType = RetryShareType.Manual;
                        }
                    }
                    else
                    {
                        shareCreateResult.FailReason = shareResponse.code + ":" + faileDetail.ErrMsg;
                        shareCreateResult.RetryType = RetryShareType.Auto;
                        shareCreateResult.Status = CommonResultState.Failed;
                    }
                    return shareCreateResult;
                }
                shareCreateResult.Status = CommonResultState.Failed;
                return shareCreateResult;
            }
            //手续费分账完成，改为待开票
            if (shareOrder.ShareType == ProfitShareType.TradeCharge)
            {
                shareOrder.InvoiceStatus = InvoiceStatus.NotInvoiced;
            }
            shareCreateResult.Status = CommonResultState.Success;
            shareCreateResult.out_order_no = shareOrder.ID;
            shareCreateResult.order_id = shareResponse.order_id;
            shareCreateResult.FinancedMchNo = mallChannelPayAccountConfig.MchNum;
            return shareCreateResult;

        }
        /// <summary>
        /// 分账查询
        /// </summary>
        /// <param name="shareOrder"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<SharingQueryResult> OrderSharingQuery(SharingProfitOrder shareOrder, WxPayNewAccount account)
        {

            SharingQueryResult shareCreateResult = new SharingQueryResult() { Status = CommonResultState.Waiting };

            //执行分账
            var queryResponse = await WxBusinessCirclePayUtil.OrderSharingQuery(shareOrder, shareOrder.FinancedMchNo, account);

            if (!queryResponse.IsSuccess)
            {
                shareCreateResult.Channel = shareOrder.Channel;
                shareCreateResult.ErrCode = queryResponse.code;
                shareCreateResult.ErrMsg = queryResponse.message;
                return shareCreateResult;
            }

            shareCreateResult.TransactionId = queryResponse.transaction_id;
            shareCreateResult.ChannelShareOrderId = queryResponse.order_id;
            shareCreateResult.FinancedMchNo = queryResponse.sub_mchid;
            shareCreateResult.OutOrderNo = queryResponse.out_order_no;
            shareCreateResult.ShareState = queryResponse.status;

            var shareReceiverResult = queryResponse.receivers.FirstOrDefault();
            shareCreateResult.MchNo = shareReceiverResult.receiver_mchid;
            shareCreateResult.ShareResult = shareReceiverResult.result;

            if (queryResponse.status == "FINISHED" && shareReceiverResult.result == "SUCCESS")
            {
                shareCreateResult.Status = CommonResultState.Success;
                shareCreateResult.FinishTime = DateTime.Parse(shareReceiverResult.finish_time);
                shareCreateResult.DetailId = shareReceiverResult.detail_id;
            }
            else if (shareReceiverResult.result == "REFUND")
            {
                shareCreateResult.Status = CommonResultState.Failed;
                shareCreateResult.FailReason = shareReceiverResult.fail_reason;
            }
            else if (shareReceiverResult.result == "CLOSED")
            {
                //分账失败
                shareCreateResult.Status = CommonResultState.Failed;
                shareCreateResult.IsNeedRetryShare = true;
                //允许重试列表
                if (ShareResultConst.shareResultDict.ContainsKey(shareReceiverResult.fail_reason))
                {
                    ShareResultEntityConst faileDetail = null;
                    if (ShareResultConst.shareResultDict.TryGetValue(shareReceiverResult.fail_reason, out faileDetail))
                    {
                        shareCreateResult.FailReason = shareReceiverResult.fail_reason + ":" + faileDetail.ErrMsg;
                        if (faileDetail.Type == 2)
                        {
                            shareCreateResult.RetryType = RetryShareType.Auto;
                        }
                        else
                        {
                            shareCreateResult.RetryType = RetryShareType.Manual;
                        }
                    }
                    else
                    {
                        shareCreateResult.FailReason = shareReceiverResult.fail_reason;
                        shareCreateResult.RetryType = RetryShareType.Auto;
                    }
                    return shareCreateResult;
                }
                else
                {
                    shareCreateResult.FailReason = shareReceiverResult.fail_reason;
                    shareCreateResult.RetryType = RetryShareType.Manual;
                    return shareCreateResult;
                }
            }
            return shareCreateResult;
        }

        #endregion


        #region 完结分账相关


        /// <summary>
        /// 完结分账
        /// </summary>
        /// <param name="sharingOrder">完结分账单</param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<FinishSharingResult> FinishOrderSharing(FinishSharingOrderTask sharingOrder, PayOrderExtend orderExtend, WxPayNewAccount account)
        {
            FinishSharingResult result = new FinishSharingResult()
            {
                IsSuccess = false,
                NeedRetry = false,
                IsAllShared = false,
            };
            WxbCirclePayBaseExt wxCircleMallChannelConfig;

            //是否需要校验分账信息
            bool isNeedCheckShareInfo = true;
            //如果需要异步分账，则允许直接完结分账
            if (orderExtend.SharingExtend != null && orderExtend.SharingExtend.NeedAsyncShare)
            {
                isNeedCheckShareInfo = false;
            }
            try
            {
                string wxbCircleConfigId = $"{sharingOrder.MallId}_{(int)ApplyCategories.WxBusinessCircle}";
                //获取商圈支付账号
                var circlePayAccount = await _shopMallPayChannelConfigRep.GetAsync(wxbCircleConfigId);

                wxCircleMallChannelConfig = BsonSerializer.Deserialize<WxbCirclePayBaseExt>(circlePayAccount.Extend);
                if (isNeedCheckShareInfo)
                {
                    if (wxCircleMallChannelConfig.MchId <= 0)
                    {
                        result.Message = "商场商圈手续费支付账号未配置";
                        result.NeedRetry = true;
                        return result;
                    }
                }
            }
            catch (Exception ex)
            {
                result.Message = "商场商圈基础支付账号配置异常：" + ex.Message;
                result.NeedRetry = true;
                return result;
            }
            //获取支付单下分账单列表
            var paymentShareOrders = await _sharingProfitOrderRep.GetOrdersByPayOrderId(sharingOrder.PayOrderId);
            //校验分账单是否创建
            if (isNeedCheckShareInfo)
            {
                if (paymentShareOrders == null || paymentShareOrders.Count <= 0)
                {
                    result.Message = "分账单未创建";
                    result.NeedRetry = true;
                    return result;
                }
            }
            if (paymentShareOrders != null && paymentShareOrders.Count > 0 && paymentShareOrders.Where(p => p.ShareStatus != SharingProfitStatus.Finished).ToList().Count > 0)
            {
                result.Message = "订单暂时无法完结分账";
                result.NeedRetry = true;
                return result;
            }
            //获取分帐方支付账号
            string congfigId = $"{wxCircleMallChannelConfig.MchId}_{(int)sharingOrder.Channel}";
            var mallChannelPayAccountConfig = await _shopChannelPayAccountConfigRep.GetAsync(congfigId);
            if (mallChannelPayAccountConfig == null || string.IsNullOrEmpty(mallChannelPayAccountConfig.MchNum))
            {
                result.Message = "分帐方支付账号异常";
                result.NeedRetry = true;
                return result;
            }
            sharingOrder.MchNo = mallChannelPayAccountConfig.MchNum;
            var response = await WxBusinessCirclePayUtil.FinishOrderSharing(sharingOrder, account);
            if (response.IsSuccess)
            {
                result.IsSuccess = response.IsSuccess;
                result.SharingOrderNo = response.order_id;
            }

            //商圈全部分账，完结分账报错{"code":"INVALID_REQUEST","message":"分账金额不足"}，认为分账成功
            if (!response.IsSuccess && response.code == "INVALID_REQUEST" && !string.IsNullOrEmpty(response.message) &&
                response.message == "分账金额不足")
            {
                foreach (var itemShareOrder in paymentShareOrders)
                {
                    itemShareOrder.FinishSharingStatus = SharingStatus.FINISHED;
                    itemShareOrder.FinishSharingTime = DateTime.Now;
                    itemShareOrder.UpdateTime = DateTime.Now;
                }
                await _sharingProfitOrderRep.UpdateManyAsync(paymentShareOrders);
                result.IsAllShared = true;
                result.IsSuccess = true;
                result.Code = response.code;
                result.Message = response.message;
                return result;
            }
            //是否需要重试
            string[] NeedRetries = new string[] { "SYSTEM_ERROR" };
            if (NeedRetries.Contains(response.code))
            {
                result.NeedRetry = true;
            }
            //如果支付完成，立即进行解冻，会出现订单重复的问题,目前应该出现这个问题比较少了，因为做了延迟解冻处理
            if (response.code == "INVALID_REQUEST" && ((response.message ?? "").Contains("订单处理中，请稍后重试")))
            {
                result.NeedRetry = true;
            }
            result.Code = response.code;
            result.Message = response.message;
            return result;
        }
        /// <summary>
        /// 完结反正查询
        /// </summary>
        /// <param name="orderQueryTask"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<SharingOrderStatus> FinishOrderSharingQuery(FinishSharingOrderStatusQueryTask orderQueryTask, WxPayNewAccount account)
        {
            SharingOrderStatus result = new SharingOrderStatus()
            {
                SharingStatus = SharingStatus.None
            };
            var response = await WxBusinessCirclePayUtil.FinishOrderSharingStatusQuery(orderQueryTask, account);
            if (response.IsSuccess)
            {
                result.CloseReason = response.close_reason;
                result.SharingStatus = (SharingStatus)System.Enum.Parse(typeof(SharingStatus), response.status);//这边转换如果微信那边新增了状态会报错，推荐使用tryParse
            }
            return result;
        }

        #endregion



        #region 创建分账回退单

        /// <summary>
        /// 创建分帐回退单
        /// </summary>
        /// <param name="refundOrder"></param>
        /// <param name="refundOrderExtend"></param>
        /// <param name="payOrder"></param>
        /// <param name="shareOrders"></param>
        /// <param name="sharingCreatedOrders"></param>
        /// <returns></returns>
        public override async Task<CommonRspResult> CreateSharingProfitReturnOrderInfo(RefundOrder refundOrder, RefundOrderExtend refundOrderExtend, PaymentOrder payOrder, List<SharingProfitOrder> shareOrders, List<SharingProfitReturnOrder> sharingCreatedOrders = null)
        {
            CommonRspResult result = new CommonRspResult()
            {
                IsSuccess = true,
                Message = "成功"
            };

            if (refundOrder?.State != RefundState.PreRefund)
            {
                result.IsSuccess = false;
                result.Message = "未找到退款单，或退款单状态不是待退款";
                return result;
            }

            //验证退款期限
            string wxbCircleConfigId = $"{payOrder.MallId}_{(int)ApplyCategories.WxBusinessCircle}";
            //获取商圈支付账号
            var wxbCirclePayConfig = await _shopMallPayChannelConfigRep.GetAsync(wxbCircleConfigId);
            WxbCirclePayBaseExt wxbCircleExt = BsonSerializer.Deserialize<WxbCirclePayBaseExt>(wxbCirclePayConfig.Extend);

            //验证退款期限
            if (wxbCircleExt != null && wxbCircleExt.RefundPeriod > 0)
            {
                if (payOrder.PaymentTime.AddDays(wxbCircleExt.RefundPeriod) < DateTime.Now)
                {
                    await _process.RefundFailed(refundOrder, ResponseCode.RefundPeriodOverConfig);
                    result.IsSuccess = true;
                    result.Message = ResponseCode.RefundPeriodOverConfig.Description();
                    return result;
                }
            }

            //添加分账回退订单
            List<SharingProfitReturnOrder> sharingReturnOrders = new List<SharingProfitReturnOrder>();

            List<SharingProfitReturnTask> shareReturnOrderTasks = new List<SharingProfitReturnTask>();


            //本次交易退款金额(以分为单位)
            var TradeRefundFee = Convert.ToInt64(refundOrder.RefundAmount * 100);

            //可退金额
            var returnableTradeFee = Convert.ToInt64(payOrder.RefundableAmonut * 100) + TradeRefundFee;

            //验证回退金额
            refundOrderExtend.RefundSharingData.ForEach(shareData =>
            {
                SharingProfitOrder shareProfitOrder = shareOrders.Where(p => p.MchId == shareData.ReturnMchId).FirstOrDefault();
                if (shareProfitOrder == null || shareProfitOrder.Amount <= shareData.Amount || shareProfitOrder.RefundableAmonut < shareData.Amount)
                {
                    throw new McPayException(ResponseCode.OutOfShareRefundableAmount);
                }
            });

            bool isChoosedCommission = false;
            //抽佣回退金额
            Decimal CommissionFee = 0;

            foreach (var shareData in refundOrderExtend.RefundSharingData)
            {
                SharingProfitOrder shareProfitOrder = shareOrders.Where(p => p.MchId == shareData.ReturnMchId).FirstOrDefault();

                if (shareProfitOrder != null && shareProfitOrder.ShareType == ProfitShareType.Commission)
                {
                    var returnAmount = Convert.ToInt64(shareData.Amount * 100);

                    //扣减分账可回退分账金额
                    await _sharingProfitOrderRep.ReduceRefundableAmonut(shareProfitOrder.ID, returnAmount);
                    SharingProfitReturnOrder shareRetrunOrder = await GeneratSharingReturnOrder(shareProfitOrder, returnAmount, shareData.Description);
                    shareRetrunOrder.PayRefundOrderId = refundOrder.Id;

                    //选择一个抽佣做抽佣回退，回退按照：抽佣--收款--手续费分账退回顺序
                    if (shareRetrunOrder.ReturnType == ShareProfitReturnType.Commission && isChoosedCommission == false)
                    {
                        isChoosedCommission = true;
                        shareRetrunOrder.IsCanReturn = true;
                        shareRetrunOrder.ReturnStatus = ShareProfitReturnStatus.PreRefund;
                    }
                    sharingReturnOrders.Add(shareRetrunOrder);

                    CommissionFee += shareData.Amount;
                    //添加分账回退任务
                    shareReturnOrderTasks.Add(GeneratShareProfitReturnTask(shareRetrunOrder));
                }
            }

            #region  交易手续费分账回退
            long returnChargeAmount = 0;

            //猫酷手续费分账单
            SharingProfitOrder shareChargeOrder = shareOrders.Where(p => p.ShareType == ProfitShareType.TradeCharge).FirstOrDefault();
            if (shareChargeOrder != null && shareChargeOrder.RefundableAmonut > 0)
            {
                //交易手续费已退金额
                long shareReturnedChargeAmount = 0;
                if (sharingCreatedOrders != null && sharingCreatedOrders.Count > 0)
                {
                    shareReturnedChargeAmount = sharingCreatedOrders.Where(p => p.ReturnType == ShareProfitReturnType.TradeCharge).Select(t => t.ReturnAmount).Sum();
                }
                //可退手续费 
                var returnableChargefee = shareChargeOrder.Amount - shareReturnedChargeAmount;
                if (returnableChargefee > 0)
                {
                    //手续费回退金额，向下取整，到分
                    returnChargeAmount = (TradeRefundFee * returnableChargefee) / returnableTradeFee;
                    //UNDO手续费小于1，是否展示
                    if (returnChargeAmount > 0)
                    {
                        SharingProfitReturnOrder shareRetrunChargeOrder = await GeneratSharingReturnOrder(shareChargeOrder, returnChargeAmount, "手续费回退");

                        shareRetrunChargeOrder.PayRefundOrderId = refundOrder.Id;
                        //等待抽佣退回完成
                        shareRetrunChargeOrder.ReturnStatus = ShareProfitReturnStatus.WaitShopPaymentReturn;
                        //扣减分账可回退分账金额
                        await _sharingProfitOrderRep.ReduceRefundableAmonut(shareChargeOrder.ID, returnChargeAmount);
                        sharingReturnOrders.Add(shareRetrunChargeOrder);
                        //添加分账回退任务
                        shareReturnOrderTasks.Add(GeneratShareProfitReturnTask(shareRetrunChargeOrder));
                    }
                }
            }
            #endregion
            #region 商户收款分账退回金额
            //商户收款分账单
            SharingProfitOrder sharePaymentOrder = shareOrders.Where(p => p.ShareType == ProfitShareType.ShopPayment).FirstOrDefault();
            //
            if (sharePaymentOrder != null && sharePaymentOrder.RefundableAmonut >= 0)
            {
                //商户回退金额
                var shopPaymentReturnAmount = Convert.ToInt64(TradeRefundFee + refundOrderExtend.SubsidyReturnData.SubsidyReturnAmount) - returnChargeAmount - Convert.ToInt64(CommissionFee * 100);
                if (shopPaymentReturnAmount > 0 && shopPaymentReturnAmount <= sharePaymentOrder.RefundableAmonut)
                {
                    SharingProfitReturnOrder shareRetrunPaymentOrder = await GeneratSharingReturnOrder(sharePaymentOrder, shopPaymentReturnAmount, refundOrder.RefundDes);
                    shareRetrunPaymentOrder.PayRefundOrderId = refundOrder.Id;
                    if (sharingReturnOrders.Count > 0 && sharingReturnOrders.Where(p => p.ReturnType == ShareProfitReturnType.Commission).Any())
                    {
                        //等待抽佣回退
                        shareRetrunPaymentOrder.ReturnStatus = ShareProfitReturnStatus.WaitCommissionReturn;
                    }
                    else
                    {
                        //等待退款
                        shareRetrunPaymentOrder.ReturnStatus = ShareProfitReturnStatus.PreRefund;
                        shareRetrunPaymentOrder.IsCanReturn = true;
                    }

                    //扣减分账可回退分账金额
                    await _sharingProfitOrderRep.ReduceRefundableAmonut(sharePaymentOrder.ID, shopPaymentReturnAmount);
                    sharingReturnOrders.Add(shareRetrunPaymentOrder);

                    //添加分账回退任务
                    shareReturnOrderTasks.Add(GeneratShareProfitReturnTask(shareRetrunPaymentOrder));
                }
            }
            #endregion

            if (sharingReturnOrders.Count > 0)
            {
                //如果只有一个回退单，设置为可以回退
                if (sharingReturnOrders.Count == 1)
                {
                    sharingReturnOrders.FirstOrDefault().IsCanReturn = true;
                }
                await _sharingProfitReturnOrderRepository.InsertManyAsync(sharingReturnOrders);
                await _sharingProfitReturnTaskRep.InsertManyAsync(shareReturnOrderTasks);
            }
            return result;
        }

        #endregion


        #region 分账回退相关
        /// <summary>
        /// 请求分账回退
        /// </summary>
        /// <param name="returnOrder"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<SharingReturnResult> DoOrderSharingRefund(SharingProfitReturnOrder returnOrder, WxPayNewAccount account)
        {
            SharingReturnResult shareCreateResult = new SharingReturnResult() { Status = CommonResultState.Waiting };

            var returnResponse = await WxBusinessCirclePayUtil.SharingOrderReturn(returnOrder, account);

            if (!returnResponse.IsSuccess)
            {
                shareCreateResult.Status = CommonResultState.Failed;
                shareCreateResult.ErrCode = returnResponse.code;
                shareCreateResult.ErrMsg = returnResponse.message;
                return shareCreateResult;
            }

            shareCreateResult.ChannelShareReturnId = returnResponse.return_no;
            //受理成功
            if (returnResponse.result == "PROCESSING" || returnResponse.result == "SUCCESS")
            {
                shareCreateResult.Status = CommonResultState.Success;
            }
            //请求分账失败
            else if (returnResponse.result == "FAIL")
            {
                shareCreateResult.Status = CommonResultState.Failed;
            }
            shareCreateResult.Result = returnResponse.result;
            return shareCreateResult;
        }
        /// <summary>
        /// 分账回退查询
        /// </summary>
        /// <param name="returnOrder"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<SharingReturnResult> OrderSharingReturnQuery(SharingProfitReturnOrder returnOrder, WxPayNewAccount account)
        {
            SharingReturnResult shareCreateResult = new SharingReturnResult() { Status = CommonResultState.Waiting };

            var returnResponse = await WxBusinessCirclePayUtil.SharingOrderReturnQuery(returnOrder, account);

            if (!returnResponse.IsSuccess)
            {
                shareCreateResult.ErrCode = returnResponse.code;
                shareCreateResult.ErrMsg = returnResponse.message;
                return shareCreateResult;
            }

            shareCreateResult.ChannelShareReturnId = returnResponse.return_no;

            //分账回退成功
            if (returnResponse.result == "SUCCESS")
            {
                shareCreateResult.Status = CommonResultState.Success;
                shareCreateResult.FinishTime = DateTime.Parse(returnResponse.finish_time);
            }
            //请求分账失败
            else if (returnResponse.result == "FAIL")
            {
                shareCreateResult.Status = CommonResultState.Failed;
            }
            shareCreateResult.Result = returnResponse.result;
            return shareCreateResult;
        }

        #endregion


        #region  私有方法

        /// <summary>
        /// 获取手续费费率
        /// </summary>
        /// <param name="shopAccount"></param>
        /// <param name="chargeRate"></param>
        /// <returns></returns>
        private double GetChargeRate(ShopAccount shopAccount, double chargeRate)
        {
            if (shopAccount.ChargeType.HasValue && shopAccount.ChargeType == ShopChargeType.Shop)
            {
                return shopAccount.ShopChargeRate;
            }
            else
            {
                return chargeRate;
            }
        }



        /// <summary>
        /// 生成分账回退任务
        /// </summary>
        /// <param name="refundOrder"></param>
        /// <returns></returns>
        private SharingProfitReturnTask GeneratShareProfitReturnTask(SharingProfitReturnOrder returnOrder)
        {
            return
            new SharingProfitReturnTask()
            {
                MallId = returnOrder.MallId,
                NextExeTime = DateTime.Now.AddSeconds(15),
                Channel = returnOrder.Channel,
                Interval = 15,
                RetryCount = 0,
                ID = returnOrder.ID
            };
        }


        /// <summary>
        /// 生成回退单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="returnAmount"></param>
        /// <param name="description"></param>
        /// <returns></returns>
        private async Task<SharingProfitReturnOrder> GeneratSharingReturnOrder(SharingProfitOrder order, long returnAmount, string description)
        {
            var appName = await _accountService.GetIdPre(order.PayTarget);
            return new SharingProfitReturnOrder
            {
                ID = StringUtils.GenerateId(PayCenterConst.ShareReturnOrderPre, appName, _cacheService.IncByKey(PayCenterConst.RefundOrderIncKey)),
                Channel = order.Channel,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now,
                MallId = order.MallId,
                ShareOrderId = order.ID,
                PayOrderId = order.PayOrderId,
                ShareOrderFlowId = !string.IsNullOrEmpty(order.ShareFlowId) ? order.ShareFlowId : order.ID,
                TransactionId = order.TransactionId,
                PayTarget = order.PayTarget,
                ErrCode = "",
                ErrMsg = "",
                PayRefundOrderId = "",
                ReturnType = ConvertToShareReturnType(order.ShareType),
                ReturnMerchantName = order.MerchantName,
                AccountType = order.AccountType,
                ReturnMchId = order.MchId,
                ReturnMchNo = order.MchNo,
                ReturnAmount = returnAmount,
                Decription = description,
                IsCanReturn = false,
                FinancedMchId = order.FinancedMchId,
                FinancedMchNo = order.FinancedMchNo,
                ChannelShareOrderId = order.ChannelOrderId,
                ApplyType = ShareReturnApplyType.UserRefund,
                BelongMchId = order.BelongMchId

            };
        }

        /// <summary>
        /// 转换分账回退类型
        /// </summary>
        /// <param name="shareType"></param>
        /// <returns></returns>
        private ShareProfitReturnType ConvertToShareReturnType(ProfitShareType shareType)
        {
            ShareProfitReturnType returnType = ShareProfitReturnType.None;
            switch (shareType)
            {

                case ProfitShareType.ShopPayment:
                    returnType = ShareProfitReturnType.ShopPayment;
                    break;
                case ProfitShareType.Commission:
                    returnType = ShareProfitReturnType.Commission;
                    break;
                case ProfitShareType.TradeCharge:
                    returnType = ShareProfitReturnType.TradeCharge;
                    break;
            }

            return returnType;
        }

        /// <summary>
        /// 回退订单处理分账数据
        /// </summary>
        /// <param name="shareReturnOrder"></param>
        /// <returns></returns>
        public override async Task<bool> ReturnOrderProcessShareData(SharingProfitReturnOrder shareReturnOrder)
        {
            if (shareReturnOrder.ReturnStatus == ShareProfitReturnStatus.Returned)
            {
                if (shareReturnOrder.ApplyType == ShareReturnApplyType.UserRefund && !string.IsNullOrEmpty(shareReturnOrder.PayRefundOrderId))
                {
                    //获取支付中心退款单关联分账回退单号列表
                    var shareReturnOrders = await _sharingProfitReturnOrderRepository.GetOrdersByPayRefundOrderId(shareReturnOrder.PayRefundOrderId);

                    if (shareReturnOrders == null || shareReturnOrders.Count <= 0)
                    {
                        await _process.CreateRefundTask(shareReturnOrder.PayRefundOrderId);

                        return true;
                    }
                    if (shareReturnOrder.ReturnType == ShareProfitReturnType.Commission)
                    {
                        var notCanReturnCommissionOrder = shareReturnOrders.Where(p => p.IsCanReturn == false && p.ReturnType == ShareProfitReturnType.Commission).FirstOrDefault();

                        if (notCanReturnCommissionOrder != null)
                        {
                            await _sharingProfitReturnOrderRepository.SetReturnOrderExeStatus(notCanReturnCommissionOrder.ID);
                        }
                        else
                        {
                            var notCanReturnPaymentOrder = shareReturnOrders.Where(p => p.IsCanReturn == false && p.ReturnType == ShareProfitReturnType.ShopPayment).FirstOrDefault();

                            if (notCanReturnPaymentOrder != null)
                            {
                                await _sharingProfitReturnOrderRepository.SetReturnOrderExeStatus(notCanReturnPaymentOrder.ID);
                            }
                        }
                    }
                    else if (shareReturnOrder.ReturnType == ShareProfitReturnType.ShopPayment)
                    {
                        var notCanReturnChargeOrder = shareReturnOrders.Where(p => p.IsCanReturn == false && p.ReturnType == ShareProfitReturnType.TradeCharge).FirstOrDefault();

                        if (notCanReturnChargeOrder != null)
                        {
                            await _sharingProfitReturnOrderRepository.SetReturnOrderExeStatus(notCanReturnChargeOrder.ID);
                        }
                    }
                }
                return true;
            }
            return false;
        }


        /// <summary>
        /// 激活分账接收方
        /// </summary>
        /// <param name="shopAccount"></param>
        /// <param name="receiverPayAccount"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override Task<ChannelCommonRspResult> ActiveShareReceiver(ShopAccount shopAccount, SharingReceiverPayAccount receiverPayAccount, WxPayNewAccount account)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 删除分账接收方
        /// </summary>
        /// <param name="shopAccount"></param>
        /// <param name="receiverPayAccount"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override Task<ChannelCommonRspResult> DeleteShareReceiver(ShopAccount shopAccount, SharingReceiverPayAccount receiverPayAccount, WxPayNewAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<ChannelCommonRspResult> AddSharePayAccount(Protocol.AddShopPayAccountRequest request, WxPayNewAccount account)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}
