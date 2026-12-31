using Mallcoo.AspNetCore;
using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Wechat;
using Mallcoo.LiteApp.WechatEnity;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;

namespace Mallcoo.LiteApp.API.Service
{
    [DependencyIoc(typeof(SecCheckService))]
    public class SecCheckService : BaseService
    {
        private WxMiniAppService appService = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppService>();
        private SourceCodeUtil sourceUtil = new SourceCodeUtil(null);


        public async Task CheckMsg(long mallId, string appId, string content)
        {
            CheckParamMallId(mallId);
            CheckParamContent(content);
            if (string.IsNullOrEmpty(appId))//有appid，直接用
            {
                appId = await GetAppId(mallId);//没有就取mallid的第一个appId
            }
            if (string.IsNullOrEmpty(appId))//如果appId为控，就直接返回正常
            {
                return;
            }

            var request = new WxaMsgSecCheckRequest()
            {
                access_token = await GetAndCheckMiniTokenAsync(appId),
                content = content
            };
            var result = await sourceUtil.WxaMsgSeckCheck(request);
            //只考虑审核图片明确被打回的逻辑，暂时不考虑大尺寸的图片审核
            if (result.errcode == (int)SecCheckResult.NotNormal)
            {
                throw new McException(Code.ApiReponseCode.WxSecCheckFailt, SecCheckResult.NotNormal.GetDesc());
            }
        }

        public async Task CheckImg(long mallId, string appId, string imageUrl)
        {
            CheckParamMallId(mallId);
            CheckParamImageUrl(imageUrl);
            if (string.IsNullOrEmpty(appId))//有appid，直接用
            {
                appId = await GetAppId(mallId);//没有就取mallid的第一个appId
            }
            if (string.IsNullOrEmpty(appId))//如果appId为控，就直接返回正常
            {
                return;
            }
            var CheckImg_Url_OldDomain = ConfigurationManager.AppSettings["CheckImg_Url_OldDomain"];
            var CheckImg_Url_NewDomain = ConfigurationManager.AppSettings["CheckImg_Url_NewDomain"];
            if (!string.IsNullOrEmpty(CheckImg_Url_OldDomain)) {
                imageUrl=imageUrl.Replace(CheckImg_Url_OldDomain, CheckImg_Url_NewDomain);
            }
            var fileName = Path.GetFileName(imageUrl);
            var responseBytes = await SingletonProvider<HttpClient>.Instance.GetByteArrayAsync(imageUrl);
            using (Stream fileStream = new MemoryStream(responseBytes))
            {
                //设置请求
                var multipart = new MultipartContent("form-data");
                multipart.Headers.ContentType.Parameters.ElementAt(0).Value = multipart.Headers.ContentType.Parameters.ElementAt(0).Value.Replace("\"", "");//去掉双引号，否则微信服务器提示media data missing
                var filePart = new StreamContent(fileStream);
                var contentDisposition = new ContentDispositionHeaderValue("form-data")
                {
                    Name = "\"media\"",//增加双引号，否则微信服务器提示media data missing
                    FileName = "\"" + fileName + "\"",//增加双引号，否则微信服务器提示media data missing
                    FileNameStar = ""
                };
                filePart.Headers.ContentDisposition = contentDisposition;
                filePart.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");//image/jpeg
                multipart.Add(filePart);
                await CheckImage(appId, multipart);
                fileStream.Close();
            }
        }

        private async Task CheckImage(string appId, HttpContent content)
        {
            var request = new WxaImgSecCheckRequest()
            {
                access_token = await GetAndCheckMiniTokenAsync(appId),
                content = content
            };
            var result = await sourceUtil.WxaImgSeckCheck(request);
            //只考虑审核图片明确被打回的逻辑，暂时不考虑大尺寸的图片审核
            if (result.errcode == (int)SecCheckResult.NotNormal)
            {
                throw new McException(Code.ApiReponseCode.WxSecCheckFailt, SecCheckResult.NotNormal.GetDesc());
            }
        }

        private async Task<string> GetAppId(long mallId)
        {
            var response = await appService.GetWxMiniAppList(mallId, true);
            if (response.Data.Count <= 0)
            {
                return "";
            }
            return response.Data.First().AppID;
        }

        /// <summary>
        /// 获取并验证小程序token
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <returns></returns>
        private async Task<string> GetAndCheckMiniTokenAsync(string miniAppId)
        {
            var miniToken = await GetMiniToken(miniAppId);
            if (string.IsNullOrEmpty(miniToken))
            {
                throw new McException(Code.ApiReponseCode.WxSecCheckFailt, "生成的小程序token为空");
            }
            return miniToken;
        }

        /// <summary>
        /// 验证MallId
        /// </summary>
        /// <param name="mallId"></param>
        private void CheckParamMallId(long mallId)
        {
            if (mallId == 0)
            {
                throw new McException(Code.ApiReponseCode.WxSecCheckFailt, "参数MallId不能为空");
            }
        }


        /// <summary>
        /// 验证文本内容
        /// </summary>
        /// <param name="content"></param>
        private void CheckParamContent(string content)
        {
            if (string.IsNullOrEmpty(content))
            {
                throw new McException(Code.ApiReponseCode.WxSecCheckFailt, "参数Content不能为空");
            }
        }

        /// <summary>
        /// 验证图片Url
        /// </summary>
        /// <param name="imageUrl"></param>
        private void CheckParamImageUrl(string imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl))
            {
                throw new McException(Code.ApiReponseCode.WxSecCheckFailt, "参数imageUrl不能为空");
            }
        }

    }
}
