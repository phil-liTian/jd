using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.CustomDeclare;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.FundOversea;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.CustomDeclare;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.CustomDeclare;
using Mc.PayCenter.Util;
using System;
using System.Threading.Tasks;

namespace Mc.PayCenter.Service
{
    /// <summary>
    /// 报关相关接口
    /// </summary>
    [DependencyIoc(typeof(ICustomDeclareService))]
    public class CustomDeclareService : ICustomDeclareService
    {
        private readonly IPaymentOrderRepository _orderRepository;
        readonly ICacheService _cacheService;
        readonly IAppAccountRepository _appAccountRepository;
        private readonly IPayOrderExtendRepository _payOrderExtendRepository;

        private readonly ICustomDeclareOrderRepository _customDeclareOrderRep;
        private readonly ICustomDeclareOrderFlowRepository _customDeclareOrderFlowRep;
        private readonly IOverseaShopConfigRepository _overseaShopConfigRep;
        private readonly ICustomDeclareOrderTaskRepository _customDeclareOrderTaskRep;


        private Microsoft.Extensions.DependencyInjection.IServiceCollection services = null;

        public CustomDeclareService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            services = _services;
            _orderRepository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
            _cacheService = ObjectFactory.GetInstance<ICacheService>(_services);
            _appAccountRepository = ObjectFactory.GetInstance<IAppAccountRepository>(_services);
            _payOrderExtendRepository = ObjectFactory.GetInstance<IPayOrderExtendRepository>(_services);
            _customDeclareOrderRep = ObjectFactory.GetInstance<ICustomDeclareOrderRepository>(_services);
            _customDeclareOrderFlowRep = ObjectFactory.GetInstance<ICustomDeclareOrderFlowRepository>(_services);
            _overseaShopConfigRep = ObjectFactory.GetInstance<IOverseaShopConfigRepository>(_services);
            _customDeclareOrderTaskRep= ObjectFactory.GetInstance<ICustomDeclareOrderTaskRepository>(_services);

        }

