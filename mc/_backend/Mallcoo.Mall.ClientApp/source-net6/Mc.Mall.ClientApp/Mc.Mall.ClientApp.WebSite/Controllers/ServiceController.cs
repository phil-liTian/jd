using Mc.MessageCenter.Protocol.Std;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;
using System.Text;
using System.Text.Encodings.Web;
using System.Web;

namespace Mc.Mall.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 服务类
    /// </summary>
    [Raven.AspNetCore.WebApiExtensions.Tracing.NonTracing]
    public class ServiceController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public ServiceController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        #region 生成二维码
        /// <summary>
        /// 生成二维码
        /// </summary>
        /// <param name="code">带生成内容</param>
        /// <param name="w">生成图片的宽度</param>
        /// <param name="h">生成图片的高度</param>
        /// <param name="l">生成图片质量</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FileContentResult> CreateQrCode(string code, int w, int h, int l = 4)
        {
            string url = $"qrcode/createqrcode?code={HttpUtility.UrlEncode(code)}&w={w}&h={h}&l={l}";
            var res = await _httpClientFactory.CreateClient("CommonService").GetAsync(url);
            var content = await res.Content.ReadAsByteArrayAsync();

            return new FileContentResult(content, MediaTypeHeaderValue.Parse("image/png"));

        }
        /// <summary>
        /// 生成彩色二维码
        /// </summary>
        /// <param name="code">带生成内容</param>
        /// <param name="w">生成图片的宽度</param>
        /// <param name="h">生成图片的高度</param>
        /// <param name="l">生成图片质量</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FileContentResult> CreateColorQrCode(string code, int w, int h, int l = 4,string foreColor= "#000000", string backColor= "#FFFFFF")
        {
            string url = $"qrcode/createqrcode?code={HttpUtility.UrlEncode(code)}&w={w}&h={h}&l={l}&foreColor={HttpUtility.UrlEncode(foreColor)}&backColor={HttpUtility.UrlEncode(backColor)}";
            var res = await _httpClientFactory.CreateClient("CommonService").GetAsync(url);
            var content = await res.Content.ReadAsByteArrayAsync();

            return new FileContentResult(content, MediaTypeHeaderValue.Parse("image/png"));

        }
        #endregion

        #region 生成条形码

        /// <summary>
        /// 生成条形码
        /// </summary>
        /// <param name="str">带生成内容</param>
        /// <param name="w">生成图片的宽度</param>
        /// <param name="h">生成图片的高度</param>
        /// <returns></returns>
        [HttpGet]
        public  async Task<FileContentResult> CreateBarCode(string code, int w, int h)
        {
            string url = $"qrcode/CreateBarCode?code={HttpUtility.UrlEncode(code)}&w={w}&h={h}";
            var res = await _httpClientFactory.CreateClient("CommonService").GetAsync(url);
            var content = await res.Content.ReadAsByteArrayAsync();

            return new FileContentResult(content, MediaTypeHeaderValue.Parse("image/png"));
        }

        #endregion

        //protected override void OnActionExecuted(ActionExecutedContext filterContext)
        //{
        //    if (Request.UrlReferrer != null && !string.IsNullOrWhiteSpace(Request.UrlReferrer.Host) && Request.UrlReferrer.Host.EndsWith("mallcoo.cn", StringComparison.InvariantCultureIgnoreCase))
        //    {
        //        Response.Headers.Add("Access-Control-Allow-Origin", "http://" + Request.UrlReferrer.Host);
        //    }
        //    base.OnActionExecuted(filterContext);
        //}
    }
}