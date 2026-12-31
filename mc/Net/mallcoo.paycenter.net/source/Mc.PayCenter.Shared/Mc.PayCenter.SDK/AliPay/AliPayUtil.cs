using System;
using System.Threading.Tasks;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.AliPay.AliClient;
using Mc.PayCenter.SDK.AliPay.AliRequest;
using Mc.PayCenter.SDK.AliPay.AliResult;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.AliPay
{
    /// <summary>
    /// 支付宝支付帮助类
    /// </summary>
    public static class AliPayUtil
    {
        /// <summary>
        /// 预下单，生成支付宝收银台链接，前端可直接跳转
        /// </summary>
        /// <param name="order">订单数据</param>
        /// <param name="account">支付账户</param>
        /// <param name="isApp">是否APP支付</param>
        /// <param name="returnUrl">支付完成或取消时跳转链接</param>
        /// <returns></returns>
        public static string UnifiedOrder(PaymentOrder order, AliPayAccount account, bool isApp = false, string returnUrl = "")
        {
            //新版本接口使用开放平台
            //创建请求参数实体
            var request = AliPayDataBuilder.CreateRequest<AliPayRequest, PaymentOrder>(order, account);
            if (!string.IsNullOrEmpty(returnUrl))
            {
                request.ReturnUrl = returnUrl;
            }

            request.Method = isApp ? "alipay.trade.app.pay" : request.Method;
            //设置销售产品码参数（由支付宝定义）
            request.BizContent.ProductCode = isApp ? "QUICK_MSECURITY_PAY" : "QUICK_WAP_PAY";
            request.SignType = account.IsRsa2 ? "RSA2" : "RSA";
            //生成签名
            request.Sign = AliPayDataBuilder.MakeSign(request, false, request.SignType);
            //生成支付链接并返回
            return request.BuilderRequestString(isApp);
        }

        /// <summary>
        /// 预下单，生成支付宝收银台链接，前端可直接跳转
        /// </summary>
        /// <param name="order">订单数据</param>
        /// <param name="account">支付账户</param>
        /// <param name="uid">用户支付宝ID</param>
        /// <param name="parkingId"></param>
        /// <returns></returns>
        public static async Task<AliJsPayResult> JsUnifiedOrder(PaymentOrder order, AliPayAccount account, string uid = "", string parkingId = "", string carNumber="")
        {
            //新版本接口使用开放平台
            //创建请求参数实体
            var request = AliPayDataBuilder.CreateRequest<AliJsPayRequest, PaymentOrder>(order, account);
            request.BizContent.BuyerId = uid;
            if (!string.IsNullOrEmpty(parkingId))
            {
                request.BizContent.StoreId = parkingId;
                request.BizContent.PromoParams = new PromoParams { ParkingId = parkingId };

                var industryRefluxInfo = new IndustryRefluxInfo
                {
                    SceneCode = "parking_fee_order",
                    Channel = "common_park_provider",
                    SceneData = new SceneData
                    {
                        LicensePlate = !string.IsNullOrEmpty(carNumber)?carNumber: "沪I12345",
                        StartTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        ParkingLotId= parkingId
                    }
                };
                string refluxInfoStr = JsonConvert.SerializeObject(industryRefluxInfo);

                request.BizContent.ExtendParams = new ExtendParams
                {
                    SysServiceProviderId = AliPayConfig.MallServicePid,
                    IndustryRefluxInfo = refluxInfoStr
                };
            }
            request.SignType = account.IsRsa2 ? "RSA2" : "RSA";
            //生成签名
            request.Sign = AliPayDataBuilder.MakeSign(request, false, request.SignType);
            return await AliPayClient<AliJsPayRequest, AliJsPayResult>.ExecuteAsync(request, request.SignType);
        }
        /// <summary>
        /// 老版本预下单，生成支付宝收银台链接
        /// </summary>
        /// <param name="order">订单数据</param>
        /// <param name="account">支付账户</param>
        /// <param name="isApp">是否APP支付</param>
        /// <param name="returnUrl">支付完成或取消时跳转链接</param>
        /// <returns></returns>
        public static string UnifiedOrderV1(PaymentOrder order, AliPayAccount account, bool isApp = false, string returnUrl = "")
        {
            //旧版APP支付
            if (isApp)
            {
                var oldRequest = AliPayDataBuilder.CreateRequest<AliPayRequestV1, PaymentOrder>(order, account);
                oldRequest.Sign = AliPayDataBuilder.MakeSign(oldRequest, true);
                return AliPayDataBuilder.ToUrlData(oldRequest);
            }
            //旧版手机支付
            var request = AliPayDataBuilder.CreateRequest<AliWapPayV1, PaymentOrder>(order, account);
            if (!string.IsNullOrEmpty(returnUrl))
            {
                request.ReturnUrl = returnUrl;
                request.ShowUrl = returnUrl;
            }
            request.Sign = AliPayDataBuilder.MakeSign(request, true);
            return $"{request.ServerUrl}?{AliPayDataBuilder.ToUrlData(request)}";
        }
        /// <summary>
        /// 查询订单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<AliOrderQueryResult> OrderQuery(PaymentOrder order, AliPayAccount account)
        {
            var request = AliPayDataBuilder.CreateRequest<AliOrderQueryData, PaymentOrder>(order, account);
            request.SignType = account.IsRsa2 ? "RSA2" : "RSA";
            request.Sign = AliPayDataBuilder.MakeSign(request, signType: request.SignType);


            return await AliPayClient<AliOrderQueryData, AliOrderQueryResult>.ExecuteAsync(request, request.SignType);
        }

        /// <summary>
        /// 发起退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<AliRefundResult> Refund(RefundOrder order, AliPayAccount account)
        {
            var request = AliPayDataBuilder.CreateRequest<AliRefundData, RefundOrder>(order, account);
            request.SignType = account.IsRsa2 ? "RSA2" : "RSA";
            request.Sign = AliPayDataBuilder.MakeSign(request, signType: request.SignType);
            return await AliPayClient<AliRefundData, AliRefundResult>.ExecuteAsync(request, request.SignType);
        }
        /// <summary>
        /// 退款结果查询 
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<AliRefundQueryResult> RefundQuery(RefundOrder order, AliPayAccount account)
        {
            var request = AliPayDataBuilder.CreateRequest<AliRefundQueryData, RefundOrder>(order, account);
            request.SignType = account.IsRsa2 ? "RSA2" : "RSA";
            request.Sign = AliPayDataBuilder.MakeSign(request, signType: request.SignType);
            return await AliPayClient<AliRefundQueryData, AliRefundQueryResult>.ExecuteAsync(request, request.SignType);
        }

        /// <summary>
        /// 免密支付
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="outParkingId"></param>
        /// <param name="parkingId"></param>
        /// <param name="carNumber"></param>
        /// <returns></returns>
        public static async Task<AliNoSecResponse> NoSecPay(PaymentOrder order, AliPayAccount account, string carNumber, string outParkingId, string parkingId)
        {
            var request = AliPayDataBuilder.CreateRequest<AliNoSecPayRequest, PaymentOrder>(order, account);
            request.BizContent.CarNumber = carNumber;
            request.BizContent.OutParkingId = outParkingId;
            request.BizContent.ParkingId = parkingId;
            request.Sign = AliPayDataBuilder.MakeSign(request);
            return await AliPayClient<AliNoSecPayRequest, AliNoSecResponse>.ExecuteAsync(request, request.SignType);
        }


        public static async Task<AliTokenResponse> GetAliUid(string code, AliPayAccount account)
        {
            var request = new AliTokenRequest();
            request.Init<PaymentOrder>(null, account);
            request.Code = code;
            request.SignType = account.IsRsa2 ? "RSA2" : "RSA";
            request.Sign = AliPayDataBuilder.MakeSign(request, signType: request.SignType);
            return await AliPayClient<AliTokenRequest, AliTokenResponse>.ExecuteAsync(request, request.SignType);
        }
        /// <summary>
        /// 验证签名
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="publicKey"></param>
        /// <returns></returns>
        public static bool ValidateSign(string notify, string publicKey)
        {
            return AliPayDataBuilder.ValidateSign(notify, publicKey);
        }



        #region 支付宝小程序支付



        /// <summary>
        /// 支付宝小程序预下单，生成支付宝交易号
        /// </summary>
        /// <param name="order">订单数据</param>
        /// <param name="account">支付账户</param>
        /// <param name="uid">用户支付宝ID</param>
        /// <param name="parkingId"></param>
        /// <returns></returns>
        public static async Task<AliMinPayResult> MinUnifiedOrder(PaymentOrder order, AliMinPayAccount account, string uid = "", string parkingId = "", string appAuthToken = "",string carNumber = "")
        {
            //新版本接口使用开放平台
            //创建请求参数实体
            var request = AliPayDataBuilder.CreateRequest<AliMinPayRequest, PaymentOrder>(order, account);
            request.BizContent.BuyerId = uid;
            request.AppAuthToken = appAuthToken;
            if (!string.IsNullOrEmpty(parkingId))
            {
                request.BizContent.StoreId = parkingId;
                request.BizContent.PromoParams = new PromoParams { ParkingId = parkingId };
                var industryRefluxInfo = new IndustryRefluxInfo
                {
                    SceneCode = "parking_fee_order",
                    Channel = "common_park_provider",
                    SceneData = new SceneData
                    {
                        LicensePlate = !string.IsNullOrEmpty(carNumber) ? carNumber : "沪I12345",
                        StartTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        ParkingLotId = parkingId
                    }
                };
                string refluxInfoStr = JsonConvert.SerializeObject(industryRefluxInfo);

                request.BizContent.ExtendParams = new ExtendParams
                {
                    SysServiceProviderId = AliPayConfig.MallServicePid,
                    IndustryRefluxInfo = refluxInfoStr
                };
            }
            request.SignType = account.IsRsa2 ? "RSA2" : "RSA";

            //生成签名
            request.Sign = AliPayDataBuilder.MakeSign(request, false, request.SignType);
            return await AliPayClient<AliMinPayRequest, AliMinPayResult>.ExecuteAsync(request, request.SignType);
        }

        /// <summary>
        /// 查询订单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<AliOrderQueryResult> MinOrderQuery(PaymentOrder order, AliMinPayAccount account, string appAuthToken = "")
        {
            var request = AliPayDataBuilder.CreateRequest<AliMinOrderQueryData, PaymentOrder>(order, account);
            request.SignType = account.IsRsa2 ? "RSA2" : "RSA";
            request.AppAuthToken = appAuthToken;
            request.Sign = AliPayDataBuilder.MakeSign(request, signType: request.SignType);
            return await AliPayClient<AliMinOrderQueryData, AliOrderQueryResult>.ExecuteAsync(request, request.SignType);
        }

        /// <summary>
        /// 发起退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<AliRefundResult> MinRefund(RefundOrder order, AliMinPayAccount account, string appAuthToken = "")
        {
            var request = AliPayDataBuilder.CreateRequest<AliMinRefundData, RefundOrder>(order, account);
            request.SignType = account.IsRsa2 ? "RSA2" : "RSA";
            request.AppAuthToken = appAuthToken;
            request.Sign = AliPayDataBuilder.MakeSign(request, signType: request.SignType);
            return await AliPayClient<AliMinRefundData, AliRefundResult>.ExecuteAsync(request, request.SignType);
        }
        /// <summary>
        /// 退款结果查询 
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<AliRefundQueryResult> MinRefundQuery(RefundOrder order, AliMinPayAccount account, string appAuthToken = "")
        {
            var request = AliPayDataBuilder.CreateRequest<AliMinRefundQueryData, RefundOrder>(order, account);
            request.SignType = account.IsRsa2 ? "RSA2" : "RSA";
            request.AppAuthToken = appAuthToken;
            request.Sign = AliPayDataBuilder.MakeSign(request, signType: request.SignType);
            return await AliPayClient<AliMinRefundQueryData, AliRefundQueryResult>.ExecuteAsync(request, request.SignType);
        }

        #endregion


        #region 支付宝V2版本小程序，只有预下单接口变更，其他接口复用V1版本

        /// <summary>
        /// 支付宝小程序V2版本预下单，生成支付宝交易号
        /// </summary>
        /// <param name="order">订单数据</param>
        /// <param name="account">支付账户</param>
        /// <param name="uid">用户支付宝ID</param>
        /// <param name="parkingId"></param>
        /// <returns></returns>
        public static async Task<AliMinPayResult> MinV2UnifiedOrder(PaymentOrder order, AliMinPayAccount account, string uid = "", string parkingId = "", string appAuthToken = "", string carNumber = "")
        {
            //新版本接口使用开放平台
            //创建请求参数实体
            var request = AliPayDataBuilder.CreateRequest<AliMinPayV2Request, PaymentOrder>(order, account);
            request.BizContent.BuyerId = uid;
            request.AppAuthToken = appAuthToken;
            if (!string.IsNullOrEmpty(parkingId))
            {
                request.BizContent.StoreId = parkingId;
                request.BizContent.PromoParams = new PromoParams { ParkingId = parkingId };
                var industryRefluxInfo = new IndustryRefluxInfo
                {
                    SceneCode = "parking_fee_order",
                    Channel = "common_park_provider",
                    SceneData = new SceneData
                    {
                        LicensePlate = !string.IsNullOrEmpty(carNumber) ? carNumber : "沪I12345",
                        StartTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        ParkingLotId = parkingId
                    }
                };
                string refluxInfoStr = JsonConvert.SerializeObject(industryRefluxInfo);

                request.BizContent.ExtendParams = new ExtendParams
                {
                    SysServiceProviderId = AliPayConfig.MallServicePid,
                    IndustryRefluxInfo = refluxInfoStr
                };
            }
            request.SignType = account.IsRsa2 ? "RSA2" : "RSA";

            //生成签名
            request.Sign = AliPayDataBuilder.MakeSign(request, false, request.SignType);
            return await AliPayClient<AliMinPayV2Request, AliMinPayResult>.ExecuteAsync(request, request.SignType);
        }


        #endregion
    }
}
