using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.Sharing;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.Apply;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.SDK.WxPayNew;
using Mc.PayCenter.Util;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using Newtonsoft.Json;

namespace Mc.PayCenter.PaymentProvider.SharingProfitProvider
{
    /// <summary>
    /// 微信收付通分账实现
    /// </summary>
    [DependencyIoc(typeof(ISharingProfitProvider), (int)PayChannel.WxPayNew)]
    public class WxPayNewShareProvider : BaseSharingProfitProvider<WxPayNewAccount>
    {

        protected readonly IShopApplyMentOrderRepository _shopApplyMentOrderRep;

        protected readonly IShopApplyMentsInfoRepository _shopApplyMentsInfoRep;

        public WxPayNewShareProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
            _shopApplyMentOrderRep = ObjectFactory.GetInstance<IShopApplyMentOrderRepository>(_services);
            _shopApplyMentsInfoRep = ObjectFactory.GetInstance<IShopApplyMentsInfoRepository>(_services);
        }

        #region 完结分账

        /// <summary>
        /// 完结分账
        /// </summary>
        /// <param name="sharingOrder"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<FinishSharingResult> FinishOrderSharing(FinishSharingOrderTask sharingOrder, PayOrderExtend orderExtend, WxPayNewAccount account)
        {
            FinishSharingResult result = new FinishSharingResult()
            {
                IsSuccess = false,
                NeedRetry = false,
                IsAllShared = false
            };
            var response = await WxPayNewUtil.FinishOrderSharing(sharingOrder, account);
            if (response.IsSuccess)
            {
                result.IsSuccess = response.IsSuccess;
                result.SharingOrderNo = response.order_id;
            }

            //是否需要重试
            string[] NeedRetries = new string[] { "SYSTEM_ERROR", "SIGN_ERROR" };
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
            var response = await WxPayNewUtil.FinishOrderSharingStatusQuery(orderQueryTask, account);
            if (response.IsSuccess)
            {
                result.CloseReason = response.close_reason;
                result.SharingStatus = (SharingStatus)System.Enum.Parse(typeof(SharingStatus), response.status);//这边转换如果微信那边新增了状态会报错，推荐使用tryParse
            }
            return result;
        }

        #endregion



        #region 分账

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

            #region 异步分账逻辑，隐藏


            //if (!orderExtends.Any(p => p.SharingExtend.CanFinishSharing == true))
            //{
            //    result.Message = "未开启分账";
            //    result.IsSuccess = false;
            //    return result;
            //}
            ////支付单列表
            //var orderList = combineOrder.PaymentOrderList;

            ////分账基础订单列表
            //List<SharingProfitBaseOrder> sharingBaseOrders = new List<SharingProfitBaseOrder>();
            ////分账单列表
            //List<SharingProfitOrder> shareProfitOrders = new List<SharingProfitOrder>();
            ////分账订单任务列表
            //List<SharingProfitOrderTask> sharingOrderTaskList = new List<SharingProfitOrderTask>();

            //var app = await _accountService.GetAccount(orderList.FirstOrDefault().PayTarget);
            //string appName = app?.IdPre ?? "";

            //foreach (var orderExtend in orderExtends)
            //{
            //    if (!orderExtend.SharingExtend.CanBeginSharing)
            //    {
            //        continue;
            //    }
            //    #region 分账单相关信息
            //    var paymentOrder = orderList.FirstOrDefault(l => l.Id == orderExtend.ID);

            //    //账号id
            //    List<long> mchIds = new List<long>();
            //    //添加分帐方猫酷支付账号
            //    if (orderExtend.SharingExtend != null && orderExtend.SharingExtend.SharingData != null && orderExtend.SharingExtend.SharingData.Count > 0)
            //    {
            //        var shareMchIds = orderExtend.SharingExtend.SharingData.Select(p => p.MchId).Distinct().ToList();
            //        mchIds.AddRange(shareMchIds);
            //        //允许分账类型
            //        var allowShareTypeList = new ProfitShareType[] { ProfitShareType.Commission, ProfitShareType.FundClear };
            //        //获取商户账号
            //        List<ShopAccount> shopAccountList = await _ShopAccountRepository.GetShopAccountByIds(mchIds);

