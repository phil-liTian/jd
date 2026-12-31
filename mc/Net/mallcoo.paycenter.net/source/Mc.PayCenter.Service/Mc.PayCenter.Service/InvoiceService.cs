using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Cache;
using MongoDB.Bson.Serialization;

namespace Mc.PayCenter.Service
{

    /// <summary>
    /// 开票相关能力接口
    /// </summary>
    [DependencyIoc(typeof(IInvoiceService))]
    public class InvoiceService : IInvoiceService
    {
        protected ISharingProfitOrderRepository _sharingProfitOrderRep;
        private readonly IAppAccountRepository _appAccountRep;
        readonly ICacheService _cacheService;
        protected readonly IShopAccountRepository _shopAccountRepository;

        private readonly IShopMallPayChannelConfigRepository _mallShopPayChannelConfigRep;

        private readonly IInvoiceOrderRepository _invoiceOrderRepository;

        private readonly IInvoiceResultCheckTaskRepository _invoiceResultCheckTaskRep;


        public InvoiceService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _cacheService = ObjectFactory.GetInstance<ICacheService>(_services);
            _appAccountRep = ObjectFactory.GetInstance<IAppAccountRepository>(_services);
            //分账单
            _sharingProfitOrderRep = ObjectFactory.GetInstance<ISharingProfitOrderRepository>(_services);
            _shopAccountRepository = ObjectFactory.GetInstance<IShopAccountRepository>(_services);
            _mallShopPayChannelConfigRep = ObjectFactory.GetInstance<IShopMallPayChannelConfigRepository>(_services);
            _invoiceOrderRepository = ObjectFactory.GetInstance<IInvoiceOrderRepository>(_services);
            _invoiceResultCheckTaskRep = ObjectFactory.GetInstance<IInvoiceResultCheckTaskRepository>(_services);

        }

