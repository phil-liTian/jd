using Mc.Park.MP.WebSite.Model.BIService;
using Newtonsoft.Json;
using Raven.Rpc.HttpProtocol;
using System.Text;

namespace Mc.Park.MP.WebSite.Util
{
    public class BIServiceUtil
    {
        /// <summary>
        /// 私有化BI
        /// </summary>
        private HttpClient _splbiHttpClient;

        public BIServiceUtil()
        {
            #region 私有化BI客户端配置
            _splbiHttpClient = new HttpClient();
            //超时时间180s
            _splbiHttpClient.Timeout = new TimeSpan(0, 3, 0);
            _splbiHttpClient.DefaultRequestHeaders.Clear();
            #endregion

        }

        /// <summary>
        /// 序列化设置
        /// </summary>
        protected static readonly JsonSerializerSettings settings = new JsonSerializerSettings()
        {
            NullValueHandling = NullValueHandling.Ignore
        };

        /// <summary>
        /// 私有化BI2.0-获取用户标签列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SPLBIProjectGetUserTagsByMemberIDRsponseV2> SPLBIProjectGetUserTagsByMemberIDV2(SPLBIProjectGetUserTagsByMemberIDRequestV2 request)
        {

            var otherDic = JsonConvert.DeserializeObject<Dictionary<string, object>>(request.OtherData, settings);
            var secret = otherDic != null ? otherDic["Secret"].ToString() : null;
            var iv = otherDic != null ? otherDic["IV"].ToString() : null;
            var appId = otherDic != null ? otherDic["AppId"].ToString() : null;

            var dataDic = new Dictionary<string, long> { { "project_id", request.projectId }, { "member_id", long.Parse(request.memberId) } };
            var url = request.Url + request.biAction;//https://middleware.spl-bi.com/api/Query/GetUserTags

            var requestJson = JsonConvert.SerializeObject(dataDic);
            #region 加密
            var body = BIHelper.AESEncrypt(requestJson, secret, iv);
            #endregion

            #region 签名
            var sign = BIHelper.GetMd5Hash(body + "&" + secret);
            #endregion

            var requestContent = new StringContent(body, encoding: Encoding.UTF8, MediaType.json);
            requestContent.Headers.Clear();
            requestContent.Headers.Add("content-type", "application/json; charset=utf-8");
            requestContent.Headers.Add("appId", appId);
            requestContent.Headers.Add("sign", sign);
            var response = await _splbiHttpClient.PostAsync(url, requestContent);

            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                try
                {
                    return JsonConvert.DeserializeObject<SPLBIProjectGetUserTagsByMemberIDRsponseV2>(responseJson, settings);
                }
                catch (Exception ex)
                {
                    return null;
                }
            }
            else
            {
                //var res = System.Activator.CreateInstance<TResponse>();
                //res.code = -1;
                //res.msg = $"code:{(int)response.StatusCode}";
                //return res;
                return null;
            }

        }

        /// <summary>
        /// 私有化BI2.0 获取当前项目标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SPLBIProjectGetMallTagsRsponseV2> SPLBIProjectGetMallTagsV2(SPLBIProjectGetUserTagsByMemberIDRequestV2 request)
        {

            var otherDic = JsonConvert.DeserializeObject<Dictionary<string, object>>(request.OtherData, settings);
            var secret = otherDic != null ? otherDic["Secret"].ToString() : null;
            var iv = otherDic != null ? otherDic["IV"].ToString() : null;
            var appId = otherDic != null ? otherDic["AppId"].ToString() : null;

            var dataDic = new Dictionary<string, long> { { "project_id", request.projectId } };
            var url = request.Url + request.biAction;

            var requestJson = JsonConvert.SerializeObject(dataDic);
            #region 加密
            var body = BIHelper.AESEncrypt(requestJson, secret, iv);
            #endregion

            #region 签名
            var sign = BIHelper.GetMd5Hash(body + "&" + secret);
            #endregion

            var requestContent = new StringContent(body, encoding: Encoding.UTF8, MediaType.json);
            requestContent.Headers.Clear();
            requestContent.Headers.Add("content-type", "application/json; charset=utf-8");
            requestContent.Headers.Add("appId", appId);
            requestContent.Headers.Add("sign", sign);
            var response = await _splbiHttpClient.PostAsync(url, requestContent);

            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<SPLBIProjectGetMallTagsRsponseV2>(responseJson, settings);
            }
            else
            {
                //var res = System.Activator.CreateInstance<TResponse>();
                //res.code = -1;
                //res.msg = $"code:{(int)response.StatusCode}";
                //return res;
                return null;
            }

        }

    }
}
