using Mc.CouponCenter.Enum;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.Market.Client.Contract;
using Mc.Market.Client.Contract.Request;
using Mc.PayCenter.Enum.Std;
using Mc.PayCenter.Protocol.Std;
using Mc.Tuan.AllClientService;
using Mc.Tuan.API.ContractModel.Order;
using Mc.Tuan.Code;
using Mc.Tuan.Config;
using Mc.Tuan.Entity;
using Mc.Tuan.Entity.Share;
using Mc.Tuan.Entity.Tuan;
using Mc.Tuan.Enum;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Service.Abstract;
using Mc.Tuan.TaskLib;
using Mc.Tuan.Util;
using Mc.Tuan.Util.Cache;
using Microsoft.Extensions.DependencyInjection;
using Raven.Rpc.IContractModel;
using System.Collections;
using System.Text;

namespace Mc.Tuan.Service
{
    [DependencyIoc(typeof(IOrderPayService))]
    public class OrderPayService : IOrderPayService
    {
        //IMallService _mallService = null;
        ITuanQueryService _tuanQueryService = null;
        ITuanService _tuanService = null;
        IOrderCommonService _orderCommonService = null;
        IOrderRefundService _orderRefundService = null;
        IOrderRepository _orderRepository = null;
        IOrderItemRepository _orderItemRepository = null;
        IOrderGoodsInfoRepository _orderGoodsInfoRepository = null;
        //IPayTypeConfigRepository _payTypeConfigRepository = null;
        ICommonRepository _commonRepository = null;
        IOrderExtendRepository _orderExtendRepository = null;
        Log _log = null;
        TaskCenter _taskCenter = null;
        private IDistributedCache distributedCache = null;

        //HttpClient _apiHttpClient = null;

        ITuanSettingService _tuanSettingService = null;

        string _payResultUrl = null;
        string _httpsPayResultUrl = null;

        IGroupFoundRepository _groupFoundRepository = null;
        IGroupItemRepository _groupItemRepository = null;
        private MallService mallService = new MallService();

        private ClientUserService clientUserService = GlobalAppContext.ServiceProvider.GetRequiredService<ClientUserService>();
        private IUserRiskService userRiskService = GlobalAppContext.ServiceProvider.GetRequiredService<IUserRiskService>();

        ITuanShareDetailRepository _tuanShareDetailRepository = null;

        IGlobalConfigRepository _globalConfigRepository = null;


        ITuanShareOrderRepository _tuanShareOrderRepository = null;


        public OrderPayService()
        {
            _log = new Log("OrderPayService");
            _orderCommonService = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderCommonService>();
            _taskCenter = GlobalAppContext.ServiceProvider.GetRequiredService<TaskCenter>();
            _tuanQueryService = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanQueryService>();
            _tuanService = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanService>();
            _orderRefundService = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderRefundService>();
            _orderRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderRepository>();
            _orderItemRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderItemRepository>();
            _orderGoodsInfoRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderGoodsInfoRepository>();
            //_payTypeConfigRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IPayTypeConfigRepository>();
            _commonRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ICommonRepository>();
            _orderExtendRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderExtendRepository>();

            distributedCache = GlobalAppContext.ServiceProvider.GetRequiredService<IDistributedCache>();
            //_apiHttpClient = new HttpClient();
            //_apiHttpClient.BaseAddress = new Uri(ConfigContainer.SiteDomain_MallcooAPI);
            //_apiHttpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            _taskCenter.OnTaskRun(TaskConstant.PayCallbackTaskKey, OnPayCallbackTask);

            _tuanSettingService = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanSettingService>();
            _payResultUrl = "http:" + ConfigContainer.PayResultUrl;
            _httpsPayResultUrl = "https:" + ConfigContainer.PayResultUrl;

            _groupItemRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IGroupItemRepository>();
            _groupFoundRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IGroupFoundRepository>();
            _taskCenter.OnTaskRun(TaskConstant.EnoughPeopleToFoundGroupTaskKey, OnEnoughPeopleGroupTask);
            _taskCenter.OnTaskRun(TaskConstant.ExpireFoundGroupTaskKey, OnExpireFoundGroupTask);

            _taskCenter.OnTaskRun(TaskConstant.DeductScoreTaskKey, OnDeductScoreTask);
            _taskCenter.OnTaskRun(TaskConstant.GroupResultMessageTaskKey, OnGroupResultMessageTask);

            _taskCenter.OnTaskRun(TaskConstant.OrderShareProfitTaskKey, OnOrderShareProfitTask);
            _tuanShareDetailRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanShareDetailRepository>();
            _tuanShareOrderRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanShareOrderRepository>();

            _taskCenter.OnTaskRun(TaskConstant.CouponAllUseddOrderShareTaskKey, OnCouponAllUsedOrderShareTask);

            _globalConfigRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IGlobalConfigRepository>();

        }



        #region 分账相关

        /// <summary>
        /// 执行券全部使用处理业务
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        private bool OnCouponAllUsedOrderShareTask(TaskRunInfo message)
        {
            if (message.IsExpire())
                return true;

            APIResponseCode code = APIResponseCode.Success;

            code = DoCouponAllUsedProcess(message.InfoId);
            return code == APIResponseCode.Success;
        }

        /// <summary>
        /// 执行券全部使用处理业务
        /// </summary>
        /// <param name="detailId"></param>
        /// <returns></returns>
        APIResponseCode DoCouponAllUsedProcess(string orderId)
        {

            Order order = _orderRepository.GetOrder(orderId);
            if (order == null)
                return APIResponseCode.OrderNotFound;

            //(int)PayChannel.WxBusinessCirclePay)当前支持分账，2025-07-14
            //if (order.PayChannel != (int)PayChannel.WxBusinessCirclePay)
            //    return APIResponseCode.ChannelNotSupportShare;

            var orderItems = _orderCommonService.GetOrderItemsByOrderId(orderId);

            if (orderItems == null || orderItems.Count == 0)
                return APIResponseCode.OrderItemNotFound;

            var orderExtend = _orderExtendRepository.GetByIdSyncPrimary(orderId);

            if (orderExtend == null)
                return APIResponseCode.OrderNotFound;


            //资源Id
            string resourceId = string.Format("tuan_couponallused_{0}", order.ID);
            int lockExpire = 1000;
            using (var lockResult = distributedCache.DistributedLock(resourceId, lockExpire))
            {
                if (!lockResult.GetLockResult())
                {
                    return APIResponseCode.ResourceBusy;
                }

                //获取券分账明细
                var shareDetailList = _tuanShareDetailRepository.GetListByTuanOrderIdSync(order.MallId, order.ID);
                if (!shareDetailList.All(p => p.CouponStatus == TuanCouponUseStatus.Used) || shareDetailList.Any(p => p.ShareStatus == TuanShareStatus.Waiting || p.ShareStatus == TuanShareStatus.CreateFailed))
                {
                    return APIResponseCode.ShareFailed;
                }

                //支付中心抽佣支付账号Id
                long mallCommissionMchId = 0;

                //是否继续执行下一步
                bool isExecuteNextStep = true;

                //如果不存在商场抽佣，则进行完结分账
                bool isExistCommission = shareDetailList.Any(p => p.MallCommissionAmount > 0 && p.MallCommissionRate > 0 && p.VerificationType == CouponVerificationType.ShopVerification
                 && (p.ShareStatus == TuanShareStatus.Success || p.ShareStatus == TuanShareStatus.Sharing));

                //存在商场需要抽佣得
                if (isExistCommission)
                {
                    var shareOrderList = _tuanShareOrderRepository.GetListByTuanOrderIdSync(order.MallId, order.ID);
                    var commissionShareOrder = shareOrderList.Where(p => p.ShareType == TuanShareType.Commission).FirstOrDefault();

                    if (commissionShareOrder == null || commissionShareOrder.ShareStatus == TuanShareStatus.CreateFailed)
                    {
                        //获取团购全局配置
                        var globalConfig = _globalConfigRepository.GetGlobalConfigSync(order.MallId);
                        if (globalConfig != null && globalConfig.SharingConfig != null)
                        {
                            mallCommissionMchId = globalConfig.SharingConfig.MallCommissionMchId;
                        }
                        if (mallCommissionMchId <= 0)
                        {
                            return APIResponseCode.ShareFailed;
                        }

                        long commissionAmount = shareDetailList.Where(p => p.MallCommissionAmount > 0 && p.MallCommissionRate > 0 && p.VerificationType == CouponVerificationType.ShopVerification
                           && (p.ShareStatus == TuanShareStatus.Sharing || p.ShareStatus == TuanShareStatus.Success)).Select(x => x.MallCommissionAmount).Sum();
                        if (commissionAmount > 0)
                        {
                            if (commissionShareOrder == null)
                            {
                                commissionShareOrder = new TuanShareOrder()
                                {
                                    ID = IdBuilder.CreateTuanShareOrderId(order.UserId),
                                    TuanId = order.TuanId,
                                    ShareAmount = commissionAmount,
                                    ShareType = TuanShareType.Commission,
                                    CreateTime = DateTime.Now,
                                    ShopId = 0,
                                    ShareStatus = TuanShareStatus.Waiting,
                                    TuanOrderId = order.ID,
                                    MallId = order.MallId
                                };
                            }
                            AsyncShareOrderRequest request = new AsyncShareOrderRequest()
                            {
                                SharingDataExtend = new AsyncSharingDataExtend() { },
                                PayTarget = (int)Mc.PayCenter.Enum.Std.PayApp.Tuan
                            };
                            request.MallId = order.MallId;
                            request.OrderNo = order.ID;

                            request.MchId = mallCommissionMchId;

                            request.SharingDataExtend.SharingData = new List<SharingData>();


                            request.SharingDataExtend.SharingData.Add(new SharingData()
                            {
                                Amount = Convert.ToDecimal(commissionAmount * 0.01),
                                Type = PayCenter.Enum.Std.ProfitShareType.Commission,
                                Description = ProfitShareType.Commission.GetDesc() ?? "商场抽佣",
                                MchId = mallCommissionMchId,
                                ShopId = 0,
                                ShareOrderNo = commissionShareOrder.ID
                            });
                            //创建分帐单
                            var res = PayCenter.Client.PayService.Instance.AsyncCreateShareOrder(request);
                            if (res.Code == 1 && res.Data != null && res.Data.IsSuccess && res.Data.ShareOrderList != null && res.Data.ShareOrderList.Count > 0)
                            {
                                string payShareOrderId = res.Data.ShareOrderList.FirstOrDefault(p => p.OrderNo == commissionShareOrder.ID)?.PayShareOrderId ?? "";
                                commissionShareOrder.PayShareOrderId = payShareOrderId;
                                commissionShareOrder.UpdateTime = DateTime.Now;
                                commissionShareOrder.ShareStatus = TuanShareStatus.Sharing;
                                _tuanShareOrderRepository.InsertOrUpdateSync(commissionShareOrder, true);
                            }
                            else
                            {
                                commissionShareOrder.ErrMsg = $"{res.Code}:{res.Message}";
                                commissionShareOrder.ShareStatus = TuanShareStatus.CreateFailed;
                                commissionShareOrder.UpdateTime = DateTime.Now;
                                isExecuteNextStep = false;
                                _tuanShareOrderRepository.InsertOrUpdateSync(commissionShareOrder, true);
                            }
                        }
                    }
               
                }
                if (isExecuteNextStep)
                {
                    if (orderExtend.EnableShareProfit && orderExtend.FreezeStatus != FundFreezeStatus.UnFreezing && orderExtend.FreezeStatus != FundFreezeStatus.UnFreezed)
                    {
                        string tuanFinishShareOrderId = IdBuilder.CreateTuanFinishShareOrderId(order.UserId);
                        var finishRequest = new SharingFinishOrderRequest()
                        {

                            MallId = order.MallId,
                            OrderNo = order.ID,
                            SharingOrderNo = tuanFinishShareOrderId,
                            Description = "团购解冻",
                            PayTarget = (int)Mc.PayCenter.Enum.Std.PayApp.Tuan
                        };
                        //调用完结分账接口
                        var resFinish = PayCenter.Client.PayService.Instance.SharingFinishOrder(finishRequest);

                        if (resFinish.Code == 1 && resFinish.Data != null && !string.IsNullOrEmpty(resFinish.Data.PayFinishSharingOrderId))
                        {
                            orderExtend.PayFinishShareOrderId = resFinish.Data.PayFinishSharingOrderId;
                            orderExtend.FreezeStatus = FundFreezeStatus.UnFreezing;
                            orderExtend.TuanFinishShareOrderId = tuanFinishShareOrderId;
                            _orderCommonService.UpdateUnFreezeInfo(orderExtend);
                            return APIResponseCode.Success;
                        }
                        else
                        {
                            orderExtend.TuanFinishShareOrderId = tuanFinishShareOrderId;
                            _orderCommonService.UpdateUnFreezeInfo(orderExtend);
                            return APIResponseCode.ShareFailed;
                        }
                    }
                    else
                    {
                        return APIResponseCode.Success;
                    }
                }
                return APIResponseCode.ShareFailed;
            }
        }



        /// <summary>
        /// 订单分账任务
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        private bool OnOrderShareProfitTask(TaskRunInfo message)
        {
            if (message.IsExpire())
                return true;

            APIResponseCode code = APIResponseCode.Success;

            code = DoOrderShareProfit(message.InfoId);
            return code == APIResponseCode.Success;
        }

        /// <summary>
        /// 执行订单分账
        /// </summary>
        /// <param name="detailId"></param>
        /// <returns></returns>
        APIResponseCode DoOrderShareProfit(string detailId)
        {

            //获取券分账明细
            var shareDetail = _tuanShareDetailRepository.GetByIdSync(detailId);

            if (shareDetail == null)
            {
                return APIResponseCode.Success;
            }

            if (shareDetail.ShareStatus == TuanShareStatus.Success || shareDetail.ShareStatus== TuanShareStatus.Sharing)
            {
                return APIResponseCode.Success;
            }
            //资源Id
            string resourceId = string.Format("tuan_ordershareprofit_{0}", shareDetail.ID);
            int lockExpire = 1000;
            using (var lockResult = distributedCache.DistributedLock(resourceId, lockExpire))
            {

                if (!lockResult.GetLockResult())
                {
                    return APIResponseCode.ResourceBusy;
                }

                //获取订单项下所有得卡券
                var orderItemCoupons = CouponService.GetCouponListSync(shareDetail.MallId, shareDetail.UserId, shareDetail.TuanOrderItemId);

                var currentCouponInfo = orderItemCoupons.Where(p => p.CouponID == shareDetail.CouponId).FirstOrDefault();

                //本张券已经被最终核销
                bool isUsed = orderItemCoupons.Any(p => p.UseState == UseCouponState.Used && shareDetail.CouponId == p.CouponID);

                if (isUsed)
                {
                    if (string.IsNullOrEmpty(shareDetail.TuanShareOrderId))
                    {
                        shareDetail.TuanShareOrderId = IdBuilder.CreateTuanShareOrderId(shareDetail.UserId);
                    }

                    AsyncShareOrderRequest request = new AsyncShareOrderRequest()
                    {
                        SharingDataExtend = new AsyncSharingDataExtend() { },
                        PayTarget = (int)Mc.PayCenter.Enum.Std.PayApp.Tuan
                    };
                    request.MallId = shareDetail.MallId;
                    request.OrderNo = shareDetail.TuanOrderId;
                    request.ShopId = shareDetail.ShopId;
                    if (shareDetail.VerificationType == CouponVerificationType.MallVerification)
                    {
                        request.MchId = shareDetail.MallCommissionMchId;
                    }

                    request.SharingDataExtend.SharingData = new List<SharingData>();

                    request.SharingDataExtend.SharingData.Add(new SharingData()
                    {
                        Amount = Convert.ToDecimal(shareDetail.ShareAmount * 0.01),
                        Type = PayCenter.Enum.Std.ProfitShareType.ShopPayment,
                        Description = ProfitShareType.ShopPayment.GetDesc() ?? "商户收款",
                        MchId = shareDetail.VerificationType == CouponVerificationType.MallVerification ? shareDetail.MallCommissionMchId : 0,
                        ShopId = shareDetail.ShopId,
                        ShareOrderNo = shareDetail.TuanShareOrderId
                    });

                    TuanShareOrder tuanShareOrder = new TuanShareOrder()
                    {

                        MallId = shareDetail.MallId,
                        TuanId = shareDetail.TuanId,
                        ShareAmount = shareDetail.ShareAmount,
                        ShareType = shareDetail.VerificationType == CouponVerificationType.ShopVerification ? TuanShareType.ShopPayment : TuanShareType.MallPayment,
                        ID = shareDetail.TuanShareOrderId,
                        CreateTime = DateTime.Now,
                        UpdateTime = DateTime.Now,
                        PayOrderId = shareDetail.PayOrderId,
                        ShopId = shareDetail.ShopId,
                        ShareStatus = shareDetail.ShareStatus,
                        TuanOrderId = shareDetail.TuanOrderId,

                    };

                    var res = PayCenter.Client.PayService.Instance.AsyncCreateShareOrder(request);
                    if (res.Code == 1 && res.Data != null && res.Data.IsSuccess && res.Data.ShareOrderList != null && res.Data.ShareOrderList.Count > 0)
                    {
                        string payShareOrderId = res.Data.ShareOrderList.FirstOrDefault(p => p.OrderNo == shareDetail.TuanShareOrderId)?.PayShareOrderId ?? "";
                        shareDetail.PayShareOrderId = payShareOrderId;
                        tuanShareOrder.PayShareOrderId = payShareOrderId;
                        shareDetail.ShareStatus = TuanShareStatus.Sharing;
                        tuanShareOrder.ShareStatus = TuanShareStatus.Sharing;
                        _tuanShareDetailRepository.InsertOrUpdateSync(shareDetail);
                        _tuanShareOrderRepository.InsertOrUpdateSync(tuanShareOrder, true);

                        return APIResponseCode.Success;
                    }
                    else
                    {
                        tuanShareOrder.ErrMsg = res.Message;
                        tuanShareOrder.ShareStatus = TuanShareStatus.CreateFailed;
                        _tuanShareDetailRepository.InsertOrUpdateSync(shareDetail);
                        _tuanShareOrderRepository.InsertOrUpdateSync(tuanShareOrder, true);

                        return APIResponseCode.ShareFailed;
                    }
                }
                else
                {
                    shareDetail.CouponStatus = GetTuanCouponUseStatus(currentCouponInfo.UseState);
                    shareDetail.UpdateTime = DateTime.Now;
                    _tuanShareDetailRepository.InsertOrUpdateSync(shareDetail);
                }
                return APIResponseCode.Success;
            }
        }

