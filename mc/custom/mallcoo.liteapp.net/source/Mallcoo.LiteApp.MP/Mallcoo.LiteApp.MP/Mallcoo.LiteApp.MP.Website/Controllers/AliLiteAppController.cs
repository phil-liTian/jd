using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Filters;
using Mallcoo.LiteApp.MP.Models;
using Mallcoo.LiteApp.Service;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Mallcoo.LiteApp.MP.Controllers
{
    /// <summary>
    /// 支付宝controller
    /// </summary>
    public class AliLiteAppController : BaseController
    {
        private AliMiniAppService miniAppService = new AliMiniAppService();

        /// <summary>
        /// 小程序列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(LiteAppPermissionList.LiteAppList)]
        public ActionResult List()
        {
            return View();
        }

        /// 新增小程序
        /// </summary>
        /// <returns></returns>
        [CheckPermission(LiteAppPermissionList.LiteAppEdit)]
        public ActionResult Add(long miniAppId = 0)
        {
            return View(miniAppId);
        }

        /// <summary>
        /// 转换微信的数据流
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FileStreamResult> QrCode(long miniAppId)
        {
            ResponseModel<QrCodeModel> result = new ResponseModel<QrCodeModel>();
            var miniApp = await miniAppService.GetAliMiniApp(miniAppId);
            WebRequest webRequest = WebRequest.Create(miniApp.ExpQrUrl);
            WebResponse webResponse = webRequest.GetResponse();
            Stream responseStream = webResponse.GetResponseStream();
            return File(responseStream, "image/jpeg");
        }
    }
}