            //        //暂定只包含抽佣分账以及资金清分
            //        foreach (var shareData in orderExtend.SharingExtend.SharingData.Where(p => allowShareTypeList.Contains(p.Type)))
            //        {
            //            var shopAccount = shopAccountList.Where(p => p.ID == shareData.MchId).FirstOrDefault();
            //            //佣金分账单
            //            SharingProfitBaseOrder commissionBaseOrder = new SharingProfitBaseOrder()
            //            {
            //                Amount = shareData.Amount,
            //                Channel = paymentOrder.Channel,
            //                CreateTime = DateTime.Now,
            //                Description = shareData.Description,
            //                PayOrderId = paymentOrder.Id,
            //                UpdateTime = DateTime.Now,
            //                MallId = paymentOrder.MallId,
            //                TransactionId = paymentOrder.TransactionId,
            //                ShareActionType = ConvertToSharingActionType(shareData.Type),
            //                MchId = shareData.MchId,
            //                CombineOrderId = paymentOrder.CombineOrderId,
            //                BelongMchId = orderExtend.SharingExtend.MchId,
            //            };

            //            sharingBaseOrders.Add(commissionBaseOrder);

            //            //抽佣或者资金清分
            //            SharingProfitOrder profitCommissionOrder = new SharingProfitOrder()
            //            {
            //                ID = StringUtils.GenerateId(PayCenterConst.ShareProfitOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey)),
            //                MallId = paymentOrder.MallId,
            //                Channel = paymentOrder.Channel,
            //                PayOrderId = paymentOrder.Id,
            //                TransactionId = paymentOrder.TransactionId,
            //                ShareType = shareData.Type,
            //                Amount = shareData.Amount,
            //                RefundableAmonut = shareData.Amount,
            //                CreateTime = DateTime.Now,
            //                Description = !string.IsNullOrEmpty(shareData.Description) ? shareData.Description : shareData.Type.Description(),

            //                PayTarget = paymentOrder.PayTarget,
            //                BelongMchId = orderExtend.SharingExtend.MchId,
            //                UpdateTime = DateTime.Now,
            //                MchId = shareData.MchId,
            //                MchNo = "",
            //                FinancedMchId = shareData.MchId,  //添加分账方商户号（分账出资方）
            //                AccountType = shopAccount.AccountType,
            //                MerchantName = shopAccount.AccountType == Enum.MerchantAccountType.Shop ? shopAccount.ShopName : shopAccount.AccountType.Description(),
            //                CombineOrderId = paymentOrder.CombineOrderId,
            //                ShareStatus = SharingProfitStatus.WaitShare
            //            };
            //            shareProfitOrders.Add(profitCommissionOrder);
            //        }
            //    }
            //    #endregion
            //}
            ////有实际的分账订单的时候
            //if (sharingBaseOrders.Count > 0)
            //{
            //    await _sharingProfitBaseOrderRep.InsertManyAsync(sharingBaseOrders);
            //    await _sharingProfitOrderRep.InsertManyAsync(shareProfitOrders);

            //    foreach (var shareOrder in shareProfitOrders)
            //    {
            //        #region  分账任务

            //        SharingProfitOrderTask shareOrderTask = new SharingProfitOrderTask()
            //        {
            //            ID = Guid.NewGuid().ToString("N"),
            //            NextExeTime = DateTime.Now.AddSeconds(60),
            //            Channel = shareOrder.Channel,
            //            SharingOrderId = shareOrder.ID,
            //            PaymentOrderId = shareOrder.PayOrderId,
            //            MallId = shareOrder.MallId,
            //            Interval = 10,
            //            CreateTime = DateTime.Now
            //        };
            //        sharingOrderTaskList.Add(shareOrderTask);
            //        #endregion
            //    }
            //    await _sharingProfitOrderTaskRep.InsertManyAsync(sharingOrderTaskList);
            //}

            #endregion