        #endregion



        ///// <summary>
        ///// 获取支付方式
        ///// </summary>
        ///// <param name="mid">商场id</param>
        ///// <param name="sid">商户id</param>
        ///// <param name="datasource"></param>
        ///// <returns>m|接口访问结果,d|支付方式列表[{pt|支付方式(2:支付宝,5:银联,8:微信公众平台,9:微信开放平台,10:支付宝wap,11:银联控件,99:会员积分),pn|支付方式名称}]</returns>
        //public async Task<PayTypeResponse> GetPayType(long mid, long sid = 0, DataSource datasource = DataSource.Web)
        //{
        //    Mall.GeneralEntity.Pay.PayTarget pt = Mall.GeneralEntity.Pay.PayTarget.Groupon;
        //    List<PayTypeModel> payList = new List<PayTypeModel>();
        //    var paytypeConfig = await _payTypeConfigRepository.GetByMallID(mid);
        //    //猫酷支付方式配置
        //    //var mallCooPaytypeConfig = await _payTypeConfigRepository.GetByMallID(1);
        //    var payTypeList = paytypeConfig != null ? paytypeConfig.PayTargetPayTypeList.FirstOrDefault(p => p.PayTarget == pt) : null;
        //    //if (payTypeList == null)
        //    //{
        //    //    payTypeList = mallCooPaytypeConfig.PayTargetPayTypeList.FirstOrDefault(p => p.PayTarget == pt);
        //    //}
        //    if (payTypeList != null)
        //    {
        //        if (payTypeList.WebPayTypeList != null && payTypeList.WebPayTypeList.Count > 0)
        //        {
        //            foreach (PayType type in payTypeList.WebPayTypeList)
        //            {

        //                PayTypeModel payModel = new PayTypeModel()
        //                {
        //                    PayType = type,
        //                    PayTypeName = DataDict.PayTypeDict[type]
        //                };
        //                payList.Add(payModel);
        //            }
        //        }
        //        if (datasource == DataSource.Android || datasource == DataSource.IOS)
        //        {
        //            if (payTypeList.AppPayTypeList != null && payTypeList.AppPayTypeList.Count > 0)
        //            {
        //                foreach (PayType type in payTypeList.AppPayTypeList)
        //                {
        //                    PayTypeModel payModel = new PayTypeModel()
        //                    {
        //                        PayType = type,
        //                        PayTypeName = DataDict.PayTypeDict[type]
        //                    };
        //                    payList.Add(payModel);
        //                }
        //            }
        //        }
        //    }
        //    PayTypeResponse response = new PayTypeResponse();
        //    response.Data = payList;
        //    return response;
        //}
        /// <summary>
        /// 创建订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<OrderDetailDto, int>> CreateOrderAsync(CreateRequest request, List<KeyValuePair<string, DateTime>> eventTimes = null)
        {
            if (request.Channel <= 0)
                return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.ChannelEmpty);
            return await CreateOrderInternalAsync(request, eventTimes);
        }
        /// <summary>
        /// 创建支付中心订单
        /// </summary>
        /// <param name="request"></param>
        /// <param name="eventTimes"></param>
        /// <returns></returns>
        public async Task<ResponseModel<OrderDetailDto, int>> CreateOrderForPayCenterAsync(CreateRequest request, List<KeyValuePair<string, DateTime>> eventTimes = null, string orderIp = "")
        {
            var result = await CreateOrderInternalAsync(request, eventTimes, OnCreateOrderAsync,orderIp:orderIp);
            return result;
        }

        /// <summary>
        /// 支付成功回调
        /// </summary>
        /// <param name="channel"></param>
        /// <param name="orderId"></param>
        /// <param name="payNumber"></param>
        /// <param name="fee"></param>
        /// <param name="payTime"></param>
        /// <returns></returns>
        public async Task<ResponseModel<int>> PaySuccessCallback(int channel, string orderId, string payNumber, decimal fee, DateTime payTime)
        {
            _log.Info("PaySuccessCallback called, channel:{0}, orderId:{1}, payNumber:{2}, fee:{3}, payTime:{4}", channel, orderId, payNumber, fee, payTime);
            var res = CheckPayCallbackArg(channel, orderId, payNumber, fee, payTime);
            if (res != null)
                return res;
            int tried = 0;
            bool success = false;
            do
            {
                tried++;
                success = await AddPayCallbackTaskAsync(channel, orderId, payNumber, fee, payTime);
                _log.Info("PaySuccessCallback add task:{5}, channel:{0}, orderId:{1}, payNumber:{2}, fee:{3}, payTime:{4}", channel, orderId, payNumber, fee, payTime, success);
                if (tried > 2)
                    break;
                if (!success)
                    Thread.Sleep(100);
            }
            while (!success);
            if (success)
                return ResponseBuilder.Create(APIResponseCode.Success);
            return OnPayCallback(channel, orderId, payNumber, fee, payTime);
        }

        public ResponseModel<int> PaySuccessCallbackForPayCenter(int channel, string orderId, string payNumber, decimal fee, DateTime payTime)
        {
            return OnPayCallback(channel, orderId, payNumber, fee, payTime);
        }

        ///// <summary>
        ///// 获取支付票据
        ///// </summary>
        ///// <param name="orderId"></param>
        ///// <param name="mallId"></param>
        ///// <param name="userId"></param>
        ///// <returns></returns>
        //public async Task<PayResponse> GetPayTokenAsync(PayRequest request)
        //{
        //    #region 参数校验
        //    if (string.IsNullOrEmpty(request.OrderId))
        //        return ResponseBuilder.CreateCustomResponse<PayResponse>(APIResponseCode.OrderIdEmpty);
        //    if (request.MallId <= 0)
        //        return ResponseBuilder.CreateCustomResponse<PayResponse>(APIResponseCode.MallIdEmpty);
        //    if (request.UserId <= 0)
        //        return ResponseBuilder.CreateCustomResponse<PayResponse>(APIResponseCode.UserIdEmpty);
        //    #endregion
        //    #region 订单校验
        //    Order order = await _orderRepository.GetOrderAsync(request.OrderId);
        //    if (order == null)
        //        return ResponseBuilder.CreateCustomResponse<PayResponse>(APIResponseCode.OrderNotFound);
        //    if (order.MallId != request.MallId)
        //        return ResponseBuilder.CreateCustomResponse<PayResponse>(APIResponseCode.ErrorMall);
        //    if (order.UserId != request.UserId)
        //        return ResponseBuilder.CreateCustomResponse<PayResponse>(APIResponseCode.UserIdError);
        //    if (order.OrderStatus != OrderStatus.Created)
        //        return ResponseBuilder.CreateCustomResponse<PayResponse>(APIResponseCode.OrderCannotPay);
        //    if (order.DataSource != request.datasource)
        //    {
        //        //判断订单是否可在新数据源中支付
        //        var code = CanOrderPayInNewDatasource(order, request);
        //        if (code != APIResponseCode.Success)
        //            return ResponseBuilder.CreateCustomResponse<PayResponse>(code);
        //    }
        //    #endregion
        //    string rawStr = string.Format("mid={0}&m={1}&orderno={2}&totalamount={3}{4}", request.MallId, request.UserId, order.ID, order.PayCash, "*&^%%^uhgfg7645FGJH745F$%&^");
        //    string sign = Mc.Util.EncryptHelper.MD5EncryptTo32(rawStr).ToUpper();

        //    string requestUrl = string.Format("{0}/SPTuan/Pay/GetPayTokenV2?pt={1}&curl={2}&murl={3}&_s={4}&_at=1&_pv=&_mc=&mid={5}&orderId={6}&orderNo={7}&createTime={8}&openid={9}&totalAmount={10}&m={11}&md5Str={12}&body={13}", ConfigContainer.SiteDomain_MallcooAPI, order.PayChannel, System.Web.HttpUtility.UrlEncode(request.SuccessCallbackUrl), System.Web.HttpUtility.UrlEncode(request.FailCallbackUrl),
        //           request.datasource, order.MallId, IdBuilder.GetOrderLongId(order.ID), order.ID, order.CreateTime, request.OpenId, order.PayCash, order.UserId, sign,
        //           System.Web.HttpUtility.UrlEncode($"com:Mallcoo,app:团购,tid:{order.TuanId},tname:{order.TuanName}"));
        //    _log.Info("GetPayToken url {0}", requestUrl);
        //    string result = "";
        //    using (HttpResponseMessage response1 = _apiHttpClient.GetAsync(requestUrl).Result)
        //    {
        //        result = response1.Content.ReadAsStringAsync().Result;
        //    }

        //    if (!string.IsNullOrEmpty(result))
        //    {
        //        _log.Info("GetPayToken result {0}", result);
        //        PayResponse response = Newtonsoft.Json.JsonConvert.DeserializeObject<PayResponse>(result);
        //        return response;
        //    }
        //    return ResponseBuilder.CreateCustomResponse<PayResponse>(APIResponseCode.MallAPIResponseEmpty);
        //}

        /// <summary>
        /// 创建支付中心支付单，创建订单时可能创建支付单失败
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<int>> CreatePayOrderAsync(CreatePayOrderRequest request)
        {
            try
            {
                if (request == null || string.IsNullOrEmpty(request.Id))
                    return ResponseBuilder.Create(APIResponseCode.OrderIdEmpty);
                Order order = await _orderRepository.GetOrderAsync(request.Id);
                if (order == null)
                    return ResponseBuilder.Create(APIResponseCode.OrderNotFound);
                if (order.PayOrderCreated)
                    return ResponseBuilder.Create(APIResponseCode.Success);

                //获取全局配置
                var globalconfig = await _tuanQueryService.GetGlobalConfig(request.MallId);
                var res = await CreatePayOrderInternalAsync(order, globalconfig, request.SSL);
                if (res.Code != (int)APIResponseCode.Success)
                    return res;
                OrderItemLog log = new OrderItemLog(order);
                log.Content = "CreatePayOrder";
                order.PayOrderCreated = true;
                bool success = await UpdateOrderAsync(order, log);
                if (success)
                    return res;
                else
                    return ResponseBuilder.Create(APIResponseCode.DBError);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return ResponseBuilder.Create(APIResponseCode.Error);
            }
        }

