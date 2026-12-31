using Mc.PayCenter.BaseRepository.EntityFramework;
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
using Mc.PayCenter.SDK.WxPay;
using Mc.PayCenter.SDK.WxPay.WxResult;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using Newtonsoft.Json;
using System.Text;

namespace Mc.PayCenter.PaymentProvider.Providers
{
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.WxNoSec)]
    public class WxNoSecPayProvider : WxPayProvider
    {
        private readonly IWxNosecRePayTaskRepository _taskRepository;
        private readonly IPayErrorLogRepository _logRepository;
        protected readonly IWxNoSecPayRecordExtRepository _WxNoSecExtRepository;
        protected readonly IMallService _mallService;

        public WxNoSecPayProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
            _taskRepository = ObjectFactory.GetInstance<IWxNosecRePayTaskRepository>(_services);
            _logRepository = ObjectFactory.GetInstance<IPayErrorLogRepository>(_services);
            _WxNoSecExtRepository = ObjectFactory.GetInstance<IWxNoSecPayRecordExtRepository>(_services);
            _mallService = ObjectFactory.GetInstance<IMallService>(_services);
        }
        public override async Task OrderQuery(OrderQueryTask task)
        {
            //todo 检查订单状态
            //增长订单查询任务次数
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

            var notify = await WxPayUtil.NosecQuery(order, account);
            await CallbackProcess(notify, (int)PayChannel.WxNoSec, new StringBuilder(), account, order);
        }

        protected override async Task<PayParams> GetPayParams(PaymentOrder order, WxPayAccount account, string openid, string returnUrl, string flowId)
        {
            var orderExtend = await _OrderExtendRepository.GetAsync(order.Id, ReadPreference.PrimaryPreferred);
            ParkingExtend extend = orderExtend.ParkingExtend;
            if (!extend.AllowWxNosecPay)
                throw new McPayException(ResponseCode.InvalidParam, "车场扩展");
            var response = await WxPayUtil.NosecPay(order, account, extend.CarNumber, extend.ChargingTime, extend.OutParkingId);
            if (response.Success)
            {
                order.PayState = PayState.NoSecAccept;
                order.UpdateTime = DateTime.Now;
                await _payOrderRepository.UpdateAsync(order);
            }
            else
            {
                order.PayState = PayState.NoSecFail;
                order.UpdateTime = DateTime.Now;
                await _payOrderRepository.UpdateAsync(order);
            }
            return new PayParams
            {
                WxNoSec = response
            };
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
            var wechat = result as WechatNotify;
            //取出支付单
            var order = await _payOrderRepository.GetAsync(wechat.OutTradeNo);
            if (order == null)
            {
                await LogStringBuilder(sb, "未找到支付单", log);
                return "fail";
            }
            //验证通知的金额
            if (wechat.TradeState == WxPayConst.SUCCESS && order.Amount != wechat.GetAmount())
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
            return await CallbackProcess(wechat, channel, sb, account, order, log);
        }

        private async Task<string> CallbackProcess(WechatNotify wechat, int channel, StringBuilder sb, WxPayAccount account, PaymentOrder order, CallBackLog log = null)
        {
            log = log ?? new CallBackLog { Channel = channel.ToString(), Notify = JsonConvert.SerializeObject(wechat) };
            if (wechat.TradeState == WxPayConst.PayAccepted)
                return Succuess(account);


            var callback = wechat.ToPaymentNotify(channel);
            callback.AccountVersion = wechat.GetAccountVersion();

            if (string.IsNullOrWhiteSpace(callback.SellerId))
                callback.SellerId = account.GetMchId();

            //微信免密支付记录
            WxNoSecPayRecordExt noSecPayExtInfo = new WxNoSecPayRecordExt
            {
                MallId = order.MallId,
                Amount = order.Amount,
                MchId = account.MchId,
                ParkOrderNo = order.OrderNo,
                PayOrderNo = order.Id,
                Notify = JsonConvert.SerializeObject(wechat),
                MallName = await _mallService.GetMallNameById(order.MallId)
            };

            if (order.PayState == PayState.Success)
            {
                if (wechat.TradeState == WxPayConst.PayFail)
                    return Succuess(account);
                if (wechat.TradeState == WxPayConst.SUCCESS)
                {
                    //如果通知的第三方ID相同，则表示重复通知，直接返回
                    if (order.TransactionId == callback.TransactionId)
                    {
                        await LogStringBuilder(sb, "重复通知，回调结束", log);
                        return Succuess(account);
                    }
                    //发起自动退款
                    await _payProcess.AutoRefundOrder(order, ResponseCode.RepeatPay, account.GetAppId(), account.GetMchId(), account.Version, callback);
                    await LogStringBuilder(sb, "支付单已支付，自动发起退款", log);
                    return Succuess(account);
                }
            }
            var orderExt = await _OrderExtendRepository.GetAsync(order.Id);

            //获取车牌号
            string carNumber = "";
            if (orderExt != null && orderExt.ParkingExtend != null)
            {
                ParkingExtend extend = orderExt.ParkingExtend;
                carNumber = string.IsNullOrEmpty(extend.CarNumber) ? "" : extend.CarNumber;
                noSecPayExtInfo.CarNumber = carNumber;
            }
            if (order.PayState == PayState.NoSecAccept)
            {
                if (wechat.TradeState == WxPayConst.SUCCESS)
                {
                    try
                    {
                        //支付完成处理
                        await _payProcess.PayCompleted(order, callback);
                        await LogStringBuilder(sb, $"========={channel}支付回调结束=============", log);
                        return Succuess(account);
                    }
                    catch (Exception ex)
                    {
                        _log.Error(ex);
                        await LogStringBuilder(sb, $"========={channel}支付回调失败============={ex}", log);
                        return "fail";
                    }
                }

                if (wechat.TradeState == WxPayConst.PayFail)
                {

                    if (!string.IsNullOrEmpty(orderExt?.ReferOrderId) && orderExt.ReferCount >= 3)
                    {
                        order.PayState = PayState.NoSecFail;
                        order.UpdateTime = DateTime.Now;

                        //添加微信免密支付收款失败统计功能
                        try
                        {
                            noSecPayExtInfo.OrderResult = "免密扣款失败";
                            await _WxNoSecExtRepository.InsertAsync(noSecPayExtInfo);
                        }
                        catch { }

                        if (await _payOrderRepository.UpdateAsync(order))
                        {
                            // 记录异常
                            var errorlog = PayErrorLog.FromOrder(order, (int)PayChannel.WxNoSec, orderExt?.ReferOrderId, "代扣通知，失败3次");
                            await _logRepository.InsertAsync(errorlog);
                            await LogStringBuilder(sb, $"========={channel}支付回调结束=============", log);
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
                                Channel= (int)PayChannel.WxNoSec,
                                CreateTime=DateTime.Now
                            };
                            await _taskRepository.InsertAsync(task);
                            tran.Commit();
                        }
                    }
                }
            }

            if (order.PayState == PayState.NoSecFail)
            {
                if (wechat.TradeState == WxPayConst.SUCCESS)
                {
                    // 记录异常
                    var errorlog = PayErrorLog.FromOrder(order, (int)PayChannel.WxNoSec, orderExt?.ReferOrderId, "通知状态成功，订单状态代扣失败");
                    await _logRepository.InsertAsync(errorlog);
                }
                else if (wechat.TradeState == WxPayConst.PayFail)
                {
                    //添加收款失败统计功能
                    try
                    {
                        noSecPayExtInfo.OrderResult = "免密扣款失败";
                        await _WxNoSecExtRepository.InsertAsync(noSecPayExtInfo);
                    }
                    catch { }
                }

                await LogStringBuilder(sb, $"========={channel}支付回调结束=============", log);
                return Succuess(account);
            }
            //if (wechat.TradeState == WxPayConst.SUCCESS)
            //{
            //    // 发起自动退款
            //    await _payProcess.AutoRefundOrder(order, ResponseCode.PayOrderStateError, account.GetAppId(), account.GetMchId(), account.Version, callback);
            //    await LogStringBuilder(sb, "支付单状态异常，自动发起退款", log);
            //    return Succuess(account);
            //}
            //添加收款失败统计功能
            try
            {
                if (order.PayState == PayState.Closed)
                {
                    noSecPayExtInfo.OrderResult = "交易关闭";
                    await _WxNoSecExtRepository.InsertAsync(noSecPayExtInfo);
                }
            }
            catch { }

            await LogStringBuilder(sb, $"========={channel}支付回调结束=============", log);
            return Succuess(account);
        }

        //protected override async Task<RefundCreateResult> DoRefund(RefundOrder order, WxPayAccount account)
        //{
        //    //var refundResult = new RefundCreateResult { State = ResultState.Failed, ErrMsg = "支付渠道不支持退款", ErrCode = "998" };
        //    //return await Task.FromResult(refundResult);
        //    return await base.DoRefund(order, account);
        //}
        //protected override Task DoRefundQuery(RefundOrder order, WxPayAccount account)
        //{
        //    throw new NotImplementedException();
        //}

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
