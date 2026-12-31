using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.FundOversea;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.FundOversea;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.FundOversea;
using Mc.PayCenter.Util;
using MongoDB.Bson.Serialization;

namespace Mc.PayCenter.Service
{
    /// <summary>
    /// 资金出境
    /// </summary>
    [DependencyIoc(typeof(IFundOverseaService))]
    public class FundOverseaService : IFundOverseaService
    {
        //订单相关
        private readonly IPaymentOrderRepository _paymentOrderRepository;

        //退款单相关
        private readonly IRefundOrderRepository _refundOrderRepository;
        //账号相关
        private readonly IAppAccountRepository _appAccountRep;
        private readonly IShopChannelPayAccountConfigRepository _shopChannelPayAccountConfigRep;
        protected readonly IShopAccountRepository _shopAccountRepository;
        private readonly IShopMallPayChannelConfigRepository _mallShopPayChannelConfigRep;

        readonly ICacheService _cacheService;
        //分账相关
        protected ISharingProfitOrderRepository _sharingProfitOrderRep;

        //资金出境相关
        private readonly IFundOverseaPayOrderRepository _fundOverseaPayOrderRep;
        private readonly IFundOverseaRecordRepository _fundOverseaRecordRep;
        private readonly IFundOverseaOrderApplyTaskRepository _fundOverseaOrderApplyTaskRep;
        private readonly IOverseaShopConfigRepository _overseaShopConfigRepository;
        private readonly ITempFundOverseaOrderRepository _tempFundOverseaOrderRep;


        private readonly IPlatformAccountService _platformAccountService;

        private readonly IPayOrderExtendRepository _orderExtendRepository;

        private readonly ISharingProfitReturnOrderRepository _sharingProfitReturnOrderRep;
        private readonly IPayChannelRepository payChannelRepository;
        //补差相关
        private readonly ISubsidyOrderRepository subsidyOrderRepository;
        private readonly ISubsidyReturnOrderRepository subsidyReturnOrderRepository;
        //完结分账相关

        readonly IFinishSharingOrderRepository _finishSharingOrderRepository;

        private Microsoft.Extensions.DependencyInjection.IServiceCollection services = null;
        public FundOverseaService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            services = _services;
            _cacheService = ObjectFactory.GetInstance<ICacheService>(_services);
            _appAccountRep = ObjectFactory.GetInstance<IAppAccountRepository>(_services);
            _fundOverseaPayOrderRep = ObjectFactory.GetInstance<IFundOverseaPayOrderRepository>(_services);
            _fundOverseaRecordRep = ObjectFactory.GetInstance<IFundOverseaRecordRepository>(_services);
            _shopAccountRepository = ObjectFactory.GetInstance<IShopAccountRepository>(_services);
            _mallShopPayChannelConfigRep = ObjectFactory.GetInstance<IShopMallPayChannelConfigRepository>(_services);
            _sharingProfitOrderRep = ObjectFactory.GetInstance<ISharingProfitOrderRepository>(_services);

            _paymentOrderRepository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
            _tempFundOverseaOrderRep = ObjectFactory.GetInstance<ITempFundOverseaOrderRepository>(_services);
            _shopChannelPayAccountConfigRep = ObjectFactory.GetInstance<IShopChannelPayAccountConfigRepository>(_services);
            _fundOverseaOrderApplyTaskRep = ObjectFactory.GetInstance<IFundOverseaOrderApplyTaskRepository>(_services);
            _overseaShopConfigRepository = ObjectFactory.GetInstance<IOverseaShopConfigRepository>(_services);
            _platformAccountService = ObjectFactory.GetInstance<IPlatformAccountService>(_services);