        /// <summary>
        /// 创建开票单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<CreateInvoiceOrderResult>> CreateInvoiceOrder(CreateInvoiceOrderRequest request)
        {
            PayResponse<CreateInvoiceOrderResult> result = new PayResponse<CreateInvoiceOrderResult>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new CreateInvoiceOrderResult()
            };
            //如果未竞争到锁，跳出本次任务
            string distributedLockKey = "CreateInvoiceOrder-" + request.MallId + "-" + request.ShopId;
            TimeSpan distributedLockTime = new TimeSpan(0, 0, 10);
            using (var lockResult = _cacheService.DistributedLock(distributedLockKey, distributedLockTime))
            {
                if (!lockResult.GetLockResult())
                {
                    throw new McPayException(ResponseCode.Fail);
                }
                //取商场收款账号信息
                string mallConfigId = $"{request.MallId}_{(int)ApplyCategories.WxBusinessCircle}";
                var wxbCirclePayConfig = await _mallShopPayChannelConfigRep.GetAsync(mallConfigId);

                if (wxbCirclePayConfig == null || wxbCirclePayConfig.Enabled == false || wxbCirclePayConfig.Extend == null)
                {
                    result.Code = (int)ResponseCode.MallPayChannelConfigIsNotSet;
                    result.Message = ResponseCode.MallPayChannelConfigIsNotSet.Description();
                    return result;
                }
                WxbCirclePayBaseExt wxbCircleExt = BsonSerializer.Deserialize<WxbCirclePayBaseExt>(wxbCirclePayConfig.Extend);
                if (wxbCircleExt == null || !wxbCircleExt.InvoiceEnabled || wxbCircleExt.RefundPeriod <= 0)
                {
                    result.Code = (int)ResponseCode.InvoiceParameterIsNotExist;
                    result.Message = ResponseCode.InvoiceParameterIsNotExist.Description();
                    return result;
                }

                List<InvoiceOrderStatus> invoiceOrderStatusList = new List<InvoiceOrderStatus>();
                invoiceOrderStatusList.Add(InvoiceOrderStatus.InvoiceSuccess);
                invoiceOrderStatusList.Add(InvoiceOrderStatus.Invoicing);

                //验证在其他账号中是否存在现在绑定的订单号
                var isExist = await _invoiceOrderRepository.IsExistSamePayOrderId(invoiceOrderStatusList, request.PayOrderIdList);
                if (isExist)
                {
                    result.Code = (int)ResponseCode.ParameterError;
                    result.Message = "存在已有的订单号重复开票";
                    return result;
                }
                //获取手续费
                var chargeOrderList = await _sharingProfitOrderRep.GetOrdersByPayOrderIds(request.PayOrderIdList, request.MchId,
                    request.Channel, Enum.SharingProfitStatus.Finished
                    );

                //未解锁
                if (chargeOrderList.Any(p => p.InvoiceStatus == InvoiceStatus.NotInvoiced && p.FinishSharingTime >= DateTime.Now.AddDays(-wxbCircleExt.RefundPeriod)))
                {
                    result.Code = (int)ResponseCode.InvoiceStatusIsError;
                    result.Message = ResponseCode.InvoiceStatusIsError.Description();
                    return result;
                }

                var payOrderIds = chargeOrderList.Select(p => p.PayOrderId).Distinct().ToList();
                if (payOrderIds == null || payOrderIds.Count != request.PayOrderIdList.Count)
                {
                    result.Code = (int)ResponseCode.ParameterError;
                    result.Message = "订单号不匹配";
                    return result;
                }
                //开票金额
                var invociceAmount = chargeOrderList.Sum(p => p.RefundableAmonut);

                if (invociceAmount != request.Amount)
                {
                    result.Code = (int)ResponseCode.ParameterError;
                    result.Message = "统计开票金额有误";
                    return result;
                }

                try
                {
                    //判断开票参数
                    if (wxbCircleExt.InvoiceConfig == null)
                    {
                        result.Code = (int)ResponseCode.InvoiceParameterIsNotExist;
                        result.Message = ResponseCode.InvoiceParameterIsNotExist.Description();
                        return result;
                    }
                    //生成订单ID
                    string invoiceOrderId =
                        StringUtils.GenerateId(PayCenterConst.PayOrderPre, "CI", _cacheService.IncByKey(PayCenterConst.PayOrderIncKey));//8ms

                    var invoiceRequest = new InvoiceCenter.ClientApp.Service.ContractModel.CreateInvoiceOrderRequest()
                    {
                        MallID = request.MallId,
                        BusinessType = InvoiceCenter.Enum.BusinessType.BDCAP,
                        ShopID = request.ShopId,
                        BusinessOrderNo = invoiceOrderId,
                        InvoiceAmount = (int)invociceAmount,
                        OrderList = new List<InvoiceCenter.ClientApp.Service.ContractModel.BusinessOrderModel>(),
                        ProjectList = new List<InvoiceCenter.ClientApp.Service.ContractModel.InvoiceProjectModel>(),
                        ExpireMinutes = 15
                    };

                    foreach (var orderId in payOrderIds)
                    {
                        invoiceRequest.OrderList.Add(new InvoiceCenter.ClientApp.Service.ContractModel.BusinessOrderModel()
                        {
                            PayNo = orderId
                        });
                    }

                    invoiceRequest.ProjectList.Add(new InvoiceCenter.ClientApp.Service.ContractModel.InvoiceProjectModel()
                    {
                        spmc = wxbCircleExt.InvoiceConfig?.GoodsName,
                        spbm2 = wxbCircleExt.InvoiceConfig?.GoodsCode,
                        dw = wxbCircleExt.InvoiceConfig?.Unit,
                        slv = wxbCircleExt.InvoiceConfig.Rate * 0.01,
                        ggxh = wxbCircleExt.InvoiceConfig?.Specs,
                        sl = 1,
                        je = chargeOrderList.Sum(p => p.RefundableAmonut),
                        flbm= wxbCircleExt.InvoiceConfig?.ClassificationCode
                    });
                    var invoiceCreateResult = await Mc.InvoiceCenter.Client.APIClient.GetInstance.CreateInvoiceOrderAsync(invoiceRequest);
                    if (invoiceCreateResult.Code != 1 || invoiceCreateResult.Data == null)
                    {
                        result.Code = (int)ResponseCode.InvoiceFailed;
                        result.Message = string.Format(ResponseCode.InvoiceFailed.Description(), invoiceCreateResult.Message);
                        return result;
                    }

                    if (chargeOrderList != null && chargeOrderList.Count > 0)
                    {
                        foreach (var item in chargeOrderList)
                        {
                            item.InvoiceStatus = InvoiceStatus.Invoicing;
                        }
                        await _sharingProfitOrderRep.UpdateManyAsync(chargeOrderList);
                    }
                    InvoiceOrder invoiceOrder = new InvoiceOrder()
                    {
                        ID = invoiceOrderId,
                        MallId = request.MallId,
                        ShopId = request.ShopId,
                        Amount = request.Amount,
                        Channel = request.Channel,
                        CreateTime = DateTime.Now,
                        InvoiceOrderNo = invoiceCreateResult.Data.InvoiceOrderNo,
                        PayOrderIdList = request.PayOrderIdList,
                        ReturnUrl = invoiceCreateResult.Data.ReturnUrl,
                        Status = InvoiceOrderStatus.Invoicing,
                        UpdateTime = DateTime.Now,
                        MchId = request.MchId
                    };

                    await _invoiceOrderRepository.InsertAsync(invoiceOrder);

                    // 转换成任务
                    InvoiceResultCheckTask invoiceOrderCheckTask = new InvoiceResultCheckTask()
                    {
                        ID = invoiceOrder.ID,
                        Channel = request.Channel,
                        CreateTime = DateTime.Now,
                        Interval = 60,
                        InvoiceOrderNo = invoiceOrder.InvoiceOrderNo,
                        MallId = request.MallId,
                        NextExeTime = DateTime.Now.AddSeconds(60)
                    };
                    await _invoiceResultCheckTaskRep.InsertAsync(invoiceOrderCheckTask);

                    result.Data.InvoiceOrderNo = invoiceCreateResult.Data.InvoiceOrderNo;
                    result.Data.ReturnUrl = invoiceCreateResult.Data.ReturnUrl;
                    result.Data.InvoiceOrderId = invoiceCreateResult.Data.BusinessOrderNo;
                    return result;

                }
                catch (Exception ex)
                {
                    result.Code = (int)ResponseCode.InvoiceFailed;
                    result.Message = string.Format(ResponseCode.InvoiceFailed.Description(), ex.Message);
                    return result;
                }
            }
        }

        /// <summary>
        /// 查询商户开票详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<ShopChargeInfoQueryResult>> ShopInvoiceInfoQuery(ShopChargeInfoRequest request)
        {
            PayResponse<ShopChargeInfoQueryResult> result = new PayResponse<ShopChargeInfoQueryResult>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new ShopChargeInfoQueryResult()
                {
                    ChargeList = new List<ChargeInvoiceDetail>() { }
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
                result.Code = (int)ResponseCode.CurrentShopAccountNotFoundOrComplete;
                result.Message = ResponseCode.CurrentShopAccountNotFoundOrComplete.Description();
                return result;
            }
            //查询时间
            string beninTimeStr = "";
            string endTimeStr = "";
            if (request.TimeRangeType == ExportTimeRangeType.CustomizePeriod || request.TimeRangeType == ExportTimeRangeType.MonthSpan)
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
            string mallConfigId = $"{request.MallId}_{(int)ApplyCategories.WxBusinessCircle}";
            var wxbCirclePayConfig = await _mallShopPayChannelConfigRep.GetAsync(mallConfigId);
            WxbCirclePayBaseExt wxbCircleExt = BsonSerializer.Deserialize<WxbCirclePayBaseExt>(wxbCirclePayConfig.Extend);

            if (wxbCircleExt != null && wxbCircleExt.InvoiceEnabled)
            {
                result.Data.InvoiceEnabled = true;
                result.Data.RefundPeriod = wxbCircleExt.RefundPeriod;
            }
            //获取手续费分账单
            var chargeShareOrders = await _sharingProfitOrderRep.GetOrdersByMchIdAndPayTime(shopAccount.ID, (int)PayChannel.WxBusinessCirclePay, beninTimeStr, endTimeStr, null);

            //启动开票按钮
            if (result.Data.InvoiceEnabled)
            {
                if (chargeShareOrders != null && chargeShareOrders.Count > 0)
                {
                    //待开票
                    var waitInvoiceList = chargeShareOrders.Where(p => p.InvoiceStatus == InvoiceStatus.NotInvoiced && p.FinishSharingTime < DateTime.Now.AddDays(-1 * wxbCircleExt.RefundPeriod)).ToList();
                    //未解锁
                    var lockInvoiceList = chargeShareOrders.Where(p => p.InvoiceStatus == InvoiceStatus.NotInvoiced && p.FinishSharingTime >= DateTime.Now.AddDays(-1 * wxbCircleExt.RefundPeriod)).ToList();
                    //已开票金额
                    var invoicedList = chargeShareOrders.Where(p => p.InvoiceStatus == InvoiceStatus.Invoiced).ToList();

                    //待开锁金额
                    result.Data.LockedAmount = lockInvoiceList.Count > 0 ? lockInvoiceList.Sum(a => a.RefundableAmonut) : 0;
                    //已开票金额
                    result.Data.InvoicedAmount = invoicedList.Count > 0 ? invoicedList.Sum(a => a.RefundableAmonut) : 0;
                    //待开票金额
                    result.Data.WatiInvoicedAmount = waitInvoiceList.Count > 0 ? waitInvoiceList.Sum(a => a.RefundableAmonut) : 0;
                }

                //开票状态
                if (request.Status != QueryInvoiceStatus.None)
                {
                    if (request.Status == QueryInvoiceStatus.CanInvoiced)
                    {
                        chargeShareOrders = chargeShareOrders.Where(p => p.FinishSharingTime < DateTime.Now.AddDays(-1 * wxbCircleExt.RefundPeriod) && p.InvoiceStatus == InvoiceStatus.NotInvoiced).ToList();
                    }
                    else if (request.Status == QueryInvoiceStatus.LockInvoice)
                    {
                        chargeShareOrders = chargeShareOrders.Where(p => p.FinishSharingTime >= DateTime.Now.AddDays(-1 * wxbCircleExt.RefundPeriod) && p.InvoiceStatus == InvoiceStatus.NotInvoiced).ToList();
                    }
                    else
                    {
                        var status = GetInvoiceStatus(request.Status);
                        chargeShareOrders = chargeShareOrders.Where(p => p.InvoiceStatus == status).ToList();
                    }
                }
            }

            if (chargeShareOrders != null && chargeShareOrders.Count > 0)
            {
                //查询应用类型数据
                var idlist = chargeShareOrders.Select(x => x.PayTarget).Distinct().ToList();
                var appAcountList = await _appAccountRep.GetListByIDListAsync(idlist: idlist);
                //遍历分帐单
                foreach (var chargeOrder in chargeShareOrders)
                {
                    var appAcountName = "";
                    var appEntity = appAcountList.Find(x => x.ID == chargeOrder.PayTarget);
                    if (appEntity != null)
                    {
                        appAcountName = appEntity.Name;
                    };

                    var chargeInvoiceDetail = new ChargeInvoiceDetail()
                    {
                        PayOrderId = chargeOrder.PayOrderId,
                        PayTime = chargeOrder.PayTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        AppName = appAcountName,
                        AppId = chargeOrder.PayTarget,
                        Amount = chargeOrder.RefundableAmonut
                    };
                    if (result.Data.InvoiceEnabled)
                    {
                        QueryInvoiceStatus queryInvoiceStatus = GetQueryInvoiceStatus(chargeOrder,
                       wxbCircleExt.RefundPeriod, chargeOrder.InvoiceStatus);
                        chargeInvoiceDetail.Status = queryInvoiceStatus;
                        chargeInvoiceDetail.StatusDesc = queryInvoiceStatus.Description();
                    }
                    result.Data.ChargeList.Add(chargeInvoiceDetail);
                }
            }
            return result;
        }

        /// <summary>
        /// 获取开票状态
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        private InvoiceStatus GetInvoiceStatus(QueryInvoiceStatus status)
        {
            InvoiceStatus invoiceStatus = new InvoiceStatus();
            switch (status)
            {
                case QueryInvoiceStatus.CanInvoiced:
                case QueryInvoiceStatus.LockInvoice:
                    invoiceStatus = InvoiceStatus.NotInvoiced;
                    break;
                case QueryInvoiceStatus.Invoicing:
                    invoiceStatus = InvoiceStatus.Invoicing;
                    break;
                case QueryInvoiceStatus.Invoiced:
                    invoiceStatus = InvoiceStatus.Invoiced;
                    break;
            }
            return invoiceStatus;
        }


        /// <summary>
        /// 获取开票查询状态
        /// </summary>
        /// <param name="order"></param>
        /// <param name="refundPeriod"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        private QueryInvoiceStatus GetQueryInvoiceStatus(SharingProfitOrder order, int refundPeriod, InvoiceStatus status)
        {
            QueryInvoiceStatus queryInvoiceStatus = new QueryInvoiceStatus();

            if (status == InvoiceStatus.Invoicing)
            {
                queryInvoiceStatus = QueryInvoiceStatus.Invoicing;
            }
            else if (status == InvoiceStatus.Invoiced)
            {
                queryInvoiceStatus = QueryInvoiceStatus.Invoiced;
            }
            else
            {
                if (order.FinishSharingTime < DateTime.Now.AddDays(-refundPeriod))
                {
                    queryInvoiceStatus = QueryInvoiceStatus.CanInvoiced;
                }
                else
                {
                    queryInvoiceStatus = QueryInvoiceStatus.LockInvoice;
                }
            }
            return queryInvoiceStatus;
        }


    }
}
