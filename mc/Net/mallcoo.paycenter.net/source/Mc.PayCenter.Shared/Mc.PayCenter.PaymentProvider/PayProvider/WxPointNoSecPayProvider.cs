using Mc.PayCenter.BaseRepository.EntityFramework;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Logs;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.WxPointNoSecPay;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using Newtonsoft.Json;
using System.Text;

namespace Mc.PayCenter.PaymentProvider.Providers
{
    /// <summary>
    /// 微信支付分免密支付
    /// </summary>
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.WxPointNoSec)]
    public class WxPointNoSecPayProvider : WxPayProvider
    {
        private readonly IPayErrorLogRepository _logRepository;

        protected readonly IWxNoSecPayRecordExtRepository _WxNoSecExtRepository;

        private readonly IWxNosecRePayTaskRepository _taskRepository;

        private readonly INoSecPayHistoryRepository _wxPointNoSecHistoryRep;

        private readonly IServiceAccountRepository _serviceAccountRepository;

        public WxPointNoSecPayProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
            _WxNoSecExtRepository = ObjectFactory.GetInstance<IWxNoSecPayRecordExtRepository>(_services);
            _logRepository = ObjectFactory.GetInstance<IPayErrorLogRepository>(_services);
            _taskRepository = ObjectFactory.GetInstance<IWxNosecRePayTaskRepository>(_services);
            _wxPointNoSecHistoryRep = ObjectFactory.GetInstance<INoSecPayHistoryRepository>(_services);
            _serviceAccountRepository = ObjectFactory.GetInstance<IServiceAccountRepository>(_services);
        }
        /// <summary>
        /// 获取支付参数
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="openid"></param>
        /// <param name="returnUrl"></param>
        /// <returns></returns>
        protected override async Task<PayParams> GetPayParams(PaymentOrder order, WxPayAccount account, string openid, string returnUrl, string flowId)
        {
            var orderExtend = await _OrderExtendRepository.GetAsync(order.Id, ReadPreference.PrimaryPreferred);
            ParkingExtend extend = orderExtend.ParkingExtend;
            if (!extend.AllowWxPointNosecPay)
            {
                throw new McPayException(ResponseCode.InvalidParam, "车场扩展");
            }

            var spendMilliseconds = -1d;
            //历史记录
            var payHistory = new NoSecPayHistory()
            {
                MallId = order.MallId,
                CarNumber = extend.CarNumber,
                Amount = order.Amount,
                PayOrderId = order.Id,
                OrderNo = order.OrderNo,
                IsSuccessPay = false,
                Channel = (int)PayChannel.WxPointNoSec,
                RequestType = NoSecPayRequestType.NoSecAccept
            };

            var beginTime = DateTime.Now;
            //免密支付
            WxPointUnifiedResponse result = await WxPointNoSecPayUtil.NosecPay(order, account, extend);
            var endTime = DateTime.Now;
            var ts = endTime.Subtract(beginTime);
            spendMilliseconds = ts.TotalMilliseconds;

            var response = result.UnifiedResult;

            //历史记录
            payHistory.CreateTime = DateTime.Now;
            payHistory.SpendMilliseconds = spendMilliseconds;
            payHistory.RequestInfo = result.RequestInfo;
            payHistory.ResponseInfo = result.ResponseInfo;

            if (response.Success)
            {
                //插入记录
                payHistory.IsSuccessPay = true;
                payHistory.RspResultType = NoSecPayRspResultType.NoSecAccept;
                payHistory.Content = "免密提交成功:微信支付分免密支付扣款受理成功";
                payHistory.ErrorMsg = "微信支付分免密支付扣款受理成功";
                await _wxPointNoSecHistoryRep.InsertAsync(payHistory);

                order.PayState = PayState.NoSecAccept;
                order.UpdateTime = DateTime.Now;
                await _payOrderRepository.UpdateAsync(order);
            }
            else
            {
                //插入记录
                payHistory.RspResultType = NoSecPayRspResultType.NoSecAcceptFail;
                payHistory.Content = "免密提交失败:微信支付分免密支付扣款受理失败";
                payHistory.ErrorMsg = "微信支付分免密支付扣款受理失败" + response.ErrorCode + "，" + response.ErrorDesc;
                await _wxPointNoSecHistoryRep.InsertAsync(payHistory);

                order.PayState = PayState.NoSecFail;
                order.UpdateTime = DateTime.Now;
                await _payOrderRepository.UpdateAsync(order);
            }
            return new PayParams
            {
                WxPointNoSec = response
            };
        }
        /// <summary>
        /// 订单查询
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
            if (order.PayState != PayState.NoSecAccept)
                return;
            var account = await _payAccountService.GetRefundAccount<WxPayAccount>(order.AccountId, task.Channel, task.AccountVersion);
            //如果未找到支付账号（一般情况下不会出现，除非直接操作数据库删除）
            if (account == null)
            {
                //关闭支付单
                await _payProcess.PayOrderClosed(order);
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            var beginTime = DateTime.Now;
            //调起招行接口，查询订单
            var result = await WxPointNoSecPayUtil.NoSecTradeQuery(order, account);
            var endTime = DateTime.Now;
            var ts = endTime.Subtract(beginTime);
            var milliseconds = ts.TotalMilliseconds;
            var notify = result.Item1;
            var requestInfo = result.Item2;

            if (notify != null && notify.IsSuccess)
            {
                await QueryProcess(notify, requestInfo, milliseconds, new StringBuilder(), account, order);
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
        private async Task<string> QueryProcess(WxPointNoSecQueryResult notifyResult, string reqInfo, double spendTime, StringBuilder sb, WxPayAccount account, PaymentOrder order, CallBackLog log = null)
        {
            var responseInfo = JsonConvert.SerializeObject(notifyResult);
            log = log ?? new CallBackLog { Channel = PayChannel.WxPointNoSec.Description(), Notify = responseInfo };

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
                Channel = (int)PayChannel.WxPointNoSec
            };
            if (order.PayState == PayState.NoSecAccept)
            {
                if (notifyResult.trade_state == WxPointConst.PaySuccess)
                {
                    try
                    {
                        var paymentNotify = notifyResult.ToNotify();
                        paymentNotify.AccountVersion = order.PayAccountVersion;
                        //支付完成处理
                        await _payProcess.PayCompleted(order, paymentNotify);
                        await LogStringBuilder(sb, $"========={PayChannel.WxPointNoSec}支付查询结束=============", log);
                        //插入记录
                        payHistory.IsSuccessPay = true;
                        payHistory.ErrorMsg = "微信支付分免密支付扣款成功";
                        payHistory.Content = "异步订单查询:微信支付分免密支付扣款成功";
                        payHistory.RspResultType = NoSecPayRspResultType.Success;
                        await _wxPointNoSecHistoryRep.InsertAsync(payHistory);
                        return Succuess(account);
                    }
                    catch (Exception ex)
                    {
                        _log.Error(ex);
                        await LogStringBuilder(sb, $"========={PayChannel.WxPointNoSec}支付回调失败============={ex}", log);
                        return "fail";
                    }
                }
                else if (notifyResult.trade_state == WxPointConst.PayAccepted)
                {
                    try
                    {
                        payHistory.IsSuccessPay = false;
                        payHistory.ErrorMsg = notifyResult.trade_state + ":" + notifyResult.trade_state_description;
                        payHistory.Content = "异步订单查询:微信支付分免密支付扣款处理中";
                        payHistory.RspResultType = NoSecPayRspResultType.Processing;
                        await _wxPointNoSecHistoryRep.InsertAsync(payHistory);
                    }
                    catch
                    { }
                    return "fail";
                }
                else if (notifyResult.trade_state == WxPointConst.PayFail)
                {
                    order.PayState = PayState.NoSecFail;
                    order.UpdateTime = DateTime.Now;
                    if (await _payOrderRepository.UpdateAsync(order))
                    {
                        // 记录异常
                        var errorlog = PayErrorLog.FromOrder(order, (int)PayChannel.WxPointNoSec, orderExt?.ReferOrderId, "代扣通知，微信支付分免密支付扣款失败");
                        await _logRepository.InsertAsync(errorlog);
                        await LogStringBuilder(sb, $"========={PayChannel.WxPointNoSec}异步查询结束=============", log);
                        try
                        {
                            payHistory.IsSuccessPay = false;
                            payHistory.ErrorMsg = notifyResult.trade_state + ":" + notifyResult.trade_state_description;
                            payHistory.Content = "异步订单查询:微信支付分免密支付扣款失败";
                            payHistory.RspResultType = NoSecPayRspResultType.NoSecFail;
                            await _wxPointNoSecHistoryRep.InsertAsync(payHistory);
                        }
                        catch
                        { }
                        return Succuess(account);
                    }
                    return "fail";
                }
            }
            await LogStringBuilder(sb, $"========={PayChannel.WxPointNoSec}支付回调结束=============", log);
            return Succuess(account);
        }



        public override async Task<string> CallBack(string notify, int channel)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"======{channel}支付回调开始,时间:{DateTime.Now:yyyy-MM-dd HH:mm:ss}========");
            //sb.AppendLine($"通知信息:{notify}");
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
            var wechat = result as WxPointNoSecNotify;
            //取出支付单
            var order = await _payOrderRepository.GetAsync(wechat.out_trade_no);
            if (order == null)
            {
                await LogStringBuilder(sb, "未找到支付单", log);
                return "fail";
            }
            //验证通知的金额
            if (wechat.trade_state == WxPointConst.PaySuccess && order.Amount != wechat.GetAmount())
            {
                await LogStringBuilder(sb, $"支付金额不正确,订单金额:{order.Amount}元,回调金额:{wechat.GetAmount()}元", log);
                return "fail";
            }

            var accountVersion = wechat.GetAccountVersion() == 0 ? order.PayAccountVersion : wechat.GetAccountVersion();
            //取出支付账号信息
            var account = await _payAccountService.GetPayAccountByVersion<WxPayAccount>(order.AccountId, channel, accountVersion);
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
            return await CallbackProcess(wechat, sb, account, order, log);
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
        private async Task<string> CallbackProcess(WxPointNoSecNotify wechat, StringBuilder sb, WxPayAccount account, PaymentOrder order, CallBackLog log = null)
        {
            var responseInfo = JsonConvert.SerializeObject(wechat);
            log = log ?? new CallBackLog { Channel = PayChannel.WxPointNoSec.Description(), Notify = responseInfo };
            var callback = wechat.ToPaymentNotify((int)PayChannel.WxPointNoSec);
            callback.AccountVersion = wechat.GetAccountVersion();

            if (string.IsNullOrWhiteSpace(callback.SellerId))
                callback.SellerId = account.GetMchId();

            var orderExt = await _OrderExtendRepository.GetAsync(order.Id);
            ParkingExtend extend = orderExt.ParkingExtend;
            //微信免密支付记录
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
                Channel = (int)PayChannel.WxPointNoSec
            };

            //如果已经支付成功
            if (order.PayState == PayState.Success)
            {
                if (wechat.trade_state == WxPointConst.PaySuccess)
                {
                    //如果通知的第三方ID相同，则表示重复通知，直接返回
                    if (order.TransactionId == callback.TransactionId)
                    {
                        await LogStringBuilder(sb, "重复通知，回调结束", log);

                        //插入记录
                        payHistory.IsSuccessPay = true;
                        payHistory.ErrorMsg = "微信支付分免密支付重复通知,回调结束";
                        payHistory.Content = "支付回调:重复通知,微信支付分免密支付扣款成功";
                        payHistory.RspResultType = NoSecPayRspResultType.Success;
                        //插入记录
                        await _wxPointNoSecHistoryRep.InsertAsync(payHistory);
                        return Succuess(account);
                    }
                    //发起自动退款
                    await _payProcess.AutoRefundOrder(order, ResponseCode.RepeatPay, account.GetAppId(), account.GetMchId(), account.Version, callback);
                    await LogStringBuilder(sb, "支付单已支付，自动发起退款", log);
                    return Succuess(account);
                }
                return Succuess(account);
            }

            if (order.PayState == PayState.NoSecAccept)
            {
                if (wechat.trade_state == WxPointConst.PaySuccess)
                {
                    try
                    {
                        //支付完成处理
                        await _payProcess.PayCompleted(order, callback);
                        await LogStringBuilder(sb, $"========={PayChannel.WxPointNoSec}支付回调结束=============", log);

                        //插入记录
                        payHistory.IsSuccessPay = true;
                        payHistory.ErrorMsg = "微信支付分免密支付扣款成功";
                        payHistory.Content = "支付回调:微信支付分免密支付扣款成功";
                        payHistory.RspResultType = NoSecPayRspResultType.Success;
                        //插入记录
                        await _wxPointNoSecHistoryRep.InsertAsync(payHistory);
                        return Succuess(account);
                    }
                    catch (Exception ex)
                    {
                        _log.Error(ex);
                        await LogStringBuilder(sb, $"========={PayChannel.WxPointNoSec}支付回调失败============={ex}", log);
                        return "fail";
                    }
                }
                else if (wechat.trade_state == WxPointConst.PayFail)
                {
                    if (!string.IsNullOrEmpty(orderExt?.ReferOrderId) && orderExt.ReferCount >= 3)
                    {
                        order.PayState = PayState.NoSecFail;
                        order.UpdateTime = DateTime.Now;

                        //添加微信免密支付收款失败统计功能
                        try
                        {
                            //插入记录
                            payHistory.IsSuccessPay = false;
                            payHistory.ErrorMsg = "微信支付分免密支付扣款失败，失败3次";
                            payHistory.Content = "支付回调:微信支付分免密支付扣款失败";
                            payHistory.RspResultType = NoSecPayRspResultType.NoSecFail;
                            //插入记录
                            await _wxPointNoSecHistoryRep.InsertAsync(payHistory);
                        }
                        catch { }

                        if (await _payOrderRepository.UpdateAsync(order))
                        {
                            // 记录异常
                            var errorlog = PayErrorLog.FromOrder(order, (int)PayChannel.WxPointNoSec, orderExt?.ReferOrderId, "代扣通知，失败3次");
                            await _logRepository.InsertAsync(errorlog);
                            await LogStringBuilder(sb, $"========={PayChannel.WxPointNoSec}支付回调结束=============", log);
                            return Succuess(account);
                        }
                        return "fail";
                    }
                    else
                    {
                        var reffercount = (orderExt?.ReferCount ?? 0) + 1;
                        var referPayId = string.IsNullOrEmpty(orderExt?.ReferPayOrderId)
                            ? order.Id
                            : orderExt.ReferOrderId;
                        var referOrderId = string.IsNullOrEmpty(orderExt?.ReferOrderId)
                            ? order.OrderNo
                            : orderExt.ReferOrderId;
                        //订单状态改为失败，并写入重新发起代扣任务
                        using (var context = new PayCenterConnection())
                        {
                            var tran = context.BeginTransaction();
                            order.PayState = PayState.NoSecFail;
                            order.UpdateTime = DateTime.Now;
                            if (!await context.UpdateAsync(order, tran))
                                return "fail";
                            var nOrder = GetExceptionOrder(order, reffercount);
                            var ext = new PayOrderExtend
                            {
                                ID = nOrder.Id,
                                ReferCount = reffercount,
                                ReferOrderId = referOrderId,
                                ReferPayOrderId = referPayId,
                                ParkingExtend = new ParkingExtend
                                {
                                    AllowWxNosecPay = orderExt?.ParkingExtend?.AllowWxNosecPay ?? false,
                                    CarNumber = orderExt?.ParkingExtend?.CarNumber,
                                    OutParkingId = orderExt?.ParkingExtend?.OutParkingId,
                                    ChargingTime = orderExt?.ParkingExtend?.ChargingTime ?? 0,
                                    ParkingId = orderExt?.ParkingExtend?.ParkingId,
                                }
                            };
                            await context.InsertAsync(nOrder, tran);
                            await _OrderExtendRepository.InsertAsync(ext);
                            var task = new WxNosecRePayTask
                            {
                                Interval = 30,
                                NextExeTime = DateTime.Now.AddSeconds(30),
                                PayOrderId = nOrder.Id,
                                Channel = (int)PayChannel.WxPointNoSec,
                                CreateTime = DateTime.Now
                            };
                            await _taskRepository.InsertAsync(task);
                            tran.Commit();
                        }
                    }
                }
            }

            else if (order.PayState == PayState.NoSecFail)
            {
                if (wechat.trade_state == WxPointConst.PaySuccess)
                {
                    // 记录异常
                    var errorlog = PayErrorLog.FromOrder(order, (int)PayChannel.WxPointNoSec, orderExt?.ReferOrderId, "通知状态成功，订单状态代扣失败");
                    await _logRepository.InsertAsync(errorlog);
                }
                await LogStringBuilder(sb, $"========={PayChannel.WxPointNoSec}支付回调结束=============", log);
                return Succuess(account);
            }
            else if (order.PayState == PayState.Closed)
            {
                try
                {
                    payHistory.IsSuccessPay = false;
                    payHistory.ErrorMsg = wechat.trade_state + ":" + wechat?.trade_state_description;
                    payHistory.Content = "支付回调:微信支付分免密支付扣款失败，交易关闭";
                    payHistory.RspResultType = NoSecPayRspResultType.Closed;
                    await _wxPointNoSecHistoryRep.InsertAsync(payHistory);
                }
                catch { }
            }
            await LogStringBuilder(sb, $"========={PayChannel.WxPointNoSec}支付回调结束=============", log);
            return Succuess(account);
        }


        protected override IPayNotify GetPayNotify(string notify, int channel)
        {
            string payNotify = System.Text.RegularExpressions.Regex.Split(notify, "##")[1];
            try
            {
                var response = Newtonsoft.Json.JsonConvert.DeserializeObject<WxPointCallbackResult>(payNotify);
                string orderNotify = WxAesGcmUtil.AesGcmDecrypt(response.resource.associated_data, response.resource.nonce, response.resource.ciphertext);
                return Newtonsoft.Json.JsonConvert.DeserializeObject<WxPointNoSecNotify>(orderNotify);
            }
            catch (Exception)
            {
                throw new McPayException(ResponseCode.Fail);
            }
        }

        /// <summary>
        /// 验签
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override bool ValidateSign(string notify, WxPayAccount account)
        {
            bool isVerify = false;
            try
            {
                var signData = System.Text.RegularExpressions.Regex.Split(notify, "##");
                string payNotify = signData[1];
                var signatureStr = signData[2];
                var nonceStr = signData[3];
                var timestampStr = signData[4];
                var serialNo = signData[5];

                if (!string.IsNullOrEmpty(signatureStr) && !string.IsNullOrEmpty(nonceStr) && !string.IsNullOrEmpty(timestampStr))
                {
                    string message = $"{timestampStr}\n{nonceStr}\n{payNotify}\n";
                    if (!string.IsNullOrEmpty(serialNo) && serialNo.StartsWith("PUB_KEY_ID_"))
                    {
                        // 获取普通服务商账号的支付公钥进行验签
                        var platformPayPublicKey = GetServiceAccountPayPublicKey(account.ParentMchId);
                        if (string.IsNullOrEmpty(platformPayPublicKey))
                        {
                            _log.Error($"验签失败：未找到普通服务商账号的支付公钥，MchId：{account.MchId}");
                        }
                        isVerify = WxRsaEncryptUtil.RSA256PayPubVerifySign(signatureStr, platformPayPublicKey, "", message);
                    }
                    else
                    {
                        isVerify = WxRsaEncryptUtil.RSA256VerifySign(signatureStr, account.PlatformCert, account.CertificatePwd, message);
                    }
                }
                return isVerify;
            }
            catch (Exception ex)
            {
                _log.Error("验签失败：{0}", ex);
                throw new McPayException(ResponseCode.VerifySignFaild);
            }
        }

        /// <summary>
        /// 获取普通服务商账号的支付公钥
        /// 如果微信支付分停车支付商户是普通服务商的子商户，就返回支付公钥以便进行验签
        /// </summary>
        private string GetServiceAccountPayPublicKey(string mchId)
        {
            var serviceAccounts = _serviceAccountRepository.GetListAsync(null).ConfigureAwait(false).GetAwaiter().GetResult();
            var serviceAccount = serviceAccounts?.Where(t => t.ParentMchId == mchId)?.FirstOrDefault();
            if (serviceAccount != null)
            {
                return serviceAccount?.PlatformPayPublicKey;
            }
            return null;
        }

        protected override bool ValidateTradeStatus(IPayNotify notify, out string code, out string msg)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 重新生成订单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="referCount"></param>
        /// <returns></returns>
        private PaymentOrder GetExceptionOrder(PaymentOrder order, int referCount)
        {
            var orderId = order.Id;
            var orderNo = order.OrderNo;
            if (referCount > 1)
            {
                orderId = order.Id.Substring(0, order.Id.Length - 2);
                orderNo = order.OrderNo.Substring(0, order.OrderNo.Length - 2);
            }
            return new PaymentOrder
            {
                Id = orderId + "_" + referCount,
                AccountId = order.AccountId,
                Amount = order.Amount,
                Body = order.Body,
                Buyer = order.Buyer,
                Channel = order.Channel,
                CreateTime = DateTime.Now,
                OrderNo = orderNo + "_" + referCount,
                ExpireTime = order.ExpireTime,
                MallId = order.MallId,
                PayState = PayState.Watting,
                PayAccountVersion = order.PayAccountVersion,
                PayTarget = order.PayTarget,
                RefundableAmonut = order.RefundableAmonut,
                OrderDes = order.OrderDes,
                ProjectId = order.ProjectId,
                SellerId = order.SellerId,
                TransactionId = order.TransactionId,
                UserId = order.UserId,
                PaymentTime = order.PaymentTime,
                ReturnUrl = order.ReturnUrl,
                UpdateTime = DateTime.Now,
                Version = 0,
            };
        }
    }
}
