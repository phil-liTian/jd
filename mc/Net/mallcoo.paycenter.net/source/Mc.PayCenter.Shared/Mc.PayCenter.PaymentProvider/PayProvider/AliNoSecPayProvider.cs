using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.AliPay;
using Mc.PayCenter.SDK.AliPay.AliResult;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using Newtonsoft.Json;
using System.Text;

namespace Mc.PayCenter.PaymentProvider.Providers
{
    /// <summary>
    /// 支付宝免密支付
    /// </summary>
    //[DependencyIoc(typeof(IPayProvider), PayChannel.AliNoSec)]
    public class AliNoSecPayProvider : ProviderBase<AliPayAccount>
    {
        readonly ISyncOrderRepository _syncOrderRepository;
        readonly IOrderQueryTaskRepository _queryTaskRepository;
        readonly IAliNoSecPayTaskRepository _aliNoSecPayTaskRepository;
        readonly IAliNoSecPayHistoryRepository _aliNoSecPayHistoryRepository;

        /// <summary>
        /// 免密支付特殊处理
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public override async Task OrderQuery(OrderQueryTask task)
        {
            //增长订单查询任务次数
            await _payProcess.IncreQueryTaskCount(task);
            //取出支付单信息
            var order = await _payOrderRepository.GetAsync(task.OrderId);
            ////验证任务及支付单状态，如果超出次数直接删除
            //var validate = await _payProcess.ValidateQueryTask(task, order);
            //if (!validate)
            //    return;
            //if (order.PayState != PayState.Paying)
            //    return;
            var account = await _payAccountService.GetRefundAccount<AliPayAccount>(order.AccountId, task.Channel, task.AccountVersion);
            //如果未找到支付账号（一般情况下不会出现，除非直接操作数据库删除）
            if (account == null)
            {
                //关闭支付单
                await _payProcess.PayOrderClosed(order);
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            var result = await AliNoSecPayUtil.OrderQuery(order, account);
            //判断查询状态
            if (result.Code == "10000")
            {
                switch (result.TradeStatus)
                {
                    case "1":
                    case "3":
                        var id = $"{order.Id}_{(int)PayChannel.AliNoSec}";
                        // 创建同步订单任务
                        if (!await _syncOrderRepository.Exists(id))
                        {
                            var notify = result.ToPaymentNotify((int)PayChannel.AliNoSec);
                            await _syncOrderRepository.InsertAsync(new SyncParkOrderTask
                            {
                                ID = id,
                                AccountVersion = account.Version,
                                SellerId = account.SellerId,
                                Buyer = notify.Buyer,
                                Channel = (int)PayChannel.AliNoSec,
                                CreateTime = DateTime.Now,
                                Interval = 15,
                                OutTradeNo = order.Id,
                                RetryCount = 0,
                                State = NotifyState.Watting,
                                TimeEnd = notify.TimeEnd,
                                TransactionId = notify.TransactionId,
                                TradeState = notify.TradeState,
                                NextExeTime = DateTime.Now,
                                MallId = order.MallId
                            });
                        }
                        await _queryTaskRepository.RemoveTaskByOrderNo(order.Id);
                        break;
                    case "0":
                    case "4"://0或4需要等待下一次执行，其它情况 删除任务
                        break;
                    default:
                        await _queryTaskRepository.RemoveTaskByOrderNo(order.Id);
                        break;
                }
            }
            else if (result.Code == "40004")
            {
                //订单不存在
                await _queryTaskRepository.RemoveTaskByOrderNo(order.Id);
            }
        }

        protected override async Task<PaymentNotify> GetOrderQueryNotify(PaymentOrder order, AliPayAccount account)
        {
            var result = await AliNoSecPayUtil.OrderQuery(order, account);
            if (result.Code == "10000" && result.TradeStatus == "1")
            {
                var notify = result.ToPaymentNotify((int)PayChannel.AliNoSec);
                notify.AccountVersion = account.Version;
                notify.SellerId = account.SellerId;
                return notify;
            }
            return null;
        }

        protected override async Task<PayParams> GetPayParams(PaymentOrder order, AliPayAccount account, string openid, string returnUrl, string flowId)
        {
            var orderExtend = await _OrderExtendRepository.GetAsync(order.Id, ReadPreference.PrimaryPreferred);
            ParkingExtend extend = orderExtend.ParkingExtend;
            if (!extend.AllowNoSecPay)
                throw new McPayException(ResponseCode.InvalidParam, "车场扩展");

            AliNoSecAgreementQueryResponse response = null;
            //这里将支付账号版本号传出，以便后续添加支付单查询任务时使用
            order.PayAccountVersion = account.Version;

            bool success = false;
            var errorMsg = "";
            var requestInfo = "";
            var responseInfo = "";
            var logSb = new StringBuilder();
            var spendMilliseconds = -1d;
            logSb.AppendLine($"免密代扣垫资查询调用开始,支付单号：{order.Id},订单号：{order.OrderNo},{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}");
            try
            {
                var beginTime = DateTime.Now;
                var result = await AliNoSecPayUtil.AgreementQuery(order, account, extend.CarNumber);
                var endTime = DateTime.Now;
                var ts = endTime.Subtract(beginTime);
                spendMilliseconds = ts.TotalMilliseconds;
                response = result.Item1;
                requestInfo = result.Item2;
                logSb.AppendLine($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")},查询响应:{JsonConvert.SerializeObject(response)}");
                responseInfo = JsonConvert.SerializeObject(response);
                if (response.Code == "10000" && response.AdvanceStatus == "0")
                {
                    order.PayState = PayState.NoSecAccept;
                    order.UpdateTime = DateTime.Now;
                    var r = await _payOrderRepository.UpdateAsync(order);

                    var task = new AliNoSecPayTask
                    {
                        Interval = 30,
                        NextExeTime = DateTime.Now.AddSeconds(30),
                        MallId = order.MallId,
                        OrderId = order.Id,
                        OrderNo = order.OrderNo,
                        Amount = order.Amount,
                        CarNumber = extend.CarNumber,
                        OutParkingId = extend.OutParkingId,
                        ParkingId = extend.ParkingId,
                        OrderAppId = account.AppId,
                        OrderReturnUrl = order.ReturnUrl,
                        OrderChannel = account.Channel,
                        OrderAccountId = order.AccountId
                    };
                    await _aliNoSecPayTaskRepository.InsertAsync(task);

                    success = true;
                }
                else
                {
                    order.PayState = PayState.NoSecFail;
                    order.UpdateTime = DateTime.Now;
                    await _payOrderRepository.UpdateAsync(order);

                    errorMsg = response.Code != "10000" ? response.Msg : (response.AdvanceStatus == "1" ? "不可垫资" : "未知请重试");
                }
            }
            catch (Exception ex)
            {
                logSb.AppendLine($"下单异常:{ex}");
                errorMsg = ex.ToString();
            }

            var date = DateTime.Now;
            var payHistory = new AliNoSecPayHistory()
            {
                MallId = order.MallId,
                CarNumber = extend.CarNumber,
                Amount = order.Amount,
                OrderId = order.Id,
                OrderNo = order.OrderNo,
                CreateTime = date,
                AgreementQueryRequestData = new RequestData()
                {
                    OperateTime = date,
                    RequestInfo = requestInfo,
                    ResponseInfo = responseInfo,
                    IsSuccess = success,
                    ErrorMsg = errorMsg,
                    SpendMilliseconds = spendMilliseconds
                }
            };
            await _aliNoSecPayHistoryRepository.InsertAsync(payHistory);

            _log.Info(logSb.ToString());
            return new PayParams
            {
                AliNoSec = new AliNoSecResult
                {
                    Success = success,
                    PayOrderId = order.Id,
                    TransactionId = "",
                    TradeTime = null,
                    ErrCode = response?.SubCode,
                    Msg = response?.SubMsg,
                    QueryCode = "",
                    QueryMsg = "",
                    AliUserId = "",
                    NeedQuery = !success,
                },
            };
        }


        protected override async Task DoRefundQuery(RefundOrder order, AliPayAccount account)
        {
            //调用支付宝接口查询退款
            var result = await AliNoSecPayUtil.RefundQuery(order, account);
            //退款成功 
            if (result.Code == "10000" && (result.TradeStatus == "8" || result.TradeStatus == "9") && result.SendBackFee == order.RefundAmount)
            {
                //结果转为通知
                var notify = result.ToNotify();
                if (string.IsNullOrEmpty(notify.AppId))
                    notify.AppId = account.AppId;
                notify.RefundAmount = order.RefundAmount;
                //完成退款单
                await _payProcess.RefundCompleted(order, notify);
                order.State = RefundState.Refunded;
                return;
            }
            if (result.TradeStatus == "7")
            {
                await _payProcess.RefundFailed(order, ResponseCode.Error);
            }
            //如果查询退款结果未成功，待下次查询
        }

        protected override IPayNotify GetPayNotify(string notify, int channel)
        {
            throw new NotImplementedException();
        }

        protected override bool ValidateTradeStatus(IPayNotify notify, out string code, out string msg)
        {
            throw new NotImplementedException();
        }

        protected override bool ValidateSign(string notify, AliPayAccount account)
        {
            throw new NotImplementedException();
        }

        protected override string Succuess(AliPayAccount account)
        {
            throw new NotImplementedException();
        }

        protected override async Task<RefundCreateResult> DoRefund(RefundOrder order, AliPayAccount account)
        {
            //调起支付宝退款接口
            var result = await AliNoSecPayUtil.Refund(order, account);
            var refundResult = new RefundCreateResult { State = ResultState.Watting };
            //10000表示成功，待后续处理,
            if (result.Code == "10000" || result.SubCode == "BIZ_SUCCESS")
            {
                refundResult.State = ResultState.Success;
                refundResult.TransactionId = result.RefundNo;
                return refundResult;
            }
            //ACQ.SYSTEM_ERROR 表示系统错误，如果系统错误，不做操作，等待下一次退款请求
            if (result.SubCode != "SYSTEM_ERROR" && result.SubCode != "BIZ_UNKNOWN")
            {
                refundResult.State = ResultState.Failed;
                refundResult.ErrMsg = result.SubMsg;
                refundResult.ErrCode = result.SubCode;
                return refundResult;
            }
            return refundResult;
        }

        protected override bool ValidateRefundAccount(AliPayAccount account, AliPayAccount currentAccount, out ResponseCode code)
        {
            code = ResponseCode.Error;
            //如果账号有变更，且商户号不一致，则这笔退款单无法处理，直接作失败处理
            if (currentAccount?.Version != account.Version && currentAccount?.AppId != account.AppId)
            {
                code = ResponseCode.AccountChanged;
                return false;
            }
            return true;
        }

        public AliNoSecPayProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Log(nameof(AliNoSecPayProvider)), _services)
        {
            _syncOrderRepository = ObjectFactory.GetInstance<ISyncOrderRepository>(_services);
            _queryTaskRepository = ObjectFactory.GetInstance<IOrderQueryTaskRepository>(_services);
            _aliNoSecPayTaskRepository = ObjectFactory.GetInstance<IAliNoSecPayTaskRepository>(_services);
            _aliNoSecPayHistoryRepository = ObjectFactory.GetInstance<IAliNoSecPayHistoryRepository>(_services);
        }
    }
}
