using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Logs;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.JdNoSecPay;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using Newtonsoft.Json;
using System.Text;

namespace Mc.PayCenter.PaymentProvider.Providers
{
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.JdNoSecPay)]
    public class JdNoSecPayProvider : ProviderBase<JdNoSecPayAccount>
    {
        protected readonly IPayAccountService _payAccountService;
        private readonly IPayErrorLogRepository _logRepository;
        protected readonly IPayOrderExtendRepository _OrderExtendRepository;
        private readonly INoSecPayHistoryRepository _jdNoSecHistoryRep;

        public JdNoSecPayProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Log(nameof(JdNoSecPayProvider)), _services)
        {
            _OrderExtendRepository = ObjectFactory.GetInstance<IPayOrderExtendRepository>(_services);
            _payAccountService = ObjectFactory.GetInstance<IPayAccountService>(_services);
            _jdNoSecHistoryRep = ObjectFactory.GetInstance<INoSecPayHistoryRepository>(_services);
        }

        /// <summary>
        /// 获取支付参数
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="openid"></param>
        /// <param name="returnUrl"></param>
        /// <returns></returns>
        protected override async Task<PayParams> GetPayParams(PaymentOrder order, JdNoSecPayAccount account, string openid, string returnUrl, string flowId)
        {

            var orderExtend = await _OrderExtendRepository.GetAsync(order.Id, ReadPreference.PrimaryPreferred);
            ParkingExtend extend = orderExtend.ParkingExtend;
            if (!extend.AllowJdNoSecPay || string.IsNullOrEmpty(extend.JdNoSecAgrNo))
                throw new McPayException(ResponseCode.InvalidParam, "车场扩展");
            bool success = false;
            bool isSuccessSubmit = false;
            var requestInfo = "";
            var responseInfo = "";
            var errorMsg = "";
            var i = 0;
            var logSb = new StringBuilder();
            var spendMilliseconds = -1d;
            PaymentNotify notify = null;
            JdNoSecPayResult jdNoSecPayResult = null;
            JdNoSecPayQueryResult jdNoSecPayQueryResult = null;

            string noSecPayMsg = "";

            //历史记录
            var payHistory = new NoSecPayHistory()
            {
                MallId = order.MallId,
                CarNumber = extend.CarNumber,
                Amount = order.Amount,
                PayOrderId = order.Id,
                OrderNo = order.OrderNo,
                IsSuccessPay = false,
                Channel = (int)PayChannel.JdNoSecPay
            };

            try
            {
                var beginTime = DateTime.Now;

                var result = await JdNoSecPayUtil.NosecPay(order, account, extend.CarNumber, extend.ChargingTime, extend.OutParkingId, extend.JdNoSecAgrNo, extend.ParkPlace);

                var endTime = DateTime.Now;
                var ts = endTime.Subtract(beginTime);
                spendMilliseconds = ts.TotalMilliseconds;
                jdNoSecPayResult = result?.Item1;
                requestInfo = result.Item2;
                responseInfo = JsonConvert.SerializeObject(jdNoSecPayResult);
                //历史记录
                payHistory.ExecSortNum = i;
                payHistory.CreateTime = DateTime.Now;
                payHistory.SpendMilliseconds = spendMilliseconds;
                payHistory.RequestInfo = requestInfo;
                payHistory.ResponseInfo = responseInfo;


                if (jdNoSecPayResult != null)
                {
                    if (jdNoSecPayResult.Code == "00050")
                    {
                        payHistory.RequestType = NoSecPayRequestType.NoSecAccept;
                        payHistory.RspResultType = NoSecPayRspResultType.NoSecAcceptFail;
                        payHistory.Content = "京东无感停车免密提交失败";
                        payHistory.ErrorMsg = "京东无感停车扣款失败:" + jdNoSecPayResult.Code + "，" + jdNoSecPayResult.Desc;
                        noSecPayMsg = jdNoSecPayResult.Desc;
                        //插入记录
                        await _jdNoSecHistoryRep.InsertAsync(payHistory);
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(jdNoSecPayResult.TradeStatus))
                        {
                            if (jdNoSecPayResult.Code == "00007" || jdNoSecPayResult.Code == "00019" || jdNoSecPayResult.Code == "99998" || jdNoSecPayResult.Code == "99999")
                            {
                                isSuccessSubmit = true;
                                //请求记录
                                payHistory.RequestType = NoSecPayRequestType.NoSecAccept;
                                payHistory.RspResultType = NoSecPayRspResultType.NoSecAccept;
                                payHistory.Content = "免密提交成功：交易处理中,京东无感停车等待扣款";
                                payHistory.ErrorMsg = "京东无感停车等待扣款：" + jdNoSecPayResult.Code + "，" + jdNoSecPayResult.Desc;
                                noSecPayMsg = "交易处理中";
                                //插入记录
                                await _jdNoSecHistoryRep.InsertAsync(payHistory);
                            }
                            else
                            {
                                payHistory.RequestType = NoSecPayRequestType.NoSecAccept;
                                payHistory.RspResultType = NoSecPayRspResultType.NoSecAcceptFail;
                                payHistory.Content = "京东无感停车免密提交失败";
                                payHistory.ErrorMsg = "京东无感停车扣款失败:" + jdNoSecPayResult.Code + "，" + jdNoSecPayResult.Desc;
                                noSecPayMsg = jdNoSecPayResult.Desc;
                                //插入记录
                                await _jdNoSecHistoryRep.InsertAsync(payHistory);
                            }
                        }
                        //处理成功
                        else if (jdNoSecPayResult.TradeStatus == "FINI")
                        {
                            //获取返回
                            notify = jdNoSecPayResult.ToPaymentNotify((int)PayChannel.JdNoSecPay);
                            notify.AccountVersion = account.Version;
                            notify.SellerId = account.GetAppId();

                            //订单完成
                            await _payProcess.PayCompleted(order, notify);
                            success = true;
                            isSuccessSubmit = true;
                            //插入记录
                            payHistory.IsSuccessPay = true;
                            payHistory.ErrorMsg = "京东无感停车扣款成功";
                            payHistory.Content = "京东免密提交成功:无感停车扣款成功";
                            payHistory.RspResultType = NoSecPayRspResultType.Success;
                            payHistory.RequestType = NoSecPayRequestType.NoSecAccept;
                            noSecPayMsg = jdNoSecPayResult.Desc;
                            isSuccessSubmit = true;
                            //插入记录
                            await _jdNoSecHistoryRep.InsertAsync(payHistory);


                        }
                        else if (jdNoSecPayResult.TradeStatus == "BUID" || jdNoSecPayResult.TradeStatus == "WPAR" || jdNoSecPayResult.TradeStatus == "ACSU")
                        {
                            isSuccessSubmit = true;
                            //请求记录
                            payHistory.RequestType = NoSecPayRequestType.NoSecAccept;
                            payHistory.RspResultType = NoSecPayRspResultType.NoSecAccept;
                            payHistory.Content = "免密提交成功：交易处理中,京东无感停车等待扣款";
                            payHistory.ErrorMsg = "京东无感停车等待扣款：" + jdNoSecPayResult.Code + "，" + jdNoSecPayResult.Desc;
                            noSecPayMsg = "交易处理中";
                            //插入记录
                            await _jdNoSecHistoryRep.InsertAsync(payHistory);
                        }
                        else
                        {
                            payHistory.RequestType = NoSecPayRequestType.NoSecAccept;
                            payHistory.RspResultType = NoSecPayRspResultType.NoSecAcceptFail;
                            payHistory.Content = "京东无感停车免密提交失败";
                            payHistory.ErrorMsg = "京东无感停车扣款失败:" + jdNoSecPayResult.Code + "，" + jdNoSecPayResult.Desc;
                            noSecPayMsg = jdNoSecPayResult.Desc;
                            //插入记录
                            await _jdNoSecHistoryRep.InsertAsync(payHistory);
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                logSb.AppendLine($"支付单号为：" + order.Id + $"的支付单下单异常:{ex}");
                errorMsg = ex.ToString();
                noSecPayMsg = "下单异常";
            }
            //如果没有提交成功，直接返回交易失败
            if (!isSuccessSubmit)
            {
                //记录异常
                _log.Info(logSb.ToString());
                return new PayParams
                {
                    JdNoSec = new JdNoSecResult
                    {
                        Success = false,
                        NoSecAccept = isSuccessSubmit,
                        PayOrderId = order.Id,
                        ErrorCode = jdNoSecPayResult?.Code,
                        ErrorDesc = jdNoSecPayResult.Desc,
                        NeedQuery = false,
                    },
                };
            }

            #region   查询接口
            if (!success)
            {
                do
                {
                    i++;
                    try
                    {
                        var queryBeginTime = DateTime.Now;
                        var tupleResult = await JdNoSecPayUtil.NoSecTradeQuery(order, account);


                        var queryEndTime = DateTime.Now;
                        var queryTs = queryEndTime.Subtract(queryBeginTime);
                        spendMilliseconds = queryTs.TotalMilliseconds;
                        jdNoSecPayQueryResult = tupleResult.Item1;
                        requestInfo = tupleResult.Item2;
                        responseInfo = JsonConvert.SerializeObject(jdNoSecPayQueryResult);

                        //历史记录
                        payHistory.ExecSortNum = i;
                        payHistory.CreateTime = DateTime.Now;
                        payHistory.SpendMilliseconds = spendMilliseconds;
                        payHistory.RequestInfo = requestInfo;
                        payHistory.ResponseInfo = responseInfo;


                        if (jdNoSecPayQueryResult != null && jdNoSecPayQueryResult.Code == "0000")
                        {
                            //返回成功处理
                            if (jdNoSecPayQueryResult.TradeStatus == "FINI")
                            {
                                notify = jdNoSecPayQueryResult.ToPaymentNotify((int)PayChannel.JdNoSecPay);
                                notify.AccountVersion = account.Version;
                                notify.SellerId = account.GetAppId();
                                //订单完成
                                await _payProcess.PayCompleted(order, notify);
                                success = true;
                                //记录信息
                                payHistory.IsSuccessPay = true;
                                payHistory.ErrorMsg = "京东无感停车扣款成功";
                                payHistory.Content = "订单查询:京东无感停车扣款成功";
                                payHistory.RspResultType = NoSecPayRspResultType.Success;
                                payHistory.RequestType = NoSecPayRequestType.OrderStateQuery;
                                //插入记录
                                await _jdNoSecHistoryRep.InsertAsync(payHistory);
                                //查询执行成功后就不需要再执行了，跳出循环
                                break;
                            }
                            else if (jdNoSecPayResult.TradeStatus == "BUID" || jdNoSecPayResult.TradeStatus == "WPAR" || jdNoSecPayResult.TradeStatus == "ACSU")
                            {
                                payHistory.RequestType = NoSecPayRequestType.OrderStateQuery;
                                payHistory.IsSuccessPay = false;
                                payHistory.ErrorMsg = jdNoSecPayQueryResult.FailCode + ":" + jdNoSecPayQueryResult.FailDesc;
                                payHistory.Content = "订单查询:京东无感停车交易处理中";
                                payHistory.RspResultType = NoSecPayRspResultType.Processing;
                                //插入记录
                                await _jdNoSecHistoryRep.InsertAsync(payHistory);
                            }
                            else
                            {
                                payHistory.RequestType = NoSecPayRequestType.OrderStateQuery;
                                payHistory.IsSuccessPay = false;
                                payHistory.ErrorMsg = jdNoSecPayQueryResult.TradeStatus + ":" + "京东无感停车扣款失败";
                                payHistory.Content = "订单查询:京东无感停车扣款失败";
                                payHistory.RspResultType = NoSecPayRspResultType.NoSecFail;
                                //插入记录
                                await _jdNoSecHistoryRep.InsertAsync(payHistory);
                            }
                        }
                        else
                        {
                            payHistory.RequestType = NoSecPayRequestType.OrderStateQuery;
                            payHistory.IsSuccessPay = false;
                            payHistory.ErrorMsg = jdNoSecPayQueryResult.FailCode + ":" + jdNoSecPayQueryResult.FailDesc;
                            payHistory.Content = "订单查询:京东无感停车查询失败";
                            payHistory.RspResultType = NoSecPayRspResultType.NoSecFail;
                            //插入记录
                            await _jdNoSecHistoryRep.InsertAsync(payHistory);
                        }
                    }
                    catch (Exception ex)
                    {

                        logSb.AppendLine($"支付单号为：" + order.Id + $"的京东无感停车支付单查询异常:{ex}");
                    }

                } while (i < 3);
            }
            #endregion
            return new PayParams
            {
                JdNoSec = new JdNoSecResult
                {
                    Success = success,
                    NoSecAccept = isSuccessSubmit,
                    PayOrderId = order.Id,
                    TransactionId = notify?.TransactionId,
                    TradeTime = notify?.TimeEnd,
                    ErrorCode = jdNoSecPayResult?.Code,
                    ErrorDesc = noSecPayMsg,
                    QueryCode = jdNoSecPayQueryResult?.Code,
                    QueryDesc = jdNoSecPayQueryResult?.Desc,
                    NeedQuery = !success,
                },
            };
        }


        #region 支付回调


        /// <summary>
        /// 支付回调
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public override async Task<string> CallBack(string notify, int channel)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"======{channel}支付回调开始,时间:{DateTime.Now:yyyy-MM-dd HH:mm:ss}========");
            var log = new CallBackLog { Channel = channel.ToString(), Notify = notify };
            var result = GetPayNotify(notify, channel);
            //验证通知信息
            if (result == null)
            {
                await LogStringBuilder(sb, "通知类型不正确", log);
                throw new Exception("通知类型不正确");
            }
            sb.AppendLine($"交易单号：{result.GetOutTradeNo()}");
            log.OrderNo = result.GetOutTradeNo();
            var jdNotify = result as JdNoSecPayNotifyEntity;
            //取出支付单
            var order = await _payOrderRepository.GetAsync(result.GetOutTradeNo());
            if (order == null)
            {
                await LogStringBuilder(sb, "未找到支付单", log);
                return "fail";
            }
            //验证通知的金额
            if (jdNotify.TradeStatus == "FINI" && order.Amount != result.GetAmount())
            {
                await LogStringBuilder(sb, $"支付金额不正确,订单金额:{order.Amount}元,回调金额:{result.GetAmount()}元", log);
                return "fail";
            }

            var accountVersion = result.GetAccountVersion() == 0 ? order.PayAccountVersion : result.GetAccountVersion();
            //取出支付账号信息
            var account = await _payAccountService.GetPayAccountByVersion<JdNoSecPayAccount>(order.AccountId, channel, accountVersion);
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
            return await CallbackProcess(jdNotify, channel, sb, account, order, log);
        }

        /// <summary>
        /// 回调处理
        /// </summary>
        /// <param name="noticeResult"></param>
        /// <param name="channel"></param>
        /// <param name="sb"></param>
        /// <param name="account"></param>
        /// <param name="order"></param>
        /// <param name="log"></param>
        /// <returns></returns>
        private async Task<string> CallbackProcess(JdNoSecPayNotifyEntity noticeResult, int channel, StringBuilder sb, JdNoSecPayAccount account, PaymentOrder order, CallBackLog log = null)
        {
            var responseInfo = JsonConvert.SerializeObject(noticeResult);
            log = log ?? new CallBackLog { Channel = PayChannel.JdNoSecPay.Description(), Notify = responseInfo };

            PaymentNotify paymentNotify = new PaymentNotify()
            {
                SellerId = account.GetAppId(),
                Buyer = "",
                OutTradeNo = noticeResult.OutTradeNo,
                TimeEnd = DateTime.ParseExact(noticeResult.FinishDate, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                TransactionId = noticeResult?.TradeNo,
                TradeState = "0",
                Channel = (int)PayChannel.JdNoSecPay,
                AccountVersion = order.PayAccountVersion
            };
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
                IsSuccessPay = false,
                Channel = (int)PayChannel.JdNoSecPay,
                ResponseInfo = responseInfo,
                CreateTime = DateTime.Now,
                RequestType = NoSecPayRequestType.PayCallBack
            };

            if (order.PayState == PayState.Success)
            {
                if (noticeResult.TradeStatus == "FINI")
                {
                    //如果通知的第三方ID相同，则表示重复通知，直接返回
                    if (order.TransactionId == paymentNotify.TransactionId)
                    {
                        await LogStringBuilder(sb, "重复通知，回调结束", log);

                        //插入记录
                        payHistory.IsSuccessPay = true;
                        payHistory.ErrorMsg = "京东无感停车重复通知,回调结束";
                        payHistory.Content = "支付回调:重复通知,京东无感停车扣款成功";
                        payHistory.RspResultType = NoSecPayRspResultType.Success;
                        //插入记录
                        await _jdNoSecHistoryRep.InsertAsync(payHistory);

                        return Succuess(account);
                    }
                    //发起自动退款
                    await _payProcess.AutoRefundOrder(order, ResponseCode.RepeatPay, account.GetAppId(), account.GetMchId(), account.Version, paymentNotify);
                    await LogStringBuilder(sb, "支付单已支付，自动发起退款", log);

                    return Succuess(account);
                }
                return Succuess(account);
            }
            else if (order.PayState == PayState.Paying)
            {
                if (noticeResult.TradeStatus == "FINI")
                {
                    try
                    {
                        //支付完成处理
                        await _payProcess.PayCompleted(order, paymentNotify);
                        await LogStringBuilder(sb, $"========={channel}支付回调结束=============", log);

                        //插入记录
                        payHistory.IsSuccessPay = true;
                        payHistory.ErrorMsg = "京东无感停车扣款成功";
                        payHistory.Content = "支付回调:京东无感停车扣款成功";
                        payHistory.RspResultType = NoSecPayRspResultType.Success;
                        //插入记录
                        await _jdNoSecHistoryRep.InsertAsync(payHistory);
                        return Succuess(account);
                    }
                    catch (Exception ex)
                    {
                        _log.Error(ex);
                        await LogStringBuilder(sb, $"========={channel}支付回调失败============={ex}", log);
                        return "fail";
                    }
                }
                else
                {
                    order.PayState = PayState.NoSecFail;
                    order.UpdateTime = DateTime.Now;
                    if (await _payOrderRepository.UpdateAsync(order))
                    {
                        // 记录异常
                        var errorlog = PayErrorLog.FromOrder(order, (int)PayChannel.JdNoSecPay, orderExt?.ReferOrderId, "代扣通知，京东无感停车扣款失败");
                        await _logRepository.InsertAsync(errorlog);
                        await LogStringBuilder(sb, $"========={channel}支付回调结束=============", log);

                        try
                        {
                            payHistory.IsSuccessPay = false;
                            payHistory.ErrorMsg = noticeResult.Code + ":" + noticeResult.Desc;
                            payHistory.Content = "支付回调：京东无感停车扣款失败";
                            payHistory.RspResultType = NoSecPayRspResultType.NoSecFail;
                            await _jdNoSecHistoryRep.InsertAsync(payHistory);
                        }
                        catch
                        { }
                        return Succuess(account);
                    }
                    return "fail";
                }
            }
            else if (order.PayState == PayState.NoSecFail)
            {
                if (noticeResult.TradeStatus == "FINI")
                {
                    // 记录异常
                    var errorlog = PayErrorLog.FromOrder(order, (int)PayChannel.JdNoSecPay, orderExt?.ReferOrderId, "通知状态成功，订单状态代扣失败");
                    await _logRepository.InsertAsync(errorlog);
                }
                await LogStringBuilder(sb, $"========={channel}支付回调结束=============", log);
                return Succuess(account);
            }
            else if (order.PayState == PayState.Closed)
            {
                try
                {
                    payHistory.IsSuccessPay = false;
                    payHistory.ErrorMsg = noticeResult.TradeStatus + ":" + noticeResult.Desc;
                    payHistory.Content = "支付回调:交易关闭";
                    payHistory.RspResultType = NoSecPayRspResultType.Closed;
                    await _jdNoSecHistoryRep.InsertAsync(payHistory);
                }
                catch
                { }
            }

            await LogStringBuilder(sb, $"========={channel}支付回调结束=============", log);
            return Succuess(account);
        }


        #endregion

        /// <summary>
        /// 查询订单结果
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public override async Task OrderQuery(OrderQueryTask task)
        {
            await _payProcess.IncreQueryTaskCount(task);
            //取出支付单信息
            var order = await _payOrderRepository.GetAsync(task.OrderId);
            //验证任务及支付单状态，如果超出次数直接删除
            var validate = await _payProcess.ValidateQueryTask(task, order);
            if (!validate)
                return;
            var account = await _payAccountService.GetRefundAccount<JdNoSecPayAccount>(order.AccountId, task.Channel, task.AccountVersion);
            //如果未找到支付账号（一般情况下不会出现，除非直接操作数据库删除）
            if (account == null)
            {
                //关闭支付单
                await _payProcess.PayOrderClosed(order);
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            var beginTime = DateTime.Now;
            //调起招行接口，查询订单
            var result = await JdNoSecPayUtil.NoSecTradeQuery(order, account);
            var endTime = DateTime.Now;
            var ts = endTime.Subtract(beginTime);
            var milliseconds = ts.TotalMilliseconds;
            var notify = result.Item1;
            var requestInfo = result.Item2;
            //if (notify != null && notify.rspData != null)
            //{
            //    await QueryProcess(notify.rspData, requestInfo, milliseconds, PayChannel.JdNoSecPay, new StringBuilder(), account, order);
            //}

            if (notify != null && notify.Code == "0000")
            {
                await QueryProcess(notify, requestInfo, milliseconds, (int)PayChannel.JdNoSecPay, new StringBuilder(), account, order);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="notifyResult"></param>
        /// <param name="reqInfo"></param>
        /// <param name="spendTime"></param>
        /// <param name="channel"></param>
        /// <param name="sb"></param>
        /// <param name="account"></param>
        /// <param name="order"></param>
        /// <param name="log"></param>
        /// <returns></returns>
        private async Task<string> QueryProcess(JdNoSecPayQueryResult notifyResult, string reqInfo, double spendTime, int channel, StringBuilder sb, JdNoSecPayAccount account, PaymentOrder order, CallBackLog log = null)
        {
            var responseInfo = JsonConvert.SerializeObject(notifyResult);
            log = log ?? new CallBackLog { Channel = PayChannel.CmbNoSecPay.Description(), Notify = responseInfo };

            PaymentNotify paymentNotify = new PaymentNotify()
            {
                SellerId = account.GetAppId(),
                Buyer = "",
                OutTradeNo = notifyResult?.TradeNo,
                TimeEnd = DateTime.ParseExact(notifyResult.FinishDate, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                TransactionId = notifyResult?.TradeNo,
                TradeState = "0",
                Channel = (int)PayChannel.JdNoSecPay,
                AccountVersion = order.PayAccountVersion
            };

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
                Channel = (int)PayChannel.JdNoSecPay
            };
            if (order.PayState == PayState.Success)
            {
                if (notifyResult.Code == "0000" && notifyResult.TradeStatus == "FINI")
                {
                    //如果通知的第三方ID相同，则表示重复通知，直接返回
                    if (order.TransactionId == paymentNotify.TransactionId)
                    {
                        await LogStringBuilder(sb, "重复通知，查询结束", log);
                        return Succuess(account);
                    }
                    //发起自动退款
                    await _payProcess.AutoRefundOrder(order, ResponseCode.RepeatPay, account.GetAppId(), account.GetMchId(), account.Version, paymentNotify);
                    await LogStringBuilder(sb, "支付单已支付，自动发起退款", log);
                    return Succuess(account);
                }
                return Succuess(account);
            }
            else if (order.PayState == PayState.Paying)
            {
                if (notifyResult.Code == "0000" && notifyResult.TradeStatus == "FINI")
                {
                    try
                    {
                        //支付完成处理
                        await _payProcess.PayCompleted(order, paymentNotify);
                        await LogStringBuilder(sb, $"========={channel}支付回调结束=============", log);
                        //插入记录
                        payHistory.IsSuccessPay = true;
                        payHistory.ErrorMsg = "京东无感停车扣款成功";
                        payHistory.Content = "异步订单查询:京东无感停车扣款成功";
                        payHistory.RspResultType = NoSecPayRspResultType.Success;
                        await _jdNoSecHistoryRep.InsertAsync(payHistory);
                        return Succuess(account);
                    }
                    catch (Exception ex)
                    {
                        _log.Error(ex);
                        await LogStringBuilder(sb, $"========={channel}支付回调失败============={ex}", log);
                        return "fail";
                    }
                }
                else
                {
                    order.PayState = PayState.NoSecFail;
                    order.UpdateTime = DateTime.Now;
                    if (await _payOrderRepository.UpdateAsync(order))
                    {
                        // 记录异常
                        var errorlog = PayErrorLog.FromOrder(order, (int)PayChannel.JdNoSecPay, orderExt?.ReferOrderId, "代扣通知，京东无感停车扣款失败");
                        await _logRepository.InsertAsync(errorlog);
                        await LogStringBuilder(sb, $"========={channel}支付回调结束=============", log);
                        try
                        {
                            payHistory.IsSuccessPay = false;
                            payHistory.ErrorMsg = notifyResult.TradeStatus + ":" + notifyResult.Desc;
                            payHistory.Content = "异步订单查询:京东无感停车扣款失败";
                            payHistory.RspResultType = NoSecPayRspResultType.NoSecFail;
                            await _jdNoSecHistoryRep.InsertAsync(payHistory);
                        }
                        catch
                        { }
                        return Succuess(account);
                    }
                    return "fail";
                }
            }
            else if (order.PayState == PayState.NoSecFail)
            {
                if (notifyResult.Code == "0000" && notifyResult.TradeStatus == "FINI")
                {
                    // 记录异常
                    var errorlog = PayErrorLog.FromOrder(order, (int)PayChannel.JdNoSecPay, orderExt?.ReferOrderId, "通知状态成功，订单状态代扣失败");
                    await _logRepository.InsertAsync(errorlog);
                }
                await LogStringBuilder(sb, $"========={channel}支付回调结束=============", log);
                return Succuess(account);
            }
            else if (order.PayState == PayState.Closed)
            {
                try
                {
                    payHistory.IsSuccessPay = false;
                    payHistory.ErrorMsg = notifyResult.TradeStatus + ":" + notifyResult.Desc;
                    payHistory.Content = "异步订单查询:交易关闭";
                    payHistory.RspResultType = NoSecPayRspResultType.Closed;
                    await _jdNoSecHistoryRep.InsertAsync(payHistory);
                }
                catch
                { }
            }
            await LogStringBuilder(sb, $"========={channel}支付回调结束=============", log);
            return Succuess(account);
        }


        public override async Task<RefundCallbackResponse> RefundCallBack(string notify, int channel)
        {
            //支付通知序列化
            var refundNotify = JsonConvert.DeserializeObject<JdNoSecRefundNotify>(notify);
            var refundNotifyData = JdNoSecDataBuilder.DecodeBase64(refundNotify.Data, "UTF-8");
            var result = JsonConvert.DeserializeObject<JdNoSecRefundNotifyEntity>(refundNotifyData);

            if (result == null)
                throw new Exception("通知类型不正确");
            if (string.IsNullOrEmpty(result.TradeStatus) || result.TradeStatus != "FINI")
            {
                _log.Info("请求处理失败，通知信息：{0}", notify);
                throw new McPayMpException("请求处理失败");
            }
            _log.Info($"======京东无感停车退款回调开始,时间:{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}========");
            _log.Info($"通知信息:{notify}");
            //取出支付单信息
            var order = await _refundOrderRepository.GetAsync(result.OutTradeNo);
            if (order == null)
                throw new Exception("未找到退款单");
            if (order.State != RefundState.Refunding)
                return new RefundCallbackResponse { Result = "success" };
            //根据通知里带的支付版本号信息及支付账号ID取出支付账号信息
            var account = await _payAccountService.GetRefundAccount<JdNoSecPayAccount>(order.AccountId, (int)PayChannel.JdNoSecPay, order.AccountVersion);
            if (account == null)
                throw new Exception("未找到支付账户");
            //验证签名
            if (!ValidateSign(notify, account))
                throw new Exception("验证签名失败");
            await _payProcess.RefundCompleted(order, result.ToNotify());
            return new RefundCallbackResponse { Result = "success" };
        }

        protected override async Task<RefundCreateResult> DoRefund(RefundOrder order, JdNoSecPayAccount account)
        {
            //取出支付单信息
            var paymentOrder = await _payOrderRepository.GetAsync(order.PayOrderId);

            var result = await JdNoSecPayUtil.NoSecRefund(order, account, paymentOrder);
            var refundResult = new RefundCreateResult { State = ResultState.Watting };

            if (string.IsNullOrEmpty(result.TradeStatus))
            {
                if (result.Code == "00007" || result.Code == "00019" || result.Code == "99998" || result.Code == "99999")
                {
                    refundResult.State = ResultState.Watting;
                    refundResult.ErrCode = result.Code;
                    refundResult.ErrMsg = result.Desc;
                }
                else
                {
                    refundResult.State = ResultState.Failed;
                    refundResult.ErrCode = result.Code;
                    refundResult.ErrMsg = result.Desc;
                }
            }
            else
            {
                if (result.TradeStatus == "FINI")//退款成功
                {
                    refundResult.State = ResultState.Success;
                    refundResult.TransactionId = result.TradeNo;
                }
                else if (result.TradeStatus == "BUID" || result.TradeStatus == "WPAR" || result.TradeStatus == "ACSU")
                {
                    refundResult.State = ResultState.Watting;
                    refundResult.ErrCode = result.TradeStatus;
                    refundResult.ErrMsg = result.Desc;
                }
                else
                {
                    refundResult.State = ResultState.Failed;
                    refundResult.ErrCode = result.TradeStatus;
                    refundResult.ErrMsg = result.Desc;
                }
            }
            return refundResult;
        }
        /// <summary>
        /// 退款查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task DoRefundQuery(RefundOrder order, JdNoSecPayAccount account)
        {
            var result = await JdNoSecPayUtil.NoSecRefundQuery(order, account);
            if (result != null && result.Code == "0000" && result.TradeStatus == "FINI")
            {
                RefundNotify notify = new RefundNotify()
                {
                    AppId = "",
                    Buyer = account.MchId,
                    RefundNo = result.TradeNo,
                    RefundAmount = Convert.ToDecimal(order.RefundAmount),
                    TimeEnd = DateTime.ParseExact(result.FinishDate, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                    TransactionId = result.TradeNo,
                };
                await _payProcess.RefundCompleted(order, notify);
                return;
            }
            //其余情况直接return
            return;
        }

        protected override Task<PaymentNotify> GetOrderQueryNotify(PaymentOrder order, JdNoSecPayAccount account)
        {
            throw new NotImplementedException();
        }


        /// <summary>
        /// 解析支付回调内容
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        protected override IPayNotify GetPayNotify(string notify,int channel)
        {
            var result = JsonConvert.DeserializeObject<JdNoSecPayNotify>(notify);
            var resultData = JdNoSecDataBuilder.DecodeBase64(result.Data, "UTF-8");
            return JsonConvert.DeserializeObject<JdNoSecPayNotifyEntity>(resultData);
        }



        protected override string Succuess(JdNoSecPayAccount account)
        {
            return "success";
        }
        /// <summary>
        /// 退款之前的判断逻辑
        /// </summary>
        /// <param name="account"></param>
        /// <param name="currentAccount"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        protected override bool ValidateRefundAccount(JdNoSecPayAccount account, JdNoSecPayAccount currentAccount, out ResponseCode code)
        {
            code = ResponseCode.Error;
            //如果账号有变更，且商户号不一致，则这笔退款单无法处理，直接作失败处理
            if (currentAccount?.Version != account.Version && currentAccount?.MchId != account.MchId)
            {
                code = ResponseCode.AccountChanged;
                return false;
            }
            //如果微信退款账号未上传退款证书，则作失败处理，因为微信退款发起请求时需要退款证书及证书密钥
            if (string.IsNullOrEmpty(currentAccount?.MchId) || string.IsNullOrEmpty(currentAccount?.MerId))
            {
                code = ResponseCode.RefundArgsNotConfig;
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
        protected override bool ValidateSign(string notify, JdNoSecPayAccount account)
        {
            return JdNoSecPayUtil.VerifySign(notify, account.PayKey);
        }

        protected override bool ValidateTradeStatus(IPayNotify notify, out string code, out string msg)
        {
            throw new NotImplementedException();
        }
    }
}
