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
using Mc.PayCenter.SDK.CmbPay;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using Newtonsoft.Json;
using System.Text;

namespace Mc.PayCenter.PaymentProvider.Providers
{
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.CmbNoSecPay)]
    public class CmbNoSecPayprovider : ProviderBase<CmbPayAccount>
    {
        protected readonly ICmbUserRepository cmbRep;
        protected readonly ICmbUserSyncTaskRepository taskRep;
        protected readonly IPayAccountService _payAccountService;
        private readonly IPayErrorLogRepository _logRepository;
        private readonly ICmbNoSecPayHistoryRepository _cmbNoSecHistoryRep;

        public CmbNoSecPayprovider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Log(nameof(CmbNoSecPayprovider)),_services)
        {
            cmbRep = ObjectFactory.GetInstance<ICmbUserRepository>(_services);
            taskRep = ObjectFactory.GetInstance<ICmbUserSyncTaskRepository>(_services);
            _payAccountService = ObjectFactory.GetInstance<IPayAccountService>(_services);
            _cmbNoSecHistoryRep = ObjectFactory.GetInstance<ICmbNoSecPayHistoryRepository>(_services);
        }
        #region 免密支付重写方法
        /// <summary>
        /// 招行免密支付
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="openid"></param>
        /// <param name="returnUrl"></param>
        /// <returns></returns>
        protected override async Task<PayParams> GetPayParams(PaymentOrder order, CmbPayAccount account, string openid, string returnUrl, string flowId)
        {
            var orderExtend = await _OrderExtendRepository.GetAsync(order.Id, ReadPreference.PrimaryPreferred);
            ParkingExtend extend = orderExtend.ParkingExtend;
            if (!extend.AllowCmbNoSecPay)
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
            NoSecPayQueryResult cmbNoSecQueryResult = null;
            CmbNoSecPayResult cmbNoSecPayResult = null;
            string noSecPayMsg = "";

            //历史记录
            var payHistory = new CmbNoSecPayHistory()
            {
                MallId = order.MallId,
                CarNumber = extend.CarNumber,
                Amount = order.Amount,
                PayOrderId = order.Id,
                OrderNo = order.OrderNo,
                IsSuccessPay = false
            };

            logSb.AppendLine($"免密支付调用开始,支付单号：{order.Id},订单号：{order.OrderNo},{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}");
            #region 执行代扣接口
            try
            {
                var beginTime = DateTime.Now;
                var result = await CmbPayUtil.NosecPay(order, account, extend.CarNumber, extend.ChargingTime, extend.OutParkingId);
                var endTime = DateTime.Now;
                var ts = endTime.Subtract(beginTime);
                spendMilliseconds = ts.TotalMilliseconds;
                var cmbNoSecResult = result?.Item1;
                cmbNoSecPayResult = cmbNoSecResult?.rspData;
                requestInfo = result.Item2;
                responseInfo = JsonConvert.SerializeObject(cmbNoSecResult);
                //历史记录
                payHistory.ExecSortNum = i;
                payHistory.CreateTime = DateTime.Now;
                payHistory.SpendMilliseconds = spendMilliseconds;
                payHistory.RequestInfo = requestInfo;
                payHistory.ResponseInfo = responseInfo;

                if (cmbNoSecPayResult != null && cmbNoSecPayResult.rspCode == "SUC0000")
                {
                    notify = cmbNoSecPayResult.ToPaymentNotify((int)PayChannel.CmbNoSecPay);
                    notify.AccountVersion = account.Version;
                    //订单完成
                    await _payProcess.PayCompleted(order, notify);
                    success = true;
                    //插入记录
                    payHistory.IsSuccessPay = true;
                    payHistory.ErrorMsg = "无感停车扣款成功";
                    payHistory.Content = "免密提交成功:无感停车扣款成功";
                    payHistory.RspResultType = CmbNoSecPayRspResultType.Success;
                    payHistory.RequestType = CmbNoSecPayRequestType.NoSecAccept;
                    noSecPayMsg = cmbNoSecPayResult.rspMsg;
                    isSuccessSubmit = true;
                    //插入记录
                    await _cmbNoSecHistoryRep.InsertAsync(payHistory);
                }
                else if (cmbNoSecPayResult != null && cmbNoSecPayResult.rspCode == "CMBRECV")
                {
                    payHistory.RequestType = CmbNoSecPayRequestType.NoSecAccept;
                    payHistory.RspResultType = CmbNoSecPayRspResultType.NoSecAccept;
                    payHistory.Content = "免密提交成功：交易已处理,无感停车等待扣款";
                    payHistory.ErrorMsg = "无感停车等待扣款：" + cmbNoSecPayResult.rspCode + "，" + cmbNoSecPayResult.rspMsg;
                    noSecPayMsg = "交易处理中";
                    isSuccessSubmit = true;
                    //插入记录
                    await _cmbNoSecHistoryRep.InsertAsync(payHistory);
                }
                //系统错误时需要重新请求一次
                else
                {
                    payHistory.RequestType = CmbNoSecPayRequestType.NoSecAccept;
                    payHistory.RspResultType = CmbNoSecPayRspResultType.NoSecAcceptFail;
                    payHistory.Content = "免密提交失败";
                    payHistory.ErrorMsg = "无感停车扣款失败";
                    noSecPayMsg = cmbNoSecPayResult.rspMsg;
                    //插入记录
                    await _cmbNoSecHistoryRep.InsertAsync(payHistory);
                }
            }
            catch (System.Net.WebException webEx)
            {
                //查询索引
                int queryIndex = 0;
                do
                {
                    queryIndex++;
                    try
                    {
                        var queryBeginTime = DateTime.Now;
                        var tupleResult = await CmbPayUtil.NoSecOrderQuery(order, account);
                        var queryEndTime = DateTime.Now;
                        var queryTs = queryEndTime.Subtract(queryBeginTime);
                        spendMilliseconds = queryTs.TotalMilliseconds;
                        cmbNoSecQueryResult = tupleResult.Item1.rspData;
                        requestInfo = tupleResult.Item2;
                        responseInfo = JsonConvert.SerializeObject(cmbNoSecQueryResult);

                        //历史记录
                        payHistory.ExecSortNum = queryIndex;
                        payHistory.CreateTime = DateTime.Now;
                        payHistory.SpendMilliseconds = spendMilliseconds;
                        payHistory.RequestInfo = requestInfo;
                        payHistory.ResponseInfo = responseInfo;
                        payHistory.RequestType = CmbNoSecPayRequestType.OrderStateQuery;

                        //返回成功处理
                        if (cmbNoSecQueryResult.rspCode == "SUC0000")
                        {
                            if (cmbNoSecQueryResult.origRspCode == "SUC0000")
                            {
                                notify = cmbNoSecQueryResult.ToPaymentNotify((int)PayChannel.CmbNoSecPay);
                                notify.AccountVersion = account.Version;
                                //订单完成
                                await _payProcess.PayCompleted(order, notify);
                                success = true;
                                isSuccessSubmit = true;
                                //记录信息
                                payHistory.IsSuccessPay = true;
                                payHistory.ErrorMsg = "招行无感停车扣款成功";
                                payHistory.Content = "超时操作订单查询:招行无感停车扣款成功";
                                payHistory.RspResultType = CmbNoSecPayRspResultType.Success;
                                //插入记录
                                await _cmbNoSecHistoryRep.InsertAsync(payHistory);
                                //查询执行成功后就不需要再执行了，跳出循环
                                break;
                            }
                            else
                            {
                                payHistory.IsSuccessPay = false;
                                payHistory.ErrorMsg = cmbNoSecQueryResult?.rspCode + ":" + cmbNoSecQueryResult?.rspMsg;
                                payHistory.Content = "超时查询:招行无感停车扣款未成功," + cmbNoSecQueryResult?.origRspCode + ":" + cmbNoSecQueryResult?.origRspMsg;
                                payHistory.RspResultType = CmbNoSecPayRspResultType.NoSecFail;
                                noSecPayMsg = cmbNoSecQueryResult?.origRspMsg;
                                //插入记录
                                await _cmbNoSecHistoryRep.InsertAsync(payHistory);
                                //其他：原交易处理失败,无须再次查询
                                break;
                            }
                        }
                        else if (cmbNoSecQueryResult.rspCode == "CMBMB92")
                        {

                            payHistory.IsSuccessPay = false;
                            payHistory.ErrorMsg = cmbNoSecQueryResult.rspCode + ":" + cmbNoSecQueryResult.rspMsg;
                            payHistory.Content = "超时查询:招行无感停车扣款交易处理中";
                            payHistory.RspResultType = CmbNoSecPayRspResultType.NoSecFail;
                            //插入记录
                            await _cmbNoSecHistoryRep.InsertAsync(payHistory);
                        }
                        else
                        {
                            payHistory.IsSuccessPay = false;
                            payHistory.ErrorMsg = cmbNoSecQueryResult?.rspCode + ":" + cmbNoSecQueryResult?.rspMsg;
                            payHistory.Content = "超时查询:招行无感停车扣款未成功," + cmbNoSecQueryResult?.origRspCode + ":" + cmbNoSecQueryResult?.origRspMsg;
                            payHistory.RspResultType = CmbNoSecPayRspResultType.NoSecFail;
                            noSecPayMsg = "扣款未成功";
                            //插入记录
                            await _cmbNoSecHistoryRep.InsertAsync(payHistory);
                        }
                    }
                    catch (Exception ex)
                    {
                        //记录异常
                        _log.Info("支付单号为：{0}支付单查询异常{1}", order.Id, ex);
                        noSecPayMsg = "查询异常";
                    }
                } while (queryIndex < 16);


                return new PayParams
                {
                    CmbNoSec = new CmbNoSecResult
                    {
                        Success = success,
                        NoSecAccept = isSuccessSubmit,
                        PayOrderId = order.Id,
                        TransactionId = notify?.TransactionId,
                        TradeTime = notify?.TimeEnd,
                        ErrorCode = cmbNoSecQueryResult?.origRspCode,
                        ErrorDesc = noSecPayMsg,
                        QueryCode = cmbNoSecQueryResult?.origRspCode,
                        QueryDesc = cmbNoSecQueryResult?.origRspMsg,
                        NeedQuery = !success,
                    },
                };
            }
            catch (Exception ex)
            {
                logSb.AppendLine($"下单异常:{ex}");
                errorMsg = ex.ToString();
                noSecPayMsg = "下单异常";
            }
            #endregion
            //如果没有提交成功，直接返回交易失败
            if (!isSuccessSubmit)
            {
                //记录异常
                _log.Info(logSb.ToString());
                return new PayParams
                {
                    CmbNoSec = new CmbNoSecResult
                    {
                        Success = false,
                        NoSecAccept = cmbNoSecPayResult != null && !string.IsNullOrEmpty(cmbNoSecPayResult.rspCode),
                        PayOrderId = order.Id,
                        ErrorCode = cmbNoSecPayResult?.rspCode,
                        ErrorDesc = noSecPayMsg,
                        NeedQuery = false,
                    },
                };
            }

            #region 查询订单接口

            if (!success)
            {
                do
                {
                    i++;
                    try
                    {
                        var queryBeginTime = DateTime.Now;
                        var tupleResult = await CmbPayUtil.NoSecOrderQuery(order, account);
                        var queryEndTime = DateTime.Now;
                        var queryTs = queryEndTime.Subtract(queryBeginTime);
                        spendMilliseconds = queryTs.TotalMilliseconds;
                        cmbNoSecQueryResult = tupleResult.Item1.rspData;
                        requestInfo = tupleResult.Item2;
                        responseInfo = JsonConvert.SerializeObject(cmbNoSecQueryResult);

                        //历史记录
                        payHistory.ExecSortNum = i;
                        payHistory.CreateTime = DateTime.Now;
                        payHistory.SpendMilliseconds = spendMilliseconds;
                        payHistory.RequestInfo = requestInfo;
                        payHistory.ResponseInfo = responseInfo;

                        //返回成功处理
                        if (cmbNoSecQueryResult.rspCode == "SUC0000" && cmbNoSecQueryResult.origRspCode == "SUC0000")
                        {
                            notify = cmbNoSecQueryResult.ToPaymentNotify((int)PayChannel.CmbNoSecPay);
                            notify.AccountVersion = account.Version;
                            //订单完成
                            await _payProcess.PayCompleted(order, notify);
                            success = true;
                            //记录信息
                            payHistory.IsSuccessPay = true;
                            payHistory.ErrorMsg = "无感停车扣款成功";
                            payHistory.Content = "订单查询:无感停车扣款成功";
                            payHistory.RspResultType = CmbNoSecPayRspResultType.Success;
                            payHistory.RequestType = CmbNoSecPayRequestType.OrderStateQuery;
                            //插入记录
                            await _cmbNoSecHistoryRep.InsertAsync(payHistory);
                            //查询执行成功后就不需要再执行了，跳出循环
                            break;
                        }
                        else
                        {
                            payHistory.RequestType = CmbNoSecPayRequestType.OrderStateQuery;
                            payHistory.IsSuccessPay = false;
                            payHistory.ErrorMsg = cmbNoSecQueryResult.rspCode + ":" + cmbNoSecQueryResult.rspMsg;
                            payHistory.Content = "订单查询:无感停车扣款失败";
                            payHistory.RspResultType = CmbNoSecPayRspResultType.NoSecFail;
                            //插入记录
                            await _cmbNoSecHistoryRep.InsertAsync(payHistory);
                        }
                    }
                    catch (Exception ex)
                    {
                        logSb.AppendLine($"支付单号为：" + order.Id + $"的支付单查询异常:{ex}");
                    }

                } while (i < 3);
            }

            #endregion

            return new PayParams
            {
                CmbNoSec = new CmbNoSecResult
                {
                    Success = success,
                    NoSecAccept = isSuccessSubmit,
                    PayOrderId = order.Id,
                    TransactionId = notify?.TransactionId,
                    TradeTime = notify?.TimeEnd,
                    ErrorCode = cmbNoSecPayResult?.rspCode,
                    ErrorDesc = noSecPayMsg,
                    QueryCode = cmbNoSecQueryResult?.origRspCode,
                    QueryDesc = cmbNoSecQueryResult?.origRspMsg,
                    NeedQuery = !success,
                },
            };
        }
        /// <summary>
        /// 解析支付回调内容
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        protected override IPayNotify GetPayNotify(string notify,int channel)
        {
            return CmbDataBuilder.ConvertFromJson<CmbNoSecPayNotify>(notify);
        }
        /// <summary>
        /// 获取回调信息
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<PaymentNotify> GetOrderQueryNotify(PaymentOrder order, CmbPayAccount account)
        {
            //调起招行接口，查询订单
            var tupleResult = await CmbPayUtil.NoSecOrderQuery(order, account);
            var result = tupleResult.Item1;
            //返回成功处理
            if (result.rspData.rspCode == "SUC0000" && result.rspData.origRspCode == "SUC0000")
            {
                PaymentNotify paymentNotify = new PaymentNotify()
                {
                    SellerId = "",
                    Buyer = "",
                    OutTradeNo = result.rspData?.origBankSerialNo,
                    TimeEnd = DateTime.ParseExact(result.rspData.dateTime, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                    TransactionId = result.rspData?.origBankSerialNo,
                    TradeState = "0",
                    Channel = (int)PayChannel.CmbNoSecPay,
                    AccountVersion = order.PayAccountVersion
                };
                return paymentNotify;
            }
            return null;
        }
        /// <summary>
        /// 退款回调
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public override async Task<RefundCallbackResponse> RefundCallBack(string notify, int channel)
        {
            //支付通知序列化
            var result = CmbDataBuilder.ConvertFromJson<CmbNoSecRefundNotify>(notify);
            if (result == null || result.noticeData == null)
                throw new Exception("通知类型不正确");
            if (result.noticeData.rspCode != "SUC0000")
            {
                _log.Info("请求处理失败，通知信息：{0}", notify);
                throw new McPayMpException("请求处理失败");
            }
            _log.Info($"======招行免密退款回调开始,时间:{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}========");
            _log.Info($"通知信息:{notify}");
            //取出支付单信息
            var order = await _refundOrderRepository.GetAsync(result.noticeData.merchantSerialNo);
            if (order == null)
                throw new Exception("未找到退款单");
            if (order.State != RefundState.Refunding)
                return new RefundCallbackResponse {  Result= "success" };
            //根据通知里带的支付版本号信息及支付账号ID取出支付账号信息
            var account = await _payAccountService.GetRefundAccount<CmbPayAccount>(order.AccountId, (int)PayChannel.CmbNoSecPay, order.AccountVersion);
            if (account == null)
                throw new Exception("未找到支付账户");
            //验证签名
            if (!CmbPayUtil.VerifySign(notify, account.PublicKey))
                throw new Exception("验证签名失败");
            await _payProcess.RefundCompleted(order, result.ToNotify());
            return new RefundCallbackResponse { Result = "success" };
        }
        /// <summary>
        /// 进行退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<RefundCreateResult> DoRefund(RefundOrder order, CmbPayAccount account)
        {
            //取出支付单信息
            var paymentOrder = await _payOrderRepository.GetAsync(order.PayOrderId);
            var result = await CmbPayUtil.NoSecRefund(order, account, paymentOrder);
            var refundResult = new RefundCreateResult { State = ResultState.Watting };
            //退款成功以及业务处理超时默认开始退款，生成查询任务或者等待退款回调通知
            if (result.rspData.rspCode == "SUC0000" || result.rspData.rspCode == "CMBMB05")
            {
                refundResult.State = ResultState.Success;
                refundResult.TransactionId = result.rspData.bankSerialNo;
            }
            else
            {
                refundResult.State = ResultState.Failed;
                refundResult.ErrCode = result.rspData.rspCode;
                refundResult.ErrMsg = result.rspData.rspMsg;
            }
            return refundResult;
        }

        /// <summary>
        /// 退款接口
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task DoRefundQuery(RefundOrder order, CmbPayAccount account)
        {
            var result = await CmbPayUtil.NoSecRefundQuery(order, account);
            if (result != null && result.rspData != null && result.rspData.rspCode == "SUC0000")
            {
                if (result.rspData.origRspCode == "SUC0000")
                {
                    RefundNotify notify = new RefundNotify()
                    {
                        AppId = "",
                        Buyer = account.MerchantNo,
                        RefundNo = result.rspData.origBankSerialNo,
                        RefundAmount = Convert.ToDecimal(order.RefundAmount),
                        TimeEnd = DateTime.ParseExact(result.rspData.dateTime, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                        TransactionId = result.rspData.origBankSerialNo,
                    };
                    await _payProcess.RefundCompleted(order, notify);
                    return;
                }
                else if (result.rspData.origRspCode == "CMBMB92")
                {
                    return;
                }
                else
                {
                    //其它状态都作退款失败处理
                    await _payProcess.RefundFailed(order, result.rspData.origRspCode, result.rspData.origRspMsg);
                }
            }
            //其他情况则不做处理
            return;
        }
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
            var account = await _payAccountService.GetRefundAccount<CmbPayAccount>(order.AccountId, task.Channel, task.AccountVersion);
            //如果未找到支付账号（一般情况下不会出现，除非直接操作数据库删除）
            if (account == null)
            {
                //关闭支付单
                await _payProcess.PayOrderClosed(order);
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            var beginTime = DateTime.Now;
            //调起招行接口，查询订单
            var result = await CmbPayUtil.NoSecOrderQuery(order, account);
            var endTime = DateTime.Now;
            var ts = endTime.Subtract(beginTime);
            var milliseconds = ts.TotalMilliseconds;
            var notify = result.Item1;
            var requestInfo = result.Item2;
            if (notify != null && notify.rspData != null)
            {
                await QueryProcess(notify.rspData, requestInfo, milliseconds, (int)PayChannel.CmbNoSecPay, new StringBuilder(), account, order);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="notifyResult"></param>
        /// <param name="channel"></param>
        /// <param name="sb"></param>
        /// <param name="account"></param>
        /// <param name="order"></param>
        /// <param name="log"></param>
        /// <returns></returns>
        private async Task<string> QueryProcess(NoSecPayQueryResult notifyResult, string reqInfo, double spendTime, int channel, StringBuilder sb, CmbPayAccount account, PaymentOrder order, CallBackLog log = null)
        {
            var responseInfo = JsonConvert.SerializeObject(notifyResult);
            log = log ?? new CallBackLog { Channel = PayChannel.CmbNoSecPay.Description(), Notify = responseInfo };

            PaymentNotify paymentNotify = new PaymentNotify()
            {

                SellerId = "",
                Buyer = "",
                OutTradeNo = notifyResult?.origBankSerialNo,
                TimeEnd = DateTime.ParseExact(notifyResult.dateTime, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                TransactionId = notifyResult?.origBankSerialNo,
                TradeState = "0",
                Channel = (int)PayChannel.CmbNoSecPay,
                AccountVersion = order.PayAccountVersion
            };

            var orderExt = await _OrderExtendRepository.GetAsync(order.Id);
            ParkingExtend extend = orderExt.ParkingExtend;
            //历史记录
            var payHistory = new CmbNoSecPayHistory()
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
                RequestType = CmbNoSecPayRequestType.OrderStateQuery,
                SpendMilliseconds = spendTime
            };
            if (order.PayState == PayState.Success)
            {
                if (notifyResult.rspCode == "SUC0000" && notifyResult.origRspCode == "SUC0000")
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
                if (notifyResult.rspCode == "SUC0000" && notifyResult.origRspCode == "SUC0000")
                {
                    try
                    {
                        //支付完成处理
                        await _payProcess.PayCompleted(order, paymentNotify);
                        await LogStringBuilder(sb, $"========={channel}支付回调结束=============", log);
                        //插入记录
                        payHistory.IsSuccessPay = true;
                        payHistory.ErrorMsg = "无感停车扣款成功";
                        payHistory.Content = "异步订单查询:无感停车扣款成功";
                        payHistory.RspResultType = CmbNoSecPayRspResultType.Success;
                        await _cmbNoSecHistoryRep.InsertAsync(payHistory);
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
                        var errorlog = PayErrorLog.FromOrder(order, (int)PayChannel.CmbNoSecPay, orderExt?.ReferOrderId, "代扣通知，招行无感停车扣款失败");
                        await _logRepository.InsertAsync(errorlog);
                        await LogStringBuilder(sb, $"========={channel}支付回调结束=============", log);
                        try
                        {
                            payHistory.IsSuccessPay = false;
                            payHistory.ErrorMsg = notifyResult.rspCode + ":" + notifyResult.rspMsg;
                            payHistory.Content = "异步订单查询:无感停车扣款失败";
                            payHistory.RspResultType = CmbNoSecPayRspResultType.NoSecFail;
                            await _cmbNoSecHistoryRep.InsertAsync(payHistory);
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
                if (notifyResult.rspCode == "SUC0000" && notifyResult.origRspCode == "SUC0000")
                {
                    // 记录异常
                    var errorlog = PayErrorLog.FromOrder(order, (int)PayChannel.CmbNoSecPay, orderExt?.ReferOrderId, "通知状态成功，订单状态代扣失败");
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
                    payHistory.ErrorMsg = notifyResult.rspCode + ":" + notifyResult.rspMsg;
                    payHistory.Content = "异步订单查询:交易关闭";
                    payHistory.RspResultType = CmbNoSecPayRspResultType.Closed;
                    await _cmbNoSecHistoryRep.InsertAsync(payHistory);
                }
                catch
                { }
            }
            await LogStringBuilder(sb, $"========={channel}支付回调结束=============", log);
            return Succuess(account);
        }

        /// <summary>
        /// 更新公钥
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        public async Task<string> GetNewPubKey(CmbPayAccount account)
        {
            return await CmbPayUtil.UpdatePublicKey(account);
        }
        /// <summary>
        /// 关闭免密支付功能
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<CloseNoSecPayResponse>> CloseNoSecPayAction(CloseNoSecPayRequest request)
        {
            var result = new PayResponse<CloseNoSecPayResponse>();
            result.Data = new CloseNoSecPayResponse();
            string accountid = await _payAccountService.GetAccountId(request.MallID, 1, new Dictionary<string, string>());
            var payAccount = await _payAccountService.GetPayAccount(accountid);
            if (payAccount == null)
            {
                result.Code = -1;
                result.Message = "支付账号未找到";
                return result;
            }
            var account = await _payAccountService.GetPayAccount<CmbPayAccount>(accountid, (int)PayChannel.CmbNoSecPay, "");
            var closeResult = await CmbPayUtil.CloseNoSecPayAction(account, request.MallID, request.UserId.ToString());

            if (closeResult.rspData.rspCode == "SUC0000")
            {
                result.Code = 1;
                result.Data.IsClosed = true;
            }
            else
            {
                result.Code = -1;
                result.Data.IsClosed = false;
                result.Message = closeResult.rspData.rspMsg;
            }
            return result;
        }

        /// <summary>
        /// 招行无感停车支付回调
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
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
            var cmbNotify = result as CmbNoSecPayNotify;
            //取出支付单
            var order = await _payOrderRepository.GetAsync(result.GetOutTradeNo());
            if (order == null)
            {
                await LogStringBuilder(sb, "未找到支付单", log);
                return "fail";
            }
            //验证通知的金额
            if (cmbNotify.noticeData.rspCode == "SUC0000" && order.Amount != result.GetAmount())
            {
                await LogStringBuilder(sb, $"支付金额不正确,订单金额:{order.Amount}元,回调金额:{result.GetAmount()}元", log);
                return "fail";
            }

            var accountVersion = result.GetAccountVersion() == 0 ? order.PayAccountVersion : result.GetAccountVersion();
            //取出支付账号信息
            var account = await _payAccountService.GetPayAccountByVersion<CmbPayAccount>(order.AccountId, channel, accountVersion);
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
            return await CallbackProcess(cmbNotify.noticeData, channel, sb, account, order, log);
        }

        private async Task<string> CallbackProcess(CmbNoSecPayNoticeEntity noticeResult, int channel, StringBuilder sb, CmbPayAccount account, PaymentOrder order, CallBackLog log = null)
        {
            var responseInfo = JsonConvert.SerializeObject(noticeResult);
            var errorMsg = "";
            log = log ?? new CallBackLog { Channel = PayChannel.CmbNoSecPay.Description(), Notify = responseInfo };

            PaymentNotify paymentNotify = new PaymentNotify()
            {

                SellerId = account.MerchantNo,
                Buyer = "",
                OutTradeNo = noticeResult?.merchantSerialNo,
                TimeEnd = DateTime.ParseExact(noticeResult.dateTime, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                TransactionId = noticeResult?.bankSerialNo,
                TradeState = "0",
                Channel = (int)PayChannel.CmbNoSecPay,
                AccountVersion = order.PayAccountVersion
            };
            var orderExt = await _OrderExtendRepository.GetAsync(order.Id);
            ParkingExtend extend = orderExt.ParkingExtend;
            //历史记录
            var payHistory = new CmbNoSecPayHistory()
            {
                MallId = order.MallId,
                CarNumber = extend.CarNumber,
                Amount = order.Amount,
                PayOrderId = order.Id,
                OrderNo = order.OrderNo,
                CreateTime = DateTime.Now,
                ResponseInfo = responseInfo,
                IsSuccessPay = false,
                ErrorMsg = errorMsg,
                RequestType = CmbNoSecPayRequestType.PayCallBack
            };
            if (order.PayState == PayState.Success)
            {
                if (noticeResult.rspCode == "SUC0000")
                {
                    //如果通知的第三方ID相同，则表示重复通知，直接返回
                    if (order.TransactionId == paymentNotify.TransactionId)
                    {
                        await LogStringBuilder(sb, "重复通知，回调结束", log);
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
                if (noticeResult.rspCode == "SUC0000")
                {
                    try
                    {
                        //支付完成处理
                        await _payProcess.PayCompleted(order, paymentNotify);
                        await LogStringBuilder(sb, $"========={channel}支付回调结束=============", log);
                        payHistory.IsSuccessPay = true;
                        payHistory.ErrorMsg = "无感停车扣款成功";
                        payHistory.Content = "支付回调:无感停车扣款成功";
                        payHistory.RspResultType = CmbNoSecPayRspResultType.Success;
                        await _cmbNoSecHistoryRep.InsertAsync(payHistory);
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
                        var errorlog = PayErrorLog.FromOrder(order, (int)PayChannel.CmbNoSecPay, orderExt?.ReferOrderId, "代扣通知，招行无感停车扣款失败");
                        await _logRepository.InsertAsync(errorlog);
                        await LogStringBuilder(sb, $"========={channel}支付回调结束=============", log);

                        try
                        {
                            payHistory.IsSuccessPay = false;
                            payHistory.ErrorMsg = noticeResult.rspCode + ":" + noticeResult.rspMsg;
                            payHistory.Content = "支付回调：无感停车扣款失败";
                            payHistory.RspResultType = CmbNoSecPayRspResultType.NoSecFail;
                            await _cmbNoSecHistoryRep.InsertAsync(payHistory);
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
                if (noticeResult.rspCode == "SUC0000")
                {
                    // 记录异常
                    var errorlog = PayErrorLog.FromOrder(order, (int)PayChannel.CmbNoSecPay, orderExt?.ReferOrderId, "通知状态成功，订单状态代扣失败");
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
                    payHistory.ErrorMsg = noticeResult.rspCode + ":" + noticeResult.rspMsg;
                    payHistory.Content = "支付回调:交易关闭";
                    payHistory.RspResultType = CmbNoSecPayRspResultType.Closed;
                    await _cmbNoSecHistoryRep.InsertAsync(payHistory);
                }
                catch
                { }
            }

            await LogStringBuilder(sb, $"========={channel}支付回调结束=============", log);
            return Succuess(account);
        }

        #endregion
        /// <summary>
        /// 查询用户是否已经签约
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<CmbCheckSignResponse>> CheckSign(CmbCheckSignRequest request)
        {
            PayResponse<CmbCheckSignResponse> result = new PayResponse<CmbCheckSignResponse>();
            result.Data = new CmbCheckSignResponse();
            if (request.MallID < 1 || request.UserID < 1)
            {
                result.Code = -1;
                result.Message = "参数错误";
                return result;
            }
            var user = await cmbRep.GetUser(request.MallID, request.UserID);
            result.Code = 1;
            result.Data.HasSign = user != null;
            return result;
        }
        /// <summary>
        /// 获取免密支付签约字符串
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<UserSignResponse>> GetNoSecSignHtml(UserSignRequest request)
        {
            PayResponse<UserSignResponse> result = new PayResponse<UserSignResponse>();
            string accountid = await _payAccountService.GetAccountId(request.MallID, 1, new Dictionary<string, string>());
            var payAccount = await _payAccountService.GetPayAccount(accountid);
            if (payAccount == null)
            {
                result.Code = -1;
                result.Message = "支付账号未找到";
                return result;
            }
            var account = await _payAccountService.GetPayAccount<CmbPayAccount>(accountid, (int)PayChannel.CmbNoSecPay, "");
            string html = CmbPayUtil.NoSecUserSign(account, request.MallID, accountid, payAccount.Version.ToString(), request.UserId.ToString(), request.ReturnUrl);
            result.Code = 1;
            result.Data = new UserSignResponse()
            {
                SubmitHtml = html
            };
            return result;
        }
        /// <summary>
        /// 招行支付回调，存入临时表中，并进行
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        public async Task<string> UserSignCallback(string notify)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"======免密签约回调开始,时间:{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}========");
            sb.AppendLine($"======免密签约回调内容" + notify);
            _log.Info(sb.ToString());

            var result = CmbDataBuilder.ConvertFromJson<UserSignNotify>(notify);
            if (result == null || result.noticeData == null || result.noticeData.rspCode != "SUC0000")
            {
                return "fail";
            }
            var account = await _payAccountService.GetPayAccountByVersion<CmbPayAccount>(result.GetAccountId(), (int)PayChannel.CmbNoSecPay, result.GetAccountVersion(), "");
            if (!CmbPayUtil.VerifySign(notify, account.PublicKey))//验签没有通过
            {
                return "fail";
            }
            var mallid = Convert.ToInt64(result.GetMallId());
            //用户ID转换
            long userId = 0;
            //招行未登录协议不记录,userId是随机字符串，直接返回成功
            if (!long.TryParse(result.noticeData.userID, out userId))
            {
                return "success";
            }
            //先判断用户有没有签约过
            var cmbUserInfo = await cmbRep.GetUser(mallid, userId);
            if (cmbUserInfo != null)
            {
                if (cmbUserInfo.IsAllowNoSec == true)
                {
                    return "success";
                }
                else
                {
                    if (result.noticeData.noPwdPay == "Y")
                    {
                        await cmbRep.ChangeNoSecStatus(mallid, userId, true);
                    }
                    else
                    {
                        return "fail";
                    }
                }
                return "success";
            }
            //记录签约
            CmbUser user = new CmbUser()
            {
                AgrNo = result.noticeData.agrNo,
                MallId = mallid,
                MerchantSerialNo = result.noticeData.merchantNo,
                UserId = Convert.ToInt64(result.noticeData.userID),
                IsAllowNoSec = result.noticeData.noPwdPay == "Y" ? true : false
            };
            await cmbRep.AddOne(user);

            //加入同步业务系统任务
            CmbUserSyncTask task = new CmbUserSyncTask()
            {
                MallId = mallid,
                UserId = Convert.ToInt64(result.noticeData.userID),
                State = NotifyState.Watting,//未同步
            };
            await taskRep.AddTask(task);
            return "success";
        }
        /// <summary>
        /// 成功回调显示内容
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override string Succuess(CmbPayAccount account)
        {
            return "true";
        }
        /// <summary>
        /// 退款之前的判断逻辑
        /// </summary>
        /// <param name="account"></param>
        /// <param name="currentAccount"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        protected override bool ValidateRefundAccount(CmbPayAccount account, CmbPayAccount currentAccount, out ResponseCode code)
        {
            code = ResponseCode.Error;
            //如果账号有变更，且商户号不一致，则这笔退款单无法处理，直接作失败处理
            if (currentAccount?.Version != account.Version && currentAccount?.MerchantNo != account.MerchantNo)
            {
                code = ResponseCode.AccountChanged;
                return false;
            }
            //退款验证删除操作员密码和操作员号的验证
            return true;
        }

        /// <summary>
        /// 验证签名
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override bool ValidateSign(string notify, CmbPayAccount account)
        {
            return CmbPayUtil.VerifySign(notify, account.PublicKey);
        }

        /// <summary>
        /// 验证支付状态
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="code"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        protected override bool ValidateTradeStatus(IPayNotify notify, out string code, out string msg)
        {
            //返回 HTTP Status Code 200，表示成功接收。否则表示未成功
            code = "httpStatus Code:200";
            msg = "支付成功";
            return true;
        }
    }
}
