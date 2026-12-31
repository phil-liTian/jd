using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Data.MongoRepositorys.Order;
using Mc.PayCenter.Data.MongoRepositorys.PayChannels;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.PaymentProvider;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Responses;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Cache;
using MongoDB.Driver;
using Newtonsoft.Json.Linq;
using System.Diagnostics;

namespace Mc.PayCenter.Service
{
    /// <summary>
    /// 支付单处理服务实现
    /// </summary>
    [DependencyIoc(typeof(IPaymentOrderService))]
    public class PaymentOrderService : IPaymentOrderService
    {
        private readonly IPaymentOrderRepository _repository;
        readonly IOrderQueryTaskRepository _orderQueryTaskRepository;
        //readonly IPaymentProviderFactory _providerFactory;
        readonly IPayOrderExtendRepository _orderExtendRepository;
        readonly IAppAccountRepository _appAccountRepository;
        readonly IMcPayProcess _payProcess;
        readonly IPayAccountService _payAccountService;
        readonly IOrderLogService _orderLogService;
        readonly IAccountRouteConfigRepository _accountRouteConfigRepository;
        readonly IRefundOrderRepository _refundOrderRepository;
        readonly IOrderCloseTaskRepository _orderCloseRep;
        readonly ICacheService _cacheService;
        readonly Log _log = new Log("PaymentOrderService");
        readonly IOrderCreateTaskRepository orderCreateTaskRepository = null;
        readonly IDistributedCache distributedCache = null;
        readonly IUrlRouteConfigRepository urlRouteConfigRepository;

        readonly IPaymentOrderFlowRepository _paymentOrderFlowRep = null;

        readonly PaymentProviderFactory paymentProviderFactory = null;

        public PaymentOrderService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _repository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
            //_providerFactory = ObjectFactory.GetInstance<IPaymentProviderFactory>(_services);
            _orderQueryTaskRepository = ObjectFactory.GetInstance<IOrderQueryTaskRepository>(_services);
            _orderExtendRepository = ObjectFactory.GetInstance<IPayOrderExtendRepository>(_services);
            _appAccountRepository = ObjectFactory.GetInstance<IAppAccountRepository>(_services);
            _payProcess = ObjectFactory.GetInstance<IMcPayProcess>(_services);
            _payAccountService = ObjectFactory.GetInstance<IPayAccountService>(_services);
            _orderLogService = ObjectFactory.GetInstance<IOrderLogService>(_services);
            _accountRouteConfigRepository = ObjectFactory.GetInstance<IAccountRouteConfigRepository>(_services);
            _refundOrderRepository = ObjectFactory.GetInstance<IRefundOrderRepository>(_services);
            _cacheService = ObjectFactory.GetInstance<ICacheService>(_services);
            _orderCloseRep = ObjectFactory.GetInstance<IOrderCloseTaskRepository>(_services);
            orderCreateTaskRepository = ObjectFactory.GetInstance<IOrderCreateTaskRepository>(_services);
            distributedCache = SingleInstance<RedisDistributedCache>.Instance;
            urlRouteConfigRepository = ObjectFactory.GetInstance<IUrlRouteConfigRepository>(_services);
            _paymentOrderFlowRep = ObjectFactory.GetInstance<IPaymentOrderFlowRepository>(_services);

            paymentProviderFactory= ObjectFactory.GetInstance<PaymentProviderFactory>(_services);
        }

