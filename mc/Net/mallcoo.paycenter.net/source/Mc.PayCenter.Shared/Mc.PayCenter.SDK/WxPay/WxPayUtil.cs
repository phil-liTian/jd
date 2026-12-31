using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.SDK.WxPay.WxClient;
using Mc.PayCenter.SDK.WxPay.WxRequest;
using Mc.PayCenter.SDK.WxPay.WxResult;
using Mc.PayCenter.Util;
using Newtonsoft.Json;
using System.Text;

namespace Mc.PayCenter.SDK.WxPay
{
    /// <summary>
    /// 微信支付相关请求帮助类
    /// </summary>
    public static class WxPayUtil
    {
        /// <summary>
        /// 统一下单接口
        /// </summary>
        /// <param name="order">支付单</param>
        /// <param name="account">支付账户</param>
        /// <param name="channel">支付方式 公众号或开放平台</param>
        /// <param name="openid">用户在公众号下的openid(如果支付方式为JSAPI则必传)</param>
        /// <returns></returns>
        public static async Task<UnifiedResult> UnifiedOrder(PaymentOrder order, WxPayAccount account, int channel, string openid = "",string goodstag="")
        {
            order.PayAccountVersion = account.Version;
            var data = WxPayDataBuilder.CreateRequest<UnifiedOrderData, PaymentOrder>(account, order);

            if (!string.IsNullOrEmpty(goodstag))
            {
                data.GoodsTag= goodstag;
            }

            //因为支付单必须等到提交支付时才能确定是js还是app支付，所以这里要根据传入的参数来确定支付方式 
            data.TradeType = GetTradeType(channel);
            if (channel == (int)PayChannel.WxMin)
            {
                openid = await HttpUtil.GetOpenId(openid, account.AppId, account.AppSecret);
            }
            if (channel != (int)PayChannel.WxOpenPay && string.IsNullOrEmpty(openid))
                throw new WxPayException("必须传入openid");
            if (channel != (int)PayChannel.WxOpenPay)
            {
                if (account.IsSubAccount)
                    data.SubOpenId = openid;
                else
                    data.OpenId = openid;
            }
            return await WxPayClient<UnifiedOrderData, UnifiedResult>.ExcuteAsync(data);
        }
        /// <summary>
        /// 订单查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<WechatNotify> OrderQuery(PaymentOrder order, WxPayAccount account)
        {
            var data = WxPayDataBuilder.CreateRequest<WxOrderQueryData, PaymentOrder>(account, order);
            return await WxPayClient<WxOrderQueryData, WechatNotify>.ExcuteAsync(data);
        }

        /// <summary>
        /// 退款请求
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="refundAccount"></param>
        /// <returns></returns>
        public static async Task<RefundResult> Refund(RefundOrder order, WxPayAccount account, string refundAccount = "REFUND_SOURCE_UNSETTLED_FUNDS")
        {
            var data = WxPayDataBuilder.CreateRequest<RefundData, RefundOrder>(account, order);
            data.RefundAccount = refundAccount;
            return await WxPayClient<RefundData, RefundResult>.ExcuteWithCertAsyncSSL(data, account.MchId);
        }

        /// <summary>
        /// 退款查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<RefundQueryResult> RefundQuery(RefundOrder order, WxPayAccount account)
        {
            var data = WxPayDataBuilder.CreateRequest<RefundQueryData, RefundOrder>(account, order);
            return await WxPayClient<RefundQueryData, RefundQueryResult>.ExcuteWithCertAsync(data);
        }
        /// <summary>
        /// 验证通知签名
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static bool ValidateSign(WechatNotify notify, WxPayAccount account)
        {
            notify.PayKey = account.IsSubAccount ? account.ParentPayKey : account.PayKey;
            return WxPayDataBuilder.ValidateSign(notify);
        }
        /// <summary>
        /// 验证通知签名
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static bool ValidateSign(string notify, WxPayAccount account)
        {
            var paykey = account.IsSubAccount ? account.ParentPayKey : account.PayKey;
            return WxPayDataBuilder.ValidateSign(notify, paykey);
        }
        static Log _log = new Log(nameof(WxPayUtil));
        public static async Task<WxNoSecResult> NosecPay(PaymentOrder order, WxPayAccount account, string carNumber, int chargingTime, string parkingName)
        {
            var data = WxPayDataBuilder.CreateRequest<NoSecPayRequest, PaymentOrder>(account, order);
            var sceneInfo = new
            {
                scene_info = new SceneInfo
                {
                    PlateNumber = carNumber,
                    ChargingTime = chargingTime.ToString(),
                    ParkingName = parkingName,
                    StartTime = order.CreateTime.AddSeconds(-chargingTime).ToString("yyyyMMddHHmmss"),
                }
            };
            data.SceneInfo = JsonConvert.SerializeObject(sceneInfo);

            var i = 0;
            var response = new WxNoSecResult
            {
                Success = false,
                ErrorDesc = "超时3次",
                ErrorCode = "outofcount",
                PayOrderId=order.Id
            };
            //这里将支付账号版本号传出，以便后续添加支付单查询任务时使用
            order.PayAccountVersion = account.Version;
            var logSb = new StringBuilder();
            do
            {
                i++;
                logSb.AppendLine($"第{i}次免密支付调用开始,支付单号：{order.Id},订单号：{order.OrderNo}");
                //调起停车平台代扣接口
                try
                {
                    var payResult = await WxPayClient<NoSecPayRequest, WxResult.WxResult>.ExcuteAsync(data);
                    logSb.AppendLine($"下单响应:{JsonConvert.SerializeObject(payResult)}");
                    //请求及业务成功或订单已提交及订单已支付都算作成功
                    if ((payResult.ReturnCode == WxPayConst.SUCCESS && payResult.ResultCode == WxPayConst.SUCCESS) ||
                        payResult.ErrCode == WxPayConst.OrderAccepted ||
                        payResult.ErrCode == WxPayConst.OrderPaid)
                    {
                        response.Success = true;
                        response.ErrorDesc = "";
                        response.ErrorCode = "";
                        //代扣接口返回成功则可以直接跳出
                        break;
                    }
                    //系统错误时需要重新请求一次
                    if (payResult.ErrCode == WxPayConst.Systemerror)
                        continue;
                    //其它响应作失败处理
                    response.ErrorCode = payResult.ErrCode;
                    response.ErrorDesc = payResult.ErrCodeDes;
                    break;
                }
                catch (Exception ex)
                {
                    logSb.AppendLine($"下单异常:{ex}");
                }
            } while (i < 2);
            _log.Info(logSb.ToString());
            return response;
        }
        public static async Task<WechatNotify> NosecQuery(PaymentOrder order, WxPayAccount account)
        {
            var data = WxPayDataBuilder.CreateRequest<WxOrderQueryData, PaymentOrder>(account, order);
            data.SignType = "HMAC-SHA256";
            data.Url = WxPayConfig.NosecQuery;
            return await WxPayClient<WxOrderQueryData, WechatNotify>.ExcuteAsync(data);
        }

        private static string GetTradeType(int channel)
        {
            switch (channel)
            {
                case (int)PayChannel.WxMpPay:
                case (int)PayChannel.WxMin:
                    return "JSAPI";
                case (int)PayChannel.WxOpenPay:
                    return "APP";
            }
            return "";
        }
    }
}
