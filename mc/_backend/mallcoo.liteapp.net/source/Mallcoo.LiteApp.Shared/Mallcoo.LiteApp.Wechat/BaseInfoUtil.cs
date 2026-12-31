using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.WechatEnity;
using Mallcoo.LiteApp.WechatEnity.BaseInfo.Request;
using Mallcoo.LiteApp.WechatEnity.BaseInfo.Response;
using Newtonsoft.Json;

namespace Mallcoo.LiteApp.Wechat
{
    public class BaseInfoUtil
    {
        private ILitelog log;
        public BaseInfoUtil(ILitelog liteLog)
        {
            log = liteLog;
        }

        /// <summary>
        /// 获取获取帐号基本信息
        /// </summary>
        /// <returns></returns>
        /// get
        public async Task<GetAccountBasicInfoResponse> GetAccountBasicInfo(GetAccountBasicInfoRequest request)
        {
            string url = string.Format(WechatLiteUrl.GETACCOUNTBASICINFO, request.access_token);
            GetAccountBasicInfoResponse result = await NetUtil.NetGetRequest<GetAccountBasicInfoResponse>(url, log);
            return result;
        }

        /// <summary>
        /// 查询小程序用户隐私保护指引
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetPrivacySettingResponse> GetPrivacySetting(GetPrivacySettingRequest request)
        {
            string url = string.Format(WechatLiteUrl.GETPRIVACYSETTING, request.access_token);
            string postData = JsonConvert.SerializeObject(request);
            GetPrivacySettingResponse result = await NetUtil.NetPostRequest<GetPrivacySettingResponse>(url, postData, log);
            return result;
        }

        /// <summary>
        /// 配置小程序用户隐私保护指引
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SetPrivacySettingResponse> SetPrivacySetting(SetPrivacySettingRequest request)
        {
            string url = string.Format(WechatLiteUrl.SETPRIVACYSETTING, request.access_token);
            string postData = JsonConvert.SerializeObject(request);
            SetPrivacySettingResponse result = await NetUtil.NetPostRequest<SetPrivacySettingResponse>(url, postData, log);
            return result;
        }

        /// <summary>
        /// 上传小程序用户隐私保护指引
        /// </summary>
        /// <returns></returns>
        public async Task<UploadprivacyextfileResponse> Uploadprivacyextfile(UploadprivacyextfileRequest request)
        {
            string url = string.Format(WechatLiteUrl.UPLOADPRIVACYEXTFILE, request.access_token);
            using (Stream fileStream = new MemoryStream(Encoding.UTF8.GetBytes(request.privacyContent)))
            {
                //设置请求
                var multipart = new MultipartContent("form-data");
                multipart.Headers.ContentType.Parameters.ElementAt(0).Value = multipart.Headers.ContentType.Parameters.ElementAt(0).Value.Replace("\"", "");//去掉双引号，否则微信服务器提示media data missing
                var filePart = new StreamContent(fileStream);
                var contentDisposition = new ContentDispositionHeaderValue("form-data")
                {
                    Name = "\"file\"",//增加双引号，否则微信服务器提示media data missing
                    FileName = "\"" + "Customer Privacy Policy" + ".txt" + "\"",//增加双引号，否则微信服务器提示media data missing
                    FileNameStar = ""
                };
                filePart.Headers.ContentDisposition = contentDisposition;
                filePart.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");//image/jpeg
                multipart.Add(filePart);

                var result = await NetUtil.NetPostHttpContentRequest<UploadprivacyextfileResponse>(url, multipart);
                fileStream.Close();
                return result;
            }
        }
    }
}
