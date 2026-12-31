using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Repository.SVC;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.SVC;
using Mc.Custom.Entity.SVC;
using Mc.Custom.Enum.SVC;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.MallCardHelper;
using Mc.PayCenter.Client;
using Mc.PayCenter.Protocol;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 储值卡业务逻辑操作
    /// </summary>
    public class SvcService
    {
        /// <summary>
        /// 储值卡
        /// </summary>
        private SvcOrderRepo svcOrderRepo => RepositoryContainer.Resolve<SvcOrderRepo>();

        /// <summary>
        /// 日志
        /// </summary>
        private SvcOrderLogRepo svcOrderLogRepo => RepositoryContainer.Resolve<SvcOrderLogRepo>();


        private AutoIncrementedRepo autoIncrementedRepo => RepositoryContainer.Resolve<AutoIncrementedRepo>();
        private static CommonService commonService => new CommonService();

        /// <summary>
        /// 创建储值卡订单,生成支付中心支付单
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<CreatePayOrderResponse> CreatePayOrder(CreatePayOrderRequest request, long uid)
        {
            var res = new CreatePayOrderResponse();
            #region 创建订单
            // 1 获取会员信息
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = uid
            });
            if (cardRes.Code != (int)CodeEnum.Success)
            {
                res.Code = cardRes.Code;
                res.Message = cardRes.Message;
                return res;
            }
            var card = cardRes.Data;
            // 2 生成订单号/交易单号
            var orderNo = await GetOrderNo(request.MallID);
            var orderTradeNo = await GetOrderTradeNo(request.MallID);
            // 3 生成订单
            var svcOrder = new SvcOrder
            {
                CardID = card.RefID,
                CardNo = card.CardNo,
                Mobile = card.Mobile,
                CreateTime = DateTime.Now,
                BuyCount = request.BuyCount,
                MallID = request.MallID,
                MallName = request.MallName,
                OrderNo = orderNo,
                OrderTradeNo = orderTradeNo,
                OrderSource = request.OrderSource,
                OrderStatus = Mall.Enum.PayOrderStatus.WaitPay,
                PayMoney = request.PayMoney,
                PayType = PayType.NoSelect,
                RechargeStatus = Enum.SVC.RechargeStatus.WaitRecharge,
                TotalMoney = request.TotalMoney,
                UID = uid,
                OrderName = request.TotalMoney + "元储值卡"
            };
            await svcOrderRepo.InsertAsync(svcOrder);
            // 4 生成订单日志
            await AddOrderLog(svcOrder, "创建储值卡订单");
            #endregion
            #region 创建支付订单
            // 5 前置校验
            if (svcOrder.OrderStatus != PayOrderStatus.WaitPay)
            {
                res.Code = CodeEnum.Error.GetValue();
                res.Message = "该订单为非可支付状态";
                return res;
            }
            if ((DateTime.Now - svcOrder.CreateTime).TotalMinutes > 15)
            {
                res.Code = CodeEnum.Error.GetValue();
                res.Message = "订单已过期,请重新下单";
                return res;
            }

            // 6 生成支付中心支付单
            var payOrder = new PayOrderRequest
            {
                OrderNo = svcOrder.OrderTradeNo,
                Amount = (decimal)svcOrder.PayMoney,
                MallId = request.MallID,
                OrderDes = string.Format("储值卡充值：{0}元", svcOrder.PayMoney),
                UserId = uid,
                ExpireMintues = 15,//订单过期时间
                PayTarget = 6,
                ReturnUrl = request.CallbackUrl + svcOrder.ID,
                CreateTime = DateTime.Now
            };
            var createPayOrder = await PayService.Instance.CreatePayOrderAsync(payOrder);
            if (createPayOrder.Code != 1)
            {
                // 创建支付中心支付单
                await AddOrderLog(svcOrder, string.Format("业务系统--->创建支付中心支付单失败，{0}", createPayOrder.Message));
                res.Code = createPayOrder.Code;
                res.Message = createPayOrder.Message;
                return res;
            }
            string payOrderId = createPayOrder.Data.PayOrderId;
            await svcOrderRepo.FindOneAndUpdateAsync(x => x.ID == svcOrder.ID, x => x.Set(u => u.PayOrderID, payOrderId));
            await AddOrderLog(svcOrder, string.Format("业务系统--->创建支付中心支付单成功,更新PayOrderID为{0}", payOrderId));
            #endregion
            res.Data = new CreatePayOrderModel { OrderID = svcOrder.ID, PayOrderID = payOrderId };
            return res;
        }


        /// <summary>
        /// 支付中心支付成功回调
        /// </summary>
        /// <param name="orderTradeNo"></param>
        /// <param name="orderPrice"></param>
        /// <param name="paymentPlatformTradeNo"></param>
        /// <param name="payTime"></param>
        /// <param name="payType"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> PaySvcOrderNotify(string orderTradeNo, double orderPrice, string paymentPlatformTradeNo, DateTime payTime, Mc.Mall.Enum.PayType payType)
        {
            var result = new Raven.Rpc.IContractModel.ResponseModel<int>();

            var order = await svcOrderRepo.GetAsync(SvcOrderRepo.Filter.Where(e => e.OrderTradeNo == orderTradeNo));
            string desc = string.Empty;
            string strPay = string.Empty;
            if (order == null)
            {
                desc = string.Format("交易号为:{0}的待支付的订单未找到", orderTradeNo);
                await AddOrderLog(order, desc);
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = desc;
                return result;
            }
            
            if (order.OrderStatus != PayOrderStatus.WaitPay)
            {
                desc = string.Format("支付中心 ---> 交易号为:{0},支付单号:{1},订单状态不是待支付状态", orderTradeNo, order.PayOrderID);
                await AddOrderLog(order, desc);
                result.Code = 1;
                result.Message = desc;
                return result;
            }

            try
            {
                var u_order = await svcOrderRepo.FindOneAndUpdateAsync(SvcOrderRepo.Filter.Where(e => e.ID == order.ID && e.OrderStatus == PayOrderStatus.WaitPay), SvcOrderRepo.Update
                    .Set(e => e.PaymentPlatformTradeNo, paymentPlatformTradeNo)
                    .Set(e => e.OrderStatus, PayOrderStatus.Payed)
                    .Set(e => e.PayTime, payTime).Set(e => e.PayType, payType));
                if(u_order == null)
                {
                    desc = string.Format("支付中心 ---> 交易号为:{0},支付单号:{1},订单状态不是待支付状态", orderTradeNo, order.PayOrderID);
                    await AddOrderLog(order, desc);
                    result.Code = 1;
                    result.Message = desc;
                    return result;
                }
                var payMoney = order.PayMoney;
                if (payMoney != orderPrice)
                {
                    desc = string.Format("支付完成,但交易号为:{0}的订单支付价格{1}不等于订单价格{2}", orderTradeNo, orderPrice, payMoney);
                    await AddOrderLog(order, desc);
                    result.Code = CodeEnum.Success.GetValue();
                    result.Message = desc;
                    return result;
                }

                await AddOrderLog(order, "完成支付,等待充值储值卡");
                // 充值储值卡
                var cardRes = MallCardOutSideHelper.QueryUser(new MVip.Contract.Param.QueryMemberParam
                {
                    MallID = order.MallID,
                    Query = order.CardID,
                    QueryType = MVip.Code.Enum.QueryType.CardNo
                });
                if (cardRes.Code != (int)CodeEnum.Success)
                {
                    await AddOrderLog(order, "完成支付,储值卡充值失败,查询会员信息异常:" + cardRes.Message);
                    result.Code = cardRes.Code;
                    result.Message = cardRes.Message;
                    return result;

                }
                var rechargeRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(order.MallID, "SvcIncrement", new List<string> { order.CardNo, DateTime.Now.ToString("yyyy-MM-dd"), orderPrice.ToString(), orderTradeNo, cardRes.Data.VipGrade })).ConfigureAwait(false);
                if (rechargeRes.m != (int)CodeEnum.Success)
                {
                    await AddOrderLog(order, "完成支付,储值卡充值失败:" + rechargeRes.d);
                    result.Code = cardRes.Code;
                    result.Message = cardRes.Message;
                    await svcOrderRepo.FindOneAndUpdateAsync(SvcOrderRepo.Filter.Where(e => e.ID == order.ID), SvcOrderRepo.Update.Set(e => e.RechargeStatus, RechargeStatus.RechargeFail).Set(e => e.RechargeRemark, rechargeRes.d));
                    return result;
                }
                await AddOrderLog(order, "完成支付,储值卡充值成功");
                await svcOrderRepo.FindOneAndUpdateAsync(SvcOrderRepo.Filter.Where(e => e.ID == order.ID), SvcOrderRepo.Update.Set(e => e.RechargeStatus, RechargeStatus.Recharged).Set(e => e.RechargeRemark, rechargeRes.d));
                result.Code = CodeEnum.Success.GetValue();
                return result;
            }
            catch (Exception ex)
            {
                await AddOrderLog(order, "支付成功,储值卡充值异常" + ex.Message);
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = ex.Message;
                return result;
            }
        }


        #region 获取订单流水号
        /// <summary>
        /// 获取订单流水号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<string> GetOrderNo(long mid)
        {
            var no = await autoIncrementedRepo.GetSerialNumberWidthMallID("SvcOrder", "OrderNo", mid);
            return string.Format("{0}{1}{2}", "svc", FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        /// 格式化日期
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        private string FormatDateTime(DateTime time)
        {
            int value = Convert.ToInt32(time.ToString("yyyyMMdd"));
            return value.ToString("X");
        }

        /// <summary>
        /// 获取订单集合流水号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="payType"></param>
        /// <returns></returns>
        public async Task<string> GetOrderTradeNo(long mid)
        {
            var no = await autoIncrementedRepo.GetSerialNumberWidthMallID("SvcOrder", "OrderTradeNo", mid);
            return string.Format("{0}{1}_{2}", "tde_svc", FormatDateTime(DateTime.Now), no);
        }
        #endregion

        #region 生成订单操作日志
        public async Task AddOrderLog(SvcOrder svcOrder, string desc)
        {
            var svcOrderLog = new SvcOrderLog
            {
                MallID = svcOrder.MallID,
                MallName = svcOrder.MallName,
                CreatorID = svcOrder.UID,
                CreateTime = DateTime.Now,
                OrderID = svcOrder.ID,
                OrderNo = svcOrder.OrderNo,
                OrderName = svcOrder.OrderName,
                OperationDesc = desc
            };
            await svcOrderLogRepo.InsertAsync(svcOrderLog);
        }
        #endregion

        /// <summary>
        /// 储值卡余额
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<double>> QuerySvcBalance(CommonRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<double>();

            var mallCardRes = await commonService.GetMallCard(new GetMallCardRequest { MallID = request.MallID, UID = request.UID });

            if (mallCardRes.Code != (int)CodeEnum.Success)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }

            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(request.MallID, "QuerySvcBalance", new List<string> { mallCardRes.Data.RefID })).ConfigureAwait(false);
            if (result.m != 1)
            {
                res.Code = 0;
                res.Message = result._e;
                return res;
            }

            res.Data = double.Parse(result.d);
            return res;
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> QueryDoorQrCode(CommonRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>();

            var mallCardRes = await commonService.GetMallCard(new GetMallCardRequest { MallID = request.MallID, UID = request.UID });

            if (mallCardRes.Code != (int)CodeEnum.Success)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }

            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(request.MallID, "QueryDoorQrCode", new List<string> { mallCardRes.Data.RefID })).ConfigureAwait(false);
            if (result.m != 1)
            {
                res.Code = 0;
                res.Message = result._e;
                return res;
            }

            res.Data = result.d;
            return res;
        }

        /// <summary>
        /// 查询订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<OrderListResponse> GetOrderList(OrderListRequest request, long uid)
        {
            var res = new OrderListResponse();
            var filter = SvcOrderRepo.Filter.Where(e => e.MallID == request.MallID && e.UID == uid);
            if (request.Status.HasValue)
            {
                filter = SvcOrderRepo.Filter.And(filter, SvcOrderRepo.Filter.Where(e => e.OrderStatus == request.Status));
            }
            res.Count = await svcOrderRepo.CountAsync(filter);
            var orderList = await svcOrderRepo.GetListAsync(filter, sort: SvcOrderRepo.Sort.Descending(e => e.CreateTime), limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize);
            res.Data = Mc.Util.ModelConverter.ConvertObject<List<SvcOrder>, List<OrderModel>>(orderList);
            return res;
        }

        /// <summary>
        /// 获取存值卡流水
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> QuerySvcLedgers(GetLedgersRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>();

            var mallCardRes = await commonService.GetMallCard(new GetMallCardRequest { MallID = request.MallID, UID = request.UID });

            if (mallCardRes.Code != (int)CodeEnum.Success)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }

            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(request.MallID, "QuerySvcLedgers", new List<string> { mallCardRes.Data.RefID, request.BeginDate, request.EndDate })).ConfigureAwait(false);
            if (result.m != 1)
            {
                res.Code = 0;
                res.Message = result._e;
                return res;
            }

            res.Data = result.d;
            return res;
        }

        /// <summary>
        /// 支付订单详情
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        /// </summary>
        public async Task<OrderDetailResponse> GetOrderDetail(OrderDetailRequest request,long uid)
        {
            var res = new OrderDetailResponse();
            var order = await svcOrderRepo.GetAsync(SvcOrderRepo.Filter.Where(e => e.ID == request.OrderID && e.MallID == request.MallID && e.UID == uid));
            if (order == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "查询的订单不存在";
                return res;
            }
            // 实时查询支付状态，解决异步未及时回调的问题
            if (order.OrderStatus == PayOrderStatus.WaitPay && !string.IsNullOrEmpty(order.PayOrderID))
            {
                var OrderStateRes = await PayService.Instance.OrderStateQueryAsync(new OrderQueryRequest { MallId = order.MallID, OrderNo = order.PayOrderID });
                if (OrderStateRes.Code == 1 && OrderStateRes.Data != null)// 成功
                {
                    if (OrderStateRes.Data.PayOrderState == PayCenter.Enum.PayState.Success)
                    {
                        order.OrderStatus = PayOrderStatus.Payed;
                    }
                }
            }

            // 储值卡未充值成功,重新充值
            if (order.OrderStatus == PayOrderStatus.Payed && order.RechargeStatus != Enum.SVC.RechargeStatus.Recharged)
            {
                var cardRes = MallCardOutSideHelper.QueryUser(new MVip.Contract.Param.QueryMemberParam
                {
                    MallID = order.MallID,
                    Query = order.CardID,
                    QueryType = MVip.Code.Enum.QueryType.CardNo
                });
                if (cardRes.Code != (int)CodeEnum.Success)
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "会员不存在";
                    return res;
                }
                var rechargeRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(order.MallID, "SvcIncrement", new List<string> { order.CardNo, DateTime.Now.ToString("yyyy-MM-dd"), order.PayMoney.ToString(), order.OrderTradeNo, cardRes.Data.VipGrade })).ConfigureAwait(false);
                var rechargeStatus = RechargeStatus.Recharged;
                if (rechargeRes.m != (int)CodeEnum.Success)
                {
                    rechargeStatus = RechargeStatus.RechargeFail;
                    await AddOrderLog(order, "完成支付,储值卡充值失败:" + rechargeRes.d);
                }
                order.RechargeStatus = rechargeStatus;
                order.RechargeRemark = rechargeRes.d;
                await svcOrderRepo.FindOneAndUpdateAsync(SvcOrderRepo.Filter.Where(e => e.ID == order.ID), SvcOrderRepo.Update.Set(e => e.RechargeStatus, rechargeStatus).Set(e => e.RechargeRemark, rechargeRes.d));
            }

            res.Data = Mc.Util.ModelConverter.ConvertObject<SvcOrder, OrderModel>(order);
            return res;
        }


        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> QuerySvcPaymentCode(CommonRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>();

            var mallCardRes = await commonService.GetMallCard(new GetMallCardRequest { MallID = request.MallID, UID = request.UID });

            if (mallCardRes.Code != (int)CodeEnum.Success)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }

            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(request.MallID, "QuerySvcPaymentCode", new List<string> { mallCardRes.Data.RefID })).ConfigureAwait(false);
            if (result.m != 1)
            {
                res.Code = 0;
                res.Message = result._e;
                return res;
            }

            res.Data = result.d;
            return res;
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetGoodsByDay(GetGoodsRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>();

            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(request.MallID, "GetGoodsByDay", new List<string> { request.Date, request.PID })).ConfigureAwait(false);
            if (result.m != 1)
            {
                res.Code = 0;
                res.Message = result._e;
                return res;
            }

            res.Data = result.d.Response;
            return res;
        }
    }
}
