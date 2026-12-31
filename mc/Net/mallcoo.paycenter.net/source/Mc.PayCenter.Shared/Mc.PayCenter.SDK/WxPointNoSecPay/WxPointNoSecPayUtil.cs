using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.SDK.WxPointNoSecPay;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Encrypt;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 微信支付分免密支付工具类
    /// </summary>
    public class WxPointNoSecPayUtil
    {

        static Log _log = new Log(nameof(WxPointNoSecPayUtil));
        /// <summary>
        /// 交易查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="spAccount"></param>
        /// <returns></returns>
        public static async Task<Tuple<WxPointNoSecQueryResult, string>> NoSecTradeQuery(PaymentOrder order, WxPayAccount account)
        {
            //验证证书合法性
            var x509 = X509Certificate2Store.GetX509Certificate2(account.Certificate, account.CertificatePwd);
            if (x509 == null || x509.PrivateKey == null)
            {
                throw new McPayException(ResponseCode.UnifiedOrderFaild, "服务商证书不合法");
            }
            string OrderQueryUrl = string.Format("https://api.mch.weixin.qq.com/v3/vehicle/transactions/out-trade-no/{0}?sub_mchid={1}", order.Id, account.MchId);

            var payResult = await GetAsync<WxPointNoSecQueryResult>(x509, OrderQueryUrl, account);
            return new Tuple<WxPointNoSecQueryResult, string>(payResult, OrderQueryUrl);

        }


        /// <summary>
        /// 免密支付
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="spAccount"></param>
        /// <param name="parkingExtend"></param>
        /// <returns></returns>
        public static async Task<WxPointUnifiedResponse> NosecPay(PaymentOrder order, WxPayAccount account, ParkingExtend parkingExtend)
        {

            WxPointUnifiedResponse result = new WxPointUnifiedResponse()
            {
                RequestInfo = "",
                ResponseInfo = "",
                UnifiedResult = new WxPointNoSecResult()
            };

            //验证证书合法性
            var x509 = X509Certificate2Store.GetX509Certificate2(account.Certificate, account.CertificatePwd);
            if (x509 == null || x509.PrivateKey == null)
            {
                throw new McPayException(ResponseCode.UnifiedOrderFaild, "服务商证书不合法");
            }
            var request = new WxPointNoSecPayRequest(order, account, parkingExtend);
            var i = 0;
            var response = new WxPointNoSecResult
            {
                Success = false,
                ErrorDesc = "超时3次",
                ErrorCode = "outofcount",
                PayOrderId = order.Id,
            };
            //这里将支付账号版本号传出，以便后续添加支付单查询任务时使用
            order.PayAccountVersion = account.Version;
            var logSb = new StringBuilder();
            //返回报文
            string responseInfo = "";
            //请求报文
            string requestInfo = "";
            do
            {
                i++;
                logSb.AppendLine($"第{i}次微信支付分免密支付调用开始,支付单号：{order.Id},订单号：{order.OrderNo}");

                responseInfo = "";
                requestInfo = "";
                //调起停车平台代扣接口
                try
                {
                    var data = PayUtil.TypeInfoUtil.GetRequestDictionary(request);
                    string Body = JsonConvert.SerializeObject(data);
                    string UnifiedOrderUrl = "https://api.mch.weixin.qq.com/v3/vehicle/transactions/parking";

                    var payResult = await PostAsync<WxPointNoSecPayResult>(x509, Body, UnifiedOrderUrl, account);

                    responseInfo = JsonConvert.SerializeObject(payResult);
                    requestInfo = Body;
                    logSb.AppendLine($"下单响应:{responseInfo}");
                    //请求及业务成功或订单已提交及订单已支付都算作成功
                    if (payResult.IsSuccess && (payResult.trade_state == "SUCCESS" || payResult.trade_state == "ACCEPTED"))
                    {
                        response.Success = true;
                        response.ErrorDesc = "";
                        response.ErrorCode = "";
                        //代扣接口返回成功则可以直接跳出
                        break;
                    }
                    //系统错误时需要重新请求一次
                    if (payResult.code == "SYSTEM_ERROR")
                        continue;
                    //其它响应作失败处理
                    response.ErrorCode = payResult.code;
                    response.ErrorDesc = payResult.message;
                    break;
                }
                catch (Exception ex)
                {
                    logSb.AppendLine($"下单异常:{ex}");
                }
            } while (i < 2);
            _log.Info(logSb.ToString());

            result.ResponseInfo = responseInfo;
            result.RequestInfo = requestInfo;
            result.UnifiedResult = response;
            return result;
        }


        /// <summary>
        /// post提交
        /// </summary>
        /// <typeparam name="TResponse"></typeparam>
        /// <param name="x509"></param>
        /// <param name="body"></param>
        /// <param name="url"></param>
        /// <param name="isNeedEncrypt"></param>
        /// <param name="platformSeriaNo"></param>
        /// <returns></returns>
        static async Task<TResponse> PostAsync<TResponse>(X509Certificate2 x509, string body, string url, WxPayAccount account, bool isNeedEncrypt = false, string platformSeriaNo = "") where TResponse : WxPointNoSecPayResultBase
        {
            using (var httpClient = new HttpClient(new WxPayPointHttpHandler(x509, account, "", isNeedEncrypt, platformSeriaNo)))
            {
                _log.Info("WxPointNoSecPay.Request:Url:{0},Body:{1}", url, body);
                var content = new StringContent(body, Encoding.UTF8, "application/json");
                var response = await httpClient.PostAsync(url, content);
                var responseData = await response.Content.ReadAsStringAsync();
                _log.Info("WxPointNoSecPay.Result:{0}", responseData);
                var result = Newtonsoft.Json.JsonConvert.DeserializeObject<TResponse>(responseData);
                return result;
            }
        }


        /// <summary>
        /// Get
        /// </summary>
        /// <typeparam name="TResponse"></typeparam>
        /// <param name="x509"></param>
        /// <param name="url"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        static async Task<TResponse> GetAsync<TResponse>(X509Certificate2 x509, string url, WxPayAccount account) where TResponse : WxPointNoSecPayResultBase
        {
            using (var httpClient = new HttpClient(new WxPayPointHttpHandler(x509, account)))
            {
                var response = await httpClient.GetAsync(url);
                var responseData = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<TResponse>(responseData);
                return result;
            }
        }

    }
}