            _orderExtendRepository = ObjectFactory.GetInstance<IPayOrderExtendRepository>(_services);
            _refundOrderRepository = ObjectFactory.GetInstance<IRefundOrderRepository>(_services);
            payChannelRepository = ObjectFactory.GetInstance<IPayChannelRepository>(_services);
            _finishSharingOrderRepository = ObjectFactory.GetInstance<IFinishSharingOrderRepository>(_services);
            subsidyOrderRepository = ObjectFactory.GetInstance<ISubsidyOrderRepository>(_services);
            subsidyReturnOrderRepository = ObjectFactory.GetInstance<ISubsidyReturnOrderRepository>(_services);
        }
        /// <summary>
        /// 创建资金处境单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<FundOverseaPayOrderCreateResponse>> CreatePayFundOverseaOrder(FundOverseaPayOrderCreateRequest request)
        {
            //如果未竞争到锁，跳出本次任务
            string distributedLockKey = "CreatePayFundOverseaOrder-" + request.MallId + "-" + request.OrderNo;
            TimeSpan distributedLockTime = new TimeSpan(0, 0, 10);
            using (var lockResult = _cacheService.DistributedLock(distributedLockKey, distributedLockTime))
            {
                if (!lockResult.GetLockResult())
                {
                    throw new McPayException(ResponseCode.Fail);
                }

                if (!await _paymentOrderRepository.Exists(request.OrderNo, request.PayTarget))
                {
                    throw new McPayException(ResponseCode.PayOrderNotFound);
                }
                //获取订单
                PaymentOrder paymentOrder = await _paymentOrderRepository.GetByOrderNoAndAppid(request.OrderNo, request.PayTarget);
                //如果订单未支付，直接返回异常
                if (paymentOrder.PayState != PayState.Success)
                {
                    throw new McPayException(ResponseCode.PayOrderStateError);
                }

                IFundOverseaProvider provider = ObjectFactory.GetInstance<IFundOverseaProvider>(services, paymentOrder.Channel);
                if (provider == null)
                {
                    throw new McPayException(ResponseCode.ChannelNotSupportFund);
                }

                //查询支付单扩展表
                var orderExtend = await _orderExtendRepository.GetAsync(paymentOrder.Id);

                //开始填入相关信息
                //获取商户支付账号
                var shopAccount = await _shopAccountRepository.GetAccountByShopId(orderExtend.SharingExtend.MchId, orderExtend.SharingExtend.ShopId);
                if (shopAccount == null || shopAccount.PayBusinessStatus != PayBusinessStatus.Normal)
                {
                    throw new McPayException(ResponseCode.ShopAccountIsNotExist);
                }
                //取商场收款账号信息
                string mallConfigId = $"{request.MallId}_{(int)ApplyCategories.WxBusiness}";
                var wxNewPayConfig = await _mallShopPayChannelConfigRep.GetAsync(mallConfigId);
                WxPayNewBaseExt wxPayNewExt = BsonSerializer.Deserialize<WxPayNewBaseExt>(wxNewPayConfig.Extend);
                //商场不支持资金出境
                if (wxPayNewExt == null || !wxPayNewExt.FundOverSeaEnabled)
                {
                    throw new McPayException(ResponseCode.NotAllowFundOversea);
                }
                if (!wxPayNewExt.ShopIds.Contains(shopAccount.ShopID))
                {
                    throw new McPayException(ResponseCode.ShopNotSetFundOversea);
                }

                //补差订单
                var subsidyOrder = await subsidyOrderRepository.GetSubsidyOrderByPayOrderId(paymentOrder.Id);
                long orderPayAmount = Convert.ToInt64(paymentOrder.Amount * 100);

                long subsidyOrderAmount = subsidyOrder != null && subsidyOrder.Amount > 0 ? subsidyOrder.Amount : 0;
                //该笔订单收入
                var currentOrderRecipt = orderPayAmount + subsidyOrderAmount;
                if (currentOrderRecipt < request.Amount)
                {
                    throw new McPayException(ResponseCode.OutOfFundOverseaAmount);
                }

                //该笔订单退款单
                var refundOrderList = await _refundOrderRepository.GetRefundOrderByOrderNo(paymentOrder.Id, paymentOrder.MallId);
                //退款支出
                var refundOrderAmount = refundOrderList != null && refundOrderList.ToList().Count > 0 ? refundOrderList.Sum(a => a.RefundAmount) : 0;
                //获取订单分账单
                var shareOrderlist = await _sharingProfitOrderRep.GetOrdersByPayOrderId(paymentOrder.Id);
                //分账金额
                var shareOrderAmount = shareOrderlist != null && shareOrderlist.ToList().Count > 0 ? shareOrderlist.Sum(a => a.Amount) : 0;
                //本月补差回退订单
                List<SubsidyReturnOrder> subsidyRefundOrders = null;
                if (refundOrderList != null && refundOrderList.Count() > 0)
                {
                    subsidyRefundOrders = await subsidyReturnOrderRepository.GetSubsidyReturnOrderList(refundOrderList.Select(p => p.Id).ToList());
                }
                //补差回退支出
                var subsidyReturnExpense = subsidyRefundOrders != null && subsidyRefundOrders.ToList().Count > 0 ? subsidyRefundOrders.Sum(a => a.ReturnAmount) : 0;
                //该笔订单支出
                var currentOrderExpense = Convert.ToInt64(refundOrderAmount * 100) + shareOrderAmount + subsidyReturnExpense;
                //分账回退单
                List<SharingProfitReturnOrder> sharingProfitReturnOrders = await _sharingProfitReturnOrderRep.GetOrdersByPayOrderId(paymentOrder.Id);
                //分账回退金额
                var shareRefundOrderAmount = sharingProfitReturnOrders != null && sharingProfitReturnOrders.ToList().Count > 0 ? sharingProfitReturnOrders.Sum(a => a.ReturnAmount) : 0;

                //获取订单下所有得资金出境单
                var fundOverseaOrderlist = await _fundOverseaPayOrderRep.GetByPayOrderId(paymentOrder.MallId, paymentOrder.Id);

                //除本订单以外已创建资金出境总额
                long createdTotalAmount = fundOverseaOrderlist != null && fundOverseaOrderlist.Count > 0 ? fundOverseaOrderlist.Where(t => t.FundOverseaOrderNo != request.FundOverseaOrderNo).Sum(p => p.OverseaAmount) : 0;
                //已分账金额
                long sharedToatlAmount = shareOrderlist != null && shareOrderlist.Count > 0 ? shareOrderlist.Sum(p => p.Amount) : 0;

                //订单金额+补差金额-退款金额-分账金额-补差回退+分账回退金额—已盛情资金出境金额
                if (request.Amount > (currentOrderRecipt - currentOrderExpense + shareRefundOrderAmount - createdTotalAmount))
                {
                    throw new McPayException(ResponseCode.OutOfFundOverseaAmount);
                }
                //获取支付渠道信息
                var payChannelInfo = await payChannelRepository.GetByEnum(paymentOrder.Channel);

                if (payChannelInfo == null || !payChannelInfo.SupportFundOversea)
                {
                    throw new McPayException(ResponseCode.ChannelNotSupportFund);
                }


                #region 查询基础数据

                //取应用系统名称
                var app = await _appAccountRep.GetAsync(request.PayTarget);
                if (app == null)
                {
                    throw new McPayException(ResponseCode.PayAppNotFound);
                }
                var appName = app.IdPre ?? "";
                #endregion

                //创建报关单
                FundOverseaPayOrder fundOverseaPayOrder = null;
                if (await _fundOverseaPayOrderRep.ExistsByFundOverseaOrderNo(paymentOrder.MallId, request.FundOverseaOrderNo))
                {
                    fundOverseaPayOrder = await _fundOverseaPayOrderRep.GetByFundOverseaOrderNo(paymentOrder.MallId, request.FundOverseaOrderNo);
                    if (fundOverseaPayOrder != null && (fundOverseaPayOrder.Status != FundOverseaOrderState.Fail &&
                        fundOverseaPayOrder.Status != FundOverseaOrderState.NotApply))
                    {
                        throw new McPayException(ResponseCode.FundOverseaStateError);
                    }
                }
                if (fundOverseaPayOrder == null || string.IsNullOrEmpty(fundOverseaPayOrder.ID))
                {
                    fundOverseaPayOrder = new FundOverseaPayOrder()
                    {
                        MallId = paymentOrder.MallId,
                        PayTarget = paymentOrder.PayTarget,
                        MchId = shopAccount.ID,
                        PaymentOrderId = paymentOrder.Id,
                        OrderNo = paymentOrder.OrderNo,
                        TransactionId = paymentOrder.TransactionId,
                        PayChannel = paymentOrder.Channel,
                        CreateTime = DateTime.Now,
                        PayTime = paymentOrder.PaymentTime,
                        UpdateTime = DateTime.Now,
                        OrderAmount = orderPayAmount,
                        Status = Enum.FundOversea.FundOverseaOrderState.NotApply,
                        MchNo = paymentOrder?.SellerId,
                        FundOverseaOrderNo = request.FundOverseaOrderNo
                    };
                }

                //申请资金出境金额
                fundOverseaPayOrder.OverseaAmount = request.Amount;
                //判断完结分账单
                var finishShareOrder = await _finishSharingOrderRepository.GetOrderByPayOrderId(paymentOrder.Id);
                if (finishShareOrder != null && finishShareOrder.SharingStatus == SharingStatus.FINISHED)
                {
                    if (wxPayNewExt != null && wxPayNewExt.FundOverSeaEnabled && wxPayNewExt.ShopIds.Contains(shopAccount.ShopID))
                    {
                        fundOverseaPayOrder.FinishSharingStatus = SharingStatus.FINISHED;
                        fundOverseaPayOrder.FinishSharingTime = finishShareOrder.FinishSharingTime;
                        fundOverseaPayOrder.RefundExpireTime = finishShareOrder.FinishSharingTime.AddDays(wxPayNewExt.RefundPeriod);
                    }
                }
                #region   商品信息、物流信息、卖家信息、支付者信息

                fundOverseaPayOrder.GoodsInfoList = new List<FundOverseaGoodsInfo>();
                //商品信息
                request.GoodsInfoList.ForEach(l =>
                {
                    fundOverseaPayOrder.GoodsInfoList.Add(new Entity.FundOversea.FundOverseaGoodsInfo()
                    {
                        GoodsName = l?.GoodsName,
                        GoodsCategory = l?.GoodsCategory,
                        GoodsUnitPrice = l?.GoodsUnitPrice > 0 ? l.GoodsUnitPrice : 0,
                        GoodsQuanity = l?.GoodsQuanity > 0 ? l.GoodsQuanity : 0
                    });
                });

                //物流信息
                fundOverseaPayOrder.ExpressInfo = new FundOverseaExpressInfo
                {
                    CourierNumber = request?.ExpressInfo?.CourierNumber,
                    ExpressCompanyName = request?.ExpressInfo?.ExpressCompanyName
                };
                fundOverseaPayOrder.UpdateTime = DateTime.Now;
                #endregion

                if (string.IsNullOrEmpty(fundOverseaPayOrder.ID))
                {
                    string fundOverseaOrderId = StringUtils.GenerateId(PayCenterConst.FundOverseaOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey));
                    fundOverseaPayOrder.ID = fundOverseaOrderId;
                    await _fundOverseaPayOrderRep.InsertAsync(fundOverseaPayOrder);
                }
                else
                {
                    await _fundOverseaPayOrderRep.InsertOrUpdateAsync(fundOverseaPayOrder, false);
                }
                return PayResponse<FundOverseaPayOrderCreateResponse>.Success(new FundOverseaPayOrderCreateResponse() { FundOverseaOrderId = fundOverseaPayOrder.ID });
            }
        }

        /// <summary>
        /// 获取可出境订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<ShopOrderListCanFundOverSeaResponse>> GetShopOrderListCanFundOverSea(ShopOrderListCanFundOverSeaRequest request)
        {
            PayResponse<ShopOrderListCanFundOverSeaResponse> result = new PayResponse<ShopOrderListCanFundOverSeaResponse>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new ShopOrderListCanFundOverSeaResponse()
                {
                    CanOverSeaOrderList = new List<OverSeaOrderDetail>() { }
                }
            };

            //获取商户支付账号
            var shopAccount = await _shopAccountRepository.GetAccountByShopId(request.MchId, request.ShopId);
            if (shopAccount == null || shopAccount.PayBusinessStatus != PayBusinessStatus.Normal)
            {
                result.Code = (int)ResponseCode.CurrentShopAccountNotFoundOrComplete;
                result.Message = ResponseCode.CurrentShopAccountNotFoundOrComplete.Description();
                return result;
            }
            //查询时间
            string beninTimeStr = "";
            string endTimeStr = "";
            if (request.TimeRangeType == ExportTimeRangeType.CustomizePeriod)
            {
                beninTimeStr = request.BeginTime;
                endTimeStr = request.EndTime;
            }
            else if (request.TimeRangeType == ExportTimeRangeType.WholeMonthPeriod)
            {
                //获取时间
                DateTime acquireTime;
                if (DateTime.TryParse(request.MonthTime, out acquireTime))
                {
                    //获取月份第一天
                    DateTime startTime = new DateTime(acquireTime.Year, acquireTime.Month, 1);
                    //获取本月截止时间
                    DateTime endTime = startTime.AddMonths(1).AddDays(-1);
                    beninTimeStr = startTime.ToString("yyyy-MM-dd");
                    endTimeStr = endTime.ToString("yyyy-MM-dd");
                }
                else
                {
                    result.Code = (int)ResponseCode.ParameterError;
                    result.Message = ResponseCode.ParameterError.Description();
                    return result;
                }
            }

            IFundOverseaProvider provider = ObjectFactory.GetInstance<IFundOverseaProvider>(services, request.PayChannel);
            if (provider == null)
            {
                result.Code = (int)ResponseCode.ChannelNotSupportFund;
                result.Message = ResponseCode.ChannelNotSupportFund.Description();
                return result;
            }

            //取商场收款账号信息
            string mallConfigId = $"{request.MallId}_{(int)ApplyCategories.WxBusiness}";
            var wxNewPayConfig = await _mallShopPayChannelConfigRep.GetAsync(mallConfigId);
            WxPayNewBaseExt wxPayNewExt = BsonSerializer.Deserialize<WxPayNewBaseExt>(wxNewPayConfig.Extend);

            if (wxPayNewExt != null && wxPayNewExt.FundOverSeaEnabled)
            {
                result.Data.FundOverSeaEnabled = true;
            }

            //获取出境单
            var fundOverseaOrders = await _fundOverseaPayOrderRep.GetOrdersByMchIdAndPayTime(request.MallId, shopAccount.ID,
                 (int)PayChannel.WxPayNew, beninTimeStr, endTimeStr, null);

            List<SharingProfitOrder> shareOrderlist = null;
            //启动开票按钮
            if (result.Data.FundOverSeaEnabled)
            {
                //开票状态
                if (request.Status != QueryFundOverSeaStatus.None)
                {
                    //可申请出境
                    if (request.Status == QueryFundOverSeaStatus.CanApply)
                    {
                        fundOverseaOrders = fundOverseaOrders.Where(p => p.FinishSharingStatus == SharingStatus.FINISHED &&
                        p.FinishSharingTime != null && p.RefundExpireTime < DateTime.Now
                        && (p.Status == FundOverseaOrderState.NotApply || p.Status == FundOverseaOrderState.Fail)).ToList();
                    }
                    //未解锁
                    else if (request.Status == QueryFundOverSeaStatus.Locked)
                    {
                        fundOverseaOrders = fundOverseaOrders.Where(p => p.FinishSharingStatus != SharingStatus.FINISHED
                        && p.Status == FundOverseaOrderState.NotApply).ToList();
                    }
                    //未超过退款期限
                    else if (request.Status == QueryFundOverSeaStatus.NotOverRefundPeriod)
                    {
                        fundOverseaOrders = fundOverseaOrders.Where(p => p.FinishSharingStatus == SharingStatus.FINISHED &&
                       p.FinishSharingTime != null && p.RefundExpireTime > DateTime.Now
                       && p.Status == FundOverseaOrderState.NotApply).ToList();
                    }
                    //出境成功
                    else if (request.Status == QueryFundOverSeaStatus.Success)
                    {
                        fundOverseaOrders = fundOverseaOrders.Where(p => p.Status == FundOverseaOrderState.Success).ToList();
                    }
                    //已申请
                    else if (request.Status == QueryFundOverSeaStatus.Accept)
                    {
                        fundOverseaOrders = fundOverseaOrders.Where(p => p.Status == FundOverseaOrderState.Accept).ToList();
                    }
                }
            }

            var payOrderids = fundOverseaOrders.Select(p => p.PaymentOrderId).Distinct().ToList();
            if (payOrderids != null && payOrderids.Count > 0)
            {
                //获取订单分账单
                shareOrderlist = await _sharingProfitOrderRep.GetOrdersByPayOrderIds(payOrderids);
            }

            if (fundOverseaOrders != null && fundOverseaOrders.Count > 0)
            {
                //查询应用类型数据
                var idlist = fundOverseaOrders.Select(x => x.PayTarget).Distinct().ToList();
                var appAcountList = await _appAccountRep.GetListByIDListAsync(idlist: idlist);


                var fundoverseaOrderNoList = fundOverseaOrders.Select(p => p.FundOverseaOrderNo).ToList();
                var fundoverseaRecordTotalList = await _fundOverseaRecordRep.GetListByfundOverseaOrderNos(request.MallId, fundoverseaOrderNoList);
                //遍历分帐单
                foreach (var fosOrder in fundOverseaOrders)
                {
                    var appAcountName = "";
                    var appEntity = appAcountList.Find(x => x.ID == fosOrder.PayTarget);
                    if (appEntity != null)
                    {
                        appAcountName = appEntity.Name;
                    };

                    var overSeaOrderDetail = new OverSeaOrderDetail()
                    {
                        PayOrderId = fosOrder.PaymentOrderId,
                        PayTime = fosOrder.PayTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        AppName = appAcountName,
                        AppId = fosOrder.PayTarget,
                        OrderNo = fosOrder.OrderNo,
                        GoodsName = fosOrder?.GoodsInfoList?.FirstOrDefault()?.GoodsName,
                        FundOverseaOrderId = fosOrder.ID,
                        FundOverseaOrderNo = fosOrder.FundOverseaOrderNo
                    };
                    if (result.Data.FundOverSeaEnabled)
                    {
                        var fundOverseaRecordList = fundoverseaRecordTotalList.Where(x => x.FundOverseaOrderNo == fosOrder.FundOverseaOrderNo).ToList();
                        QueryFundOverSeaStatus queryFundOverSeaStatus = GetQueryFundOverSeaStatus(fosOrder,
                       wxPayNewExt.RefundPeriod, fosOrder.Status);

                        var shareOrders = shareOrderlist.Where(p => p.PayOrderId == fosOrder.PaymentOrderId && p.ShareStatus == SharingProfitStatus.Finished).ToList();
                        overSeaOrderDetail.Amount = GetCanOverseaAmount(fosOrder, shareOrders);
                        overSeaOrderDetail.Status = queryFundOverSeaStatus;
                        overSeaOrderDetail.StatusDesc = queryFundOverSeaStatus.Description();
                        overSeaOrderDetail.CanShowHistoryApplyRecord = fundOverseaRecordList != null && fundOverseaRecordList.Count > 0;
                    }
                    result.Data.CanOverSeaOrderList.Add(overSeaOrderDetail);
                }
            }
            return result;
        }

        /// <summary>
        /// 获取查询资金出境状态
        /// </summary>
        /// <param name="order"></param>
        /// <param name="refundPeriod"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        private QueryFundOverSeaStatus GetQueryFundOverSeaStatus(FundOverseaPayOrder order, int refundPeriod, FundOverseaOrderState status)
        {
            QueryFundOverSeaStatus queryFundOverSeaStatus = new QueryFundOverSeaStatus();

            if (status == FundOverseaOrderState.Accept)
            {
                queryFundOverSeaStatus = QueryFundOverSeaStatus.Accept;
            }
            else if (status == FundOverseaOrderState.Success)
            {
                queryFundOverSeaStatus = QueryFundOverSeaStatus.Success;
            }
            else if (status == FundOverseaOrderState.Apply)
            {
                queryFundOverSeaStatus = QueryFundOverSeaStatus.Accept;
            }
            else if (status == FundOverseaOrderState.NotApply || status == FundOverseaOrderState.Fail)
            {
                if (order.FinishSharingStatus == SharingStatus.FINISHED)
                {
                    if (order.RefundExpireTime < DateTime.Now)
                    {
                        queryFundOverSeaStatus = QueryFundOverSeaStatus.CanApply;
                    }
                    else
                    {
                        queryFundOverSeaStatus = QueryFundOverSeaStatus.NotOverRefundPeriod;
                    }
                }
                else if (order.FinishSharingStatus == SharingStatus.None)
                {
                    queryFundOverSeaStatus = QueryFundOverSeaStatus.Locked;
                }
            }
            return queryFundOverSeaStatus;
        }


        /// <summary>
        /// 获取可出境金额
        /// </summary>
        /// <param name="order"></param>
        /// <param name="shareOrders"></param>
        /// <returns></returns>
        private long GetCanOverseaAmount(FundOverseaPayOrder order, List<SharingProfitOrder> shareOrders)
        {
            //if (order.Status == FundOverseaOrderState.Success || order.FinishSharingStatus == SharingStatus.FINISHED)
            //{
            //    return order.CanOverseaAmount;
            //}
            //else
            //{
            //    return order.Amount - shareOrders.Sum(p => p.Amount);
            //}
            return order.OverseaAmount - shareOrders.Sum(p => p.Amount);
        }



        /// <summary>
        /// 查询可出境余额
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<FundOverseaPoolAmountResponse>> GetFundOverseaPoolAmount(FundOverseaPoolAmountRequest request)
        {
            PayResponse<FundOverseaPoolAmountResponse> result = new PayResponse<FundOverseaPoolAmountResponse>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new FundOverseaPoolAmountResponse() { }
            };
            if (!request.Validate())
            {
                result.Code = (int)ResponseCode.InvalidParam;
                result.Message = ResponseCode.InvalidParam.Description();
                return result;
            }

            IFundOverseaProvider provider = ObjectFactory.GetInstance<IFundOverseaProvider>(services, request.PayChannel);
            if (provider == null)
            {
                result.Code = (int)ResponseCode.ChannelNotSupportFund;
                result.Message = ResponseCode.ChannelNotSupportFund.Description();
                return result;
            }

            //获取商户支付账号
            var shopAccount = await _shopAccountRepository.GetAccountByShopId(request.MchId, request.ShopId);
            if (shopAccount == null || shopAccount.PayBusinessStatus != PayBusinessStatus.Normal)
            {
                result.Code = (int)ResponseCode.CurrentShopAccountNotFoundOrComplete;
                result.Message = ResponseCode.CurrentShopAccountNotFoundOrComplete.Description();
                return result;
            }

            //获取电商服务商
            var account = await this.GetPlatfromAccount(request.MallId, request.PayChannel);
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            //查询时间
            string beninTimeStr = "";
            string endTimeStr = "";
            if (request.TimeRangeType == ExportTimeRangeType.CustomizePeriod)
            {
                beninTimeStr = request.BeginTime;
                endTimeStr = request.EndTime;
            }
            else if (request.TimeRangeType == ExportTimeRangeType.WholeMonthPeriod)
            {
                //获取时间
                DateTime acquireTime;
                if (DateTime.TryParse(request.MonthTime, out acquireTime))
                {
                    //获取月份第一天
                    DateTime startTime = new DateTime(acquireTime.Year, acquireTime.Month, 1);
                    //获取本月截止时间
                    DateTime endTime = startTime.AddMonths(1).AddDays(-1);
                    beninTimeStr = startTime.ToString("yyyy-MM-dd");
                    endTimeStr = endTime.ToString("yyyy-MM-dd");
                }
                else
                {
                    result.Code = (int)ResponseCode.ParameterError;
                    result.Message = ResponseCode.ParameterError.Description();
                    return result;
                }
            }

            //取商场收款账号信息
            string mallConfigId = $"{request.MallId}_{(int)ApplyCategories.WxBusiness}";
            var wxNewPayConfig = await _mallShopPayChannelConfigRep.GetAsync(mallConfigId);
            WxPayNewBaseExt wxPayNewExt = BsonSerializer.Deserialize<WxPayNewBaseExt>(wxNewPayConfig.Extend);

            if (wxPayNewExt != null && wxPayNewExt.FundOverSeaEnabled)
            {
                result.Data.FundOverSeaEnabled = true;
                result.Data.RefundPeriod = wxPayNewExt.RefundPeriod;
            }

            //获取出境单
            var fundOverseaOrders = await _fundOverseaPayOrderRep.GetOrdersByMchIdAndPayTime(request.MallId, shopAccount.ID,
                 (int)PayChannel.WxPayNew, beninTimeStr, endTimeStr, null);
            var payOrderids = fundOverseaOrders.Select(p => p.PaymentOrderId).Distinct().ToList();
            List<SharingProfitOrder> shareOrderlist = null;
            List<PaymentOrder> paymentOrderList = null;
            if (payOrderids != null && payOrderids.Count > 0)
            {
                //获取订单分账单
                shareOrderlist = await _sharingProfitOrderRep.GetOrdersByPayOrderIds(payOrderids);
                //获取支付订单表
                paymentOrderList = (await _paymentOrderRepository.GetOrdersByNo(payOrderids)).ToList();
            }
            //启动出境按钮
            if (result.Data.FundOverSeaEnabled)
            {
                //已出境订单
                var departuredOrders = fundOverseaOrders.Where(p => p.Status == FundOverseaOrderState.Success).ToList();
                //可出境订单
                var candDepartOrders = fundOverseaOrders.Where(p => p.FinishSharingStatus == SharingStatus.FINISHED &&
                    p.FinishSharingTime != null && p.RefundExpireTime < DateTime.Now
                    && (p.Status == FundOverseaOrderState.NotApply || p.Status == FundOverseaOrderState.Fail)).ToList();

                //可出境金额
                long canDepartAmount = 0;
                if (candDepartOrders != null && candDepartOrders.Count > 0)
                {
                    foreach (var itemDepartOrder in candDepartOrders)
                    {
                        var payOrder = paymentOrderList.Where(p => p.Id == itemDepartOrder.PaymentOrderId).FirstOrDefault();

                        var shareOrders = shareOrderlist.Where(p => p.PayOrderId == itemDepartOrder.PaymentOrderId && p.ShareStatus == SharingProfitStatus.Finished).ToList();
                        var availableAbroadAmount = GetCanOverseaAmount(itemDepartOrder, shareOrders);
                        if (availableAbroadAmount > 0)
                        {
                            canDepartAmount += availableAbroadAmount;
                        }
                    }
                }
                //未解锁订单
                var lockedOrders = fundOverseaOrders.Where(p => p.FinishSharingStatus == SharingStatus.None
                   && p.Status == FundOverseaOrderState.NotApply).ToList();

                long lockedAmount = 0;

                if (lockedOrders != null && lockedOrders.Count > 0)
                {
                    var lockedPayOrderIds = lockedOrders.Select(p => p.PaymentOrderId).Distinct().ToList();
                    //获取订单分账单
                    var lockedShareOrderlist = shareOrderlist.Where(p => lockedPayOrderIds.Contains(p.PayOrderId)
                   && p.ShareStatus == SharingProfitStatus.Finished).ToList();
                    lockedAmount = lockedOrders.Sum(p => p.OverseaAmount) - lockedShareOrderlist.Sum(p => p.Amount);
                }

                long refundPeriodAmount = 0;
                //退款期限内订单
                var refundPeriodOrders = fundOverseaOrders.Where(p => p.FinishSharingStatus == SharingStatus.FINISHED &&
                    p.FinishSharingTime != null && p.RefundExpireTime > DateTime.Now
                    && p.Status == FundOverseaOrderState.NotApply).ToList();
                if (refundPeriodOrders != null && refundPeriodOrders.Count > 0)
                {
                    var refundPeriodPayOrderIds = refundPeriodOrders.Select(p => p.PaymentOrderId).Distinct().ToList();
                    //获取订单分账单
                    var refundPeriodShareOrderlist = shareOrderlist.Where(p => refundPeriodPayOrderIds.Contains(p.PayOrderId)
                    && p.ShareStatus == SharingProfitStatus.Finished).ToList();

                    refundPeriodAmount = refundPeriodOrders.Sum(p => p.OverseaAmount) - refundPeriodShareOrderlist.Sum(p => p.Amount);
                }
                //已出境金额
                result.Data.OverSeaAmount = departuredOrders.Sum(p => p.OverseaAmount);
                //可出境金额
                result.Data.CanOverSeaAmount = canDepartAmount;
                //不可出境金额
                result.Data.CanNotOverSeaAmount = lockedAmount + refundPeriodAmount;
            }
            return result;
        }



        /// <summary>
        /// 创建临时出境单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<TempFundOverseaBatchResponse>> CreateTempFundOverseaBatch(TempFundOverseaBatchRequest request)
        {
            PayResponse<TempFundOverseaBatchResponse> result = new PayResponse<TempFundOverseaBatchResponse>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new TempFundOverseaBatchResponse() { }
            };
            if (!request.Validate())
            {
                result.Code = (int)ResponseCode.InvalidParam;
                result.Message = ResponseCode.InvalidParam.Description();
                return result;
            }

            var fundOverSeaOrderList = await _fundOverseaPayOrderRep.GetListByIds(request.MallId, request.FundOverseaOrderList.Select(p => p.FundOverseaOrderId).ToList());

            if (fundOverSeaOrderList == null || fundOverSeaOrderList.Count <= 0)
            {
                result.Code = (int)ResponseCode.FundOverseaPayOrderNotFound;
                result.Message = ResponseCode.FundOverseaPayOrderNotFound.Description();
                return result;
            }

            if (fundOverSeaOrderList.Any(p => p.FinishSharingStatus != SharingStatus.FINISHED || p.RefundExpireTime > DateTime.Now))
            {
                result.Code = (int)ResponseCode.OrderStatusChanged;
                result.Message = ResponseCode.OrderStatusChanged.Description();
                return result;
            }

            if (fundOverSeaOrderList.Any(p => p.Status != FundOverseaOrderState.NotApply && p.Status != FundOverseaOrderState.Fail))
            {
                result.Code = (int)ResponseCode.OrderStatusChanged;
                result.Message = ResponseCode.OrderStatusChanged.Description();
                return result;
            }

            //获取商户支付账号
            var shopAccount = await _shopAccountRepository.GetAccountByShopId(request.MchId, request.ShopId);
            if (shopAccount == null || shopAccount.PayBusinessStatus != PayBusinessStatus.Normal)
            {
                result.Code = (int)ResponseCode.ShopAccountIsNotExist;
                result.Message = ResponseCode.ShopAccountIsNotExist.Description();
                return result;
            }

            //取商场收款账号信息
            string mallConfigId = $"{request.MallId}_{(int)ApplyCategories.WxBusiness}";
            var wxNewPayConfig = await _mallShopPayChannelConfigRep.GetAsync(mallConfigId);
            WxPayNewBaseExt wxPayNewExt = BsonSerializer.Deserialize<WxPayNewBaseExt>(wxNewPayConfig.Extend);
            //商场不支持资金出境
            if (wxPayNewExt == null || !wxPayNewExt.FundOverSeaEnabled)
            {
                result.Code = (int)ResponseCode.NotAllowFundOversea;
                result.Message = ResponseCode.NotAllowFundOversea.Description();
                return result;
            }

            if (!wxPayNewExt.ShopIds.Contains(shopAccount.ShopID))
            {
                result.Code = (int)ResponseCode.ShopNotSetFundOversea;
                result.Message = ResponseCode.ShopNotSetFundOversea.Description();
                return result;
            }

            TempFundOverseaOrder tempFundOverseaOrder = new TempFundOverseaOrder()
            {
                MallId = request.MallId,
                CreateTime = DateTime.Now,
                UserId = request.UserId,
                MchId = shopAccount.ID,
                TempFundOverseaOrderState = TempFundOverseaOrderState.NotUse,
                PayChannel = (int)PayChannel.WxPayNew,
                FundOverseaOrderList = new List<FundOverseaOrderEntity>(),
                UpdateTime = DateTime.Now
            };

            fundOverSeaOrderList.ForEach(l =>
            {
                var selectedOrder = request.FundOverseaOrderList.Where(p => p.FundOverseaOrderId == l.ID).FirstOrDefault();
                tempFundOverseaOrder.FundOverseaOrderList.Add(new FundOverseaOrderEntity()
                {
                    FundOverseaOrderId = l.ID,
                    Amount = selectedOrder.Amount
                });
                l.Status = FundOverseaOrderState.Apply;

            });
            await _tempFundOverseaOrderRep.InsertAsync(tempFundOverseaOrder);
            result.Data.TempFundOverseaOrderId = tempFundOverseaOrder.ID;
            return result;
        }

        /// <summary>
        /// 得到临时出境数据
        /// </summary>
        /// <returns></returns>
        public async Task<PayResponse<GetTempFundOverseaResponse>> GetTempFundOverseaOrder(GetTempFundOverseaRequest request)
        {
            PayResponse<GetTempFundOverseaResponse> result = new PayResponse<GetTempFundOverseaResponse>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new GetTempFundOverseaResponse()
                {
                    Remarks = new List<string>() {
                      "确认申请出境后不可撤销，请谨慎核对以上信息",
                      "确认后将提交至微信T+1结算处理，将根据换汇时汇率核算，并且扣除出境手续费，请以境外账户到账金额外准"
                    }
                }
            };

            if (string.IsNullOrEmpty(request.TempFundOverseaOrderId))
            {
                //参数错误
                throw new McPayException(ResponseCode.ParameterError);
            }
            //获取临时出境单
            var tempFundOverseaOrder = await _tempFundOverseaOrderRep.GetAsync(request.TempFundOverseaOrderId);
            if (tempFundOverseaOrder == null)
            {
                //临时出境单不存在
                throw new McPayException(ResponseCode.FundOverseaOrderNotExist);
            }
            if (tempFundOverseaOrder.UserId != request.UserId)
            {
                //非用户订单
                throw new McPayException(ResponseCode.NotUsersOrder);
            }

            //获取商户支付账号
            var shopAccount = await _shopAccountRepository.GetShopAccountById(tempFundOverseaOrder.MchId);
            if (shopAccount == null || shopAccount.PayBusinessStatus != PayBusinessStatus.Normal)
            {
                //商户账号不存在
                throw new McPayException(ResponseCode.ShopAccountIsNotExist);
            }

            //获取支付账号
            string congfigId = $"{shopAccount.ID}_{(int)tempFundOverseaOrder.PayChannel}";
            var mallChannelPayAccountConfig = await _shopChannelPayAccountConfigRep.GetAsync(congfigId);
            if (mallChannelPayAccountConfig == null || string.IsNullOrEmpty(mallChannelPayAccountConfig.MchNum))
            {
                //商户支付账号异常
                throw new McPayException(ResponseCode.ShopPayAccountIsError);
            }
            result.Data.MchNo = mallChannelPayAccountConfig.MchNum;
            result.Data.MallName = GetMallName(tempFundOverseaOrder.MallId);
            result.Data.ShopName = shopAccount.ShopName;
            result.Data.MchId = shopAccount.ID;
            result.Data.MallId = tempFundOverseaOrder.MallId;

            result.Data.TotalAmount = tempFundOverseaOrder.FundOverseaOrderList.Sum(p => p.Amount);
            result.Data.TotalCount = tempFundOverseaOrder.FundOverseaOrderList.Count;

            //获取进件账号配置表
            var shopOverseaConfig = await _overseaShopConfigRepository.GetConfigByMchId(shopAccount.ID);
            if (shopOverseaConfig != null)
            {
                result.Data.PayeeId = shopOverseaConfig.PayeeId;
                result.Data.BusinessName = shopOverseaConfig.OverseaBusinessName;
                result.Data.ForeignCurrencyType = shopOverseaConfig.Currency;
                result.Data.ForeignCurrency = shopOverseaConfig.Currency.ToString();
            }

            return result;
        }

        /// <summary>
        /// 申请资金出境
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<FundOverseaOrderBatchResponse>> CreateFundOverseaOrderBatch(FundOverseaOrderBatchRequest request)
        {
            PayResponse<FundOverseaOrderBatchResponse> result = new PayResponse<FundOverseaOrderBatchResponse>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new FundOverseaOrderBatchResponse()
                {
                    FundOverseaDataList = new List<FundOverseaOrderApplyModel>()
                }
            };

            if (!request.Validate())
            {
                result.Code = (int)ResponseCode.InvalidParam;
                result.Message = ResponseCode.InvalidParam.Description();
                return result;
            }

            //如果未竞争到锁，跳出本次任务
            string distributedLockKey = "CreateFundOverseaOrder-" + request.MallId + "-" + request.ShopId;
            TimeSpan distributedLockTime = new TimeSpan(0, 0, 10);
            using (var lockResult = _cacheService.DistributedLock(distributedLockKey, distributedLockTime))
            {
                if (!lockResult.GetLockResult())
                {
                    //系统繁忙
                    throw new McPayException(ResponseCode.SystemBusy);
                }

                //获取商户支付账号
                var shopAccount = await _shopAccountRepository.GetAccountByShopId(request.MchId, request.ShopId);
                if (shopAccount == null || shopAccount.PayBusinessStatus != PayBusinessStatus.Normal)
                {
                    //商户账号不存在
                    result.Code = (int)ResponseCode.ShopAccountIsNotExist;
                    result.Message = ResponseCode.ShopAccountIsNotExist.Description();
                    return result;
                }
                //获取临时出境单
                var tempFundOverseaOrder = await _tempFundOverseaOrderRep.GetAsync(request.TempFundOverseaOrderId);
                if (tempFundOverseaOrder == null)
                {
                    //临时出境单不存在系统繁忙
                    throw new McPayException(ResponseCode.FundOverseaOrderNotExist);
                }

                if (tempFundOverseaOrder.TempFundOverseaOrderState != TempFundOverseaOrderState.NotUse)
                {
                    //临时出境单不可使用
                    throw new McPayException(ResponseCode.FundOverseaOrderInUse);
                }
                var fundOverseaOrderIdIdList = tempFundOverseaOrder.FundOverseaOrderList.Select(l => l.FundOverseaOrderId).ToList();
                var fundOverseaOrdeList = await _fundOverseaPayOrderRep.GetListByIds(request.MallId, fundOverseaOrderIdIdList);
                if (fundOverseaOrdeList.Count() != fundOverseaOrderIdIdList.Count())
                {
                    throw new McPayException(ResponseCode.FundOverseaOrderDataError);
                }

                if (fundOverseaOrdeList.Any(l => l.Status != FundOverseaOrderState.NotApply && l.Status != FundOverseaOrderState.Fail))
                {
                    throw new McPayException(ResponseCode.OrderStatusChanged);
                }

                var payOrderids = fundOverseaOrdeList.Select(l => l.PaymentOrderId).ToList();
                //获取支付订单表
                var paymentOrderList = (await _paymentOrderRepository.GetOrdersByNo(payOrderids)).ToList();

                var provider = ObjectFactory.GetInstance<IFundOverseaProvider>(services, request.PayChannel);
                if (provider == null)
                {
                    throw new McPayException(ResponseCode.ChannelNotSupportFund);
                }

                //获取进件账号配置表
                var shopOverseaConfig = await _overseaShopConfigRepository.GetConfigByMchId(shopAccount.ID);
                //修改状态
                await _tempFundOverseaOrderRep.UpdateTempState(request.TempFundOverseaOrderId, TempFundOverseaOrderState.Used);

                var FundOverseaOrderApplyList = new List<FundOverseaOrderApplyModel>();
                foreach (var overseaOrder in fundOverseaOrdeList)
                {
                    overseaOrder.SellerInfo = new FundOverseaSellerInfo();
                    overseaOrder.PayeeInfo = new FundOverseaPayeeInfo();
                    overseaOrder.ForeignCurrency = CurrencyType.None;
                    if (shopOverseaConfig != null)
                    {
                        overseaOrder.SellerInfo = new FundOverseaSellerInfo()
                        {
                            OverseaBusinessName = shopOverseaConfig?.OverseaBusinessName,
                            OverseaShopName = shopOverseaConfig?.OverseaShopName,
                            SellerId = overseaOrder?.MchId.ToString()
                        };
                        overseaOrder.PayeeInfo = new FundOverseaPayeeInfo()
                        {
                            PayeeId = shopOverseaConfig?.PayeeId
                        };
                        overseaOrder.ForeignCurrency = shopOverseaConfig.Currency;
                    }
                    ///生成流水
                    var recordId = StringUtils.GenerateId(PayCenterConst.FundOverseaRecordPre, "", _cacheService.IncByKey(PayCenterConst.PayOrderIncKey));
                    //更新状态，这个状态一定要变更成功，如果变更失败，可能会导致用户进行反复出境，造成损失
                    bool modifyResult = await _fundOverseaPayOrderRep.UpdateFundOverseaOrderStatus(overseaOrder, recordId);

                    var payOrder = paymentOrderList.Where(p => p.Id == overseaOrder.PaymentOrderId).FirstOrDefault();
                    var fundOverseaRecord = new FundOverseaRecord()
                    {
                        ID = recordId,
                        FundOverseaOrderId = overseaOrder.ID,
                        PayTarget = overseaOrder.PayTarget,
                        CreateTime = DateTime.Now,
                        FundOverseaOrderNo = overseaOrder.FundOverseaOrderNo,
                        MchId = overseaOrder.MchId,
                        Status = FundOverseaOrderState.Apply,
                        UpdateTime = DateTime.Now,
                        MallId = overseaOrder.MallId,
                        TransactionId = overseaOrder.TransactionId,
                        OrderNo = overseaOrder.OrderNo,
                        PayChannel = overseaOrder.PayChannel,
                        PaymentOrderId = overseaOrder.PaymentOrderId,
                        Amount = overseaOrder.OverseaAmount,
                        ForeignCurrency = overseaOrder.ForeignCurrency,
                        MchNo = payOrder?.SellerId
                    };

                    //创建出境记录
                    await _fundOverseaRecordRep.InsertAsync(fundOverseaRecord);

                    //创建资金出境申请任务
                    await _fundOverseaOrderApplyTaskRep.InsertAsync(new FundOverseaOrderApplyTask()
                    {
                        ID = recordId,
                        CreateTime = DateTime.Now,
                        Interval = 15,
                        NextExeTime = DateTime.Now.AddSeconds(5),
                        MallId = overseaOrder.MallId
                    });

                    var fundOverseaData = new FundOverseaOrderApplyModel()
                    {
                        FundOverseaOrderId = overseaOrder.ID,
                        FundOverseaOrderRecordId = recordId
                    };
                    FundOverseaOrderApplyList.Add(fundOverseaData);
                }
                result.Data.FundOverseaDataList = FundOverseaOrderApplyList;
                result.Data.TempFundOverseaOrderId = request.TempFundOverseaOrderId;
                result.Data.TotalAmount = tempFundOverseaOrder.FundOverseaOrderList.Sum(p => p.Amount);
                result.Data.TotalCount = tempFundOverseaOrder.FundOverseaOrderList.Count;
                return result;
            }
        }

        /// <summary>
        /// 查询资金出境申请记录
        /// </summary>
        /// <returns></returns>
        public async Task<PayResponse<GetFundOverseaRecordListResponse>> GetFundOverseaRecordList(GetFundOverseaRecordListRequest request)

        {
            PayResponse<GetFundOverseaRecordListResponse> result = new PayResponse<GetFundOverseaRecordListResponse>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new GetFundOverseaRecordListResponse()
                {
                    FundOverSeaRecords = new List<FundOverSeaRecordModel>()
                }
            };

            if (!request.Validate())
            {
                result.Code = (int)ResponseCode.InvalidParam;
                result.Message = ResponseCode.InvalidParam.Description();
                return result;
            }

            //获取商户支付账号
            var shopAccount = await _shopAccountRepository.GetAccountByShopId(request.MchId, request.ShopId);
            if (shopAccount == null || shopAccount.PayBusinessStatus != PayBusinessStatus.Normal)
            {
                //商户账号不存在
                result.Code = (int)ResponseCode.ShopAccountIsNotExist;
                result.Message = ResponseCode.ShopAccountIsNotExist.Description();
                return result;
            }

            //查询时间
            string beninTimeStr = "";
            string endTimeStr = "";
            if (request.TimeRangeType == ExportTimeRangeType.CustomizePeriod)
            {
                beninTimeStr = request.BeginTime;
                endTimeStr = request.EndTime;
            }
            else if (request.TimeRangeType == ExportTimeRangeType.WholeMonthPeriod)
            {
                //获取时间
                DateTime acquireTime;
                if (DateTime.TryParse(request.MonthTime, out acquireTime))
                {
                    //获取月份第一天
                    DateTime startTime = new DateTime(acquireTime.Year, acquireTime.Month, 1);
                    //获取本月截止时间
                    DateTime endTime = startTime.AddMonths(1).AddDays(-1);
                    beninTimeStr = startTime.ToString("yyyy-MM-dd");
                    endTimeStr = endTime.ToString("yyyy-MM-dd");
                }
                else
                {
                    result.Code = (int)ResponseCode.ParameterError;
                    result.Message = ResponseCode.ParameterError.Description();
                    return result;
                }
            }

            //获取出境申请记录
            var tupleResult = await _fundOverseaRecordRep.GetRecordListByMchIdAndTime(request.MallId, shopAccount.ID, beninTimeStr, endTimeStr, request.PageIndex, request.PageSize, request.FundOverseaOrderNo, request.Status);


            var recordList = tupleResult.Item1;
            if (recordList != null && recordList.Count > 0)
            {

                //查询应用类型数据
                var idlist = recordList.Select(x => x.PayTarget).Distinct().ToList();
                var appAcountList = await _appAccountRep.GetListByIDListAsync(idlist: idlist);

                foreach (var itemRecord in recordList)
                {
                    var appInfo = appAcountList.Where(p => p.ID == itemRecord.PayTarget).FirstOrDefault();

                    var recordModel = new FundOverSeaRecordModel()
                    {
                        FundOverseaApplyRecordId = itemRecord.ID,
                        ShopId = shopAccount.ShopID,
                        MchId = itemRecord.MchId,
                        Amount = itemRecord.Amount,
                        AppId = itemRecord.PayTarget,
                        AppName = appInfo.Name,
                        CreateTime = itemRecord.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        FailReason = itemRecord.Status == FundOverseaOrderState.Fail ? Util.Const.FundOverseaFailReasonConst.GetChannelFailReasonDescByFailCode(itemRecord?.FailReason, itemRecord.PayChannel, true, itemRecord.Result) : "",
                        Fee = itemRecord.Fee,
                        ForeignAmount = itemRecord.ForeignAmount,
                        ForeignCurrency = (int)itemRecord.ForeignCurrency,
                        Rate = itemRecord.Rate,
                        FundOverseaOrderNo = itemRecord.FundOverseaOrderNo,
                        MallId = itemRecord.MallId,
                        OrderNo = itemRecord.OrderNo,
                        ExchangeRateTime = itemRecord.Status == FundOverseaOrderState.Success ? itemRecord.ExchangeRateTime.ToString("yyyy-MM-dd HH:mm:ss") : "",
                        Status = itemRecord.Status == FundOverseaOrderState.Apply ? FundOverseaOrderState.Accept : itemRecord.Status,
                        StatusDesc = itemRecord.Status == FundOverseaOrderState.Apply ? FundOverseaOrderState.Accept.Description() : itemRecord.Status.Description(),
                        PayOrderId = itemRecord.PaymentOrderId,
                        UpdateTime = itemRecord.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        PayChannel = itemRecord.PayChannel,
                        GoodsName = itemRecord.GoodsName,
                        ChargeBearerType = ChargeBearerType.None,
                        EstimateExchangeRateTime = itemRecord.Status == FundOverseaOrderState.Accept ? itemRecord.EstimateExchangeRateTime.ToString("yyyy-MM-dd HH:mm:ss") : "",
                        ForeignCurrencyConvertRate = Util.Const.CurrencyUnitConvertConst.GetCurrencyConvertRate(itemRecord.ForeignCurrency)
                    };
                    if (!string.IsNullOrEmpty(itemRecord.ChargeMchNo))
                    {
                        recordModel.ChargeBearerType = itemRecord.ChargeMchNo == itemRecord.MchNo ? ChargeBearerType.Shop : ChargeBearerType.Service;
                    }
                    result.Data.FundOverSeaRecords.Add(recordModel);
                }
            }
            result.Data.TotalCount = tupleResult.Item2;
            return result;
        }

        /// <summary>
        /// 查询商户资金出境详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<ShopFundOverseaDetailResult>> ShopFundOverseaDetailQuery(ShopFundOverseaDetailRequest request)
        {
            PayResponse<ShopFundOverseaDetailResult> result = new PayResponse<ShopFundOverseaDetailResult>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new ShopFundOverseaDetailResult()
            };
            if (!request.Validate())
            {
                result.Code = (int)ResponseCode.InvalidParam;
                result.Message = ResponseCode.InvalidParam.Description();
                return result;
            }

            IFundProvider provider = ObjectFactory.GetInstance<IFundProvider>(services,request.PayChannel);
            if (provider == null)
            {
                result.Code = (int)ResponseCode.ChannelNotSupportFund;
                result.Message = ResponseCode.ChannelNotSupportFund.Description();
                return result;
            }

            //先查询当前账户余额
            var balanceResult = await provider.GetShopAccountFundBalance(request.MchId, request.ShopId, request.MallId, request.PayChannel);
            result.Data.AccountBalance = balanceResult.AvailableAmount + balanceResult.PendingAmount;
            result.Data.FreezeAmount = balanceResult.PendingAmount;
            result.Data = new ShopFundOverseaDetailResult()
            {
                AccountBalance = balanceResult.AvailableAmount + balanceResult.PendingAmount,
                FreezeAmount = balanceResult.PendingAmount,
                FundOverseaAmount = balanceResult.FundOverseaAmount,
                RefundPeriodAmount = balanceResult.RefundPeriodAmount
            };
            return result;
        }

        #region 通用方法
        /// <summary>
        /// 获取商场名称
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        private string GetMallName(long mallId)
        {
            string mallName = "";
            try
            {
                var result = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest
                {
                    MallID = mallId
                });

                if (result.Code == 1 && result.Data != null && !string.IsNullOrEmpty(result.Data.MallName))
                {
                    mallName = result.Data.MallName;
                }
            }
            catch { }
            return mallName;
        }


        /// <summary>
        /// 获取平台账号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <param name="platformId"></param>
        /// <returns></returns>
        private async Task<BasePayAccount> GetPlatfromAccount(long mallId, int channel, long platformId = 0)
        {
            return await _platformAccountService.GetPlatfromAccount<BasePayAccount>(mallId, channel, platformId);
        }


        #endregion

    }
}