        async Task<ResponseModel<OrderDetailDto, int>> CreateOrderInternalAsync(CreateRequest request, List<KeyValuePair<string, DateTime>> eventTimes = null, Func<Order, GlobalConfig, CreateRequest, Task> onCreateAsync = null, string orderIp = "")
        {
            try
            {
                #region 参数校验

                if (request.TuanId <= 0)
                    return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.TuanIdEmpty);
                if (request.MallId <= 0)
                    return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.MallIdEmpty);
                if (request.UserId <= 0)
                    return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.UserIdEmpty);
                if (request.Count <= 0)
                    return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.BuyCountEmpty);
                //todo config count
                if (request.Count > 99999)
                    return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.BuyCountTooLarge);
                if (request.TuanPrice <= 0)
                    return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.TuanPriceEmpty);
                if (request.TuanVersion < 0)
                    return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.TuanVersionError);
                #endregion

                #region 检查团购
                if (eventTimes != null)
                    eventTimes.Add(new KeyValuePair<string, DateTime>("GetTuanAndGoods", DateTime.Now));
                var tuan = await _tuanQueryService.GetTuanAsync(request.TuanId);
                //这边获取营销活动数据，并且覆盖团购数据
                tuan = await _tuanQueryService.GetActivityDetail(tuan);

                var msgTitle = string.IsNullOrEmpty(tuan.BuyerMessageTitle) ? "买家留言" : tuan.BuyerMessageTitle;
                APIResponseCode code = APIResponseCode.Success;
                if (!CheckTuanForPay(tuan, out code))
                    return ResponseBuilder.Create<OrderDetailDto>(code);

                //获取全局配置
                var globalconfig = await _tuanQueryService.GetGlobalConfig(request.MallId);

                //支持分账
                if (globalconfig.SharingConfig != null && globalconfig.SharingConfig.EnableShareProfit && tuan.EnableShareProfit.HasValue && tuan.EnableShareProfit == true && !request.IsSupportShareProfit)
                {
                    return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.NeedTheNewestVersion);
                }
                //是否展示买家留言
                bool isOpenBuyerMsg = true;
                if (globalconfig != null && globalconfig.IsOpenBuyerMsg.HasValue && globalconfig.IsOpenBuyerMsg == false)
                {
                    isOpenBuyerMsg = false;
                }

                if (isOpenBuyerMsg && tuan.BuyerMessageRequired && string.IsNullOrWhiteSpace(request.BuyerMessage))
                    return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.BuyerMsgEmpty, msgTitle);
                if (request.BuyerMessage?.Length > 2000)
                    return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.BuyerMsgOutOfLength, msgTitle);

                if (tuan.Version != request.TuanVersion)
                    return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.TuanVersionChanged);
                if (tuan.MallId != request.MallId)
                    return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.ErrorMall);


                #endregion

                #region 检查个人

                //是否开启限购
                if (tuan.BuyLimitParams != null && (tuan.BuyLimitParams.GeneralBuyLimit > 0 || tuan.BuyLimitParams.DayBuyLimit > 0 || tuan.BuyLimitParams.WeekBuyLimit > 0 || tuan.BuyLimitParams.MonthBuyLimit > 0 || tuan.BuyLimitParams.SingleBuyLimit > 0))
                {
                    var buyLimitDto = await _tuanService.GetTuanUserBuyLimitAsync(tuan, request.UserId);

                    if (buyLimitDto != null && (buyLimitDto.BuyableQuantity <= 0 || buyLimitDto.BuyableQuantity < request.Count))
                    {
                        return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.BuyLimit);
                    }
                }

                //起购数量
                if (request.Count < tuan.BuyMinLimit)
                {
                    return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.BuyMinLimit, tuan.BuyMinLimit);
                }
                //积分抵扣
                if (request.IsUseScroe && request.UsedScore > 0 && !tuan.IsAllowScoreDeduct)
                {
                    return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.MarketNotAllowMixPay);
                }
                if (tuan.Type == TuanType.Group && request.IsGroupOrder)
                {
                    //开团并且设置了拼主价
                    if (request.GroupId <= 0 && tuan.GroupMasterPrice > 0)
                    {
                        if (tuan.GroupMasterPrice != request.TuanPrice)
                            return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.GroupVersionIsTooLow);
                    }
                    else
                    {
                        if (tuan.GroupPrice != request.TuanPrice)
                            return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.GroupPriceChanged);
                    }
                }
                else
                {

                    //校验会员优惠价格
                    if (tuan.IsOpenMemberLevelDiscount)
                    {
                        if (tuan.PaidMemberCardDiscount != null && tuan.PaidMemberCardDiscount.Count > 0 && request.PaidMemberCardLevelId > 0)
                        {
                            var paidMemberCardDiscount = tuan.PaidMemberCardDiscount.Where(t => t.Id == request.PaidMemberCardLevelId).FirstOrDefault();
                            if (paidMemberCardDiscount != null && paidMemberCardDiscount.Price != request.TuanPrice)
                            {
                                return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.TuanPriceChanged);
                            }
                        }
                        if (tuan.MallCardDiscount != null && tuan.MallCardDiscount.Count > 0 && request.MemberCardLevelId > 0)
                        {
                            var memberCardDiscount = tuan.MallCardDiscount.Where(t => t.Id == request.MemberCardLevelId).FirstOrDefault();
                            if (memberCardDiscount != null && memberCardDiscount.Price != request.TuanPrice)
                            {
                                return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.TuanPriceChanged);
                            }
                        }
                    }
                    else
                    {
                        if (tuan.Price != request.TuanPrice)
                        {
                            return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.TuanPriceChanged);
                        }
                    }
                }

                //验证是否进入黑名单
                if (userRiskService.CheckUserRisk(request.MallId, request.UserId, UserRiskLevel.Four))
                {
                    return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.UserRiskReach);
                }

                #endregion

                string resourceId = string.Empty;
                resourceId = string.Format("CreateOrder_{0}_{1}", request.MallId, request.UserId);
                int expire = request.Count > 10 ? request.Count * 100 : 1000;//锁过期时间

                if (request.GroupId > 0)
                {
                    using (var lockResult = distributedCache.DistributedLock(resourceId, expire))
                    {
                        if (!lockResult.GetLockResult())
                            return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.ResourceBusy);
                        var groupResourceId = string.Format("CheckGroupOrder_{0}_{1}_{2}", request.MallId, request.TuanId, request.GroupId);
                        using (var lockGroupItem = distributedCache.DistributedLock(groupResourceId, expire))
                        {
                            if (!lockGroupItem.GetLockResult())
                                return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.ResourceBusy);
                            return await CreateTuanOrderAsync(tuan, request, globalconfig, eventTimes, onCreateAsync,orderIp:orderIp);
                        }
                    }
                }
                else
                {
                    using (var lockResult = distributedCache.DistributedLock(resourceId, 20000))
                    {
                        if (!lockResult.GetLockResult())
                            return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.ResourceBusy);
                        return await CreateTuanOrderAsync(tuan, request, globalconfig, eventTimes, onCreateAsync,orderIp:orderIp);
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.DBError);
            }

        }

        /// <summary>
        /// 创建团购订单
        /// </summary>
        /// <param name="tuan"></param>
        /// <param name="request"></param>
        /// <param name="eventTimes"></param>
        /// <param name="onCreateAsync"></param>
        /// <returns></returns>
        private async Task<ResponseModel<OrderDetailDto, int>> CreateTuanOrderAsync(TuanOffer tuan, CreateRequest request, GlobalConfig globalConfig, List<KeyValuePair<string, DateTime>> eventTimes = null, Func<Order, GlobalConfig, CreateRequest, Task> onCreateAsync = null,string orderIp="")
        {
            string orderId = null;
            bool activityOrderCreated = false;
            //生成订单
            Order order = new Order();
            order.UserId = request.UserId;
            orderId = IdBuilder.CreateOrderId(order);


            bool stockDecred = false;
            bool buyLimitDecred = false;
            bool createOrderSuccess = false;
            bool createGroupOrderSuccess = false;
            long activityId = 0;
            //扣减库存
            int deductStock = 0;
            //是否使用混合支付
            bool isUseMixedPay = false;
            //是否使用会员优惠
            bool isUseMemberCardDiscount = false;
            List<long> applyActivityInfoIds = null;//参与的营销活动列表
            long MarketingOrderId = 0;//营销活动订单号

            //周期性购买次数
            bool cyclicBuyLimitDecred = false;
            BuyLimitType buyLimitType = BuyLimitType.None;
            bool IsGroupOrder = false;
            if (tuan.Type == TuanType.Group && request.IsGroupOrder)
            {
                IsGroupOrder = true;
            }
            //使用混合支付
            if (tuan.IsAllowScoreDeduct && request.IsUseScroe && request.UsedScore > 0)
            {
                isUseMixedPay = true;
            }

            if (tuan.IsOpenMemberLevelDiscount && (tuan.PaidMemberCardDiscount != null && tuan.PaidMemberCardDiscount.Count > 0 || tuan.MallCardDiscount != null
                && tuan.MallCardDiscount.Count > 0) && (request.MemberCardLevelId > 0 || request.PaidMemberCardLevelId > 0))
            {
                isUseMemberCardDiscount = true;
            }

            try
            {

                #region 拼团逻辑

                GroupFound groupFoundInfo = new GroupFound();
                //拼团处理逻辑
                if (IsGroupOrder)
                {
                    //最大可够买库存
                    int canBuyMaxStock = 0;
                    //发起拼单，则扣减库存为购买数量+成团人数
                    if (request.GroupId <= 0)
                    {
                        //剩余库存数>=成团人数
                        if (tuan.Stock < tuan.GroupPeopleNumber)
                        {
                            return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.StockNotEnough);
                        }
                        //最大购买数
                        canBuyMaxStock = tuan.Stock - tuan.GroupPeopleNumber + 1;
                        //扣减库存
                        deductStock = request.Count + tuan.GroupPeopleNumber - 1;
                        if (canBuyMaxStock < request.Count)
                        {
                            var errRes = ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.TuanStockNotEnough);
                            errRes.Message = string.Format("{0}，还剩{1}个", errRes.Message, canBuyMaxStock);
                            return errRes;
                        }
                    }
                    //参加拼团
                    else
                    {
                        //获取拼团信息
                        groupFoundInfo = await _tuanQueryService.GetGroupFoundInfo(request.MallId, tuan.ID, request.GroupId);

                        if (groupFoundInfo == null)
                        {
                            return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.GroupIsNotExist);
                        }
                        //拼团已结束
                        if (groupFoundInfo != null && (groupFoundInfo.GroupStatus != GroupStatus.Spelling || groupFoundInfo.ExpireTime <= DateTime.Now))
                        {
                            return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.GroupIsOver);
                        }
                        //获取用户是否已经参加该拼团
                        var groupItem = await _tuanQueryService.GetUserGroupItemByGroupId(request.MallId, request.TuanId, request.GroupId, request.UserId);
                        if (groupItem != null)
                        {
                            return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.RepeatJoinGroupRequest);
                        }
                        //扣减库存
                        deductStock = request.Count == 1 ? 0 : request.Count - 1;
                        if (groupFoundInfo.OfferedNumber >= groupFoundInfo.GroupPeopleNumber)
                        {
                            return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.GroupIsFull);
                        }
                        //最大购买数
                        canBuyMaxStock = tuan.Stock + 1;
                        if (canBuyMaxStock < request.Count)
                        {
                            var errRes = ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.TuanStockNotEnough);
                            errRes.Message = string.Format("{0}，还剩{1}个", errRes.Message, canBuyMaxStock);
                            return errRes;
                        }
                    }

                }
                else
                {
                    deductStock = request.Count;
                    if (tuan.Stock <= 0)
                        return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.TuanSaleout);
                    if (tuan.Stock < request.Count)
                    {
                        var errRes = ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.TuanStockNotEnough);
                        errRes.Message = string.Format("{0}，还剩{1}个", errRes.Message, tuan.Stock);
                        return errRes;
                    }
                }

                #endregion

                #region 新版营销活动

                try
                {
                    //检查是否在营销活动中，如果在营销活动中就进行营销活动的下单,如果在就下单
                    var marketingCheckResult = await this.CheckAndPlaceOrderForMarketing(request, orderId);
                    activityOrderCreated = marketingCheckResult.Item1;
                    if (activityOrderCreated)
                    {
                        applyActivityInfoIds = marketingCheckResult.Item2.ActivityRuleIds;
                        MarketingOrderId = marketingCheckResult.Item2.MarketingOrderId;
                    }
                }
                catch (McTuanException mcTuanException)
                {
                    return new ResponseModel<OrderDetailDto, int>()
                    {
                        Code = mcTuanException.Code,
                        Message = mcTuanException.Msg
                    };
                }

                #endregion

                #region 积分支付判断
                //积分支付判断
                if (isUseMixedPay)
                {
                    var scorePayCheckResult = ScorePayCheck(tuan, request);
                    if (scorePayCheckResult != APIResponseCode.Success)
                    {
                        return ResponseBuilder.Create<OrderDetailDto>(scorePayCheckResult);
                    }
                }
                #endregion

                if (eventTimes != null)
                    eventTimes.Add(new KeyValuePair<string, DateTime>("GetTuanGoods", DateTime.Now));
                List<GoodsInfo> goodsInfos = await _tuanQueryService.GetTuanGoodsInfosAsync(request.TuanId, true);
                if (goodsInfos == null || goodsInfos.Count == 0)
                {
                    return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.NoGoodsInfos);
                }

                #region 检查用户
                if (eventTimes != null)
                    eventTimes.Add(new KeyValuePair<string, DateTime>("GetUser", DateTime.Now));

                var response = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest
                {
                    MallID = request.MallId,
                    UID = request.UserId
                });
                var user = response?.Data;
                if (user == null)
                    return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.UserNotFound);
                if (user.ID != request.UserId)
                    return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.UserDataError);
                if (string.IsNullOrEmpty(user.Mobile))
                    return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.UserMobileEmpty);
                Task<UserClientBaseResponse<MallCardGetResponse>> mallCardTask = null;
                //使用会员卡
                bool isUserCard = tuan.NeedMallCard && tuan.MallCardTypes != null && tuan.MallCardTypes.Count > 0;
                if (isUserCard || isUseMixedPay || tuan.IsOpenMemberLevelDiscount && request.MemberCardLevelId > 0)
                {
                    //mallCardTask = ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
                    //{
                    //    MallID = request.MallId,
                    //    UserID = request.UserId,
                    //    ISRealBonus = false,
                    //    IsDynamicCode = false
                    //});
                    mallCardTask = clientUserService.GetMallCard(request.MallId, request.UserId, false);

                }
                if (mallCardTask != null)
                {
                    UserClientBaseResponse<MallCardGetResponse> mallCardResponse = await mallCardTask;
                    if (mallCardResponse == null || mallCardResponse.Data == null)
                        return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.MallCardNotFound);
                    var card = mallCardResponse.Data;
                    if (isUserCard && (card.CardTypeID == null ||
                                       !tuan.MallCardTypes.Exists(t => t.Id == card.CardTypeID.Value)))
                    {
                        if (!tuan.PaidMembersOnly && tuan.PaidMemberCardLevels != null &&
                            tuan.PaidMemberCardLevels.Count > 0)
                        {
                            bool paidCardNotMatch = await MemberService.CheckFitPaidMembersOnlyByUID(request.MallId, request.UserId, tuan.PaidMemberCardLevels.Select(p => p.Id).ToList());
                            if (!paidCardNotMatch)
                            {
                                return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.MallCardTypeError);
                            }
                        }
                        else
                        {
                            return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.MallCardTypeError);
                        }
                    }
                    //会员卡优惠，等级不匹配
                    if (tuan.IsOpenMemberLevelDiscount && request.MemberCardLevelId > 0 && (card.CardTypeID == null || card.CardTypeID != request.MemberCardLevelId || !tuan.MallCardDiscount.Exists(t => t.Id == request.MemberCardLevelId)))
                        return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.MallCardDiscountTypeNotMatch);

                    //积分不足
                    if (isUseMixedPay && card.Bonus < Convert.ToDouble(request.UsedScore))
                    {
                        return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.ScoreNotEnough);
                    }
                }
                //验证付费会员专享
                if (tuan.PaidMembersOnly)
                {
                    bool isPaidMembersOnly = false;

                    if (tuan.PaidMemberCardLevels != null && tuan.PaidMemberCardLevels.Count > 0)
                    {
                        isPaidMembersOnly = await MemberService.CheckFitPaidMembersOnlyByUID(request.MallId, request.UserId, tuan.PaidMemberCardLevels.Select(p => p.Id).ToList());
                    }
                    else
                    {
                        isPaidMembersOnly = await MemberService.GetPaidMembersOnlyByUIDAsync(request.MallId, request.UserId);
                    }
                    if (!isPaidMembersOnly)
                        return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.MallCardTypeError);
                }
                else
                {
                    //验证是否使用付费会员等级
                    if (isUserCard == false && tuan.NeedMallCard && tuan.PaidMemberCardLevels != null && tuan.PaidMemberCardLevels.Count > 0)
                    {
                        var isMatchPaidMembers = await MemberService.CheckFitPaidMembersOnlyByUID(request.MallId, request.UserId, tuan.PaidMemberCardLevels.Select(p => p.Id).ToList());
                        if (!isMatchPaidMembers)
                        {
                            return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.MallCardTypeError);
                        }
                    }
                }

                //付费会员优惠，等级是否匹配
                if (tuan.IsOpenMemberLevelDiscount && request.PaidMemberCardLevelId > 0)
                {
                    if (!tuan.PaidMemberCardDiscount.Exists(t => t.Id == request.PaidMemberCardLevelId))
                    {
                        return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.MallCardDiscountTypeNotMatch);
                    }
                    List<long> paidMemberCardIds = new List<long>();
                    paidMemberCardIds.Add(request.PaidMemberCardLevelId);
                    var isMatchPaidMembers = await MemberService.CheckFitPaidMembersOnlyByUID(request.MallId, request.UserId, paidMemberCardIds);
                    if (!isMatchPaidMembers)
                    {
                        return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.MallCardDiscountTypeNotMatch);
                    }
                }
                #endregion

                #region 创建订单
                var nowTime = DateTime.Now;

                if (eventTimes != null)
                    eventTimes.Add(new KeyValuePair<string, DateTime>("NewOrder", DateTime.Now));
                order.PayChannel = request.Channel;
                order.BuyCount = request.Count;
                order.PopulateTuanInfo(tuan);
                order.MallId = request.MallId;
                order.UserName = user.Name;
                order.NickName = user.NickName;

                order.UserMobile = user.Mobile;
                order.OrderStatus = OrderStatus.Created;
                order.CashPayStatus = MoneyPayStatus.WaitPay;
                order.DataSource = request.datasource;
                order.CreateTime = nowTime;
                order.OrderIp = orderIp;
                order.CreateTimestamp = Common.ConvertDateTimeInt(order.CreateTime);
                if (order.TuanType == TuanType.Flash)
                    order.ExpireTime = order.CreateTime.AddMinutes(GetOrderExpireMinute(order));
                else
                    order.ExpireTime = order.CreateTime.AddMinutes(GetOrderExpireMinute(order));

                //团购单价
                decimal unitPrice = 0;
                //团购应付积分
                long unitPayScore = 0;
                //团购应付金额
                decimal unitPayAmount = 0;
                bool isAllScorePay = false;
                if (IsGroupOrder)
                {
                    #region 创建拼单记录
                    GroupItem groupItem = new GroupItem();
                    groupItem.OrderId = order.ID;
                    groupItem.Avatar = string.IsNullOrEmpty(user.Avatar) ? ConfigContainer.GroupDefaultAvatarUrl : user.Avatar;
                    groupItem.NickName = user.NickName;
                    groupItem.UserId = user.ID;
                    groupItem.TuanId = tuan.ID;
                    groupItem.MallId = tuan.MallId;
                    groupItem.CreateTime = nowTime;
                    groupItem.OfferedStatus = OfferedGroupStatus.Offering;
                    groupItem.GroupStatus = GroupStatus.None;
                    //开团
                    if (request.GroupId <= 0)
                    {
                        order.GroupStatus = GroupStatus.WaitOpen;
                        GroupFound group_FoundInfo = new GroupFound();
                        group_FoundInfo.MallId = tuan.MallId;
                        group_FoundInfo.TuanId = tuan.ID;
                        group_FoundInfo.GroupStatus = GroupStatus.WaitOpen;
                        group_FoundInfo.GroupPeopleNumber = tuan.GroupPeopleNumber;
                        group_FoundInfo.OfferedNumber = 1;
                        group_FoundInfo.CreateTime = nowTime;
                        group_FoundInfo.UserId = user.ID;
                        group_FoundInfo.TuanName = tuan.Name;
                        group_FoundInfo.Avatar = string.IsNullOrEmpty(user.Avatar) ? ConfigContainer.GroupDefaultAvatarUrl : user.Avatar;
                        group_FoundInfo.NickName = user.NickName;
                        group_FoundInfo.Mobile = user.Mobile;
                        group_FoundInfo.HasMasterPriceType = tuan.GroupMasterPrice > 0 ? GroupMasterPriceType.HasMasterPrice : GroupMasterPriceType.NotHasMasterPrice;


                        await _groupFoundRepository.InsertGroupFound(group_FoundInfo);

                        if (group_FoundInfo.ID > 0)
                        {
                            order.GroupId = group_FoundInfo.ID;
                            groupItem.GroupId = group_FoundInfo.ID;
                            groupItem.IdentityType = GroupIdentityType.Leader;
                            await _groupItemRepository.InsertGroupItem(groupItem);
                        }
                        //是否采用拼主价
                        if (tuan.GroupMasterPrice > 0)
                        {
                            order.GroupMasterPrice = tuan.GroupMasterPrice;
                            order.TotalPrice = Math.Round(request.Count * tuan.GroupMasterPrice, 2);
                            unitPrice = tuan.GroupMasterPrice;
                            unitPayScore = tuan.GroupMasterPayScore;
                            unitPayAmount = tuan.GroupMasterPayAmount;
                        }
                        else
                        {
                            order.GroupMasterPrice = 0;
                            order.TotalPrice = Math.Round(request.Count * tuan.GroupPrice, 2);
                            unitPrice = tuan.GroupPrice;
                            unitPayScore = tuan.GroupPayScore;
                            unitPayAmount = tuan.GroupPayAmount;
                        }
                    }
                    else
                    {
                        //参团
                        order.GroupId = request.GroupId;
                        groupItem.GroupId = request.GroupId;
                        groupItem.IdentityType = GroupIdentityType.Member;
                        order.GroupStatus = GroupStatus.None;

                        //await UpdateGroupOfferedNumber(request.GroupId, request.MallId, tuan.ID);

                        var joinResult = await UpdateGroupOfferedNumberInc(request.GroupId, request.MallId, tuan.ID, groupFoundInfo.GroupPeopleNumber);
                        if(joinResult.Code != 1)
                        {
                            return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.GroupIsFull);
                        }

                        await _groupItemRepository.InsertGroupItem(groupItem);
                        order.TotalPrice = Math.Round(request.Count * tuan.GroupPrice, 2);
                        unitPrice = tuan.GroupPrice;
                        unitPayScore = tuan.GroupPayScore;
                        unitPayAmount = tuan.GroupPayAmount;
                    }

                    createGroupOrderSuccess = groupItem.ID > 0;
                    if (!createGroupOrderSuccess)
                    {
                        return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.GroupDBError);
                    }
                    #endregion
                }
                else
                {
                    //使用会员优惠
                    if (isUseMemberCardDiscount)
                    {
                        //付费会员
                        if (request.PaidMemberCardLevelId > 0)
                        {
                            var paidMemberAmountInfo = tuan.PaidMemberCardDiscount.Where(p => p.Id == request.PaidMemberCardLevelId).FirstOrDefault();
                            unitPayScore = paidMemberAmountInfo.PayScore;
                            unitPayAmount = paidMemberAmountInfo.PayAmount;
                            unitPrice = paidMemberAmountInfo.Price;
                        }
                        else
                        {
                            var memberAmountInfo = tuan.MallCardDiscount.Where(p => p.Id == request.MemberCardLevelId).FirstOrDefault();
                            unitPayScore = memberAmountInfo.PayScore;
                            unitPayAmount = memberAmountInfo.PayAmount;
                            unitPrice = memberAmountInfo.Price;
                        }
                    }
                    else
                    {
                        unitPrice = tuan.Price;
                        unitPayScore = tuan.TuanPayScore;
                        unitPayAmount = tuan.TuanPayAmount;
                    }
                    order.TotalPrice = Math.Round(request.Count * unitPrice, 2);
                }
                //使用混合支付
                if (isUseMixedPay)
                {
                    order.ScoreStatus = OrderResourceStatus.WaitConsume;
                    order.UsedScore = request.UsedScore;
                    order.ScorePrice = Math.Round(Convert.ToDecimal(request.ScorePrice), 2);
                    order.PayCash = order.TotalPrice - order.ScorePrice;

                    //全积分支付
                    if (tuan.IsAllowDynamicDeduct.HasValue && order.ScorePrice == order.TotalPrice && order.PayCash <= 0)
                    {
                        isAllScorePay = true;
                        order.OrderStatus = OrderStatus.Paying;
                        order.CashPayStatus = MoneyPayStatus.Payed;
                        order.PayTime = DateTime.Now;
                    }
                }
                else
                {
                    order.PayCash = order.TotalPrice;
                }
                #endregion

                //营销活动
                if (activityId > 0)
                {
                    order.ActivityId = activityId;
                }

                #region 创建orderExtend表数据

                var orderExtend = new OrderExtend() { ID = order.ID, BuyLimitExtend = new BuyLimitExtend() };
                if (!string.IsNullOrEmpty(request.BuyerMessage))
                {
                    orderExtend.BuyerMessage = request.BuyerMessage;
                }

                //使用会员优惠
                if (isUseMemberCardDiscount)
                {
                    //付费会员
                    if (request.PaidMemberCardLevelId > 0)
                    {
                        orderExtend.PaidMemberDiscountPrice = unitPrice;
                    }
                    else
                    {
                        orderExtend.MemberDiscountPrice = unitPrice;
                    }
                }

                if (activityOrderCreated)
                {
                    orderExtend.ActivityRuleIds = applyActivityInfoIds;
                    orderExtend.MarketingOrderId = MarketingOrderId;

                    string activityInfo = "";
                    foreach (var applyActivityId in applyActivityInfoIds)
                    {
                        activityInfo += $"#{applyActivityId}#,";
                    }
                    //去掉最后一个,
                    if (activityInfo.Length > 0)
                    {
                        order.ActivityInfo = activityInfo.Substring(0, activityInfo.Length - 1);
                    }
                }

                #endregion

                #region 创建订单详情&订单详情商品
                if (eventTimes != null)
                    eventTimes.Add(new KeyValuePair<string, DateTime>("NewOrderItemsAndGoodsInfo", DateTime.Now));
                List<OrderItem> items = new List<OrderItem>(request.Count);
                List<OrderGoodsInfo> orderGoodsList = new List<OrderGoodsInfo>(request.Count * goodsInfos.Count);
                decimal remainCash = order.PayCash;
                long remainScore = request.UsedScore;

                long itemScore = 0;
                decimal itemCash = 0;
                //平均分配后多出的金额
                decimal spareCash = 0;
                //平均分配后多出的积分
                long spareScore = 0;

                //使用混合支付
                if (isUseMixedPay)
                {
                    //计算每个订单项使用的积分,取整
                    itemScore = request.UsedScore / request.Count;
                    //空余的积分
                    spareScore = remainScore - itemScore * request.Count;
                    //计算每个订单项使用的金额，以分为单位
                    var itemCent = Math.Floor(remainCash * 100 / request.Count);
                    itemCash = Math.Round(itemCent * Convert.ToDecimal("0.01"), 2);
                    //空余金额
                    spareCash = remainCash - itemCash * request.Count;
                }


                for (int i = 0; i < request.Count; i++)
                {
                    OrderItem item = new OrderItem();
                    item.Sort = i;
                    //全积分支付
                    if (isAllScorePay)
                    {
                        item.OrderStatus = OrderStatus.Paying;
                        item.CashPayStatus = MoneyPayStatus.Payed;
                    }
                    else
                    {
                        item.OrderStatus = OrderStatus.Created;
                        item.CashPayStatus = MoneyPayStatus.WaitPay;
                    }
                    item.PopulateTuanInfo(tuan);
                    item.PopulateOrderInfo(order);

                    //计算订单详情价格
                    if (isUseMixedPay)
                    {
                        if (remainScore > 0)
                        {
                            item.ScoreStatus = OrderResourceStatus.WaitConsume;
                        }
                        if (isAllScorePay)
                        {
                            item.ItemScore = unitPayScore;
                            item.ScoreStatus = OrderResourceStatus.WaitConsume;
                            item.CashPayStatus = MoneyPayStatus.Payed;
                            item.ItemCash = 0;
                        }
                        else
                        {

                            //未勾选动态抵扣积分
                            if (tuan.IsAllowDynamicDeduct.HasValue && tuan.IsAllowDynamicDeduct == false)
                            {
                                item.ScoreStatus = OrderResourceStatus.WaitConsume;
                                item.CashPayStatus = MoneyPayStatus.WaitPay;
                                item.ItemScore = unitPayScore;
                                item.ItemCash = unitPayAmount;
                            }
                            else
                            {
                                //动态抵扣积分和老版本的最高抵扣金额

                                //最后的订单项,承担最后的计算
                                if (i == (request.Count - 1))
                                {
                                    item.ItemCash = remainCash;
                                    item.ItemScore = remainScore;
                                }
                                else
                                {
                                    //计算订单项金额
                                    if (spareCash > 0)
                                    {
                                        decimal presentCash = itemCash + (decimal)0.01;
                                        item.ItemCash = presentCash;
                                        remainCash -= presentCash;
                                        spareCash -= (decimal)0.01;
                                    }
                                    else
                                    {
                                        item.ItemCash = itemCash;
                                        remainCash -= itemCash;
                                    }

                                    //四舍五入计算每个订单项使用的积分
                                    if (itemScore > 0)
                                    {
                                        if (spareScore > 0)
                                        {
                                            long presentScore = itemScore + 1;
                                            item.ItemScore = presentScore;
                                            remainScore -= presentScore;
                                            spareScore -= 1;
                                        }
                                        else
                                        {
                                            item.ItemScore = itemScore;
                                            remainScore -= itemScore;
                                        }

                                    }
                                    else
                                    {
                                        //积分无法整除（使用积分数小于订单项），则每个订单项使用积分为1
                                        if (remainScore > 0)
                                        {
                                            item.ItemScore = 1;
                                            remainScore -= 1;
                                        }
                                        else
                                        {
                                            item.ItemScore = 0;
                                            remainScore = 0;
                                        }
                                    }
                                }
                            }
                        }

                    }
                    else
                    {
                        if (i == (request.Count - 1))
                        {
                            item.ItemCash = remainCash;
                        }
                        else
                        {
                            itemCash = Math.Round(order.PayCash / request.Count, 2);
                            item.ItemCash = itemCash;
                            remainCash -= itemCash;
                        }
                    }


                    item.GenerateId();
                    items.Add(item);

                    for (int j = 0; j < goodsInfos.Count; j++)
                    {
                        OrderGoodsInfo goods = new OrderGoodsInfo();
                        goods.CouponPutId = goodsInfos[j].CouponPutId;
                        goods.OrderItemId = item.ID;
                        goods.TuanId = tuan.ID;
                        goods.UserId = request.UserId;
                        goods.MallId = tuan.MallId;
                        orderGoodsList.Add(goods);
                    }
                }
                #endregion

                #region 扣团购库存&用户限购数量
                //扣团购库存
                if (eventTimes != null)
                    eventTimes.Add(new KeyValuePair<string, DateTime>("DecreStock", DateTime.Now));

                var res = new ResponseModel<int>();

                if (deductStock > 0)
                {
                    res = await _tuanService.DecreStockAsync(tuan.ID, deductStock, order.ID);
                    if (res.Code != (int)APIResponseCode.Success)
                    {
                        bool orderIdRebuild = false;
                        while (res.Code == (int)APIResponseCode.StockDecred && !orderIdRebuild)
                        {
                            orderIdRebuild = true;
                            orderId = RebuildOrderId(order, items, orderGoodsList);
                            res = await _tuanService.DecreStockAsync(tuan.ID, deductStock, order.ID);
                        }
                        if (res.Code != (int)APIResponseCode.Success)
                        {
                            if (res.Code == (int)APIResponseCode.TuanStockNotEnough)
                            {
                                return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.TuanSaleout);
                            }
                            else
                            {
                                return new ResponseModel<OrderDetailDto, int> { Code = res.Code, Message = res.Message };
                            }
                        }
                    }
                }
                stockDecred = true;

                //扣除用户可购买数以及周期性可购买数
                if (tuan.BuyLimitParams != null)
                {
                    //扣用户可购买数
                    if (tuan.BuyLimitParams.GeneralBuyLimit > 0)
                    {
                        if (eventTimes != null)
                            eventTimes.Add(new KeyValuePair<string, DateTime>("DecreUserBuyLimit", DateTime.Now));
                        res = await _tuanService.DecreUserBuyLimitAsync(tuan.ID, request.UserId, tuan.BuyLimitParams.GeneralBuyLimit, request.Count, order.ID);
                        if (res.Code != (int)APIResponseCode.Success)
                            return new ResponseModel<OrderDetailDto, int> { Code = res.Code, Message = res.Message };
                        buyLimitDecred = true;
                        orderExtend.BuyLimitExtend.GeneralDeducted = true;
                    }

                    bool isOpenCyclicBuyLimit = false;

                    if (tuan.BuyLimitParams.DayBuyLimit > 0)
                    {
                        isOpenCyclicBuyLimit = true;
                        buyLimitType = BuyLimitType.Day;
                        orderExtend.BuyLimitExtend.DayDeducted = true;
                    }
                    else if (tuan.BuyLimitParams.WeekBuyLimit > 0)
                    {
                        isOpenCyclicBuyLimit = true;
                        buyLimitType = BuyLimitType.Week;
                        orderExtend.BuyLimitExtend.WeekDeducted = true;
                    }
                    else if (tuan.BuyLimitParams.MonthBuyLimit > 0)
                    {
                        isOpenCyclicBuyLimit = true;
                        buyLimitType = BuyLimitType.Month;
                        orderExtend.BuyLimitExtend.MonthDeducted = true;
                    }
                    //扣周期性用户可购买数
                    if (isOpenCyclicBuyLimit)
                    {
                        if (eventTimes != null)
                            eventTimes.Add(new KeyValuePair<string, DateTime>("DecreCyclicUserBuyLimit", DateTime.Now));

                        res = await _tuanService.DecreTuanUserBuyLimitAsync(tuan, request.UserId, request.Count, buyLimitType, order.CreateTime);
                        if (res.Code != (int)APIResponseCode.Success)
                            return new ResponseModel<OrderDetailDto, int> { Code = res.Code, Message = res.Message };
                        cyclicBuyLimitDecred = true;
                    }
                }
                #endregion

                #region 写入orderExtend表
                //写入orderExtend表
                await _orderExtendRepository.Insert(orderExtend);
                #endregion

                #region 写入数据库
                //非全积分支付即使用了现金，并且需要创建支付中心订单
                if (!isAllScorePay && onCreateAsync != null)
                {
                    if (eventTimes != null)
                        eventTimes.Add(new KeyValuePair<string, DateTime>("onCreate", DateTime.Now));
                    await onCreateAsync(order, globalConfig, request);
                }
                if (eventTimes != null)
                    eventTimes.Add(new KeyValuePair<string, DateTime>("InsertOrder", DateTime.Now));
                if (await InsertOrderAsync(order, items, orderGoodsList))
                {
                    createOrderSuccess = true;

                    //全积分支付，插入扣积分任务
                    if (isAllScorePay)
                    {
                        await _taskCenter.CreateTaskAsync(new TaskInfo
                        {
                            Key = TaskConstant.DeductScoreTaskKey,
                            Id = order.ID
                        });
                    }

                    string expireTask = null;
                    if (order.TuanType == TuanType.Flash)
                        expireTask = TaskConstant.ExpireFlushOrderTaskKey;
                    else
                        expireTask = TaskConstant.ExpireOrderTaskKey;
                    if (eventTimes != null)
                        eventTimes.Add(new KeyValuePair<string, DateTime>("CreateExpireTask", DateTime.Now));
                    await _taskCenter.CreateTaskAsync(new TaskInfo
                    {
                        Key = expireTask,
                        Id = order.ID,
                    });


                    var tuanOrderExtend = await _orderExtendRepository.GetByIdPrimary(order.ID);

                    OrderDetailDto orderDto = new OrderDetailDto()
                    {

                        ID = order.ID,
                        TotalPrice = order.TotalPrice,
                        PayCash = order.PayCash,
                        UsedScore = order.UsedScore,
                        PayOrderCreated = order.PayOrderCreated,
                        PayOrderId = tuanOrderExtend?.PayOrderId

                    };
                    return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.Success, orderDto);
                }
                #endregion
                return ResponseBuilder.Create<OrderDetailDto>(APIResponseCode.DBError);
            }
            finally
            {
                if (!createOrderSuccess)
                {
                    if (stockDecred)
                    {
                        if (eventTimes != null)
                            eventTimes.Add(new KeyValuePair<string, DateTime>("CreateRollbackStockTask", DateTime.Now));
                        await _tuanService.CreateRollbackStockTaskAsync(request.TuanId, deductStock, orderId, OrderStatus.Init);
                    }
                    if (buyLimitDecred)
                    {
                        if (eventTimes != null)
                            eventTimes.Add(new KeyValuePair<string, DateTime>("CreateRollbackUserBuyLimitTask", DateTime.Now));
                        await _tuanService.CreateRollbackUserBuyLimitTaskAsync(request.TuanId, request.UserId, request.Count, orderId, OrderStatus.Init);
                    }

                    //创建营销活动回滚订单任务
                    if (activityOrderCreated)
                    {
                        await _tuanService.CreateRollbackActivityOrderAsync(request.TuanId, request.UserId, request.MallId, orderId);
                    }

                    //创建回滚周期性限购任务
                    if (cyclicBuyLimitDecred)
                    {
                        if (eventTimes != null)
                            eventTimes.Add(new KeyValuePair<string, DateTime>("CreateRollbackCyclicUserBuyLimitTask", DateTime.Now));
                        await _tuanService.CreateRollbackCyclicUserBuyLimitTaskAsync(request.TuanId, request.UserId, request.Count, orderId, OrderStatus.Init, buyLimitType);
                    }
                }
            }
        }

        /// <summary>
        /// 积分支付判断
        /// </summary>
        /// <param name="tuan"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        private APIResponseCode ScorePayCheck(TuanOffer tuan, CreateRequest request)
        {
            APIResponseCode result = APIResponseCode.Success;
            //使用混合支付
            if (tuan.IsAllowScoreDeduct && request.IsUseScroe && request.UsedScore > 0)
            {
                //积分抵扣金额
                decimal scoreDeductAmount = 0;
                long tuanUnitPayScore = 0;
                decimal tuanUnitPayAmount = 0;
                decimal tuanUnitPayPrice = 0;
                //积分应抵扣金额
                decimal needPayScoreAmount = 0;

                //抵扣金额
                var deductAmount = (request.UsedScore / tuan.MinDeductScore) * tuan.MinDeductAmount * 0.01;
                scoreDeductAmount = Math.Round(Convert.ToDecimal(deductAmount), 2);

                //动态抵扣积分字段是否有值(即是否兼容全积分支付版本)
                if (tuan.IsAllowDynamicDeduct.HasValue)
                {
                    //可以使用的最大积分
                    long maxUsedScore = 0;

                    //C端和后台验证积分金额
                    if (scoreDeductAmount != Math.Round(Convert.ToDecimal(request.ScorePrice), 2))
                    {
                        return APIResponseCode.ScorePriceNotRight;
                    }
                    //拼团
                    if (tuan.Type == TuanType.Group && request.IsGroupOrder)
                    {
                        //开团并且设置了拼主价
                        if (request.GroupId <= 0 && tuan.GroupMasterPrice > 0)
                        {
                            maxUsedScore = request.Count * tuan.GroupMasterPayScore;
                            //开启动态抵扣积分
                            if (tuan.IsAllowDynamicDeduct == true)
                            {
                                //验证积分
                                if (maxUsedScore < request.UsedScore)
                                {
                                    return APIResponseCode.ScorePriceNotRight;
                                }
                                //验证积分金额
                                if (scoreDeductAmount > request.Count * tuan.GroupMasterPrice)
                                {
                                    return APIResponseCode.ScorePriceNotRight;
                                }
                            }
                            else
                            {
                                //积分应抵扣金额
                                needPayScoreAmount = request.Count * tuan.GroupMasterPrice - request.Count * tuan.GroupMasterPayAmount;
                                //未开启自动抵扣积分
                                if (maxUsedScore != request.UsedScore || scoreDeductAmount != needPayScoreAmount)
                                {
                                    return APIResponseCode.ScorePriceNotRight;
                                }
                            }
                        }
                        else
                        {
                            //参团
                            maxUsedScore = request.Count * tuan.GroupPayScore;
                            //开启动态抵扣积分
                            if (tuan.IsAllowDynamicDeduct == true)
                            {
                                //验证积分
                                if (maxUsedScore < request.UsedScore)
                                {
                                    return APIResponseCode.ScorePriceNotRight;
                                }
                                //验证积分金额GroupPrice
                                if (scoreDeductAmount > request.Count * tuan.GroupPrice)
                                {
                                    return APIResponseCode.ScorePriceNotRight;
                                }
                            }
                            else
                            {
                                //积分应抵扣金额
                                needPayScoreAmount = request.Count * tuan.GroupPrice - request.Count * tuan.GroupPayAmount;
                                //未开启自动抵扣积分
                                if (maxUsedScore != request.UsedScore || scoreDeductAmount != needPayScoreAmount)
                                {
                                    return APIResponseCode.ScorePriceNotRight;
                                }
                            }
                        }
                    }
                    else
                    {
                        //使用会员优惠
                        if (tuan.IsOpenMemberLevelDiscount && (tuan.PaidMemberCardDiscount != null && tuan.PaidMemberCardDiscount.Count > 0 || tuan.MallCardDiscount != null
                           && tuan.MallCardDiscount.Count > 0) && (request.MemberCardLevelId > 0 || request.PaidMemberCardLevelId > 0))
                        {
                            //付费会员
                            if (request.PaidMemberCardLevelId > 0)
                            {
                                var paidMemberAmountInfo = tuan.PaidMemberCardDiscount.Where(p => p.Id == request.PaidMemberCardLevelId).FirstOrDefault();
                                if (paidMemberAmountInfo == null)
                                {
                                    return APIResponseCode.MallCardDiscountTypeNotMatch;
                                }

                                tuanUnitPayScore = paidMemberAmountInfo.PayScore;
                                tuanUnitPayAmount = paidMemberAmountInfo.PayAmount;
                                tuanUnitPayPrice = paidMemberAmountInfo.Price;
                            }
                            else
                            {
                                var memberAmountInfo = tuan.MallCardDiscount.Where(p => p.Id == request.MemberCardLevelId).FirstOrDefault();
                                if (memberAmountInfo == null)
                                {
                                    return APIResponseCode.MallCardDiscountTypeNotMatch;
                                }
                                tuanUnitPayScore = memberAmountInfo.PayScore;
                                tuanUnitPayAmount = memberAmountInfo.PayAmount;
                                tuanUnitPayPrice = memberAmountInfo.Price;
                            }
                            //单独购买或者纯现金购买
                            maxUsedScore = request.Count * tuanUnitPayScore;
                        }
                        else
                        {
                            //单独购买或者纯现金购买
                            maxUsedScore = request.Count * tuan.TuanPayScore;
                            tuanUnitPayAmount = tuan.TuanPayAmount;
                            tuanUnitPayPrice = tuan.Price;
                        }
                        //开启动态抵扣积分
                        if (tuan.IsAllowDynamicDeduct == true)
                        {
                            //验证积分
                            if (maxUsedScore < request.UsedScore)
                            {
                                return APIResponseCode.ScorePriceNotRight;
                            }
                            //验证积分金额
                            if (scoreDeductAmount > request.Count * tuanUnitPayPrice)
                            {
                                return APIResponseCode.ScorePriceNotRight;
                            }
                        }
                        else
                        {
                            //积分应抵扣金额
                            needPayScoreAmount = request.Count * tuanUnitPayPrice - request.Count * tuanUnitPayAmount;
                            //未开启自动抵扣积分
                            if (maxUsedScore != request.UsedScore || scoreDeductAmount != needPayScoreAmount)
                            {
                                return APIResponseCode.ScorePriceNotRight;
                            }
                        }
                    }
                }
                else
                {
                    var totalAmount = request.Count * tuan.MaxDeductAmount;
                    if (scoreDeductAmount != Math.Round(Convert.ToDecimal(request.ScorePrice), 2) || scoreDeductAmount > totalAmount)
                    {
                        return APIResponseCode.ScorePriceNotRight;
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// 检查是否在营销活动中，如果在营销活动中就进行营销活动的下单,如果在就下单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<Tuple<bool, OrderExtend>> CheckAndPlaceOrderForMarketing(CreateRequest request, string orderId)
        {
            //先进行机会查询
            var marketingResponse = await Mc.Market.Client.McMarketServiceClient.GetInstance.MarketingCheckChance(new MarketingCheckChanceRequest()
            {
                BusinessType = 1,
                GoodsId = request.TuanId,
                MallId = request.MallId,
                UserId = request.UserId
            });

            if (marketingResponse.Code != 1 || marketingResponse.Data == null)
            {
                throw new McTuanException(APIResponseCode.ActivityOrderNotCreated, marketingResponse.Message);
            }

            //不在营销活动中
            if (marketingResponse.Data.IsActivityGoods == null || marketingResponse.Data.IsActivityGoods == false)
            {
                return new Tuple<bool, OrderExtend>(false, null);
            }

            //没有购买机会
            if (marketingResponse.Data.HasChance == null || marketingResponse.Data.HasChance == false)
            {
                throw new McTuanException(APIResponseCode.ActivityOrderNotCreated, marketingResponse.Data.NoChanceMsg);
            }

            var activityOrderResponse = await Mc.Market.Client.McMarketServiceClient.GetInstance.CreateOrderAsync(new CreateOrderRequest()
            {
                mallId = request.MallId,
                goodsId = request.TuanId,
                businessType = 1,
                orderNo = orderId,
                userId = request.UserId,
                goodsCount = request.Count
            });

            if (activityOrderResponse.Code != 1 || activityOrderResponse.Data == null || activityOrderResponse.Data.MarketingOrderId <= 0)
            {
                McTuanException mcTuanException = new McTuanException(APIResponseCode.ActivityOrderNotCreated);
                mcTuanException.Msg = activityOrderResponse.Message;
                throw mcTuanException;
            }
            return new Tuple<bool, OrderExtend>(true, new OrderExtend()
            {
                ActivityRuleIds = activityOrderResponse.Data.CreatOrderResActivityInfos.Select(l => l.ActivityId).ToList(),
                MarketingOrderId = activityOrderResponse.Data.MarketingOrderId
            });
        }

        int GetOrderExpireMinute(Order order)
        {
            switch (order.TuanType)
            {
                case TuanType.Common:
                    return 15;
                case TuanType.Flash:
                    return 3;
                case TuanType.Group:
                    return 15;
                default:
                    throw new NotImplementedException();
            }
        }

        async Task OnCreateOrderAsync(Order order, GlobalConfig globalConfig, CreateRequest request)
        {
            var res = await CreatePayOrderInternalAsync(order, globalConfig, request.SSL);
            if (res.Code == (int)PayCenter.Enum.Std.ResponseCode.Success)
                order.PayOrderCreated = true;
        }
        /// <summary>
        /// 创建支付中心支付单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="ssl"></param>
        /// <returns></returns>
        async Task<ResponseModel<int>> CreatePayOrderInternalAsync(Order order, GlobalConfig globalConfig, bool ssl)
        {
            try
            {
                var tuan = await _tuanQueryService.GetTuanAsync(order.TuanId);
                //支持分账，适用合单下单
                if (tuan.EnableShareProfit.HasValue && tuan.EnableShareProfit == true && globalConfig.SharingConfig != null && globalConfig.SharingConfig.EnableShareProfit)
                {
                    return await CreateCombinePayOrderAsync(order, tuan, globalConfig, ssl);
                }
                else
                {
                    //适用普通支付
                    return await CreateCommonPayOrderAsync(order, tuan, ssl);
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return ResponseBuilder.Create(APIResponseCode.Error);
            }
        }


        /// <summary>
        /// 异步创建支付中心合单订单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="ssl"></param>
        /// <returns></returns>
        private async Task<ResponseModel<int>> CreateCombinePayOrderAsync(Order order, TuanOffer tuan, GlobalConfig globalConfig, bool ssl)
        {
            PayCenter.Protocol.Std.CombineOrderRequest request = new PayCenter.Protocol.Std.CombineOrderRequest();
            request.Amount = (decimal)order.PayCash;
            request.TotalAmount = (decimal)order.PayCash;
            request.Body = new Dictionary<string, string> { { "tid", order.TuanId.ToString() }, { "tname", order.TuanName } };
            request.CreateTime = order.CreateTime;
            request.ExpireMintues = GetOrderExpireMinute(order);
            request.ExtendStr = $"{{\"{tuan.Name}\":\"数量 x {order.BuyCount}\",\"单价\":{order.TuanPrice}}}";
            
            switch (order.TuanType)
            {
                case TuanType.Common:
                    request.OrderType = "团购";
                    break;
                case TuanType.Flash:
                    request.OrderType = "秒杀";
                    break;
                case TuanType.Group:
                    request.OrderType = "拼团";
                    if (order.GroupId > 0)
                    {
                        request.ExtendStr = $"{{\"{tuan.Name}\":\"数量 x {order.BuyCount}\",\"单价\":{order.GroupPrice}}}";
                    }
                    break;
            }
            request.MallId = order.MallId;
            request.OrderDes = order.TuanName;
            request.OrderNo = order.ID;
            request.PayTarget = (int)Mc.PayCenter.Enum.Std.PayApp.Tuan;
            request.ProjectId = mallService.getProjectId(order.MallId);
            request.AllowPaPayOnly = tuan?.AllowPaPayOnly == true;
            string payResultFormatUrl = ssl ? _httpsPayResultUrl : _payResultUrl;
            request.ReturnUrl = string.Format(payResultFormatUrl, order.MallId, order.ID);
            request.UserId = order.UserId;
            request.RouteParam = new Dictionary<string, string>() { { "tuanid", order.TuanId.ToString() } };
            request.CombineOrderNo = order.ID;


            List<SubPaymentOrder> paymentOrderList = new List<SubPaymentOrder>();

            SubPaymentOrder subPaymentOrder = new SubPaymentOrder()
            {
                OrderNo = order.ID,
                Amount = (decimal)order.PayCash,
                OrderDes = order.TuanName,
                MchId = 0,
                ShopId = 0,
                SharingDataExtend = new SharingDataExtend()
                {
                    NeedShare = true,
                    NeedFreeze = true,
                    SharingData = new List<SharingData>(),
                    NeedAsyncShare = true
                },
                SubsidyDataExtend = new SubsidyDataExtend()
            };
            paymentOrderList.Add(subPaymentOrder);//支付中心支付

            request.PaymentOrderList = paymentOrderList;
            var res = await PayCenter.Client.PayService.Instance.CreatePayOrderAsync(request);
            if (res.Code == (int)PayCenter.Enum.Std.ResponseCode.PayOrderExisted)
                res.Code = (int)PayCenter.Enum.Std.ResponseCode.Success;
            if (res.Code == 1)
            {
                // 更新orderextend payorderid
                var orderExtend = new OrderExtend
                {
                    ID = order.ID,
                    PayOrderId = res.Data.PayOrderId,
                    EnableShareProfit = true,
                    AutoShareHours = globalConfig.SharingConfig != null ? globalConfig.SharingConfig.AutoShareHours : 0
                };
                await _orderExtendRepository.InsertOrderUpdate(orderExtend);
            }
            return res;
        }



        /// <summary>
        /// 异步创建支付中心普通订单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="ssl"></param>
        /// <returns></returns>
        private async Task<ResponseModel<int>> CreateCommonPayOrderAsync(Order order, TuanOffer tuan, bool ssl)
        {
            PayCenter.Protocol.Std.PayOrderRequest request = new PayCenter.Protocol.Std.PayOrderRequest();
            request.Amount = (decimal)order.PayCash;
            request.Body = new Dictionary<string, string> { { "tid", order.TuanId.ToString() }, { "tname", order.TuanName } };
            request.CreateTime = order.CreateTime;
            request.ExpireMintues = GetOrderExpireMinute(order);
            request.ExtendStr = $"{{\"{tuan.Name}\":\"数量 x {order.BuyCount}\",\"单价\":{order.TuanPrice}}}";
            switch (order.TuanType)
            {
                case TuanType.Common:
                    request.OrderType = "团购";
                    break;
                case TuanType.Flash:
                    request.OrderType = "秒杀";
                    break;
                case TuanType.Group:
                    request.OrderType = "拼团";
                    if (order.GroupId > 0)
                    {
                        request.ExtendStr = $"{{\"{tuan.Name}\":\"数量 x {order.BuyCount}\",\"单价\":{order.GroupPrice}}}";
                    }
                    break;
            }
            request.MallId = order.MallId;
            request.OrderDes = order.TuanName;
            request.OrderNo = order.ID;
            request.PayTarget = (int)Mc.PayCenter.Enum.Std.PayApp.Tuan;
            request.ProjectId = mallService.getProjectId(order.MallId);
            request.AllowPaPayOnly = tuan?.AllowPaPayOnly == true;
            string payResultFormatUrl = ssl ? _httpsPayResultUrl : _payResultUrl;
            request.ReturnUrl = string.Format(payResultFormatUrl, order.MallId, order.ID);
            request.UserId = order.UserId;
            request.RouteParam = new Dictionary<string, string>() { { "tuanid", order.TuanId.ToString() } };
            var res = await PayCenter.Client.PayService.Instance.CreatePayOrderAsync(request);
            if (res.Code == (int)PayCenter.Enum.Std.ResponseCode.PayOrderExisted)
                res.Code = (int)PayCenter.Enum.Std.ResponseCode.Success;
            if (res.Code == 1)
            {
                // 更新orderextend payorderid
                var orderExtend = new OrderExtend
                {
                    ID = order.ID,
                    PayOrderId = res.Data.PayOrderId,
                    EnableShareProfit = false,
                    AutoShareHours = 0
                };
                await _orderExtendRepository.InsertOrderUpdate(orderExtend);
            }
            return res;
        }





        //IMallService GetMallService()
        //{
        //    if (_mallService == null)
        //        _mallService = ObjectFactory.GetInstance<IMallService>();
        //    return _mallService;
        //}

        string RebuildOrderId(Order order, List<OrderItem> items, List<OrderGoodsInfo> goodsInfos)
        {
            string orderId = IdBuilder.CreateOrderId(order);
            foreach (var orderItem in items)
            {
                string oldId = orderItem.ID;
                orderItem.OrderId = orderId;
                orderItem.GenerateId();

                goodsInfos.ForEach(g =>
                {
                    if (g.OrderItemId == oldId)
                        g.OrderItemId = orderItem.ID;
                });
            }
            return orderId;
        }

        APIResponseCode CanOrderPayInNewDatasource(Order order, Mc.Tuan.API.ContractModel.Order.PayRequest request)
        {
            APIResponseCode result = APIResponseCode.Success;
            switch (order.PayChannel)
            {
                case (int)PayType.AliPay:
                case (int)PayType.WeixinPay:
                    if (request.datasource != DataSource.Android && request.datasource != DataSource.IOS)
                        result = APIResponseCode.GoToAppPay;
                    break;
                case (int)PayType.AliPayWap:
                    if (request.datasource != DataSource.Web)
                        result = APIResponseCode.GoToWebPay;
                    break;
                case (int)PayType.MpPay:
                    if (request.datasource != DataSource.Weixin)
                        result = APIResponseCode.GoToWeixinPay;
                    break;
                default:
                    throw new NotSupportedException();
            }
            return result;
        }

        bool CheckTuanForPay(TuanOffer tuan, out APIResponseCode code)
        {
            code = APIResponseCode.Success;
            if (tuan == null || tuan.Status == Status.Deleted)
            {
                code = APIResponseCode.TuanNotFound;
                return false;
            }
            if (tuan.BeginTime > DateTime.Now)
            {
                code = APIResponseCode.TuanNotStarted;
                return false;
            }
            if (tuan.EndTime < DateTime.Now)
            {
                code = APIResponseCode.TuanStopped;
                return false;
            }
            if (tuan.Status == Status.Freezed)
            {
                code = APIResponseCode.TuanFrozen;
                return false;
            }
            if (tuan.ShelfStatus == ShelfStatusType.ShelfOff)
            {
                code = APIResponseCode.TuanShelfOff;
                return false;
            }
            return true;
        }

        async Task<bool> InsertOrderAsync(Order order, List<OrderItem> items, List<OrderGoodsInfo> goodsList)
        {
            try
            {
                object[] arry = new object[1 + items.Count + goodsList.Count];
                arry[0] = order;
                for (int i = 0; i < items.Count; i++)
                {
                    arry[1 + i] = items[i];
                }
                int itemCount = items.Count;
                for (int i = 0; i < goodsList.Count; i++)
                {
                    arry[1 + itemCount + i] = goodsList[i];
                }
                return await _commonRepository.InsertAsync(arry);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                throw;
            }
        }

        APIResponseCode OrderPayed(Order order, int channel, string orderId, string payNumber, decimal fee, DateTime payTime)
        {
            if (order.PayCash != fee)
            {
                _log.Error("OrderPayedAsync fee invalid, order.PayCash:{0}, fee:{1}, orderId:{2}, payNumber:{3}", order.PayCash, fee, orderId, payNumber);
                //todo add check pay info task
                return APIResponseCode.Success;
            }
            List<OrderItem> items = _orderItemRepository.GetOrderItemsByOrderId(order.ID);
            if (items == null || items.Count == 0)
            {
                _log.Error("OrderPayedAsync order items not found, orderId:{0}, payNumber:{1}", orderId, payNumber);
                //todo add refund task
                return APIResponseCode.Success;
            }
            bool writeDbSuccess = false;
            bool isGroupOrder = false;
            if (order.TuanType == TuanType.Group && order.GroupId > 0)
            {
                isGroupOrder = true;
            }
            OrderItemLog orderLog = new OrderItemLog();
            //是否混合支付
            bool isMixedPay = false;
            if (order.UsedScore > 0)
            {
                isMixedPay = true;
                orderLog.OldOrderStatus = order.OrderStatus;
                orderLog.NewOrderStatus = OrderStatus.Paying;
                order.OrderStatus = OrderStatus.Paying;
            }
            else
            {
                orderLog.OldOrderStatus = order.OrderStatus;
                orderLog.NewOrderStatus = OrderStatus.Payed;
                order.OrderStatus = OrderStatus.Payed;
                order.SendCouponStatus = SendCouponStatus.Delivering;
            }
            string payInfo = string.Format("OrderPayed,channel:{0},number:{1},fee:{2},time:{3}", channel, payNumber, fee, payTime);

            orderLog.OrderId = order.ID;

            orderLog.OldCashPayStatus = order.CashPayStatus;
            orderLog.NewCashPayStatus = MoneyPayStatus.Payed;
            orderLog.OldPayNumber = order.PayNumber;
            orderLog.NewPayNumber = payNumber;
            orderLog.Version = order.Version + 1;
            orderLog.Content = payInfo;
            order.CashPayStatus = MoneyPayStatus.Payed;
            order.PayNumber = payNumber;
            order.PayTime = payTime;
            order.PayChannel = channel;


            List<OrderItemLog> logs = new List<OrderItemLog>(items.Count + 1);
            logs.Add(orderLog);
            foreach (OrderItem item in items)
            {
                OrderItemLog itemLog = new OrderItemLog();
                if (isMixedPay)
                {
                    itemLog.OldOrderStatus = item.OrderStatus;
                    itemLog.NewOrderStatus = OrderStatus.Paying;
                    item.OrderStatus = OrderStatus.Paying;
                }
                else
                {
                    itemLog.OldOrderStatus = item.OrderStatus;
                    itemLog.NewOrderStatus = OrderStatus.Payed;
                    item.OrderStatus = OrderStatus.Payed;
                }
                itemLog.OrderId = order.ID;
                itemLog.OrderItemId = item.ID;
                itemLog.OldCashPayStatus = item.CashPayStatus;
                itemLog.NewCashPayStatus = MoneyPayStatus.Payed;
                itemLog.OldPayNumber = item.OrderPayNumber;
                itemLog.NewPayNumber = payNumber;
                itemLog.Version = item.Version + 1;
                itemLog.Content = payInfo;
                logs.Add(itemLog);
                item.CashPayStatus = MoneyPayStatus.Payed;
                item.ScoreStatus = item.ItemScore > 0 ? OrderResourceStatus.WaitConsume : OrderResourceStatus.None;
                item.OrderPayNumber = payNumber;
                item.PayTime = payTime;
                item.PayChannel = channel;
            }
            writeDbSuccess = UpdateOrder(order, items, logs);
            if (!writeDbSuccess)
                return APIResponseCode.DBError;
            //混合支付，新增扣积分任务
            if (isMixedPay)
            {
                _taskCenter.CreateTask(new TaskInfo
                {
                    Key = TaskConstant.DeductScoreTaskKey,
                    Id = order.ID
                });
            }
            bool success = false;
            if (!isMixedPay)
            {
                //添加已售数量
                _tuanService.IncreTuanSaled(order.TuanId, order.BuyCount, order.ID);

                if (isGroupOrder)
                {
                    success = AddOfferedGroupSucceedTask(order);
                    if (!success)
                        return APIResponseCode.AddOfferedGroupTaskFailed;
                }
                else
                {
                    success = AddDeliveryCouponTask(order);
                    //新增新天地自动化营销任务
                    try
                    {
                        AddAutoMatetask(order);
                    }
                    catch (Exception ex)
                    {
                        _log.Info("新增新天地自动化营销任务异常:" + ex.Message);
                    }
                }
            }
            APIResponseCode code = APIResponseCode.Success;
            if (!success)
                code = APIResponseCode.AddDeliveryCouponTaskFailed;
            return code;
        }

        bool UpdateOrder(Order order, List<OrderItem> orderItems, List<OrderItemLog> logs)
        {
            try
            {
                logs.ForEach(l => { l.GenerateId(); l.Time = DateTime.Now; });
                object[] update = new object[1 + orderItems.Count];
                update[0] = order;
                for (int i = 0; i < orderItems.Count; i++)
                {
                    update[1 + i] = orderItems[i];
                }
                return _commonRepository.InsertAndUpdates(logs.ToArray(), update);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            return false;
        }


        bool UpdateRefundOrder(RefundOrder refundOrder, RefundOrderLog log, Order order, List<OrderItem> orderItems, List<OrderItemLog> logs)
        {
            try
            {
                List<object> insert = new List<object>(logs == null ? 0 : logs.Count + 1);
                insert.Add(log);
                if (logs != null)
                    insert.AddRange(logs);

                List<object> update = new List<object>(orderItems == null ? 0 : orderItems.Count + 2);
                update.Add(refundOrder);
                if (order != null)
                    update.Add(order);
                if (orderItems != null)
                    update.AddRange(orderItems);
                return _commonRepository.InsertAndUpdates(insert.ToArray(), update.ToArray());
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return false;
            }
        }



        async Task<bool> UpdateOrderAsync(Order order, OrderItemLog log)
        {
            try
            {
                log.GenerateId();
                log.Time = DateTime.Now;
                return await _commonRepository.InsertAndUpdateAsync(log, order);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            return false;
        }

        bool AddDeliveryCouponTask(Order order)
        {
            return _taskCenter.CreateTask(new TaskInfo
            {
                Key = TaskConstant.DeliveryCouponTaskKey,
                Id = order.ID,
            });
        }

        async Task<bool> AddPayCallbackTaskAsync(int channel, string orderId, string payNumber, decimal fee, DateTime payTime)
        {
            Hashtable context = new Hashtable();
            context.Add("channel", channel);
            context.Add("orderId", orderId);
            context.Add("payNumber", payNumber);
            context.Add("fee", fee);
            context.Add("payTime", payTime.ToString());
            return await _taskCenter.CreateTaskAsync(new TaskInfo
            {
                Key = TaskConstant.PayCallbackTaskKey,
                Id = channel + payNumber,
                Context = context
            });
        }

        ResponseModel<int> OnPayCallback(int channel, string orderId, string payNumber, decimal fee, DateTime payTime)
        {
            //payTime = payTime.ToLocalTime();
            _log.Debug("OnPayCallback called, channel:{0}, orderId:{1}, payNumber:{2}, fee:{3}, payTime:{4}", channel, orderId, payNumber, fee, payTime.ToString());
            var checkRes = CheckPayCallbackArg(channel, orderId, payNumber, fee, payTime);
            if (checkRes != null)
                return checkRes;
            APIResponseCode code = APIResponseCode.Success;


            using (var lockResult = distributedCache.DistributedLock(orderId, 1000))
            {
                if (!lockResult.GetLockResult())
                    return ResponseBuilder.Create(APIResponseCode.ResourceBusy);
                try
                {
                    Order order = _orderRepository.GetOrder(orderId);
                    if (order == null)
                    {
                        _log.Error("OnPayCallback order null, fee:{0}, orderId:{1}, payNumber:{2}", fee, orderId, payNumber);
                        code = APIResponseCode.Success;
                    }
                    else
                    {
                        switch (order.OrderStatus)
                        {
                            case OrderStatus.Created:
                                //正常支付成功
                                code = OrderPayed(order, channel, orderId, payNumber, fee, payTime);
                                break;
                            case OrderStatus.Init:
                            case OrderStatus.Expire:
                            case OrderStatus.GroupExpire:
                            case OrderStatus.UserCanceled:
                                //异常支付成功，系统退款
                                _log.Info("异常支付成功, orderId:{0}, orderStatus:{1}, payNumber:{2}, payTime:{3}, channel:{4}, fee:{5}", order.ID, order.OrderStatus, payNumber, payTime, channel, fee);
                                var refundRes = _orderRefundService.ApplySystemRefundOrder(order, "异常支付，订单状态为" + order.OrderStatus.GetDesc(), channel);
                                code = (APIResponseCode)refundRes.Code;
                                break;

                            case OrderStatus.Payed:
                                bool isAllPayed = false;
                                if (order.UsedScore > 0)
                                {
                                    if (order.ScoreStatus == OrderResourceStatus.Consumed)
                                    {
                                        isAllPayed = true;
                                    }
                                }
                                else
                                {
                                    isAllPayed = true;
                                }
                                if (isAllPayed)
                                {
                                    //是否拼单
                                    if (order.TuanType == TuanType.Group && order.GroupId > 0)
                                    {
                                        AddOfferedGroupSucceedTask(order);
                                    }
                                    else
                                    {
                                        //已支付，新增发券任务
                                        bool addTaskSuccess = AddDeliveryCouponTask(order);
                                        //新增新天地自动化营销任务
                                        try
                                        {
                                            AddAutoMatetask(order);
                                        }
                                        catch (Exception ex)
                                        {
                                            _log.Info("新增新天地自动化营销任务异常:" + ex.Message);
                                        }
                                        if (!addTaskSuccess)
                                            code = APIResponseCode.AddTaskFailed;
                                    }
                                }
                                break;
                            default:
                                break;
                        }
                    }
                    var result = ResponseBuilder.Create(code);
                    _log.Debug("OnPayCallback result, channel:{0}, orderId:{1}, payNumber:{2}, fee:{3}, payTime:{4}, code:{5}, message:{6}", channel, orderId, payNumber, fee, payTime, result.Code, result.Message);
                    return result;
                }
                catch (Exception ex)
                {
                    _log.Error("OnPayCallback exception, channel:{0}, orderId:{1}, payNumber:{2}, fee:{3}, payTime:{4} {5}", channel, orderId, payNumber, fee, payTime, ex);
                    return new ResponseModel<int> { Code = (int)APIResponseCode.Error, Message = ex.Message };
                }
            }
        }

        ResponseModel<int> CheckPayCallbackArg(int channel, string orderId, string payNumber, decimal fee, DateTime payTime)
        {
            if (payTime == DateTime.MinValue)
                return ResponseBuilder.Create(APIResponseCode.PayTimeEmpty);
            if (channel == (int)PayType.NoSelect)
                return ResponseBuilder.Create(APIResponseCode.ChannelEmpty);
            if (string.IsNullOrEmpty(orderId))
                return ResponseBuilder.Create(APIResponseCode.OrderIdEmpty);
            if (string.IsNullOrEmpty(payNumber))
                return ResponseBuilder.Create(APIResponseCode.PayNumberEmpty);
            if (fee <= 0)
                return ResponseBuilder.Create(APIResponseCode.FeeInvalid);
            return null;
        }

        bool OnPayCallbackTask(TaskRunInfo message)
        {
            Hashtable context = message.Context;
            string timeStr = context["payTime"].ToString();
            DateTime payTime = DateTime.Parse(timeStr);
            int channel = int.Parse(context["channel"].ToString());
            decimal fee = decimal.Parse(context["fee"].ToString());
            var res = OnPayCallback(channel, context["orderId"].ToString(), context["payNumber"].ToString(), fee, payTime);
            return res.Code == (int)APIResponseCode.Success;
        }


        /// <summary>
        /// 添加自动化营销任务
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        bool AddAutoMatetask(Order order)
        {
            return _taskCenter.CreateTask(new TaskInfo
            {
                Key = TaskConstant.AutomatemarketTaskKey,
                Id = order.ID
            });
        }

        /// <summary>
        /// 参加拼团，增加参团人数
        /// </summary>
        /// <param name="groupId"></param>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        public async Task<ResponseModel<int>> UpdateGroupOfferedNumber(long groupId, long mallId, long tuanId)
        {
            try
            {
                await _groupFoundRepository.UpdateGroupOfferedNumber(groupId, mallId, tuanId);
                return ResponseBuilder.Create(APIResponseCode.Success);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return ResponseBuilder.Create(APIResponseCode.DBError);
            }
        }
        //
        /// <summary>
        /// 参加拼团，增加参团人数
        /// </summary>
        /// <param name="groupId"></param>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        public async Task<ResponseModel<int>> UpdateGroupOfferedNumberInc(long groupId, long mallId, long tuanId, int groupPeopleNumber)
        {
            try
            {
                var joinResult = await _groupFoundRepository.UpdateGroupOfferedNumberInc(groupId, mallId, tuanId, groupPeopleNumber);
                if (!joinResult)
                {
                    return ResponseBuilder.Create(APIResponseCode.GroupIsFull);
                }
                return ResponseBuilder.Create(APIResponseCode.Success);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return ResponseBuilder.Create(APIResponseCode.DBError);
            }
        }

        /// <summary>
        /// 添加拼团订单业务处理逻辑
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        bool AddOfferedGroupSucceedTask(Order order)
        {
            return _taskCenter.CreateTask(new TaskInfo
            {
                Key = TaskConstant.OfferedGroupSucceedTaskKey,
                Id = order.ID
            });
        }

        #region  到期自动成团任务
        bool OnExpireFoundGroupTask(TaskRunInfo message)
        {
            if (message.IsExpire())
                return true;

            APIResponseCode code = APIResponseCode.Success;

            Hashtable context = message.Context;
            long mallId = int.Parse(message.Context["MallID"].ToString());
            long tuanId = long.Parse(message.Context["TuanId"].ToString());
            long groupId = long.Parse(message.Context["GroupId"].ToString());

            if (mallId > 0 && tuanId > 0 && groupId > 0)
            {
                code = DoAutoFoundGroup(mallId, tuanId, groupId);
            }
            return code == APIResponseCode.Success;
        }

        APIResponseCode DoAutoFoundGroup(long mallId, long tuanId, long groupId)
        {
            var tuan = _tuanQueryService.GetTuanSync(mallId, tuanId);
            if (tuan == null)
            {
                return APIResponseCode.TuanNotFound;
            }

            var groupFoundInfo = _groupFoundRepository.GetGroupFoundSync(mallId, tuanId, groupId);
            if (groupFoundInfo == null)
            {
                return APIResponseCode.GroupIsNotExist;
            }
            //拼团成功返回true
            if (groupFoundInfo.GroupStatus == GroupStatus.SpellSuccess || groupFoundInfo.GroupStatus == GroupStatus.SpellFailed)
            {
                return APIResponseCode.Success;
            }
            //获取拼团已参团记录(参团中，参团成功)
            List<OfferedGroupStatus> statusList = new List<OfferedGroupStatus>();
            statusList.Add(OfferedGroupStatus.Offering);
            statusList.Add(OfferedGroupStatus.OfferedSuccess);
            var groupItemList = _groupItemRepository.GetGroupItemListSync(mallId, tuanId, groupId, statusList);

            if (groupItemList.Count <= 0)
            {
                return APIResponseCode.GroupItemIsNotExist;
            }
            var orderIdList = groupItemList.Select(it => it.OrderId).Distinct().ToList();
            var orderList = _orderRepository.GetGroupOrder(mallId, tuanId, groupId, orderIdList);
            if (orderList.Count > 0)
            {

                var notPaidOrderList = orderList.Where(it => it.OrderStatus == OrderStatus.Created || it.OrderStatus == OrderStatus.Paying).ToList();
                string resourceId = string.Format("tuan_expirefoundgroup_{0}", groupId);
                int lockExpire = 100 * orderList.Count;
                lockExpire = lockExpire > 1000 ? lockExpire : 1000;
                using (var lockResult = distributedCache.DistributedLock(resourceId, lockExpire))
                {
                    if (!lockResult.GetLockResult())
                    {
                        return APIResponseCode.ResourceBusy;
                    }

                    //到期自动成团
                    if (tuan.IsFormedAtMaturity)
                    {
                        //更改拼团状态
                        groupFoundInfo.GroupStatus = GroupStatus.SpellSuccess;
                        groupFoundInfo.FormSuccessTime = groupFoundInfo.ExpireTime;
                        groupFoundInfo.FoundGroupWay = FoundGroupWayType.SystemAuto;
                        _groupFoundRepository.UpdateGroupResultSync(groupFoundInfo);
                        //需回滚库存数量
                        var roallBackStock = 0;
                        foreach (var order in orderList)
                        {
                            if (order.OrderStatus == OrderStatus.Payed)
                            {
                                //新增发券业务
                                AddDeliveryCouponTask(order);
                                //新天地自动化营销
                                AddAutoMatetask(order);

                                //改变订单团购状态
                                List<OrderItemLog> logs = new List<OrderItemLog>();
                                OrderItemLog orderLog = new OrderItemLog();
                                orderLog.OrderId = order.ID;
                                orderLog.OldGroupStatus = order.GroupStatus;
                                orderLog.NewGroupStatus = GroupStatus.SpellSuccess;

                                string logInfo = string.Format("拼单成功,拼团号:{0}", order.GroupId);
                                orderLog.Version = order.Version + 1;
                                orderLog.Content = logInfo;
                                logs.Add(orderLog);
                                order.GroupStatus = GroupStatus.SpellSuccess;
                                UpdateOrder(order, new List<OrderItem>(), logs);
                            }
                            else if (order.OrderStatus == OrderStatus.Created)
                            {
                                //过期订单中已有回退库存操作
                                AddCloseOrderAtOnceTask(order.ID, "拼团已过期", OrderStatus.GroupExpire);
                            }
                            else if (order.OrderStatus == OrderStatus.Paying)
                            {
                                //自动退款
                                var res = _orderRefundService.ApplySystemRefundOrder(order, "拼团已过期,系统退款", order.PayChannel);
                                if (res.Code == (int)APIResponseCode.Success)
                                {
                                    //订单关闭
                                    AddCloseOrderAtOnceTask(order.ID, "拼团已过期", OrderStatus.GroupExpire);
                                }
                            }
                            else
                            {
                                continue;
                            }
                        }
                        //计算需返还的库存
                        var masterGroupItem = groupItemList.Where(it => it.IdentityType == GroupIdentityType.Leader).FirstOrDefault();
                        int notOfferedNumber = groupFoundInfo.GroupPeopleNumber - groupFoundInfo.OfferedNumber;
                        roallBackStock = notPaidOrderList != null && notPaidOrderList.Count > 0 ? notPaidOrderList.Count + notOfferedNumber : notOfferedNumber;
                        if (masterGroupItem != null && roallBackStock > 0)
                        {
                            //退库存
                            _tuanService.RollbackStock(tuanId, roallBackStock, masterGroupItem.OrderId);
                        }
                    }
                    //未勾选到期自动成团 退款退积分
                    else
                    {
                        //更改拼团状态
                        groupFoundInfo.GroupStatus = GroupStatus.SpellFailed;
                        groupFoundInfo.FormFailedTime = groupFoundInfo.ExpireTime;
                        _groupFoundRepository.UpdateGroupResultSync(groupFoundInfo);

                        //获取订单扩展表
                        var orderExtendList = _orderExtendRepository.GetByIdsSync(orderIdList);

                        foreach (var order in orderList)
                        {
                            if (order.OrderStatus == OrderStatus.Payed)
                            {
                                //已扣除的库存
                                int deductedStock = order.BuyCount - 1;
                                if (order.UserId == groupFoundInfo.UserId)
                                {
                                    deductedStock = order.BuyCount + groupFoundInfo.GroupPeopleNumber - 1;
                                }
                                //退库存
                                _tuanService.RollbackStock(order.TuanId, deductedStock, order.ID);

                                //获取订单扩展表
                                var orderExtend = orderExtendList.Where(p => p.ID == order.ID).FirstOrDefault();


                                //团购用户购买数
                                if (orderExtend != null && orderExtend.BuyLimitExtend != null)
                                {
                                    //全局限购
                                    if (orderExtend.BuyLimitExtend.GeneralDeducted)
                                    {
                                        //退可购买数
                                        _tuanService.RollbackUserBuyLimit(order.TuanId, order.UserId, order.BuyCount, order.ID);
                                    }
                                    //每月限购
                                    if (orderExtend.BuyLimitExtend.MonthDeducted)
                                    {
                                        _tuanService.RollbackTuanCyclicUserBuyLimit(order.TuanId, order.UserId, order.BuyCount, order.ID, BuyLimitType.Month, order.CreateTime);
                                    }
                                    else if (orderExtend.BuyLimitExtend.WeekDeducted)
                                    {
                                        _tuanService.RollbackTuanCyclicUserBuyLimit(order.TuanId, order.UserId, order.BuyCount, order.ID, BuyLimitType.Week, order.CreateTime);
                                    }
                                    else if (orderExtend.BuyLimitExtend.DayDeducted)
                                    {
                                        _tuanService.RollbackTuanCyclicUserBuyLimit(order.TuanId, order.UserId, order.BuyCount, order.ID, BuyLimitType.Day, order.CreateTime);
                                    }
                                }

                                //拼单失败,系统退款，已有退积分任务
                                _taskCenter.CreateTask(new TaskInfo
                                {
                                    Key = TaskConstant.SystemRefundTaskKey,
                                    Id = order.ID,
                                    Context = new System.Collections.Hashtable { { "refundReason", "拼单失败,系统退款" }, { "channel", order.PayChannel.ToString() } }
                                });

                                //进行新版营销活动相关回收
                                _tuanService.CreateRollbackActivityOrderAsync(order.TuanId, order.UserId, order.MallId, order.ID).Wait();
                            }
                            else if (order.OrderStatus == OrderStatus.Created)
                            {
                                //过期订单中已有回退库存操作
                                AddCloseOrderAtOnceTask(order.ID, "拼单已过期", OrderStatus.GroupExpire);
                            }
                            else if (order.OrderStatus == OrderStatus.Paying)
                            {
                                //自动退款
                                var res = _orderRefundService.ApplySystemRefundOrder(order, "拼团已过期,系统退款", order.PayChannel);
                                if (res.Code == (int)APIResponseCode.Success)
                                {
                                    //订单关闭
                                    AddCloseOrderAtOnceTask(order.ID, "拼团已过期", OrderStatus.ScoreDeductFailed);
                                }
                            }
                        }
                    }
                    //新增拼团通知任务
                    AddGroupResultMessageTask(mallId, tuanId, groupId);
                }
            }
            return APIResponseCode.Success;
        }
        #endregion


        #region 人数足够自动成团任务

        bool OnEnoughPeopleGroupTask(TaskRunInfo message)
        {
            if (message.IsExpire())
                return true;

            APIResponseCode code = APIResponseCode.Success;

            Hashtable context = message.Context;
            long mallId = int.Parse(message.Context["MallID"].ToString());
            long tuanId = long.Parse(message.Context["TuanId"].ToString());
            long groupId = long.Parse(message.Context["GroupId"].ToString());

            if (mallId > 0 && tuanId > 0 && groupId > 0)
            {
                code = DoEnoughPeopleFoundGroup(mallId, tuanId, groupId);
            }
            return code == APIResponseCode.Success;
        }

        APIResponseCode DoEnoughPeopleFoundGroup(long mallId, long tuanId, long groupId)
        {
            var tuan = _tuanQueryService.GetTuanSync(mallId, tuanId);
            if (tuan == null)
            {
                return APIResponseCode.TuanNotFound;
            }
            var groupFoundInfo = _groupFoundRepository.GetGroupFoundSync(mallId, tuanId, groupId);
            if (groupFoundInfo == null)
            {
                return APIResponseCode.GroupIsNotExist;
            }
            //拼团成功返回true
            if (groupFoundInfo.GroupStatus == GroupStatus.SpellSuccess || groupFoundInfo.GroupStatus == GroupStatus.SpellFailed)
            {
                return APIResponseCode.Success;
            }
            //获取拼团参团成功记录
            var groupItemList = _groupItemRepository.GetGroupItemListSync(mallId, tuanId, groupId, OfferedGroupStatus.OfferedSuccess);
            if (groupItemList.Count <= 0)
            {
                return APIResponseCode.GroupItemIsNotExist;
            }
            if (groupItemList.Count == groupFoundInfo.GroupPeopleNumber && groupFoundInfo.GroupPeopleNumber == groupFoundInfo.OfferedNumber)
            {
                var orderIdList = groupItemList.Select(it => it.OrderId).Distinct().ToList();
                var orderList = _orderRepository.GetGroupOrder(mallId, tuanId, groupId, orderIdList);
                if (orderList.Count > 0)
                {
                    string resourceId = string.Format("tuan_enoughpeoplegroup_{0}", groupId);
                    int lockExpire = 100 * orderList.Count;
                    lockExpire = lockExpire > 1000 ? lockExpire : 1000;
                    using (var lockResult = distributedCache.DistributedLock(resourceId, lockExpire))
                    {

                        if (!lockResult.GetLockResult())
                        {
                            return APIResponseCode.ResourceBusy;
                        }

                        //更改拼团状态
                        groupFoundInfo.GroupStatus = GroupStatus.SpellSuccess;
                        groupFoundInfo.FormSuccessTime = DateTime.Now;
                        groupFoundInfo.FoundGroupWay = FoundGroupWayType.ActiveJoin;
                        _groupFoundRepository.UpdateGroupResultSync(groupFoundInfo);

                        foreach (var order in orderList)
                        {
                            //新增发券业务
                            AddDeliveryCouponTask(order);
                            //新天地自动化营销
                            AddAutoMatetask(order);
                            //改变订单状态
                            List<OrderItemLog> logs = new List<OrderItemLog>();
                            OrderItemLog orderLog = new OrderItemLog();
                            orderLog.OrderId = order.ID;
                            orderLog.OldGroupStatus = order.GroupStatus;
                            orderLog.NewGroupStatus = GroupStatus.SpellSuccess;

                            string logInfo = string.Format("拼单成功,拼团号:{0}", order.GroupId);
                            orderLog.Version = order.Version + 1;
                            orderLog.Content = logInfo;

                            logs.Add(orderLog);
                            order.GroupStatus = GroupStatus.SpellSuccess;
                            UpdateOrder(order, new List<OrderItem>(), logs);
                        }
                        //新增拼团通知任务
                        AddGroupResultMessageTask(mallId, tuanId, groupId);
                    }
                }
            }
            return APIResponseCode.Success;
        }

        #endregion

        /// <summary>
        /// 关闭订单任务
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="reason"></param>
        /// <param name="orderStatus"></param>
        /// <returns></returns>
        bool AddCloseOrderAtOnceTask(string orderId, string reason, OrderStatus orderStatus)
        {
            Hashtable context = new Hashtable();
            context.Add("ColsedReason", reason);
            context.Add("ClosedStatus", orderStatus.ToString());

            return _taskCenter.CreateTask(new TaskInfo
            {
                Key = TaskConstant.ClosedOrderAtOnceTaskKey,
                Id = orderId,
                Context = context
            });
        }


        #region 扣积分任务
        /// <summary>
        /// 扣积分任务
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public bool OnDeductScoreTask(TaskRunInfo message)
        {
            Order order = _orderRepository.GetOrder(message.InfoId);
            if (order == null || order.UsedScore <= 0)
            {
                return true;
            }
            if (message.IsExpire())
            {
                return DeductScoreFailed(order, OrderStatus.ScoreDeductFailed, message.RetryCount);
            }
            else
            {
                return RunDeductScoreTask(order, message.RetryCount);
            }
        }
        /// <summary>
        /// 积分扣除失败
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        bool DeductScoreFailed(Order order, OrderStatus closeOrderStatus, int retryCount = 0)
        {
            _log.Info("经过" + retryCount + "次抵扣积分失败，订单需关闭，订单状态:" + order.OrderStatus.ToString() + "积分状态:" + order.ScoreStatus);
            var success = true;
            if (order.ScoreStatus == OrderResourceStatus.Consumed || order.ScoreStatus == OrderResourceStatus.ConsumeFailed)
                return success;
            if (order.CashPayStatus == MoneyPayStatus.Payed)
            {
                string refundReason = closeOrderStatus.GetDesc() + ",系统退款";
                //自动退款
                var res = _orderRefundService.ApplySystemRefundOrder(order, refundReason, order.PayChannel);

                if (res.Code == (int)APIResponseCode.Success)
                {
                    //订单关闭
                    success = AddCloseOrderAtOnceTask(order.ID, closeOrderStatus.GetDesc(), closeOrderStatus);
                }
                else
                {
                    success = false;
                }
            }
            return success;
        }
        /// <summary>
        /// 运行积分扣除Task
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        bool RunDeductScoreTask(Order order, int retryCount = 0)
        {
            _log.Info("第" + retryCount + "次，调用积分扣除接口，订单状态:" + order.OrderStatus.ToString() + "积分状态:" + order.ScoreStatus);

            if (order.OrderStatus == OrderStatus.GroupExpire)
            {
                return DeductScoreFailed(order, OrderStatus.GroupExpire, retryCount);
            }
            else if (order.OrderStatus == OrderStatus.Expire)
            {
                return DeductScoreFailed(order, OrderStatus.Expire, retryCount);
            }
            else if (order.OrderStatus != OrderStatus.Paying)
            {
                return true;
            }

            var orderItems = _orderItemRepository.GetOrderItemsByOrderId(order.ID);
            if (orderItems == null || orderItems.Count == 0)
                return true;

            OrderResourceStatus oldScoreStatus = order.ScoreStatus;
            string resourceId = string.Format("tuan_deductscore_{0}", order.ID);
            int lockExpire = 1000;
            using (var lockResult = distributedCache.DistributedLock(resourceId, lockExpire))
            {
                if (!lockResult.GetLockResult())
                    return false;
                bool isDeductScore = false;
                if (order.UsedScore > 0)
                {
                    var logSb = new StringBuilder();
                    try
                    {
                        //验证积分
                        var mallCardResponse = ClientUser.Service.Client.APIClient.GetInstance.GetMallCard(new ClientUser.Service.ContractModel.MallCardGetRequest
                        {
                            MallID = order.MallId,
                            UserID = order.UserId,
                            ISRealBonus = true,
                            IsDynamicCode = false
                        });
                        if (mallCardResponse != null && mallCardResponse.Data != null)
                        {
                            //积分不足
                            if (mallCardResponse.Data.Bonus < Convert.ToDouble(order.UsedScore))
                            {
                                var result = DeductScoreFailed(order, OrderStatus.ScoreDeductFailed, retryCount);
                                _log.Info("订单号:" + order.ID + ",第" + retryCount + "次，调用积分扣除接口，积分不足:");
                                return result;
                            }
                        }
                        //抵扣积分
                        var bonusRequest = new ClientUser.Service.ContractModel.BonusPostRequest
                        {
                            MallID = order.MallId,
                            Bonus = -order.UsedScore,
                            UserID = order.UserId,
                            BonusAction = ClientUser.Enum.BonusAction.Groupon_Redu,
                            BonusTime = DateTime.Now,
                            RefID = order.ID,
                            Reason = "积分抵团购",
                        };
                        //扣积分接口
                        var bonusResponse = ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonus(bonusRequest);
                        _log.Info("第" + retryCount + "次，调用积分扣除接口，订单状态:" + order.OrderStatus.ToString() + ",抵扣结果:" + bonusResponse.Code.ToString());
                        if (bonusResponse.Code == CodeEnum.Success.GetValue() || bonusResponse.Code == CodeEnum.RepeatSubmit.GetValue())
                        {
                            order.ScoreStatus = OrderResourceStatus.Consumed;
                            isDeductScore = true;
                        }
                        //积分不足
                        else if (bonusResponse.Code == ClientUser.Code.BonusCodeEnum.BonusLessError.GetValue())
                        {
                            var result = DeductScoreFailed(order, OrderStatus.ScoreDeductFailed, retryCount);
                            _log.Info("第" + retryCount + "次，调用积分扣除接口，订单状态:" + order.OrderStatus.ToString() + ",扣除失败结果:" + result);
                            return result;
                        }
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
                else
                {
                    return true;
                }
                if (!isDeductScore)
                {
                    return false;
                }
                List<OrderItemLog> logs = new List<OrderItemLog>(orderItems.Count + 1);


                //判断现有订单状态,是否过期
                order = _orderRepository.GetOrder(order.ID);
                bool isOrderExpire = false;
                OrderItemLog orderLog = new OrderItemLog(order);
                orderLog.OldScoreStatus = oldScoreStatus;
                orderLog.NewScoreStatus = OrderResourceStatus.Consumed;
                order.ScoreStatus = OrderResourceStatus.Consumed;
                if (order.OrderStatus == OrderStatus.Expire || order.OrderStatus == OrderStatus.GroupExpire)
                {
                    isOrderExpire = true;
                    orderItems = _orderItemRepository.GetOrderItemsByOrderId(order.ID);
                }
                else
                {
                    orderLog.OldOrderStatus = order.OrderStatus;
                    orderLog.NewOrderStatus = OrderStatus.Payed;
                    order.OrderStatus = OrderStatus.Payed;
                    order.SendCouponStatus = SendCouponStatus.Delivering;
                }
                orderLog.Content = "积分抵团购";
                logs.Add(orderLog);

                //改变订单积分状态
                foreach (OrderItem item in orderItems)
                {
                    OrderItemLog itemLog = new OrderItemLog(item);
                    if (item.ItemScore > 0)
                    {
                        itemLog.OldScoreStatus = item.ScoreStatus;
                        itemLog.NewScoreStatus = OrderResourceStatus.Consumed;
                        itemLog.Content = "积分抵团购,支付完成";
                        item.ScoreStatus = OrderResourceStatus.Consumed;
                    }
                    else
                    {
                        itemLog.Content = "支付完成";
                    }
                    if (!isOrderExpire)
                    {
                        itemLog.OldOrderStatus = item.OrderStatus;
                        itemLog.NewOrderStatus = OrderStatus.Payed;
                        item.OrderStatus = OrderStatus.Payed;
                    }
                    logs.Add(itemLog);
                }
                //订单过期,退积分
                if (isOrderExpire)
                {
                    if (!string.IsNullOrEmpty(order.SystemRefundOrderId))
                    {
                        var refundOrder = _orderRefundService.GetRefundOrder(order.SystemRefundOrderId);
                        RefundOrderLog refundOrderLog = new RefundOrderLog(refundOrder);
                        refundOrderLog.OldScoreRefundStatus = refundOrder.ScoreRefundStatus;
                        refundOrderLog.NewScoreRefundStatus = OrderResourceStatus.Returning;
                        refundOrderLog.Content = "异常抵扣积分,之前退还积分:" + refundOrder.Score + "分,现需退还积分:" + order.UsedScore + "分";
                        refundOrder.ScoreRefundStatus = OrderResourceStatus.Returning;
                        refundOrder.Score = order.UsedScore;
                        var isRollBackScore = UpdateRefundOrder(refundOrder, refundOrderLog, order, orderItems, logs);
                        if (isRollBackScore)
                        {
                            _taskCenter.CreateTask(new TaskInfo
                            {
                                Key = TaskConstant.ReturnScoreTaskKey,
                                Id = order.SystemRefundOrderId,
                                IsNeedGuid = true
                            });
                        }
                    }
                    return true;
                }

                var success = UpdateOrder(order, orderItems, logs);

                if (!success)
                    return false;

                //增加已售数量
                _tuanService.AddSaledNumberSync(order.TuanId, order.ID, order.BuyCount);
                //拼团增加参团成功逻辑
                if (order.TuanType == TuanType.Group && order.GroupId > 0)
                {
                    success = AddOfferedGroupSucceedTask(order);
                }
                //其余团购发券
                else
                {
                    success = AddDeliveryCouponTask(order);
                    //新增新天地自动化营销任务
                    try
                    {
                        AddAutoMatetask(order);
                    }
                    catch (Exception ex)
                    {

                    }
                }
                return success;
            }
        }
        #endregion

        #region  拼团结果通知任务
        bool OnGroupResultMessageTask(TaskRunInfo message)
        {
            try
            {
                APIResponseCode code = APIResponseCode.Success;
                Hashtable context = message.Context;
                long mallId = int.Parse(message.Context["MallID"].ToString());
                long tuanId = long.Parse(message.Context["TuanId"].ToString());
                long groupId = long.Parse(message.Context["GroupId"].ToString());

                if (mallId > 0 && tuanId > 0 && groupId > 0)
                {
                    code = RunGroupResultMessageTask(mallId, tuanId, groupId);
                }
                return code == APIResponseCode.Success;
            }
            catch
            {
                return true;
            }
        }
        /// <summary>
        /// 运行拼团结果通知任务
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        APIResponseCode RunGroupResultMessageTask(long mallId, long tuanId, long groupId)
        {
            var groupFoundInfo = _groupFoundRepository.GetGroupFoundSync(mallId, tuanId, groupId);
            if (groupFoundInfo == null)
            {
                return APIResponseCode.GroupIsNotExist;
            }
            //拼团中返回true
            if (groupFoundInfo.GroupStatus != GroupStatus.SpellSuccess && groupFoundInfo.GroupStatus != GroupStatus.SpellFailed)
            {
                return APIResponseCode.Success;
            }
            //获取参团成功记录
            var groupItemList = _groupItemRepository.GetGroupItemListSync(mallId, tuanId, groupId, OfferedGroupStatus.OfferedSuccess);
            if (groupItemList.Count <= 0)
            {
                return APIResponseCode.GroupItemIsNotExist;
            }
            var orderIdList = groupItemList.Select(it => it.OrderId).Distinct().ToList();
            var orderList = _orderRepository.GetGroupOrder(mallId, tuanId, groupId, orderIdList);
            if (orderList.Count > 0)
            {
                string resourceId = string.Format("tuan_groupresultmessage_{0}", groupId);
                List<Order> groupSuccessList = new List<Order>();
                //拼团人员昵称
                string groupMembersName = string.Empty;
                if (groupFoundInfo.GroupStatus == GroupStatus.SpellSuccess)
                {
                    groupSuccessList = orderList.Where(it => it.GroupStatus == GroupStatus.SpellSuccess).ToList();
                    for (int i = 0; i < groupSuccessList.Count; i++)
                    {
                        if (i == 0)
                        {
                            groupMembersName += groupSuccessList[i].NickName;
                        }
                        else
                        {
                            groupMembersName += "、" + groupSuccessList[i].NickName;
                        }
                    }
                }
                //var request = new MessageCenter.Protocol.Std.TemplateMessage
                //{
                //    BusinessId = "group",
                //    BusinessModuleId = "group",
                //    BusinessNodeId = "spellgroupsuccess",
                //    MallId = (int)groupFoundInfo.MallId
                //};
                //var parameters = new Dictionary<string, string>();
                Mc.MessageCenter2.Client.Std.contract.SendMessageRequest sendMessageRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                {
                    Module = "group",
                    Order = new MessageCenter2.Client.Std.contract.OrderCollection(),
                    MallId = groupFoundInfo.MallId,
                };
                foreach (var order in orderList)
                {
                    if (order.GroupStatus == GroupStatus.SpellSuccess)
                    {
                        //request.BusinessNodeId = "spellgroupsuccess";
                        //parameters = new Dictionary<string, string> {
                        //    { "OrderId",order.ID},
                        //    { "GroupMembers",groupMembersName},
                        //    { "Cash",order.PayCash.ToString() },
                        //    { "TuanName",order.TuanName },
                        //};

                        sendMessageRequest.Event = "spellgroupsuccess";
                        var parameters = new Dictionary<string, string> {
                            { "OrderId",order.ID},
                            { "GroupMembers",groupMembersName},
                            { "Cash",order.PayCash.ToString() },
                            { "TuanName",order.TuanName },
                        };
                        sendMessageRequest.Parameters = parameters;
                    }
                    else if (order.GroupStatus == GroupStatus.SpellFailed)
                    {
                        //request.BusinessNodeId = "spellgroupfailure";
                        //parameters = new Dictionary<string, string> {
                        //    { "OrderId",order.ID},
                        //    { "GoodsAmount",order.PayCash.ToString() },
                        //    { "RefundAmont",order.PayCash.ToString() },
                        //    { "TuanName",order.TuanName },
                        //};
                        sendMessageRequest.Event = "spellgroupfailure";
                        var parameters = new Dictionary<string, string> {
                            { "OrderId",order.ID},
                            { "GoodsAmount",order.PayCash.ToString() },
                            { "RefundAmont",order.PayCash.ToString() },
                            { "TuanName",order.TuanName },
                        };
                        sendMessageRequest.Parameters = parameters;
                    }
                    //request.UserId = order.UserId;
                    //request.Parameters = parameters;
                    //Mc.MessageCenter.Client.Std.TemplateMessageService.Instance.Send(request);

                    sendMessageRequest.UserAuth = new MessageCenter2.Client.Std.contract.UserAuth()
                    {
                        UserId = order.UserId
                    };

                    Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync(sendMessageRequest);
                }

            }
            return APIResponseCode.Success;
        }

        /// <summary>
        /// 新增拼团通知任务
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        bool AddGroupResultMessageTask(long mallId, long tuanId, long groupId)
        {
            try
            {
                Hashtable context = new Hashtable();
                context.Add("MallID", mallId);
                context.Add("TuanId", tuanId);
                context.Add("GroupId", groupId);
                return _taskCenter.CreateTask(new TaskInfo
                {
                    Key = TaskConstant.GroupResultMessageTaskKey,
                    Id = groupId.ToString(),
                    Context = context,
                    IsNeedGuid = true
                });
            }
            catch (Exception)
            {
                return false;

            }
        }
        #endregion



        #region 积分拆分逻辑
        void GetOrderItemsScoreCash(CreateRequest request, List<OrderItem> items, decimal orderCash)
        {
            decimal remainCash = orderCash;
            long remainScore = request.UsedScore;

            long itemScore = 0;
            //平均分配后多出的积分
            long spareScore = 0;
            decimal itemCash = 0;
            //平均分配后多出的金额
            decimal spareCash = 0;
            if (request.IsUseScroe && remainScore > 0)
            {
                //计算每个订单项使用的积分,取整
                itemScore = request.UsedScore / request.Count;
                spareScore = remainScore - itemScore * request.Count;
                //计算每个订单项使用的金额，以分为单位
                var itemCent = Math.Floor(remainCash * 100 / request.Count);
                itemCash = Math.Round(itemCent * Convert.ToDecimal("0.01"), 2);
                //空出金额
                spareCash = remainCash - itemCash * request.Count;
            }
            int i = 0;
            foreach (var item in items)
            {
                //计算订单详情价格
                if (request.IsUseScroe && request.UsedScore > 0)
                {
                    if (remainScore > 0)
                    {
                        item.ScoreStatus = OrderResourceStatus.WaitConsume;
                    }
                    //最后的订单项,承担最后的计算
                    if (i == (request.Count - 1))
                    {
                        item.ItemCash = remainCash;
                        item.ItemScore = remainScore;
                    }
                    else
                    {
                        //计算订单项金额
                        if (spareCash > 0)
                        {
                            decimal presentCash = itemCash + (decimal)0.01;
                            item.ItemCash = presentCash;
                            remainCash -= presentCash;
                            spareCash -= (decimal)0.01;
                        }
                        else
                        {
                            item.ItemCash = itemCash;
                            remainCash -= itemCash;

                        }

                        //long itemScore = request.UsedScore / request.Count;
                        //计算积分
                        //四舍五入计算每个订单项使用的积分
                        if (itemScore > 0)
                        {
                            if (spareScore > 0)
                            {
                                long presentScore = itemScore + 1;
                                item.ItemScore = presentScore;
                                remainScore -= presentScore;
                                spareScore -= 1;
                            }
                            else
                            {
                                item.ItemScore = itemScore;
                                remainScore -= itemScore;
                            }

                        }
                        else
                        {
                            //积分无法整除（使用积分数小于订单项），则每个订单项使用积分为1
                            if (remainScore > 0)
                            {
                                item.ItemScore = 1;
                                remainScore -= 1;
                            }
                            else
                            {
                                item.ItemScore = 0;
                                remainScore = 0;
                            }
                        }
                    }
                }
                else
                {
                    if (i == (request.Count - 1))
                    {
                        item.ItemCash = remainCash;
                    }
                    else
                    {
                        itemCash = Math.Round(orderCash / request.Count, 2);
                        item.ItemCash = itemCash;
                        remainCash -= itemCash;
                    }
                }
                i++;
            }
        }
        #endregion


        #region 通用处理方法


        /// <summary>
        /// 根据券使用状态获取团购券的状态
        /// </summary>
        /// <param name="useCouponState"></param>
        /// <returns></returns>
        private TuanCouponUseStatus GetTuanCouponUseStatus(UseCouponState useCouponState)
        {
            TuanCouponUseStatus tuanCouponUseStatus = TuanCouponUseStatus.Normal;

            switch (useCouponState)
            {

                case UseCouponState.Expire:
                    tuanCouponUseStatus = TuanCouponUseStatus.Expire; break;
                case UseCouponState.Used:
                    tuanCouponUseStatus = TuanCouponUseStatus.Used; break;
                case UseCouponState.Abandoned:
                    tuanCouponUseStatus = TuanCouponUseStatus.Abandoned; break;
                case UseCouponState.GroupbuyCancel:
                    tuanCouponUseStatus = TuanCouponUseStatus.GroupbuyCancel; break;

                default:
                    tuanCouponUseStatus = TuanCouponUseStatus.Normal; break;
            }
            return tuanCouponUseStatus;
        }
        #endregion
    }
}