            return result;
        }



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

            //添加分账支付账号----获取分帐方接收方支付账号
            string shareMchId = $"{shopAccount.ID}_{(int)PayChannel.WxPayNew}";
            var shareReceiverPayAccount = await _shopChannelPayAccountConfigRep.GetAsync(shareMchId);
            if (shareReceiverPayAccount == null || string.IsNullOrEmpty(shareReceiverPayAccount.MchNum))
            {
                throw new McPayException(ResponseCode.ShareReceiverAccountIsNotExist);
            }

            //添加分账接收方账号
            shareOrder.MchNo = shareReceiverPayAccount.MchNum;

            //执行分账
            var shareResponse = await WxPayNewUtil.OrderSharingExcute(shopAccount, shareOrder, account, mallChannelPayAccountConfig.MchNum, shareReceiverPayAccount.MchNum, shareFlowId);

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
            var queryResponse = await WxPayNewUtil.OrderSharingQuery(shareOrder, shareOrder.FinancedMchNo, account);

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


        #region 分账回退
        /// <summary>
        /// 
        /// </summary>
        /// <param name="refundOrder"></param>
        /// <param name="refundOrderExtend"></param>
        /// <param name="payOrder"></param>
        /// <param name="shareOrders"></param>
        /// <param name="sharingReturnedOrders"></param>
        /// <returns></returns>
        public override async Task<CommonRspResult> CreateSharingProfitReturnOrderInfo(RefundOrder refundOrder, RefundOrderExtend refundOrderExtend, PaymentOrder payOrder, List<SharingProfitOrder> shareOrders, List<SharingProfitReturnOrder> sharingReturnedOrders = null)
        {
            CommonRspResult result = new CommonRspResult()
            {
                IsSuccess = true,
                Message = "成功"
            };

            if (refundOrder?.State != RefundState.Refunded)
            {
                result.IsSuccess = false;
                result.Message = "未找到退款单，或退款单状态不是退款完成";
                return result;
            }
            //添加分账回退订单
            List<SharingProfitReturnOrder> sharingReturnOrders = new List<SharingProfitReturnOrder>();

            List<SharingProfitReturnTask> shareReturnOrderTasks = new List<SharingProfitReturnTask>();

            //验证回退金额
            refundOrderExtend.RefundSharingData.ForEach(shareData =>
            {
                SharingProfitOrder shareProfitOrder = shareOrders.Where(p => p.MchId == shareData.ReturnMchId).FirstOrDefault();
                if (shareProfitOrder == null || shareProfitOrder.Amount <= shareData.Amount || shareProfitOrder.RefundableAmonut < shareData.Amount)
                {
                    throw new McPayException(ResponseCode.OutOfShareRefundableAmount);
                }
            });

            foreach (var shareData in refundOrderExtend.RefundSharingData)
            {
                SharingProfitOrder shareProfitOrder = shareOrders.Where(p => p.MchId == shareData.ReturnMchId).FirstOrDefault();

                //允许分账类型
                var allowShareTypeList = new ProfitShareType[] { ProfitShareType.Commission, ProfitShareType.FundClear };
                if (shareProfitOrder != null && allowShareTypeList.Contains(shareProfitOrder.ShareType))
                {
                    var returnAmount = Convert.ToInt64(shareData.Amount * 100);

                    //扣减分账可回退分账金额
                    await _sharingProfitOrderRep.ReduceRefundableAmonut(shareProfitOrder.ID, returnAmount);
                    SharingProfitReturnOrder shareRetrunOrder = await GeneratSharingReturnOrder(shareProfitOrder, returnAmount, shareData.Description);
                    shareRetrunOrder.PayRefundOrderId = refundOrder.Id;

                    //电商收付通分账，分账回退没有顺序要求   UNDO看下这里是否有必要
                    //if (shareRetrunOrder.ReturnType == ShareProfitReturnType.Commission && isChoosedCommission == false)
                    //{
                    //    isChoosedCommission = true;
                    //    shareRetrunOrder.IsCanReturn = true;
                    //    shareRetrunOrder.ReturnStatus = ShareProfitReturnStatus.PreRefund;
                    //}
                    shareRetrunOrder.IsCanReturn = true;
                    shareRetrunOrder.ReturnStatus = ShareProfitReturnStatus.PreRefund;
                    sharingReturnOrders.Add(shareRetrunOrder);
                    //添加分账回退任务
                    shareReturnOrderTasks.Add(GeneratShareProfitReturnTask(shareRetrunOrder));
                }
            }

            if (sharingReturnOrders.Count > 0)
            {
                await _sharingProfitReturnOrderRepository.InsertManyAsync(sharingReturnOrders);
                await _sharingProfitReturnTaskRep.InsertManyAsync(shareReturnOrderTasks);
            }
            return result;
        }

        /// <summary>
        /// 请求分账回退
        /// </summary>
        /// <param name="returnOrder"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<SharingReturnResult> DoOrderSharingRefund(SharingProfitReturnOrder returnOrder, WxPayNewAccount account)
        {
            SharingReturnResult shareCreateResult = new SharingReturnResult() { Status = CommonResultState.Waiting };

            var returnResponse = await WxPayNewUtil.SharingOrderReturn(returnOrder, account);

            if (!returnResponse.IsSuccess)
            {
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
        /// 回退订单处理分账数据
        /// </summary>
        /// <param name="shareReturnOrder"></param>
        /// <returns></returns>
        public override async Task<bool> ReturnOrderProcessShareData(SharingProfitReturnOrder shareReturnOrder)
        {
            return false;
        }

        /// <summary>
        /// 分账回退查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<SharingReturnResult> OrderSharingReturnQuery(SharingProfitReturnOrder returnOrder, WxPayNewAccount account)
        {
            SharingReturnResult shareCreateResult = new SharingReturnResult() { Status = CommonResultState.Waiting };

            var returnResponse = await WxPayNewUtil.SharingOrderReturnQuery(returnOrder, account);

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


        /// <summary>
        /// 转换分账回退类型
        /// </summary>
        /// <param name="shareType"></param>
        /// <returns></returns>
        private SharingActionType ConvertToSharingActionType(ProfitShareType shareType)
        {
            SharingActionType sharingActionType = SharingActionType.None;
            switch (shareType)
            {
                case ProfitShareType.ShopPayment:
                    sharingActionType = SharingActionType.ShopPayment;
                    break;
                case ProfitShareType.Commission:
                    sharingActionType = SharingActionType.Commission;
                    break;
                case ProfitShareType.FundClear:
                    sharingActionType = SharingActionType.FundClear;
                    break;
            }
            return sharingActionType;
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
                case ProfitShareType.FundClear:
                    returnType = ShareProfitReturnType.FundClear;
                    break;
            }

            return returnType;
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

        #region 分账接收方

        /// <summary>
        /// 激活分账接收方
        /// </summary>
        /// <param name="shopAccount"></param>
        /// <param name="receiverPayAccount"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<ChannelCommonRspResult> ActiveShareReceiver(ShopAccount shopAccount, SharingReceiverPayAccount receiverPayAccount, WxPayNewAccount account)
        {
            //渠道更新结果
            ChannelCommonRspResult response = new ChannelCommonRspResult()
            {
                IsSuccess = false,
                Message = "激活失败"
            };

            WxPayNewShareReceiverExt wxPayNewReceiverExt = BsonSerializer.Deserialize<WxPayNewShareReceiverExt>(receiverPayAccount.AccountExt);
            if (wxPayNewReceiverExt == null)
            {
                response.Message = "分账接收方数据转换失败";
                return response;
            }
            bool isActived = false;
            //校验账号类型
            if (shopAccount.AccountType == MerchantAccountType.Personal && wxPayNewReceiverExt.Type != ReceiversType.PERSONAL_OPENID)
            {
                response.Message = "账号类型不匹配";
                return response;
            }

            //校验是否绑定过
            var isExist = await _sharingReceiverPayAccountRep.CountAsync(p => p.MchNum == receiverPayAccount.MchNum && p.AppId == receiverPayAccount.AppId && p.Status == ReceiverActiveState.Actived) > 0;
            if (!isExist)
            {
                SDK.WxPayNew.WxRequest.ReceiversAddRequest receiversAddRequest = new SDK.WxPayNew.WxRequest.ReceiversAddRequest()
                {
                    account = receiverPayAccount.MchNum,
                    appid = receiverPayAccount.AppId,
                    relation_type = GetReceiversRelationTypeName(wxPayNewReceiverExt.RelationType)
                };

                if (wxPayNewReceiverExt.Type == ReceiversType.MERCHANT_ID)
                {
                    receiversAddRequest.type = "MERCHANT_ID";
                    receiversAddRequest.name = wxPayNewReceiverExt.MchName;
                }
                else if (wxPayNewReceiverExt.Type == ReceiversType.PERSONAL_OPENID)
                {
                    receiversAddRequest.type = "PERSONAL_OPENID";
                }
                //添加分账接收方
                var addResult = await WxPayNewUtil.ReceiversAdd(receiversAddRequest, account);

                if (addResult.IsSuccess)
                {
                    isActived = true;
                    receiverPayAccount.Status = ReceiverActiveState.Actived;
                    receiverPayAccount.UpdateTime = DateTime.Now;
                    //添加分账支付账号
                    await _sharingReceiverPayAccountRep.InsertOrUpdateAsync(receiverPayAccount);
                }
                else
                {
                    response.Message = addResult.message;
                    return response;
                }
            }
            else
            {
                isActived = true;
                receiverPayAccount.Status = ReceiverActiveState.Actived;
                receiverPayAccount.UpdateTime = DateTime.Now;
                //添加分账支付账号
                await _sharingReceiverPayAccountRep.InsertOrUpdateAsync(receiverPayAccount);
            }
            //添加渠道支付账号
            var payAccountId = $"{shopAccount.ID}_{(int)PayChannel.WxPayNew}";
            var isExistChannelPayAccount = await _shopChannelPayAccountConfigRep.Exists(payAccountId);

            if (isActived && !isExistChannelPayAccount)
            {
                //新增商户渠道支付账号配置
                ShopChannelPayAccountConfig channelPayAccount = new ShopChannelPayAccountConfig
                {
                    ID = $"{shopAccount.ID}_{(int)PayChannel.WxPayNew}",
                    MallId = shopAccount.MallId,
                    MchNum = receiverPayAccount.MchNum,
                    ShopAccountId = shopAccount.ID,
                    ShopID = shopAccount.ShopID,
                    Channel = (int)PayChannel.WxPayNew,
                    CustomerNum = receiverPayAccount.MchNum,
                    UpdateTime = DateTime.Now
                };
                await _shopChannelPayAccountConfigRep.InsertOrUpdateApplyAccountConfig(channelPayAccount);
            }
            //只有待激活得商户，需要更新支付业务状态
            if (shopAccount.PayBusinessStatus == PayBusinessStatus.WaitActive)
            {
                //更改商户表支付业务状态
                await _ShopAccountRepository.SuccessDoSetShopAccount(shopAccount.ID);
            }
            response.IsSuccess = true;
            return response;
        }

        /// <summary>
        /// 删除分账接收方
        /// </summary>
        /// <param name="shopAccount"></param>
        /// <param name="receiverPayAccount"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<ChannelCommonRspResult> DeleteShareReceiver(ShopAccount shopAccount, SharingReceiverPayAccount receiverPayAccount, WxPayNewAccount account)
        {

            //渠道更新结果
            ChannelCommonRspResult response = new ChannelCommonRspResult()
            {
                IsSuccess = false,
                Message = "删除失败"
            };
            WxPayNewShareReceiverExt wxPayNewReceiverExt = BsonSerializer.Deserialize<WxPayNewShareReceiverExt>(receiverPayAccount.AccountExt);
            if (wxPayNewReceiverExt == null)
            {
                response.Message = "分账接收方数据转换失败";
                return response;
            }

            ReceiversDeleteRequest receiversDeleteRequest = new ReceiversDeleteRequest()
            {
                account = receiverPayAccount.MchNum,
                appid = receiverPayAccount.AppId,
            };

            if (wxPayNewReceiverExt.Type == ReceiversType.MERCHANT_ID)
            {
                receiversDeleteRequest.type = "MERCHANT_ID";
            }
            else if (wxPayNewReceiverExt.Type == ReceiversType.PERSONAL_OPENID)
            {
                receiversDeleteRequest.type = "PERSONAL_OPENID";
            }

            //删除分账接收方
            var addResult = await WxPayNewUtil.ReceiversDelete(receiversDeleteRequest, account);

            if (addResult.IsSuccess)
            {
                response.IsSuccess = true;
                response.Message = "成功";
            }
            else
            {
                response.Message = addResult.message;
            }
            return response;
        }


        #endregion


        /// <summary>
        /// 获取分账接收方关系名称
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private static string GetReceiversRelationTypeName(ReceiversRelationType type)
        {
            string typeName = "";
            switch (type)
            {
                case ReceiversRelationType.DISTRIBUTOR:
                    typeName = "DISTRIBUTOR";
                    break;
                case ReceiversRelationType.SUPPLIER:
                    typeName = "SUPPLIER";
                    break;
                case ReceiversRelationType.SERVICE_PROVIDER:
                    typeName = "SERVICE_PROVIDER";
                    break;
                case ReceiversRelationType.PLATFORM:
                    typeName = "PLATFORM";
                    break;
            }
            return typeName;
        }

        public override async Task<ChannelCommonRspResult> AddSharePayAccount(Protocol.AddShopPayAccountRequest request, WxPayNewAccount account)
        {
            ChannelCommonRspResult response = new ChannelCommonRspResult()
            {
                IsSuccess = false,
                Message = "添加分账支付账号失败",
            };
            //商户支付账号
            ShopAccount shopAccount;

            SharingReceiverPayAccount shareReceiverAccount;
            //账号存在
            if (request.MchId > 0 || request.ShopId > 0)
            {
                shopAccount = await _ShopAccountRepository.GetAccountByShopId(request.MchId, request.ShopId);
                if (shopAccount == null || (shopAccount.AccountType != MerchantAccountType.MallcooPlatform && shopAccount.MallId != request.MallId) || shopAccount.ShopStatus != Enum.ShopPayAccount.ShopState.Normal)
                    throw new McPayException(ResponseCode.ShopPayAccountIsError);
            }
            else
            {
                //新增支付账号
                if (string.IsNullOrEmpty(request.Name))
                {
                    throw new McPayException(ResponseCode.ParameterError);
                }
                shopAccount = new ShopAccount
                {
                    ShopID = 0,
                    AccountType = request.AccountType,
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now,
                    Updator = request.Updator ?? "",
                    UpdatorId = request.UpdatorId,
                    Version = 0,
                    ShopName = request.Name,
                    MallId = request.MallId,
                    PlatformAccountID = 0,
                    ShopStatus = Enum.ShopPayAccount.ShopState.Normal,
                    PayBusinessStatus = PayBusinessStatus.WaitActive
                };
            }

            //获取电商收付通添加分账接收方请求
            var wxPayNewAddReceiverReq = JsonConvert.DeserializeObject<WxAddReceiverRequest>(request.Body);
            if (wxPayNewAddReceiverReq == null)
            {
                response.Message = "进件材料转换失败。";
                return response;
            }

            //小程序appId
            string bindAppId = "";
            string mchName = wxPayNewAddReceiverReq.MchName ?? "";
            string mchNum = wxPayNewAddReceiverReq.MchNo ?? "";

            if (shopAccount.AccountType == MerchantAccountType.Personal)
            {
                string appId = GlobalConfigContainerUtil.Instance().WxPayNewMallAppId;
                if (string.IsNullOrEmpty(appId))
                {
                    throw new McPayException(ResponseCode.ParameterError);
                }
                bindAppId = appId;
            }
            else
            {
                bindAppId = account.GetAppId();

                if (shopAccount.AccountType == MerchantAccountType.Shop || wxPayNewAddReceiverReq.Type == ReceiversType.MERCHANT_ID)
                {
                    var applyOrder = await _shopApplyMentOrderRep.GetOrderByShopAccountId(shopAccount.ID);
                    if (applyOrder == null || applyOrder.WxMerchantState != MerchantState.Finish || string.IsNullOrEmpty(applyOrder.MchId))
                    {
                        response.Message = "进件工单不存在或状态异常";
                        return response;
                    }
                    var applyMentInfo = await _shopApplyMentsInfoRep.GetInfoByShopAccountId(shopAccount.ID);
                    if (applyMentInfo == null || string.IsNullOrEmpty(applyMentInfo.MerchantName))
                    {
                        response.Message = "进件信息不存在";
                        return response;
                    }
                    mchName = applyMentInfo.MerchantName;
                    mchNum = applyOrder.MchId;
                }
            }

            //校验商户账号
            if (shopAccount.AccountType == MerchantAccountType.Personal && shopAccount.ID <= 0)
            {
                //插入支付账号
                await _ShopAccountRepository.InsertAsync(shopAccount);
            }
            if (shopAccount == null || shopAccount.ID <= 0)
            {
                throw new McPayException(ResponseCode.ShopPayAccountIsNotExist);
            }

            //添加分账支付账号
            string shareMchId = $"{shopAccount.ID}_{(int)request.Channel}";
            //平台类型主键
            if (shopAccount.AccountType == MerchantAccountType.MallcooPlatform)
            {
                shareMchId = $"{shopAccount.ID}_{(int)request.Channel}_{request.MallId}";
            }

            //校验是否绑定过
            var receiverPayAccountList = await _sharingReceiverPayAccountRep.GetListAsync(p => p.MchNum == mchNum && p.AppId == bindAppId);
            if (receiverPayAccountList != null && receiverPayAccountList.Count > 0)
            {
                shareReceiverAccount = receiverPayAccountList.Where(p => p.ID == shareMchId).FirstOrDefault();
                if (shareReceiverAccount == null)
                {
                    shareReceiverAccount = new SharingReceiverPayAccount
                    {
                        ID = shareMchId,
                        MallId = request.MallId,
                        MchId = shopAccount.ID,
                        ShopId = shopAccount.ShopID,
                        Channel = (int)PayChannel.WxPayNew,
                        UpdateTime = DateTime.Now,
                        UpdatorId = request.UpdatorId,
                        Updator = request.Updator,
                        PayTarget = request.PayTarget,
                        MchNum = mchNum,
                        AppId = bindAppId,
                    };

                    if (receiverPayAccountList.Any(p => p.Status == ReceiverActiveState.Actived))
                    {
                        shareReceiverAccount.Status = ReceiverActiveState.Actived;
                        shareReceiverAccount.AccountExt = receiverPayAccountList.FirstOrDefault().AccountExt;
                    }
                    else
                    {
                        //添加分账接收方扩展参数
                        WxPayNewShareReceiverExt wxPayNewReceiverExtAdd = new WxPayNewShareReceiverExt()
                        {
                            Type = wxPayNewAddReceiverReq.Type,
                            RelationType = wxPayNewAddReceiverReq.RelationType,
                            MchName = mchName,
                            MchNum = mchNum
                        };
                        shareReceiverAccount.Status = ReceiverActiveState.WaitActive;
                        shareReceiverAccount.AccountExt = wxPayNewReceiverExtAdd.ToBsonDocument();
                    }
                    //添加分账支付账号
                    await _sharingReceiverPayAccountRep.InsertOrUpdateAsync(shareReceiverAccount);
                }
                else
                {
                    //编辑本账号
                    if (shareReceiverAccount.Status != ReceiverActiveState.Actived)
                    {
                        shareReceiverAccount.UpdateTime = DateTime.Now;
                        shareReceiverAccount.UpdatorId = request.UpdatorId;
                        shareReceiverAccount.Updator = request.Updator;
                        shareReceiverAccount.MchNum = mchNum;
                        shareReceiverAccount.AppId = bindAppId;
                        shareReceiverAccount.PayTarget = request.PayTarget;

                        //添加分账接收方扩展参数
                        WxPayNewShareReceiverExt wxPayNewReceiverExtAdd = new WxPayNewShareReceiverExt()
                        {
                            Type = wxPayNewAddReceiverReq.Type,
                            RelationType = wxPayNewAddReceiverReq.RelationType,
                            MchName = mchName,
                            MchNum = mchNum
                        };
                        shareReceiverAccount.Status = ReceiverActiveState.WaitActive;
                        shareReceiverAccount.AccountExt = wxPayNewReceiverExtAdd.ToBsonDocument();
                        //添加分账支付账号
                        await _sharingReceiverPayAccountRep.InsertOrUpdateAsync(shareReceiverAccount);
                    }
                }
            }
            else
            {
                //新增
                //添加分账接收方扩展参数
                WxPayNewShareReceiverExt wxPayNewReceiverExt = new WxPayNewShareReceiverExt()
                {
                    Type = wxPayNewAddReceiverReq.Type,
                    RelationType = wxPayNewAddReceiverReq.RelationType,
                    MchName = mchName,
                    MchNum = mchNum
                };

                shareReceiverAccount = new SharingReceiverPayAccount
                {
                    MallId = shopAccount.MallId,
                    MchId = shopAccount.ID,
                    ShopId = shopAccount.ShopID,
                    Channel = (int)PayChannel.WxPayNew,
                    UpdateTime = DateTime.Now,
                    UpdatorId = request.UpdatorId,
                    Updator = request.Updator,
                    ID = shareMchId,
                    Status = ReceiverActiveState.WaitActive,
                    PayTarget = request.PayTarget,
                    MchNum = mchNum,
                    AppId = bindAppId,
                };

                shareReceiverAccount.MchNum = mchNum;
                shareReceiverAccount.AccountExt = wxPayNewReceiverExt.ToBsonDocument();

                //添加分账支付账号
                await _sharingReceiverPayAccountRep.InsertOrUpdateAsync(shareReceiverAccount);
            }

            response.Message = "添加分账支付账号成功。";
            response.IsSuccess = true;
            response.ChannelRspData = shopAccount.ID.ToString();
            return response;
        }
    }
}