        /// <summary>
        /// 报关
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<CustomDeclareOrderReponse>> CustomDeclareOrder(CustomDeclareOrderRequest request)
        {
            //如果未竞争到锁，跳出本次任务
            string distributedLockKey = "CreateCustomDeclareOrder-" + request.MallId + "-" + request.OrderNo;
            TimeSpan distributedLockTime = new TimeSpan(0, 0, 10);
            using (var lockResult = _cacheService.DistributedLock(distributedLockKey, distributedLockTime))
            {
                if (!lockResult.GetLockResult())
                {
                    throw new McPayException(ResponseCode.Fail);
                }

                if (!await _orderRepository.Exists(request.OrderNo, request.PayTarget))
                {
                    throw new McPayException(ResponseCode.PayOrderNotFound);
                }
                //获取订单
                PaymentOrder paymentOrder = await _orderRepository.GetByOrderNoAndAppid(request.OrderNo, request.PayTarget);
                //如果订单未支付，直接返回异常
                if (paymentOrder.PayState != PayState.Success)
                {
                    throw new McPayException(ResponseCode.PayOrderStateError);
                }

                ICustomDeclareProvider provider = ObjectFactory.GetInstance<ICustomDeclareProvider>(services, paymentOrder.Channel);
                if (provider == null)
                {
                    throw new McPayException(ResponseCode.ChannelNotSupportFund);
                }

                #region 查询基础数据

                //取应用系统名称
                var app = await _appAccountRepository.GetAsync(request.PayTarget);
                if (app == null)
                {
                    throw new McPayException(ResponseCode.PayAppNotFound);
                }
                var appName = app.IdPre ?? "";
                #endregion
                //查询支付单扩展表
                var orderExtend = await _payOrderExtendRepository.GetAsync(paymentOrder.Id);

                //创建报关单
                CustomDeclareOrder customDeclareOrder = null;
                if (await _customDeclareOrderRep.ExistsByCustomDeclareOrderNo(paymentOrder.MallId, request.CustomDeclareOrderNo))
                {
                    customDeclareOrder = await _customDeclareOrderRep.GetByCustomDeclareOrderNo(paymentOrder.MallId, request.CustomDeclareOrderNo);
                    if (customDeclareOrder != null && (customDeclareOrder.CustomDeclareState == CustomDeclareOrderState.DeclareSuccess ||
                        customDeclareOrder.CustomDeclareState == CustomDeclareOrderState.Declaring))
                    {
                        throw new McPayException(ResponseCode.CustomDeclareStateError);
                    }
                }

                if (customDeclareOrder == null || string.IsNullOrEmpty(customDeclareOrder.ID))
                {
                    customDeclareOrder = new CustomDeclareOrder()
                    {
                        CustomDeclareOrderNo = request.CustomDeclareOrderNo,
                        Channel = paymentOrder.Channel,
                        CreateTime = DateTime.Now,
                        MallId = paymentOrder.MallId,
                        UpdateTime = DateTime.Now,
                        PayOrderId = paymentOrder.Id,
                        TransactionId = paymentOrder.TransactionId,
                        Customs = request.Customs,
                        MchCustomNo = request.MchCustomsNo,
                        CustomDeclareState = Enum.CustomDeclare.CustomDeclareOrderState.NotDeclare,
                        Name = request.Name,
                        CertId = request.CertId,
                        CertType = request.CertType,
                        ProductFee = request.ProductFee,
                        TransportFee = request.TransportFee,
                        OrderFee = request.OrderFee,
                        FeeType = "CNY",
                        CombineOrderId = paymentOrder?.CombineOrderId,
                        AppId = orderExtend?.AppId,
                        MchNo = paymentOrder?.SellerId,
                        PayTarget = paymentOrder.PayTarget,
                        OrderNo=paymentOrder.OrderNo,
                    };
                    //生成报关单ID
                    customDeclareOrder.ID = StringUtils.GenerateId(PayCenterConst.CustomDeclareOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey));//8ms
                    await _customDeclareOrderRep.InsertAsync(customDeclareOrder);
                }

                else
                {
                    customDeclareOrder.UpdateTime = DateTime.Now;
                    customDeclareOrder.Customs = request.Customs;
                    customDeclareOrder.MchCustomNo = request.MchCustomsNo;
                    customDeclareOrder.Name = request.Name;
                    customDeclareOrder.CertId = request.CertId;
                    customDeclareOrder.CertType = request.CertType;
                    customDeclareOrder.ProductFee = request.ProductFee;
                    customDeclareOrder.TransportFee = request.TransportFee;
                    customDeclareOrder.OrderFee = request.OrderFee;

                    await _customDeclareOrderRep.InsertOrUpdateAsync(customDeclareOrder, false);
                }

                //插入报关任务
                CustomDeclareOrderTask task = new CustomDeclareOrderTask()
                {
                    ID = Guid.NewGuid().ToString("N"),
                    NextExeTime = DateTime.Now.AddSeconds(10),
                    Channel = paymentOrder.Channel,
                    CustomDeclareOrderId = customDeclareOrder.ID,
                    PaymentOrderId = paymentOrder.Id,
                    MallId = paymentOrder.MallId,
                    Interval = 10,
                    CreateTime = DateTime.Now
                };

                await _customDeclareOrderTaskRep.InsertAsync(task);
                return PayResponse<CustomDeclareOrderReponse>.Success(new CustomDeclareOrderReponse());
            }
        }

        /// <summary>
        /// 构建报关单
        /// </summary>
        /// <param name="request"></param>
        /// <param name="payOrderFlowId"></param>
        /// <returns></returns>
        private CustomDeclareOrder FormCustomDeclareOrder(CustomDeclareOrderRequest request, string payOrderFlowId)
        {
            return null;
        }


        /// <summary>
        /// 获取报关单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<GetCustomDeclareOrderInfoResponse>> GetCustomDeclareOrderInfo(GetCustomDeclareOrderInfoRequest request)
        {
            GetCustomDeclareOrderInfoResponse response = new GetCustomDeclareOrderInfoResponse();


            //获取订单
            PaymentOrder paymentOrder = await _orderRepository.GetByOrderNoAndAppid(request.OrderNo, request.PayTarget);
            if (paymentOrder == null)
            {
                throw new McPayException(ResponseCode.PayOrderNotFound);
            }
            //如果订单未支付，直接返回异常
            if (paymentOrder.PayState != PayState.Success)
            {
                throw new McPayException(ResponseCode.PayOrderStateError);
            }

            ICustomDeclareProvider provider = ObjectFactory.GetInstance<ICustomDeclareProvider>(services, paymentOrder.Channel);
            if (provider == null)
            {
                throw new McPayException(ResponseCode.ChannelNotSupportFund);
            }

            //查询支付单扩展表
            var orderExtend = await _payOrderExtendRepository.GetAsync(paymentOrder.Id);

            //获取报关单
            var customDeclareOrder = await _customDeclareOrderRep.GetByCustomDeclareOrderNo(paymentOrder.MallId, request.CustomDeclareOrderNo);
            if (customDeclareOrder == null)
            {
                throw new McPayException(ResponseCode.CustomDeclareOrderNotFound);
            }

            var shopOverseaConfig = await _overseaShopConfigRep.GetConfigByMchId(orderExtend.SharingExtend.MchId);

            CustomDeclareOrderFlow customDeclareOrderFlow = null;
            if (!string.IsNullOrEmpty(customDeclareOrder.CustomDeclareFlowId))
            {
                customDeclareOrderFlow = await _customDeclareOrderFlowRep.GetAsync(customDeclareOrder.CustomDeclareFlowId);

                if (customDeclareOrderFlow != null)
                {
                    response = GetCustomDeclareOrderInfoReponse(customDeclareOrderFlow, paymentOrder, shopOverseaConfig);
                   return PayResponse<GetCustomDeclareOrderInfoResponse>.Success(response);
                }
            }
            return PayResponse<GetCustomDeclareOrderInfoResponse>.Error((int)ResponseCode.CustomDeclareError,"");
        }

        /// <summary>
        /// 获取报单信息返回参数
        /// </summary>
        /// <param name="flow"></param>
        /// <param name="paymentOrder"></param>
        /// <param name="overseaShopConfig"></param>
        /// <returns></returns>
        private GetCustomDeclareOrderInfoResponse GetCustomDeclareOrderInfoReponse(CustomDeclareOrderFlow flow, PaymentOrder paymentOrder, OverseaShopConfig overseaShopConfig)
        {
            return new GetCustomDeclareOrderInfoResponse()
            {

                InitalRequest = flow.RequestInfo,
                InitalResponse = flow.ResponseInfo,
                PayCode = "4403169D3W",
                PayTransactionId = flow.TransactionId,
                TotalAmount = flow.OrderFee,
                VerDept = (int)flow.VerifyDepartmentType,
                Currency = flow.FeeType,
                VerDeptDesc = flow.VerifyDepartmentType.Description(),
                PayType = 4,
                TradingTime = paymentOrder.PaymentTime.ToString("yyyy-MM-dd HH:mm:ss"),

                PayExchangeInfoList = new System.Collections.Generic.List<PayExchangeInfo>() {
                    new PayExchangeInfo(){
                    OrderNo=paymentOrder.Id,
                    RecpMchNo=overseaShopConfig?.PayeeId,
                    RecpName=overseaShopConfig?.OverseaBusinessName
                    }
                }
            };
        }
    }
}
