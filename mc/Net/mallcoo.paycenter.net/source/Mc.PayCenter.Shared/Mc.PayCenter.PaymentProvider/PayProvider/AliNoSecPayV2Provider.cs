using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Logs;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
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
    /// 支付宝免密支付V2版本
    /// </summary>
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.AliNoSec)]
    public class AliNoSecPayV2Provider : ProviderBase<AliPayAccount>
    {
        private readonly INoSecPayHistoryRepository _aliNoSecHistoryRep;
        private readonly IPayErrorLogRepository _logRepository;
        public AliNoSecPayV2Provider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Log(nameof(AliNoSecPayV2Provider)), _services)
        {
            _aliNoSecHistoryRep = ObjectFactory.GetInstance<INoSecPayHistoryRepository>(_services);
            _logRepository = ObjectFactory.GetInstance<IPayErrorLogRepository>(_services);
        }


        /// <summary>
        /// 获取支付参数
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="openid"></param>
        /// <param name="returnUrl"></param>
        /// <returns></returns>
        protected override async Task<PayParams> GetPayParams(PaymentOrder order, AliPayAccount account, string openid, string returnUrl, string flowId)
        {
            var orderExtend = await _OrderExtendRepository.GetAsync(order.Id, ReadPreference.PrimaryPreferred);
            ParkingExtend extend = orderExtend.ParkingExtend;
            if (!extend.AllowNoSecPay)
                throw new McPayException(ResponseCode.InvalidParam, "车场扩展");

            //这里将支付账号版本号传出，以便后续添加支付单查询任务时使用
            order.PayAccountVersion = account.Version;

            //历史记录
            var payHistory = new NoSecPayHistory()
            {
                MallId = order.MallId,
                CarNumber = extend.CarNumber,
                Amount = order.Amount,
                PayOrderId = order.Id,
                OrderNo = order.OrderNo,
                IsSuccessPay = false,
                Channel = (int)PayChannel.AliNoSec,
                RequestType = NoSecPayRequestType.NoSecAccept,
                CreateTime = DateTime.Now
        };


            bool success = false;
            var logSb = new StringBuilder();
            var spendMilliseconds = -1d;

            var beginTime = DateTime.Now;
            var result = await AliNoSecPayUtil.NosecPayV2(order, account, extend);
            var endTime = DateTime.Now;
            var ts = endTime.Subtract(beginTime);
            spendMilliseconds = ts.TotalMilliseconds;
            payHistory.SpendMilliseconds = spendMilliseconds;
            payHistory.RequestInfo = result.RequestInfo;
            payHistory.ResponseInfo = result.ResponseInfo;
            var response = result.UnifiedResult;

            if (response.Success)
            {
                //插入记录
                payHistory.IsSuccessPay = true;
                payHistory.RspResultType = NoSecPayRspResultType.NoSecAccept;
                payHistory.Content = "免密提交成功:支付宝免密支付扣款受理成功";
                payHistory.ErrorMsg = "支付宝免密支付扣款受理成功";
                await _aliNoSecHistoryRep.InsertAsync(payHistory);

                order.PayState = PayState.NoSecAccept;
                success = true;
            }
            else
            {
                //插入记录
                payHistory.RspResultType = NoSecPayRspResultType.NoSecAcceptFail;
                payHistory.Content = "免密提交失败:支付宝免密支付扣款受理失败";
                payHistory.ErrorMsg = "支付宝免密支付扣款受理失败：" + response.ErrCode + "，" + response.Msg;
                await _aliNoSecHistoryRep.InsertAsync(payHistory);
                order.PayState = PayState.NoSecFail;
            }

            order.UpdateTime = DateTime.Now;
            await _payOrderRepository.UpdateAsync(order);

            return new PayParams
            {
                AliNoSec = response
            };
        }

        /// <summary>
        /// 订单查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<PaymentNotify> GetOrderQueryNotify(PaymentOrder order, AliPayAccount account)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 订单查询
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public override async Task OrderQuery(OrderQueryTask task)
        {
            //await _payProcess.IncreQueryTaskCount(task);
            //取出支付单信息
            var order = await _payOrderRepository.GetAsync(task.OrderId);
            //验证任务及支付单状态，如果超出次数直接删除
            var validate = await _payProcess.ValidateQueryTask(task, order);
            if (!validate)
                return;
            if (order.PayState != PayState.NoSecAccept)
                return;
            var account = await _payAccountService.GetRefundAccount<AliPayAccount>(order.AccountId, task.Channel, task.AccountVersion);
            //如果未找到支付账号（一般情况下不会出现，除非直接操作数据库删除）
            if (account == null)
            {
                //关闭支付单
                await _payProcess.PayOrderClosed(order);
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }

            var orderExtend = await _OrderExtendRepository.GetAsync(order.Id, ReadPreference.PrimaryPreferred);
            ParkingExtend extend = orderExtend.ParkingExtend;

            var beginTime = DateTime.Now;
            //调起招行接口，查询订单
            var result = await AliNoSecPayUtil.OrderQueryV2(order, account, extend);
            var endTime = DateTime.Now;
            var ts = endTime.Subtract(beginTime);
            var milliseconds = ts.TotalMilliseconds;
            var payResult = result.Item1;
            var requestInfo = result.Item2;

            if (payResult.Code == "10000" && payResult.OrderStatus == "SUCCESS")
            {
                await QueryProcess(payResult, requestInfo, milliseconds, new StringBuilder(), account, order);
            }
        }
        /// <summary>
        /// 查询处理
        /// </summary>
        /// <param name="notifyResult"></param>
        /// <param name="reqInfo"></param>
        /// <param name="spendTime"></param>
        /// <param name="sb"></param>
        /// <param name="account"></param>
        /// <param name="order"></param>
        /// <param name="log"></param>
        /// <returns></returns>
        private async Task<string> QueryProcess(AliNoSecV2QueryResult payResult, string reqInfo, double spendTime, StringBuilder sb, AliPayAccount account, PaymentOrder order, CallBackLog log = null)
        {
            var responseInfo = JsonConvert.SerializeObject(payResult);
            log = log ?? new CallBackLog { Channel = PayChannel.AliNoSec.Description(), Notify = responseInfo };

            var orderExt = await _OrderExtendRepository.GetAsync(order.Id);
            ParkingExtend extend = orderExt.ParkingExtend;
            //历史记录
            var payHistory = new NoSecPayHistory()
            {
                MallId = order.MallId,
                CarNumber = extend.CarNumber,
                Amount = order.Amount,
                PayOrderId = order.Id,
                OrderNo = order.OrderNo,
                CreateTime = DateTime.Now,
                RequestInfo = reqInfo,
                ResponseInfo = responseInfo,
                IsSuccessPay = false,
                RequestType = NoSecPayRequestType.OrderStateQuery,
                SpendMilliseconds = spendTime,
                Channel = (int)PayChannel.AliNoSec
            };
            if (order.PayState == PayState.NoSecAccept)
            {
                if (payResult.OrderStatus == "SUCCESS")
                {
                    try
                    {
                        var paymentNotify = payResult.ToPaymentNotify((int)PayChannel.AliNoSec);
                        paymentNotify.AccountVersion = order.PayAccountVersion;
                        paymentNotify.SellerId = account.SellerId;
                        //支付完成处理
                        await _payProcess.PayCompleted(order, paymentNotify);
                        await LogStringBuilder(sb, $"========={PayChannel.AliNoSec}支付查询结束=============", log);
                        //插入记录
                        payHistory.IsSuccessPay = true;
                        payHistory.ErrorMsg = "支付宝免密支付扣款成功";
                        payHistory.Content = "异步订单查询:支付宝免密支付扣款成功";
                        payHistory.RspResultType = NoSecPayRspResultType.Success;
                        await _aliNoSecHistoryRep.InsertAsync(payHistory);
                        return Succuess(account);
                    }
                    catch (Exception ex)
                    {
                        _log.Error(ex);
                        await LogStringBuilder(sb, $"========={PayChannel.AliNoSec}支付回调失败============={ex}", log);
                        return "fail";
                    }
                }
                else if (payResult.OrderStatus == "DOING")
                {
                    try
                    {
                        payHistory.IsSuccessPay = false;
                        payHistory.ErrorMsg = payResult.OrderStatus;
                        payHistory.Content = "异步订单查询:支付宝免密支付扣款处理中";
                        payHistory.RspResultType = NoSecPayRspResultType.Processing;
                        await _aliNoSecHistoryRep.InsertAsync(payHistory);
                    }
                    catch
                    { }
                    return "fail";
                }
                else if (payResult.OrderStatus == "FAIL")
                {
                    order.PayState = PayState.NoSecFail;
                    order.UpdateTime = DateTime.Now;
                    if (await _payOrderRepository.UpdateAsync(order))
                    {
                        // 记录异常
                        var errorlog = PayErrorLog.FromOrder(order, (int)PayChannel.AliNoSec, orderExt?.ReferOrderId, "代扣通知，微信支付分免密支付扣款失败");
                        await _logRepository.InsertAsync(errorlog);
                        await LogStringBuilder(sb, $"========={PayChannel.AliNoSec}异步查询结束=============", log);
                        try
                        {
                            payHistory.IsSuccessPay = false;
                            payHistory.ErrorMsg = payResult.OrderStatus;
                            payHistory.Content = "异步订单查询:支付宝免密支付扣款失败";
                            payHistory.RspResultType = NoSecPayRspResultType.NoSecFail;
                            await _aliNoSecHistoryRep.InsertAsync(payHistory);
                        }
                        catch
                        { }
                        return Succuess(account);
                    }
                    return "fail";
                }
            }
            await LogStringBuilder(sb, $"========={PayChannel.AliNoSec}支付回调结束=============", log);
            return Succuess(account);
        }



        public override async Task<string> CallBack(string notify, int channel)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"======{channel}支付回调开始,时间:{DateTime.Now:yyyy-MM-dd HH:mm:ss}========");
            //sb.AppendLine($"通知信息:{notify}");
            var log = new CallBackLog { Channel = channel.ToString(), Notify = notify };
            var result = GetPayNotify(notify,channel);
            //验证通知信息
            if (result == null)
            {
                await LogStringBuilder(sb, "通知类型不正确", log);
                throw new Exception("通知类型不正确");
            }
            sb.AppendLine($"交易单号：{result.GetOutTradeNo()}");
            log.OrderNo = result.GetOutTradeNo();
            var alichat = result as AliNoSecNotifyV2;
            //取出支付单
            var order = await _payOrderRepository.GetAsync(alichat.OutOrderNo);
            if (order == null)
            {
                await LogStringBuilder(sb, "未找到支付单", log);
                return "fail";
            }
            //验证通知的金额
            if (alichat.OrderStatus == "SUCCESS" && order.Amount != alichat.GetAmount())
            {
                await LogStringBuilder(sb, $"支付金额不正确,订单金额:{order.Amount}元,回调金额:{alichat.GetAmount()}元", log);
                return "fail";
            }

            var accountVersion = alichat.GetAccountVersion() == 0 ? order.PayAccountVersion : alichat.GetAccountVersion();
            //取出支付账号信息
            var account = await _payAccountService.GetPayAccountByVersion<AliPayAccount>(order.AccountId, channel, accountVersion);
            if (account == null)
            {
                await LogStringBuilder(sb, "未找到支付账号", log);
                return "fail";
            }
            //验证签名
            if (!ValidateSign(notify, account))
            {
                await LogStringBuilder(sb, "验证签名失败", log);
                return "fail";
            }
            return await CallbackProcess(alichat, sb, account, order, log);
        }

        /// <summary>
        /// 通知回调处理
        /// </summary>
        /// <param name="wechat"></param>
        /// <param name="channel"></param>
        /// <param name="sb"></param>
        /// <param name="account"></param>
        /// <param name="order"></param>
        /// <param name="log"></param>
        /// <returns></returns>
        private async Task<string> CallbackProcess(AliNoSecNotifyV2 notifyResult, StringBuilder sb, AliPayAccount account, PaymentOrder order, CallBackLog log = null)
        {
            var responseInfo = JsonConvert.SerializeObject(notifyResult);
            log = log ?? new CallBackLog { Channel = PayChannel.AliNoSec.Description(), Notify = responseInfo };

            PaymentNotify paymentNotify = new PaymentNotify()
            {
                SellerId = account.SellerId,
                Buyer = "",
                OutTradeNo = notifyResult?.OutOrderNo,
                TimeEnd = DateTime.Parse(notifyResult.GmtPay),
                TransactionId = notifyResult?.TradeNo,
                TradeState = notifyResult.OrderStatus,
                Channel = (int)PayChannel.AliNoSec,
                AccountVersion = order.PayAccountVersion
            };

            var orderExt = await _OrderExtendRepository.GetAsync(order.Id);
            ParkingExtend extend = orderExt.ParkingExtend;
            //支付宝免密支付记录
            var payHistory = new NoSecPayHistory()
            {
                MallId = order.MallId,
                CarNumber = extend.CarNumber,
                Amount = order.Amount,
                PayOrderId = order.Id,
                OrderNo = order.OrderNo,
                CreateTime = DateTime.Now,
                ResponseInfo = responseInfo,
                IsSuccessPay = false,
                RequestType = NoSecPayRequestType.PayCallBack,
                Channel = (int)PayChannel.AliNoSec
            };

            //如果已经支付成功
            if (order.PayState == PayState.Success)
            {
                if (notifyResult.OrderStatus == "SUCCESS")
                {
                    //如果通知的第三方ID相同，则表示重复通知，直接返回
                    if (order.TransactionId == paymentNotify.TransactionId)
                    {
                        await LogStringBuilder(sb, "重复通知，回调结束", log);

                        //插入记录
                        payHistory.IsSuccessPay = true;
                        payHistory.ErrorMsg = "支付宝免密支付重复通知,回调结束";
                        payHistory.Content = "支付回调:重复通知,支付宝免密支付扣款成功";
                        payHistory.RspResultType = NoSecPayRspResultType.Success;
                        //插入记录
                        await _aliNoSecHistoryRep.InsertAsync(payHistory);
                        return Succuess(account);
                    }
                    //发起自动退款
                    await _payProcess.AutoRefundOrder(order, ResponseCode.RepeatPay, account.GetAppId(), account.GetMchId(), account.Version, paymentNotify);
                    await LogStringBuilder(sb, "支付单已支付，自动发起退款", log);
                    return Succuess(account);
                }
                return Succuess(account);
            }

            if (order.PayState == PayState.NoSecAccept)
            {
                if (notifyResult.OrderStatus == "SUCCESS")
                {
                    try
                    {
                        //支付完成处理
                        await _payProcess.PayCompleted(order, paymentNotify);
                        await LogStringBuilder(sb, $"========={PayChannel.AliNoSec}支付回调结束=============", log);

                        //插入记录
                        payHistory.IsSuccessPay = true;
                        payHistory.ErrorMsg = "支付宝免密支付扣款成功";
                        payHistory.Content = "支付回调:支付宝免密支付扣款成功";
                        payHistory.RspResultType = NoSecPayRspResultType.Success;
                        //插入记录
                        await _aliNoSecHistoryRep.InsertAsync(payHistory);
                        return Succuess(account);
                    }
                    catch (Exception ex)
                    {
                        _log.Error(ex);
                        await LogStringBuilder(sb, $"========={PayChannel.AliNoSec}支付回调失败============={ex}", log);
                        return "fail";
                    }
                }
                else if (notifyResult.OrderStatus == "FAIL")
                {
                    order.PayState = PayState.NoSecFail;
                    order.UpdateTime = DateTime.Now;

                    //添加微信免密支付收款失败统计功能
                    try
                    {
                        //插入记录
                        payHistory.IsSuccessPay = false;
                        payHistory.ErrorMsg = "支付宝免密支付扣款失败";
                        payHistory.Content = "支付回调:支付宝免密支付扣款失败";
                        payHistory.RspResultType = NoSecPayRspResultType.NoSecFail;
                        //插入记录
                        await _aliNoSecHistoryRep.InsertAsync(payHistory);
                    }
                    catch { }

                    if (await _payOrderRepository.UpdateAsync(order))
                    {
                        // 记录异常
                        var errorlog = PayErrorLog.FromOrder(order, (int)PayChannel.AliNoSec, orderExt?.ReferOrderId, "代扣通知，扣款失败");
                        await _logRepository.InsertAsync(errorlog);
                        await LogStringBuilder(sb, $"========={PayChannel.AliNoSec}支付回调结束=============", log);
                        return Succuess(account);
                    }
                    return "fail";
                }
            }

            else if (order.PayState == PayState.NoSecFail)
            {
                if (notifyResult.OrderStatus == "SUCCESS")
                {
                    // 记录异常
                    var errorlog = PayErrorLog.FromOrder(order, (int)PayChannel.AliNoSec, orderExt?.ReferOrderId, "通知状态成功，订单状态代扣失败");
                    await _logRepository.InsertAsync(errorlog);
                }
                await LogStringBuilder(sb, $"========={PayChannel.AliNoSec}支付回调结束=============", log);
                return Succuess(account);
            }
            else if (order.PayState == PayState.Closed)
            {
                try
                {
                    payHistory.IsSuccessPay = false;
                    payHistory.ErrorMsg = notifyResult.OrderStatus;
                    payHistory.Content = "支付回调:支付宝免密支付扣款失败，交易关闭";
                    payHistory.RspResultType = NoSecPayRspResultType.Closed;
                    await _aliNoSecHistoryRep.InsertAsync(payHistory);
                }
                catch { }
            }
            await LogStringBuilder(sb, $"========={PayChannel.AliNoSec}支付回调结束=============", log);
            return Succuess(account);
        }




        /// <summary>
        /// 退款(走撤销接口)
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<RefundCreateResult> DoRefund(RefundOrder order, AliPayAccount account)
        {

            var orderExtend = await _OrderExtendRepository.GetAsync(order.PayOrderId, ReadPreference.PrimaryPreferred);
            ParkingExtend extend = orderExtend.ParkingExtend;


            //调起支付宝退款接口
            var result = await AliNoSecPayUtil.RefundV2(order, account, extend);
            var refundResult = new RefundCreateResult { State = ResultState.Watting };
            //10000表示成功，待后续处理,
            if (result.Code == "10000")
            {
                refundResult.State = ResultState.Success;
                refundResult.TransactionId = "";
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
        /// <summary>
        /// 退款查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task DoRefundQuery(RefundOrder order, AliPayAccount account)
        {
            var orderExtend = await _OrderExtendRepository.GetAsync(order.PayOrderId, ReadPreference.PrimaryPreferred);
            ParkingExtend extend = orderExtend.ParkingExtend;

            //调用支付宝接口查询退款
            var result = await AliNoSecPayUtil.RefundQueryV2(order, account, extend);
            //退款成功 
            if (result.Code == "10000" && result.OrderStatus == "CANCELED")
            {
                RefundNotify notify = new RefundNotify()
                {
                    AppId = "",
                    Buyer = account.SellerId,
                    RefundNo = order.Id,
                    RefundAmount = Convert.ToDecimal(order.RefundAmount),
                    TimeEnd = DateTime.Now,
                    TransactionId = order.Id,
                };
                await _payProcess.RefundCompleted(order, notify);
                return;
            }
            //其余情况直接return
            return;
        }

        /// <summary>
        /// 获取支付通知
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        protected override IPayNotify GetPayNotify(string notify,int channel)
        {
            var nofityResult = AliPayDataBuilder.FromString<AliNotifyContent>(notify);
            return JsonConvert.DeserializeObject<AliNoSecNotifyV2>(nofityResult.BizContent);
        }

        protected override string Succuess(AliPayAccount account)
        {
            return "success";
        }
        /// <summary>
        /// 验证退款账号
        /// </summary>
        /// <param name="account"></param>
        /// <param name="currentAccount"></param>
        /// <param name="code"></param>
        /// <returns></returns>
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

        /// <summary>
        /// 验签
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override bool ValidateSign(string notify, AliPayAccount account)
        {
            return AliNoSecPayUtil.ValidateSign(notify, SDK.AliPay.AliPayConfig.ServicePublicKeyV2);
        }

        protected override bool ValidateTradeStatus(IPayNotify notify, out string code, out string msg)
        {
            throw new NotImplementedException();
        }
    }
}
