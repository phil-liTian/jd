using Mc.Coupon.Weixin.API.Repository.WxCoupon;
using Mc.Coupon.Weixin.ContractModel.V1;
using Mc.Coupon.Weixin.ContractModel.V1.Coupon;
using Mc.Coupon.Weixin.Util;
using MongoDB.Repository;
using Newtonsoft.Json;
using Polly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Service.V1
{
    public class CouponService
    {
        /// <summary>
        /// 接口日志仓储
        /// </summary>
        private WxApiLogRepoAsync logRepo => RepositoryContainer.Resolve<WxApiLogRepoAsync>();

        /// <summary>
        /// 发放微信代金券(单张发券)
        /// </summary>
        /// <param name="appId">商场微信商户appid</param>
        /// <param name="x509">商场服务证书</param>
        /// <param name="openId">用户微信id</param>
        /// <param name="stockId">发放批次</param>
        /// <param name="serverMchid">服务商商户号</param>
        /// <param name="outRequestNo">发放流水号</param>
        /// <param name="MallID">商场ID</param>
        /// <param name="userId">猫酷用户ID</param>
        /// <returns></returns>
        public async Task<SendCouponResponse> SendCouponAsync(WxCertConfig certConfig, string openId, string stockId, string serverMchid, string outRequestNo, long MallID, long userId)
        {
            var request = new
            {
                appid = certConfig.AppId,
                stock_id = stockId,
                stock_creator_mchid = serverMchid,
                out_request_no = outRequestNo
            };
            var url = WxApiUrls.SendCouponApi.Replace("{openid}", openId);
            var jsonRequest = JsonConvert.SerializeObject(request);

            using (var httpClient = new HttpClient(new WeixinHttpHandler(certConfig.X509, certConfig.MchId)))
            {
                #region 记录请求日志
                var log = await logRepo.RequestLog(url, "Post", jsonRequest, "微信发券", Enum.WxCoupon.WxApiType.SendCouponApi, mallId: MallID, userId: userId, stockId: stockId, openId: openId);
                var retrylog = new List<object>();
                #endregion

                try
                {
                    var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
                    var response = await Policy.Handle<HttpRequestException>()
                        .Or<WebException>()
                        .Or<System.Net.Sockets.SocketException>()
                        .RetryAsync(3, (ex, count) =>
                        {
                            retrylog.Add(new { count, message = ex.Message });
                        })
                        .ExecuteAsync(() => httpClient.PostAsync(url, content));
                    log.RetryMessage = JsonConvert.SerializeObject(retrylog);
                    #region 记录响应日志
                    await logRepo.ResponseLog(log, response);
                    #endregion

                    var result = await response.Content.ReadAsAsync<SendCouponResponse>();

                    if (result != null)
                        result.StatusCode = response.StatusCode;

                    return result;
                }
                catch (Exception ex)
                {
                    log.RetryMessage = JsonConvert.SerializeObject(retrylog);
                    #region 记录报错日志
                    await logRepo.ErrorLog(log, ex);
                    #endregion

                    return new SendCouponResponse
                    {
                        code = "0",
                        message = "微信发券接口异常"
                    };
                }
            }
        }

        public async Task<CouponEntity> GetCouponDetailAsync(WxCertConfig certConfig, long mallId, long userId, string couponId, string openId)
        {
            var url = WxApiUrls.GetCouponDetailApi.Replace("{openid}", openId).Replace("{coupon_id}", couponId);
            url += "?appid=" + certConfig.AppId;
            #region 记录请求日志
            var log = await logRepo.RequestLog(url, "Get", string.Empty, "查询券明细", Enum.WxCoupon.WxApiType.GetCouponDetailApi, mallId: mallId, couponId: couponId, userId: userId, openId: openId);
            var retrylog = new List<object>();
            #endregion

            try
            {
                using (var httpClient = new HttpClient(new WeixinHttpHandler(certConfig.X509, certConfig.MchId)))
                {
                    var response = await Policy
                        .Handle<HttpRequestException>()
                        .Or<WebException>()
                        .Or<System.Net.Sockets.SocketException>()
                        //注意Retry有同步和异步，错误使用会报异常
                        .RetryAsync(3, (ex, count) =>
                        {
                            retrylog.Add(new { count, message = ex.Message });
                        })
                        .ExecuteAsync(() => httpClient.GetAsync(url));
                    log.RetryMessage = JsonConvert.SerializeObject(retrylog);
                    var result = await response.Content.ReadAsAsync<CouponEntity>();
                    #region 记录响应日志
                    await logRepo.ResponseLog(log, response);
                    #endregion

                    return result;
                }
            }
            catch (Exception ex)
            {
                log.RetryMessage = JsonConvert.SerializeObject(retrylog);
                await logRepo.ErrorLog(log, ex);
                return null;
            }

        }
        /// <summary>
        /// 设置微信回调通知
        /// </summary>
        /// <param name="certConfig">服务商证书配置</param>
        /// <param name="notifyUrl">微信回调地址</param>
        /// <returns></returns>
        public async Task SetNotifyUrl(WxCertConfig certConfig, string notifyUrl)
        {
            var url = WxApiUrls.SetNotifyUrl;
            using (var httpClient = new HttpClient(new WeixinHttpHandler(certConfig.X509, certConfig.MchId)))
            {
                var request = new
                {
                    mchid = certConfig.MchId,
                    notify_url = notifyUrl
                };
                var jsonRequest = JsonConvert.SerializeObject(request);
                var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                #region 记录请求日志
                var log = await logRepo.RequestLog(url, "POST", jsonRequest, "设置消息通知", Enum.WxCoupon.WxApiType.SetNotifyUrl);
                #endregion

                var response = await httpClient.PostAsync(url, content);
                var result = await response.Content.ReadAsStringAsync();
                #region 记录响应日志
                await logRepo.ResponseLog(log, response);
                #endregion
            }
        }
    }
}
