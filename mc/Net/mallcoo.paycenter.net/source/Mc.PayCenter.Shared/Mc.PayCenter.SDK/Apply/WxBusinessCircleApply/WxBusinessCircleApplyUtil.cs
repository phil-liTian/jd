using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Apply;
using Mc.PayCenter.SDK.Apply.WxBusinessCircleApply;
using Mc.PayCenter.SDK.WxBusinessCircleApply;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;

namespace Mc.PayCenter.SDK.Apply
{
    /// <summary>
    /// 商圈收付通进件工具类
    /// </summary>
    public class WxBusinessCircleApplyUtil
    {
        //获取支付平台证书文件
        static readonly string WxGetPlatFormCertUrl = Util.GlobalConfigContainerUtil.Instance().WxGetPlatFormCertUrl;
        //查询进件状态
        static readonly string ApplyMentStateQueryUrl = Util.GlobalConfigContainerUtil.Instance().ApplyMentStateQueryUrl;

        //图片上传api
        static readonly string MediaUploadUrl = Util.GlobalConfigContainerUtil.Instance().MediaUploadUrl;

        //申请进件地址
        static readonly string ApplymentsOrderUrl = Util.GlobalConfigContainerUtil.Instance().ApplymentsOrderUrl;


        #region 分账相关
        /// <summary>
        /// 添加分账方
        /// </summary>
        /// <param name="subMchId"></param>
        /// <param name="mchName"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<CircleApplylReceiversAddResult> ReceiversAdd(string subMchId, string mchName, WxBusinessApplyAccount account)
        {
            CircleApplyAddReceiversData request = new CircleApplyAddReceiversData()
            {
                account = subMchId,
                name = mchName,
                relation_type = "PLATFORM",
                type = "MERCHANT_ID",
                appid = account.ServiceAppId
            };
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/profitsharing/receivers/add";
            return await WxBusinessCircleApplyClient.PostAsync<CircleApplyAddReceiversData, CircleApplylReceiversAddResult>(url, request, account);
        }

        /// <summary>
        /// 删除分账接收方
        /// </summary>
        /// <param name="subMchId"></param>
        /// <param name="mchName"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<CircleApplylReceiversAddResult> ReceiversDelete(string subMchId, string mchName, WxBusinessApplyAccount account)
        {
            CircleApplyDeleteReceiversData request = new CircleApplyDeleteReceiversData()
            {
                account = subMchId,
                type = "MERCHANT_ID",
                appid = account.ServiceAppId
            };
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/profitsharing/receivers/add";
            return await WxBusinessCircleApplyClient.PostAsync<CircleApplyDeleteReceiversData, CircleApplylReceiversAddResult>(url, request, account);
        }
        #endregion

        #region 进件相关

        /// <summary>
        /// 申请进件工单
        /// </summary>
        /// <param name="applyMentInfo"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<CircleApplyMentOrderResult> CreateApplyMentOrder(ShopWxApplyMentsInfo applyMentInfo, WxBusinessApplyAccount account)
        {
            var request = new CircleApplyMentsRequestV2(applyMentInfo, account);
            return await WxBusinessCircleApplyClient.PostAsync<CircleApplyMentsRequestV2, CircleApplyMentOrderResult>(ApplymentsOrderUrl, request, account, true);
        }

        #endregion

        /// <summary>
        /// 查询进件状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<CircleApplyMentStateQueryResult> QueryApplyMentState(string outRequestNo, WxBusinessApplyAccount account)
        {
            return await WxBusinessCircleApplyClient.GetAsync<CircleApplyMentStateQueryResult>(ApplyMentStateQueryUrl, outRequestNo, account);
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
        /// <param name="imageUrl"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<CircleMediaUploadResult> WxMediaUpload(string imageUrl, WxBusinessApplyAccount account)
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
            using (var httpClient = new HttpClient(new WxBusinessCircleApplyHttpHandler(account, json)))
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
                        var result = Newtonsoft.Json.JsonConvert.DeserializeObject<CircleMediaUploadResult>(responseBody);
                        return result;
                    }
                }
            }
        }

        #region 结算信息相关

        /// <summary>
        /// 修改结算信息
        /// </summary>
        /// <param name="x509"></param>
        /// <param name="requestData"></param>
        /// <param name="account"></param>
        /// <returns></returns>

        public static async Task<CircleModifySettleMentResult> ModifySettlement(Protocol.ModifySettleMentRequest requestData, WxBusinessApplyAccount account)
        {
            var request = new CircleModifySettlementRequest(requestData, account);
            var data = PayUtil.TypeInfoUtil.GetRequestDictionary(request);
            string Body = JsonConvert.SerializeObject(data);
            string url = "https://api.mch.weixin.qq.com/v3/apply4sub/sub_merchants/" + requestData.sub_mchid + "/modify-settlement";
            var result = await WxBusinessCircleApplyClient.PostWithNoContentAsync<CircleModifySettleMentResult>(url, Body, account, true);
            return result;
        }
        /// <summary>
        /// 查询结算商户api
        /// </summary>
        /// <param name="x509"></param>
        /// <param name="sub_mchid"></param>
        /// <returns></returns>
        public static async Task<CircleQuerySettleMentResult> QuerySettlementInfo(string sub_mchid, WxBusinessApplyAccount account)
        {
            string url = "https://api.mch.weixin.qq.com/v3/apply4sub/sub_merchants/" + sub_mchid + "/settlement";
            return await WxBusinessCircleApplyClient.GetAsync<CircleQuerySettleMentResult>(url, "", account);
        }

        #endregion

    }
}