        /// <summary>
        /// 创建支付单
        /// </summary>
        /// <param name="request"></param>
        /// <param name="delay"></param>
        /// <returns></returns>
        public async Task<PayOrderResponse> CreatePayOrder(PayOrderRequest request, bool delay = false)
        {
            Stopwatch sw = Stopwatch.StartNew();
            try
            {
                #region  原来使用数据库查询作为幂等，现在改成使用redis做幂等
                PaymentOrder order = null;
                string bizId = $"CreateOrderResult:{request.PayTarget}:{request.OrderNo}";
                var createOrderResult = distributedCache.Get(bizId);
                if (!string.IsNullOrEmpty(createOrderResult))
                {
                    return new PayOrderResponse { PayOrderId = createOrderResult };
                }

                #endregion

                #region 查询基础数据，便于后面做数据处理，目前使用了多级缓存

                //取应用系统名称，此处使用redis，做30秒的分布式缓存
                string cacheKey = $"AppAccount:{request.PayTarget}";
                var app = await TradeCache.Instance().GetCache(cacheKey, async () =>
                {
                    return await _appAccountRepository.GetAsync(request.PayTarget);
                }, 30);

                if (app == null)
                {
                    throw new McPayException(ResponseCode.PayAppNotFound);
                }
                var appName = app.IdPre ?? "";
                #endregion

                order = new PaymentOrder
                {
                    OrderNo = request.OrderNo,
                    Amount = Math.Round(request.Amount, 2),
                    CreateTime = request.CreateTime,
                    ExpireTime = request.CreateTime.AddMinutes(request.ExpireMintues),
                    MallId = request.MallId,
                    OrderDes = request.OrderDes,
                    PayState = PayState.Watting,
                    PayTarget = request.PayTarget,
                    ProjectId = request.ProjectId,
                    RefundableAmonut = 0,
                    ReturnUrl = request.ReturnUrl,
                    UpdateTime = DateTime.Now,
                    UserId = request.UserId,
                    Version = 0,

                };
                //生成订单ID
                order.Id = StringUtils.GenerateId(PayCenterConst.PayOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey));//8ms
                //获取AccountId
                order.AccountId = await _payAccountService.GetAccountId(request.MallId, request.PayTarget, request.RouteParam);//33ms
                //设置猫酷通用Body，便于区分猫酷订单和其他的平台订单
                order.Body = StringUtils.SetCommonPayBody(request.Body, appName);

                //注意这边一定要先插入数据库，数据库里面有唯一索引
                await _repository.InsertAsync(order);//49ms 35ms
                var orderExt = new PayOrderExtend
                {
                    ID = order.Id,
                    MallId=order.MallId,
                    DiscountInfos = request.DiscountList,
                    ExtendString = request.ExtendStr,
                    RouteParams = request.RouteParam,
                    OrderType = request.OrderType,
                    ParkingExtend = new ParkingExtend
                    {
                        AllowNoSecPay = request.ParkingExtend?.AllowNoSecPay == true,
                        AllowWxNosecPay = request.ParkingExtend?.AllowWxNoSecPay == true,
                        CarNumber = request.ParkingExtend?.CarNumber,
                        OutParkingId = request.ParkingExtend?.ParkingId,
                        ParkingId = request.ParkingExtend?.AliParkingId,
                        ChargingTime = request.ParkingExtend?.ChargingTime ?? 0,
                        CanUseWxSecPay = request.ParkingExtend?.CanUseWxSecPay ?? false,
                        AllowCmbNoSecPay = request.ParkingExtend?.AllowCmbNoSecPay == true,
                        AllowJdNoSecPay = request.ParkingExtend?.AllowJdNoSecPay == true,
                        JdNoSecAgrNo = request.ParkingExtend?.JdNoSecAgrNo,
                        ParkPlace = request.ParkingExtend?.ParkPlace,
                        ParkingEntryId = request.ParkingExtend?.ParkingEntryId,
                        DeviceId = request.ParkingExtend?.DeviceId,
                        ParkingName = request.ParkingExtend?.ParkingName,
                        PlateColor = request.ParkingExtend?.PlateColor,
                        AllowWxPointNosecPay = request.ParkingExtend?.AllowWxPointNosecPay == true,
                        CanUseWxPointNosecPay = request.ParkingExtend?.CanUseWxPointNosecPay == true,
                        AliSerialNo = request.ParkingExtend?.AliSerialNo,
                        FeeID = request.ParkingExtend?.FeeID,
                        DelayTime = request.ParkingExtend?.DelayTime ?? 0
                    },
                    AllowPaPayOnly = request.AllowPaPayOnly,
                    DelayNotify = delay,
                    CreateTime = DateTime.Now
                };

                if (request.ParkingExtend?.StartTime != null && (bool)request.ParkingExtend?.StartTime.HasValue)
                {
                    orderExt.ParkingExtend.StartTime = Convert.ToDateTime(request.ParkingExtend.StartTime);
                }
                if (request.ParkingExtend?.EndTime != null && (bool)request.ParkingExtend?.EndTime.HasValue)
                {
                    orderExt.ParkingExtend.EndTime = Convert.ToDateTime(request.ParkingExtend.EndTime);
                }
                if (request.ParkingExtend?.PlateColorType != null && request.ParkingExtend.PlateColorType.HasValue)
                {
                    orderExt.ParkingExtend.PlateColorType = (PlateColorType)request.ParkingExtend.PlateColorType;
                }

                await _orderExtendRepository.InsertAsync(orderExt);//90ms  10ms
                await orderCreateTaskRepository.InsertAsync(new OrderCreateTask()
                {
                    CreateOrderTime = order.CreateTime,
                    OrderExpireTime = order.ExpireTime,
                    OrderId = order.Id,
                });

                //做冪等性的接口数据插入
                distributedCache.Set(bizId, order.Id, TimeSpan.FromSeconds(15 * 60));
                return new PayOrderResponse { PayOrderId = order.Id };
            }
            catch (Exception ex)
            {
                //这边做一个简单的逻辑，进行订单号的重复性插入判断
                if (ex.Message.Contains("Duplicate entry"))
                {
                    var order = await _repository.GetByOrderNoAndAppid(request.OrderNo, request.PayTarget);
                    return new PayOrderResponse { PayOrderId = order.Id };
                }
                _log.Error(ex);
                throw;
            }
        }

        /// <summary>
        /// 获取支付参数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayParams> GetPayParams(PayRequest request)
        {
            var payOrder = await _repository.GetAsync(request.OrderNo);
            if (payOrder == null)
            {
                payOrder = await _repository.GetByOrderNo(request.OrderNo);
                if (payOrder == null)
                {
                    throw new McPayException(ResponseCode.PayOrderNotFound);
                }
            }
            if (payOrder.PayState != PayState.Watting && payOrder.PayState != PayState.Paying && payOrder.PayState != PayState.NoSecFail)
            {
                throw new McPayException(ResponseCode.PayOrderStateError);
            }

            //如果支付单创建时未写入支付账号ID，则重新生成一次
            if (string.IsNullOrEmpty(payOrder.AccountId))
            {
                //重新写入支付单的支付账号ID
                var orderExt = await _orderExtendRepository.GetAsync(payOrder.Id, ReadPreference.PrimaryPreferred);
                var paramers = orderExt?.RouteParams ?? new Dictionary<string, string>();
                payOrder.AccountId = await _payAccountService.GetAccountId(payOrder.MallId, payOrder.PayTarget, paramers);
            }
            payOrder.Channel = request.Channel;

            //这边判断当前渠道有没有在后台配置渠道中，如果在并且启用，就是用通过渠道的方式
            IPayProvider provider = await paymentProviderFactory.GetPayProvider(payOrder.Channel);

            ///生成支付单流水
            var payOrderFlowId = StringUtils.GenerateId(PayCenterConst.PayOrderFlowPre, "", _cacheService.IncByKey(PayCenterConst.PayOrderIncKey));

            PayParams result;

            //构建支付单流水
            var flow = FormPaymentOrderFlow(payOrder, request, payOrderFlowId);
            try
            {
                await _orderExtendRepository.FillInFlowId(payOrder.Id, payOrderFlowId);
                result = await provider.PayParams(payOrder, request.OpenId, request.ReturnUrl, request.LiteAppId, payOrderFlowId);
                LogPayResult(payOrder, request, result);
            }
            catch (Exception ex)
            {
                flow.ErrorMsg = ex.Message;
                flow.Status = PlaceOrderStatus.FAIL;
                _log.BizError(payOrder.MallId, request.Header.TraceID, ex.Message, payOrder.Id, payOrder.OrderNo);
                throw ex;
            }
            finally
            {
                flow.AccountVersion = payOrder.PayAccountVersion;
                await _paymentOrderFlowRep.InsertOrUpdateAsync(flow, true);
            }
            //记录支付单流水
            result.PayOrderFlowId = payOrderFlowId;
            result.OrderResultUrl = payOrder.ReturnUrl;
            //如果是免密支付，则直接返回，无须生成查询任务
            if (request.Channel == (int)PayChannel.AliNoSec && !result.AliNoSec.Success)
                return result;
            //如果是微信免密支付，并且免密支付调用接口失败，无须生成查询任务
            if (request.Channel == (int)PayChannel.WxNoSec && !result.WxNoSec.Success)
                return result;
            //如果是招行无感停车，并且免密支付调用接口成功，无须生成查询任务
            if (request.Channel == (int)PayChannel.CmbNoSecPay && !result.CmbNoSec.NeedQuery)
                return result;
            //如果是京东无感停车，并且免密支付调用接口成功，无须生成查询任务
            if (request.Channel == (int)PayChannel.JdNoSecPay && !result.JdNoSec.NeedQuery)
                return result;

            //如果是微信支付分免密支付，并且免密支付调用接口失败，无须生成查询任务
            if (request.Channel == (int)PayChannel.WxPointNoSec && !result.WxPointNoSec.Success)
                return result;

            //只有第一次请求支付参数才修改支付单状态
            if (payOrder.PayState == PayState.Watting)
            {
                payOrder.PayState = PayState.Paying;
            }
            try
            {
                await _repository.UpdateAsync(payOrder);
                var queryTask = new OrderQueryTask
                {
                    ID = $"{payOrder.Id}_{request.Channel}_{payOrder.PayAccountVersion}",
                    AccountVersion = payOrder.PayAccountVersion,
                    Channel = payOrder.Channel,
                    Interval = 3,
                    NextExeTime = DateTime.Now.AddSeconds(3),
                    StopExecTime = payOrder.ExpireTime,
                    OrderId = payOrder.Id,
                    OrderState = payOrder.PayState,
                    AppId = !string.IsNullOrEmpty(request.LiteAppId) ? request.LiteAppId : "",
                };
                await _orderQueryTaskRepository.InsertAsync(queryTask);
            }
            catch (Exception)
            {
                //有同一订单号，同一支付方式，且同一支付账号版本时，不能重复写入
                //igrone
            }

            return result;
        }

        /// <summary>
        /// 记录支付结果日志，判断各渠道是否返回失败，不阻塞主流程
        /// </summary>
        private void LogPayResult(PaymentOrder payOrder, PayRequest request, PayParams result)
        {
            try
            {
                if (result == null) 
                {
                    _log.BizError(payOrder.MallId, request.Header.TraceID, "支付结果为空", payOrder.Id, payOrder.OrderNo);
                    return;
                } 

                string errorMsg = null;

                //支付宝免密支付
                if (request.Channel == (int)PayChannel.AliNoSec && result.AliNoSec != null && !result.AliNoSec.Success)
                    errorMsg = $"支付宝免密支付失败, ErrCode:{result.AliNoSec.ErrCode}, Msg:{result.AliNoSec.Msg}";

                //微信免密支付
                else if (request.Channel == (int)PayChannel.WxNoSec && result.WxNoSec != null && !result.WxNoSec.Success)
                    errorMsg = $"微信免密支付失败, ErrorCode:{result.WxNoSec.ErrorCode}, ErrorDesc:{result.WxNoSec.ErrorDesc}";

                //招行免密支付
                else if (request.Channel == (int)PayChannel.CmbNoSecPay && result.CmbNoSec != null && !result.CmbNoSec.Success)
                    errorMsg = $"招行免密支付失败, ErrorCode:{result.CmbNoSec.ErrorCode}, ErrorDesc:{result.CmbNoSec.ErrorDesc}";

                //京东免密支付
                else if (request.Channel == (int)PayChannel.JdNoSecPay && result.JdNoSec != null && !result.JdNoSec.Success)
                    errorMsg = $"京东免密支付失败, ErrorCode:{result.JdNoSec.ErrorCode}, ErrorDesc:{result.JdNoSec.ErrorDesc}";

                //微信支付分免密支付
                else if (request.Channel == (int)PayChannel.WxPointNoSec && result.WxPointNoSec != null && !result.WxPointNoSec.Success)
                    errorMsg = $"微信支付分免密支付失败, ErrorCode:{result.WxPointNoSec.ErrorCode}, ErrorDesc:{result.WxPointNoSec.ErrorDesc}";

                if (string.IsNullOrEmpty(errorMsg))
                {
                    _log.BizInfo(payOrder.MallId, request.Header.TraceID, payOrder.Id, payOrder.OrderNo, payOrder.Amount, payOrder.Channel);
                }
                else 
                {
                    _log.BizError(payOrder.MallId, request.Header.TraceID, errorMsg, payOrder.Id, payOrder.OrderNo);
                }
            }
            catch { }
        }

        /// <summary>
        /// 订单查询 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayOrderResponse> QueryOrder(OrderQueryRequest request)
        {
            var order = await _repository.GetAsync(request.OrderNo);
            if (order == null)
            {
                order = await _repository.GetByOrderNo(request.OrderNo);
                if (order == null)
                    throw new McPayException(ResponseCode.PayOrderNotFound);
            }
            var orderExt = await _orderExtendRepository.GetAsync(order.Id);
            return FromPaymentOrder(order, orderExt);
        }
        /// <summary>
        /// 支付单状态查询 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayOrderStatus> OrderStateQuery(OrderQueryRequest request)
        {
            //修改查询订单的顺序
            var order = await _repository.GetByOrderNo(request.OrderNo);
            if (order == null)
            {
                order = await _repository.GetAsync(request.OrderNo);
                if (order == null)
                    throw new McPayException(ResponseCode.PayOrderNotFound);
            }
            //应用系统查询支付状态时，如果订单未完成，则向第三方发起查询  2018/1/19 by minghao
            if (order.PayState != PayState.Success)
            {
                try
                {
                    var task = await _orderQueryTaskRepository.GetAsync($"{order.Id}_{order.Channel}_{order.PayAccountVersion}");
                    if (task != null)
                    {
                        await (await paymentProviderFactory.GetPayProvider(task.Channel)).OrderQuery(task);
                        order = await _repository.GetAsync(order.Id);
                    }
                }
                catch (Exception ex)
                {
                    _log.Error(ex);
                }
            }
            var orderStatus = new PayOrderStatus
            {
                PayOrderId = order.Id,
                ExpireTime = order.ExpireTime,
                PayOrderAmount = order.Amount,
                PayOrderState = order.PayState,
            };
            if (order.PayState == PayState.Success || order.PayState == PayState.NoSecAccept)
            {
                orderStatus.TransactionId = order.TransactionId;
                orderStatus.PaymentTime = order.PaymentTime;
                orderStatus.Channel = order.Channel;
                orderStatus.Buyer = order.Buyer;
                //小程序appid
                var orderExt = await _orderExtendRepository.GetAsync(order.Id);
                orderStatus.AppId = string.IsNullOrEmpty(orderExt?.AppId) ? "" : orderExt?.AppId;
            }
            return orderStatus;
        }
        /// <summary>
        /// 支付单信息查询 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayOrderLogResponse> PayOrderInfoQuery(OrderLogRequest request)
        {
            var order = await _repository.GetAsync(request.OrderId);
            if (order == null)
            {
                order = await _repository.GetByOrderNo(request.OrderId);
                if (order == null)
                    throw new McPayException(ResponseCode.PayOrderNotFound);
            }
            var nowTime = DateTime.Now;
            var orderStatus = new PayOrderLogResponse
            {
                PayOrderId = order.Id,
                OrderNo = order.OrderNo,
                ExpireSeconds = (int)(order.ExpireTime - nowTime).TotalSeconds,
                Amount = order.Amount,
                State = order.PayState,
                OrderTitle = order.OrderDes,
                OrderType = "",
                RefundList = new List<string>(),
                PaymentTime = order.PaymentTime,
                PayChannels = new List<ChannelInfo>(),
                ReturnUrl = order.ReturnUrl,
                UserId = order.UserId,
                ServiceTime = nowTime,
                ExpireTime = order.ExpireTime,
            };
            //订单扩展表读取主库
            var orderExt = await _orderExtendRepository.GetOrderExtendByOrderId(order.Id);
            orderStatus.OrderInfo = GetOrderInfoDic(orderExt?.ExtendString);
            orderStatus.OrderType = orderExt?.OrderType;
            if (string.IsNullOrEmpty(orderStatus.OrderType))
            {
                var app = await _appAccountRepository.GetAsync(order.PayTarget);
                orderStatus.OrderType = app?.Name;
            }
            if (order.PayState == PayState.Paying || order.PayState == PayState.Watting || order.PayState == PayState.NoSecFail)
            {
                orderStatus.PayChannels = await _payAccountService.GetAllowChannelsByOrderNo(order, orderExt, request.DataSource, request.SupportAliOpenPay);
                orderStatus.SupportPayChannels = orderStatus.PayChannels?.Select(l => new SupportPayChannel()
                {
                    Channel = l.Channel,
                    ChannelName = l.ChannelName,
                    Description = l.Description,
                    IconUrl = l.IconUrl,
                    IsSupport = true,
                    NotSupportReason = "",
                    ShowDescription = l.ShowDescription,
                    Sort = l.Sort,
                    UseNewExecute = l.UseNewExecute,
                    ExcuteType = l.ExecuteType,
                })?.ToList();
                return orderStatus;
            }
            if (order.PayState == PayState.Success)
            {
                orderStatus.TransactionId = order.TransactionId;
                orderStatus.PayChannel = await _payAccountService.GetChannelDisplayName(order.MallId, order.Channel);
            }
            var refundOrders = await _refundOrderRepository.GetRefundOrderByOrderNo(order.Id, order.MallId);
            orderStatus.RefundList = refundOrders.Select(a => a.RefundNo).Distinct().ToList();
            return orderStatus;
        }
        /// <summary>
        /// 关闭支付单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<bool> CloseOrder(OrderQueryRequest request)
        {
            var order = await _repository.GetAsync(request.OrderNo);
            if (order == null)
            {
                order = await _repository.GetByOrderNo(request.OrderNo);
                if (order == null)
                {
                    throw new McPayException(ResponseCode.PayOrderNotFound);
                }
            }
            return await _payProcess.PayOrderClosed(order);
        }

        public async Task<PayAccountResponse> GetMpAccount(string orderNo, int channel = (int)PayChannel.WxMpPay)
        {
            var order = await _repository.GetAsync(orderNo);
            if (order == null)
            {
                order = await _repository.GetByOrderNo(orderNo);
                if (order == null)
                    throw new McPayException(ResponseCode.PayOrderNotFound);
            }
            var account = await _payAccountService.GetPayAccount<BasePayAccount>(order?.AccountId, channel);
            if (account == null)
                throw new McPayException(ResponseCode.PayAccountNotFound);
            return new PayAccountResponse { AppId = account.GetAppId(), Secret = account.GetAppSecret() };
        }

        /// <summary>
        /// 通过商场应用获取商场账号
        /// 这个方法暂时放这边
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayAccountWxMpResponse> GetPayAccountWxMp(PayAccountWxMpRequest request)
        {
            string accountId = await _payAccountService.GetAccountId(request.MallId, request.PayTarget, request.RouteParam);
            var account = await _payAccountService.GetPayAccount<WxPayAccount>(accountId, (int)PayChannel.WxMpPay);
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            return new PayAccountWxMpResponse
            {
                AppId = account.AppId,
                MchId = account.MchId,
                ParentAppId = account.ParentAppId,
                ParentMchId = account.ParentMchId,
                IsSubAccount = account.IsSubAccount
            };
        }

        public async Task<AliPayAccount> GetAliPayAccount(string orderNo)
        {
            var order = await _repository.GetAsync(orderNo);
            if (order == null)
            {
                order = await _repository.GetByOrderNo(orderNo);
                if (order == null)
                    throw new McPayException(ResponseCode.PayOrderNotFound);
            }
            var account = await _payAccountService.GetPayAccount<AliPayAccount>(order.AccountId, (int)PayChannel.AliJsPay);
            if (account == null)
                throw new McPayException(ResponseCode.PayAccountNotFound);

            return account;
        }
        /// <summary>
        /// 支付单响应信息构建
        /// </summary>
        /// <param name="order"></param>
        /// <param name="extend">订单扩展字段</param>
        /// <returns></returns>
        private PayOrderResponse FromPaymentOrder(PaymentOrder order, PayOrderExtend extend)
        {
            return new PayOrderResponse
            {
                PayOrderId = order.Id,
                OrderNo = order.OrderNo,
                PayOrderState = order.PayState,
                PayOrderAmount = order.Amount,
                StartTime = order.CreateTime,
                ExpireTime = order.ExpireTime,
                Channel = order.Channel,
                MallId = order.MallId,
                OrderDes = order.OrderDes,
                PayTarget = order.PayTarget,
                ProjectId = order.ProjectId,
                RefundableAmonut = order.RefundableAmonut,
                ReturnUrl = order.ReturnUrl,
                TransactionId = order.TransactionId,
                UserId = order.UserId,
                PaymentTime = order.PaymentTime,
                DiscountList = extend?.DiscountInfos,
                ExtendStr = extend?.ExtendString,
            };
        }
        /// <summary>
        /// json字符串转为字典
        /// </summary>
        /// <param name="orderExtString"></param>
        /// <returns></returns>
        Dictionary<string, string> GetOrderInfoDic(string orderExtString)
        {
            var dic = new Dictionary<string, string>();
            if (string.IsNullOrEmpty(orderExtString))
                return dic;
            try
            {
                var ary = JObject.Parse(orderExtString);
                foreach (var item in ary)
                {
                    if (item.Value != null)
                    {
                        var key = item.Key;
                        var value = item.Value.ToString();
                        if (item.Key == "count")
                        {
                            key = "数量";
                            value = "X" + value;
                        }
                        else if (item.Key == "unitprice")
                        {
                            key = "单价";
                            value = "￥" + value;
                        }
                        dic.Add(key, value);
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            return dic;
        }

        /// <summary>
        /// 截取固定字节长度字符串(中英文混合)
        /// </summary>
        /// <param name="str"></param>
        /// <param name="len"></param>
        /// <returns></returns>
        private string GetCutOutString(string str, int len)
        {
            string result = string.Empty;// 最终返回的结果
            int byteLen = System.Text.Encoding.Default.GetByteCount(str);// 单字节字符长度

            int charLen = str.Length;// 把字符平等对待时的字符串长度
            int byteCount = 0;// 记录读取进度
            int pos = 0;// 记录截取位置
            if (byteLen > len)
            {
                for (int i = 0; i < charLen; i++)
                {
                    if (Convert.ToInt32(str.ToCharArray()[i]) > 255)// 按中文字符计算加2
                        byteCount += 2;
                    else// 按英文字符计算加1
                        byteCount += 1;
                    if (byteCount > len)// 超出时只记下上一个有效位置
                    {
                        pos = i;
                        break;
                    }
                    else if (byteCount == len)// 记下当前位置
                    {
                        pos = i + 1;
                        break;
                    }
                }

                if (pos >= 0)
                    result = str.Substring(0, pos);
            }
            else
                result = str;

            return result + ",";
        }

        /// <summary>
        /// 获取通用支付账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayAccountCommonResponse> GetPayAccountCommon(PayAccountCommonRequest request)
        {
            string accountId = await _payAccountService.GetAccountId(request.MallId, request.PayTarget, request.RouteParam);
            var account = await _payAccountService.GetPayAccount<BasePayAccount>(accountId, request.Channel);
            if (account == null)
                throw new McPayException(ResponseCode.PayAccountNotFound);
            PayAccountCommonResponse response = new PayAccountCommonResponse();
            switch (request.Channel)
            {
                case (int)PayChannel.WxMin:
                case (int)PayChannel.WxMpPay:
                case (int)PayChannel.WxOpenPay:
                case (int)PayChannel.WxNoSec:
                    var payAccount = account as WxPayAccount;
                    response.WxPayAccount = new PayAccountWxResponse()
                    {
                        AppId = payAccount.AppId,
                        Channel = (int)request.Channel,
                        AppSecret = payAccount.AppSecret,
                        MchId = payAccount.MchId,
                        PayKey = payAccount.PayKey,
                        IsSubAccount = payAccount.IsSubAccount,
                        ParentAppId = payAccount.ParentAppId,
                        ParentPayKey = payAccount.ParentPayKey,
                        ParentMchId = payAccount.ParentMchId,
                        Authed = payAccount.Authed,
                        SubMpAppId = payAccount.SubMpAppId,
                        CertificateString = "",
                        CertificatePwd = "",
                        PlatformCertSerialNo = "",
                        PlatformCertString = "",
                        IsUsePayPub = payAccount.IsUsePayPub,
                        PlatformPayPublicKey = payAccount.PlatformPayPublicKey,
                        PlatformPayPubKeyId = payAccount.PlatformPayPubKeyId
                    };
                    break;
                case (int)PayChannel.WxPointNoSec:
                    var wxPointPayAccount = account as WxPayAccount;
                    response.WxPointNoSecPayAccount = new PayAccountWxResponse()
                    {
                        AppId = wxPointPayAccount.AppId,
                        Channel = request.Channel,
                        AppSecret = wxPointPayAccount.AppSecret,
                        MchId = wxPointPayAccount.MchId,
                        PayKey = wxPointPayAccount.PayKey,
                        IsSubAccount = wxPointPayAccount.IsSubAccount,
                        ParentAppId = wxPointPayAccount.ParentAppId,
                        ParentPayKey = wxPointPayAccount.ParentPayKey,
                        ParentMchId = wxPointPayAccount.ParentMchId,
                        Authed = wxPointPayAccount.Authed,
                        SubMpAppId = wxPointPayAccount.SubMpAppId,
                        CertificateString = Convert.ToBase64String(wxPointPayAccount.Certificate),
                        CertificatePwd = wxPointPayAccount.CertificatePwd,
                        PlatformCertSerialNo = "",
                        PlatformCertString = "",
                        IsUsePayPub = wxPointPayAccount.IsUsePayPub,
                        PlatformPayPublicKey = wxPointPayAccount.PlatformPayPublicKey,
                        PlatformPayPubKeyId = wxPointPayAccount.PlatformPayPubKeyId
                    };
                    break;
                case (int)PayChannel.AliWapPayV1:
                case (int)PayChannel.AliAppPayV1:
                case (int)PayChannel.AliNoSec:
                case (int)PayChannel.AliWapPay:
                case (int)PayChannel.AliAppPay:
                case (int)PayChannel.AliJsPay:
                    var aliPayAccount = account as AliPayAccount;
                    response.AliPayAccount = new PayAccountAliResponse()
                    {
                        AppId = aliPayAccount.AppId,
                        Channel = request.Channel,
                        PrivateKey = aliPayAccount.PrivateKey,
                        PublicKey = aliPayAccount.PublicKey,
                        SellerId = aliPayAccount.SellerId,
                        IsRsa2 = aliPayAccount.IsRsa2,
                    };
                    break;
                case (int)PayChannel.UnionPay:
                    var unionPayAccount = account as UnionPayAccount;
                    response.UnionPayAccount = new PayAccountUnionResponse()
                    {
                        Channel = request.Channel,
                        MerId = unionPayAccount.MerId,
                        PublicKey = unionPayAccount.PublicKey
                    };
                    break;
                case (int)PayChannel.PaPay:
                    var paPayAccount = account as PaPayAccount;
                    response.PafPayAccount = new PayAccountPafResponse()
                    {
                        Channel = request.Channel,
                        MerId = paPayAccount.MerId,
                        PayKey = paPayAccount.PayKey
                    };
                    break;
                case (int)PayChannel.UmsWxPay:
                case (int)PayChannel.UmsAliPay:
                    var umsWxPayAccount = account as UmsWxPayAccount;
                    response.UmsWxPayAccount = new PayAccountUmsWxResponse()
                    {
                        Channel = request.Channel,
                        MerId = umsWxPayAccount.MerId,
                        PayKey = umsWxPayAccount.PayKey,
                        Tid = umsWxPayAccount.Tid,
                        MsgSrc = umsWxPayAccount.MsgSrc,
                        InstMid = umsWxPayAccount.InstMid,
                        MsgSrcId = umsWxPayAccount.MsgSrcId
                    };

                    break;
                case (int)PayChannel.WftWx:
                    var wftPayAccount = account as WftWxAccount;
                    response.WftWxPayAccount = new PayAccountWftWxResponse()
                    {
                        Channel = request.Channel,
                        AppId = wftPayAccount.AppId,
                        PayKey = wftPayAccount.PayKey,
                        AppSecret = wftPayAccount.AppSecret,
                        MchId = wftPayAccount.MchId,
                    };
                    break;
                case (int)PayChannel.CmbPay:
                case (int)PayChannel.CmbNoSecPay:
                    var cmbPayAccount = account as CmbPayAccount;
                    response.CmbPayAccount = new PayAccountCmbResponse()
                    {
                        BranchNo = cmbPayAccount.BranchNo,
                        MerchantNo = cmbPayAccount.MerchantNo,
                        PrivateKey = cmbPayAccount.PrivateKey,
                        PublicKey = cmbPayAccount.PublicKey,
                        OperatorNo = cmbPayAccount.OperatorNo,
                        Pwd = cmbPayAccount.Pwd,
                        Channel = request.Channel
                    };
                    break;
                case (int)PayChannel.JdPay:
                    var jdPayAccount = account as JdPayAccount;
                    response.JdPayAccount = new PayAccountJdResponse()
                    {
                        MchId = jdPayAccount.MchId,
                        DesPayKey = jdPayAccount.DesPayKey,
                        Channel = request.Channel
                    };
                    break;
                case (int)PayChannel.JdNoSecPay:
                    var jdNoSecPayAccount = account as JdNoSecPayAccount;
                    response.JdNoSecPayAccount = new PayAccountJdNoSecResponse()
                    {
                        MerId = jdNoSecPayAccount.MerId,
                        MchId = jdNoSecPayAccount.MchId,
                        PayKey = jdNoSecPayAccount.PayKey,
                        CertificateString = jdNoSecPayAccount.CertificateString,
                        CertificatePwd = jdNoSecPayAccount.CertificatePwd,
                        AgreementCertString = jdNoSecPayAccount.AgreementCertString,
                        Channel = request.Channel,
                        TemplateNo = jdNoSecPayAccount.TemplateNo,

                    };
                    break;
                case (int)PayChannel.AliMinPay:
                    var aliMinPayAccount = account as AliMinPayAccount;
                    response.AliMinPayAccount = new PayAccountAliMinResponse()
                    {
                        AppId = aliMinPayAccount.AppId,
                        Channel = request.Channel,
                        MchAppId = aliMinPayAccount.MchAppId,
                        SellerId = aliMinPayAccount.SellerId
                    };
                    break;
                default:
                    break;
            }
            return response;
        }


        /// <summary>
        /// 获取微信商圈支付账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayAccountWxMpResponse> GetWxMchPayAccount(WxMchIdRequest request)
        {
            var appAccount = await _appAccountRepository.GetAppAccountByNameAsync("微信商圈");

            if (appAccount == null || appAccount.ID <= 0)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }

            string accountId = await _payAccountService.GetAccountId(request.MallID, appAccount.ID, null);
            var account = await _payAccountService.GetPayAccount<WxPayAccount>(accountId, (int)PayChannel.WxMpPay);
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            return new PayAccountWxMpResponse
            {
                MchId = account.MchId,
                IsSubAccount = false
            };
        }

        /// <summary>
        /// 上传支付参数结果
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<UploadPayParamsResultResponse>> UploadPayParamsResult(UploadPayParamsResultRequest request)
        {

            if (!string.IsNullOrEmpty(request.PayOrderFlowId))
            {
                var flow = new PaymentOrderFlow()
                {
                    DataSource = request.DataSource,
                    ID = request.PayOrderFlowId,
                    UpdateTime = DateTime.Now,
                    MallId = request.MallId,
                    ComponentErrorMsg = request.ComponentPayStatus == ComponentPayStatus.SUCCESS ? ComponentPayStatus.SUCCESS.Description() : request?.ComponentErrorMsg,
                    ComponentPayStatus = request.ComponentPayStatus
                };
                await _paymentOrderFlowRep.FillPayParamsResult(flow);
            }
            return PayResponse<UploadPayParamsResultResponse>.Success(new UploadPayParamsResultResponse());
        }



        /// <summary>
        /// 生成支付单流水
        /// </summary>
        /// <param name="payOrder"></param>
        /// <param name="request"></param>
        /// <param name="payOrderFlowId"></param>
        /// <returns></returns>
        private PaymentOrderFlow FormPaymentOrderFlow(PaymentOrder payOrder, PayRequest request, string payOrderFlowId)
        {
            return new PaymentOrderFlow()
            {
                PayOrderId = payOrder.Id,
                ID = payOrderFlowId,
                Channel = request.Channel,
                CreateTime = DateTime.Now,
                MallId = payOrder.MallId,
                ErrorMsg = PlaceOrderStatus.SUCCESS.Description(),
                AppId = request?.LiteAppId,
                Status = PlaceOrderStatus.SUCCESS,
                UpdateTime=DateTime.Now
            };
        }

        /// <summary>
        /// 订单统一关闭
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<bool> UnifiedClosedOrder(OrderUnifiedClosedRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
