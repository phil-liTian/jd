using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Entity.PlatformAccountConfig;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK.WxBusinessPay.Request;
using Mc.PayCenter.SDK.WxBusinessPay.Response;
using Mc.PayCenter.Util;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Mc.PayCenter.SDK.WxBusinessPay
{
    public class WxBusinessPayUtil
    {
        //获取支付平台证书文件
        static readonly string WxGetPlatFormCertUrl = Util.GlobalConfigContainerUtil.Instance().WxGetPlatFormCertUrl;
        //查询进件状态
        static readonly string ApplyMentStateQueryUrl = Util.GlobalConfigContainerUtil.Instance().ApplyMentStateQueryUrl;

        //图片上传api
        static readonly string MediaUploadUrl = Util.GlobalConfigContainerUtil.Instance().MediaUploadUrl;

        //申请进件地址
        static readonly string ApplymentsOrderUrl = Util.GlobalConfigContainerUtil.Instance().ApplymentsOrderUrl;

        //修改结算账号
        static readonly string ModifySettleMentUrl = Util.GlobalConfigContainerUtil.Instance().ModifySettleMentUrl;
        //结算信息占位符
        static readonly string SettleMentPlaceHolder = "sub_mchid";

        //查询结算信息
        static readonly string QuerySettleMentUrl = Util.GlobalConfigContainerUtil.Instance().QuerySettleMentUrl;

        //日志
        protected static Log _log = new Log("WxBusinessPayUtil");

        /// <summary>
        /// 申请进件工单
        /// </summary>
        /// <param name="x509"></param>
        /// <param name="applyMentInfo"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<WxApplyMentOrderResponse> CreateApplyMentOrder(X509Certificate2 x509, ShopApplyMentsInfo applyMentInfo, PlatformAccount account)
        {
            var request = new WxApplyMentsRequestV2(applyMentInfo, account);
            string Body = JsonConvert.SerializeObject(request);
            var result = await PostAsync<WxApplyMentOrderResponse>(x509, Body, ApplymentsOrderUrl, true, account.IsUsePayPub, account.IsUsePayPub ? account.PlatformPayPubKeyId : account.PayPlatformCertSerialNo);
            return result;
        }



        /// <summary>
        /// 通过webClient获取图片的字节
        /// </summary>
        /// <param name="url">要下载的url</param>
        /// <param name="protocol"></param>
        /// <returns></returns>
        private static byte[] GetImgBytes(string url)
        {
            byte[] bytes = null;
            try
            {
                if (url.Substring(0, 5).ToLower() == "https")
                {
                    // 解决WebClient不能通过https下载内容问题
                    System.Net.ServicePointManager.ServerCertificateValidationCallback +=
                        delegate (object sender, System.Security.Cryptography.X509Certificates.X509Certificate certificate,
                                 System.Security.Cryptography.X509Certificates.X509Chain chain,
                                 System.Net.Security.SslPolicyErrors sslPolicyErrors)
                        {
                            return true;
                        };
                }
                WebClient client = new WebClient();
                bytes = client.DownloadData(url);
                return bytes;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 图片上传
        /// </summary>
        /// <param name="x509"></param>
        /// <param name="imageUrl"></param>
        /// <returns></returns>
        public static async Task<WxMediaUploadResponse> WxMediaUpload(X509Certificate2 x509, string imageUrl, PlatformAccount account)
        {
            //文件名
            string fileName = System.IO.Path.GetFileName(imageUrl);
            //随机字符串
            string boundary = DateTime.Now.Ticks.ToString("x");
            //图片二进制
            byte[] bmpBytes;
            //图片sha256值
            string imgSha256 = "";
            bmpBytes = GetImgBytes(imageUrl);
            if (bmpBytes == null)
            {
                return null;
            }
            //获取图片文件的文件摘要
            SHA256 sha256 = new SHA256Managed();
            var bmpResult = sha256.ComputeHash(bmpBytes);
            StringBuilder sb = new StringBuilder();
            foreach (var b in bmpResult)
            {
                sb.Append(b.ToString("x2"));
            }
            imgSha256 = sb.ToString();

            //待加签值
            var json = "{\"filename\":\"" + fileName + "\",\"sha256\":\"" + imgSha256 + "\"}";
            var byteArrayContent = new ByteArrayContent(bmpBytes);
            using (var httpClient = new HttpClient(new WxBusinessHttpHandler(x509, json, false, account.IsUsePayPub, account.IsUsePayPub ? account.PlatformPayPubKeyId : account.PayPlatformCertSerialNo)))
            {
                using (var requestContent = new MultipartFormDataContent(boundary))
                {
                    requestContent.Headers.ContentType = MediaTypeHeaderValue.Parse("multipart/form-data"); //这里必须添加
                    requestContent.Add(new StringContent(json, Encoding.UTF8, "application/json"), "\"meta\""); //这里主要必须要双引号
                    byteArrayContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpg");
                    requestContent.Add(byteArrayContent, "\"file\"", "\"" + fileName + "\"");  //这里主要必须要双引号
                    using (var response = await httpClient.PostAsync(MediaUploadUrl, requestContent)) //上传
                    using (var responseContent = response.Content)
                    {
                        string responseBody = await responseContent.ReadAsStringAsync(); //这里就可以拿到图片id了
                        var result = Newtonsoft.Json.JsonConvert.DeserializeObject<WxMediaUploadResponse>(responseBody);
                        return result;
                    }
                }
            }
        }

        /// <summary>
        /// 查询进件状态
        /// </summary>
        /// <param name="x509"></param>
        /// <param name="outRequestNo"></param>
        /// <returns></returns>
        public static async Task<ApplyMentStateQueryResponse> QueryApplyState(X509Certificate2 x509, string outRequestNo, PlatformAccount account)
        {
            var result = await GetAsync<ApplyMentStateQueryResponse>(x509, ApplyMentStateQueryUrl, account.IsUsePayPub, account.IsUsePayPub ? account.PlatformPayPubKeyId : account.PayPlatformCertSerialNo, outRequestNo);
            return result;
        }
        /// <summary>
        /// 获取支付平台证书列表
        /// </summary>
        /// <param name="x509"></param>
        /// <returns></returns>
        public static async Task<GetPayPlatformCertListResponse> GetPayPlatformCertList(X509Certificate2 x509)
        {
            using (var httpClient = new HttpClient(new WxBusinessHttpHandler(x509)))
            {
                var response = await GetAsync<GetPayPlatformCertListResponse>(x509, WxGetPlatFormCertUrl);
                return response;
            }
        }

        /// <summary>
        /// 修改结算信息
        /// </summary>
        /// <param name="x509"></param>
        /// <param name="requestData"></param>
        /// <param name="account"></param>
        /// <returns></returns>

        public static async Task<WxModifySettleMentResponse> ModifySettlement(X509Certificate2 x509, Protocol.ModifySettleMentRequest requestData, PlatformAccount account)
        {
            var request = new WxModifySettlementRequest(requestData, account);
            var data = PayUtil.TypeInfoUtil.GetRequestDictionary(request);
            string Body = JsonConvert.SerializeObject(data);
            string url = WxBusinessBuilder.NormalizeExtJson(ModifySettleMentUrl, SettleMentPlaceHolder, requestData.sub_mchid);
            var result = await PostAsync<WxModifySettleMentResponse>(x509, Body, url, true, account.IsUsePayPub, account.IsUsePayPub ? account.PlatformPayPubKeyId : account.PayPlatformCertSerialNo);
            return result;
        }

        /// <summary>
        /// Get
        /// </summary>
        /// <typeparam name="TResponse"></typeparam>
        /// <param name="x509"></param>
        /// <param name="url"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        static async Task<TResponse> GetAsync<TResponse>(X509Certificate2 x509, string url, bool isUsePayPub = false, string platformSeriaNo = "", string request = "") where TResponse : WxBusinessResponseBase
        {
            using (var httpClient = new HttpClient(new WxBusinessHttpHandler(x509, "", false, isUsePayPub, platformSeriaNo)))
            {
                string requestUrl = url;

                if (!string.IsNullOrEmpty(request))
                {
                    requestUrl = requestUrl + request;
                }
                var response = await httpClient.GetAsync(requestUrl);
                var responseData = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<TResponse>(responseData);
                return result;
            }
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
        static async Task<TResponse> PostAsync<TResponse>(X509Certificate2 x509, string body, string url, bool isNeedEncrypt = false, bool isUsePayPub = false, string platformSeriaNo = "") where TResponse : WxBusinessResponseBase
        {

            _log.Info("电商收付通相关.PostAsync原始参数:{0}{1}", url, body);
            using (var httpClient = new HttpClient(new WxBusinessHttpHandler(x509, "", isNeedEncrypt, isUsePayPub, platformSeriaNo)))
            {
                var content = new StringContent(body, Encoding.UTF8, "application/json");
                var response = await httpClient.PostAsync(url, content);
                var responseData = await response.Content.ReadAsStringAsync();
                _log.Info("电商收付通相关.PostAsync返回结果:{0}", responseData);
                var result = Newtonsoft.Json.JsonConvert.DeserializeObject<TResponse>(responseData);
                return result;
            }
        }


        /// <summary>
        /// post提交无返回结果
        /// </summary>
        /// <typeparam name="TResponse"></typeparam>
        /// <param name="x509"></param>
        /// <param name="body"></param>
        /// <param name="url"></param>
        /// <param name="isNeedEncrypt"></param>
        /// <param name="platformSeriaNo"></param>
        /// <returns></returns>
        static async Task<TResponse> PostWithNoContentAsync<TResponse>(X509Certificate2 x509, string body, string url, bool isNeedEncrypt = false, bool IsUsePayPub = false, string platformSeriaNo = "") where TResponse : WxBusinessResponseBase
        {
            using (var httpClient = new HttpClient(new WxBusinessHttpHandler(x509, "", isNeedEncrypt, IsUsePayPub,platformSeriaNo)))
            {
                var content = new StringContent(body, Encoding.UTF8, "application/json");
                var response = await httpClient.PostAsync(url, content);
                var responseData = await response.Content.ReadAsStringAsync();

                if (response.StatusCode == HttpStatusCode.NoContent && string.IsNullOrEmpty(responseData))
                {
                    return null;
                }
                else
                {
                    var result = Newtonsoft.Json.JsonConvert.DeserializeObject<TResponse>(responseData);
                    return result;
                }
            }
        }


        /// <summary>
        /// 修改结算信息Job执行方法（仅执行一次）
        /// </summary>
        /// <param name="x509"></param>
        /// <param name="requestData"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<Tuple<WxModifySettleMentResponse, string, string>> ModifySettlementWithJob(X509Certificate2 x509, Protocol.ModifySettleMentRequest requestData, PlatformAccount account)
        {
            var request = new WxModifySettlementRequest(requestData, account);
            var data = PayUtil.TypeInfoUtil.GetRequestDictionary(request);
            string Body = JsonConvert.SerializeObject(data);
            string wxSettleMentUrl = "https://api.mch.weixin.qq.com/v3/apply4sub/sub_merchants/{sub_mchid}/modify-settlement";
            string url = WxBusinessBuilder.NormalizeExtJson(wxSettleMentUrl, SettleMentPlaceHolder, requestData.sub_mchid);
            var result = await ExecuteStringAsync(x509, Body, url, true, account.IsUsePayPub, account.IsUsePayPub ? account.PlatformPayPubKeyId : account.PayPlatformCertSerialNo);
            if (string.IsNullOrEmpty(result))
            {
                return new Tuple<WxModifySettleMentResponse, string, string>(null, Body, result);
            }
            else
            {
                var response = Newtonsoft.Json.JsonConvert.DeserializeObject<WxModifySettleMentResponse>(result);
                return new Tuple<WxModifySettleMentResponse, string, string>(response, Body, result);
            }
        }

        /// <summary>
        /// 执行获取字符串结果
        /// </summary>
        /// <param name="x509"></param>
        /// <param name="body"></param>
        /// <param name="url"></param>
        /// <param name="isNeedEncrypt"></param>
        /// <param name="platformSeriaNo"></param>
        /// <returns></returns>
        static async Task<string> ExecuteStringAsync(X509Certificate2 x509, string body, string url, bool isNeedEncrypt = false, bool IsUsePayPub = false, string platformSeriaNo = "")
        {
            _log.Info("WxBusinessPayUtil.ExecuteStringAsync:Url地址{0},{1}", url, body);
            using (var httpClient = new HttpClient(new WxBusinessHttpHandler(x509, "", isNeedEncrypt, IsUsePayPub, platformSeriaNo)))
            {
                var content = new StringContent(body, Encoding.UTF8, "application/json");
                var response = await httpClient.PostAsync(url, content);
                var responseData = await response.Content.ReadAsStringAsync();
                if (response.StatusCode == HttpStatusCode.NoContent && string.IsNullOrEmpty(responseData))
                {
                    _log.Info("执行结果为Null，成功");
                    return null;
                }
                else
                {
                    _log.Info("{0}", responseData);
                    return responseData;
                }
            }
        }


        /// <summary>
        /// 查询结算商户api
        /// </summary>
        /// <param name="x509"></param>
        /// <param name="sub_mchid"></param>
        /// <returns></returns>
        public static async Task<ApplyMentQuerySettlementResponse> QuerySettlementInfo(X509Certificate2 x509, string sub_mchid, PlatformAccount account)
        {

            string url = WxBusinessBuilder.NormalizeExtJson(QuerySettleMentUrl, SettleMentPlaceHolder, sub_mchid);
            var result = await GetAsync<ApplyMentQuerySettlementResponse>(x509, url, account.IsUsePayPub, account.IsUsePayPub ? account.PlatformPayPubKeyId : account.PayPlatformCertSerialNo);
            return result;
        }

        /// <summary>
        /// 微信商圈积分同步
        /// </summary>
        /// <param name="x509"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<SyncPointsResponse> SyncWxPoints(X509Certificate2 x509, PointsSyncRequest requestData, ServiceAccount account)
        {
            SyncPointsResponse result = new SyncPointsResponse();
            WxPointsSyncRequest request = new WxPointsSyncRequest
            {
                transaction_id = requestData.TransactionId,
                appid = requestData.appId,
                sub_mchid = requestData.MchId,
                earn_points = requestData.EarnPoints,
                increased_points = requestData.IncreasedPoints,
                points_update_time = requestData.PointsUpdateTime,
                openid = requestData.OpenId,
                no_points_remarks = requestData.NoPointsRemarks
            };

            var data = PayUtil.TypeInfoUtil.GetRequestDictionary(request);
            string Body = JsonConvert.SerializeObject(data);
            string pointsSyncUrl = "https://api.mch.weixin.qq.com/v3/businesscircle/points/notify";
            //执行接口
            var response = await ExecuteStringAsync(x509, Body, pointsSyncUrl, false, account.IsUsePayPub, account.IsUsePayPub ? account.PlatformPayPubKeyId : "");
            if (string.IsNullOrEmpty(response))
            {
                result.code = "";
                result.message = "成功";
            }
            else//异常
            {
                result = Newtonsoft.Json.JsonConvert.DeserializeObject<SyncPointsResponse>(response);
            }
            return result;
        }
    }
}
