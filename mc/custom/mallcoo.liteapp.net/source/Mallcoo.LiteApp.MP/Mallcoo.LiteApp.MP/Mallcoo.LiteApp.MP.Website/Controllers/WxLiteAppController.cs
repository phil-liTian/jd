using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Core;
using Mallcoo.LiteApp.MP.Filters;
using Mallcoo.LiteApp.MP.Models;
using Mallcoo.LiteApp.Service;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Mallcoo.LiteApp.MP.Controllers
{
    public class WxLiteAppController : BaseController
    {
        #region init

        private WxMiniAppService miniappService = new WxMiniAppService();

        #endregion

        /// <summary>
        /// 小程序列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(LiteAppPermissionList.LiteAppList)]
        public ActionResult List()
        {
            return View();
        }

        /// <summary>
        /// 转换微信的数据流
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FileStreamResult> QrCode(QrCodeRequest request)
        {
            ResponseModel<QrCodeModel> result = new ResponseModel<QrCodeModel>();
            var param = new Mc.OPService.ContractModel.AccessTokenRequest()
            {
                MallID = request.MallID,
                appID = request.AppID
            };
            var response = await TokenUtils.GetAppAccessToken(param);
            if (response.Code != Mc.OPService.Code.CodeEnum.Success)
            {
                //todo 异常处理
            }
            string url = miniappService.GetQrCode(response.Data);
            WebRequest webRequest = WebRequest.Create(url);
            WebResponse webResponse = webRequest.GetResponse();
            Stream responseStream = webResponse.GetResponseStream();
            return File(responseStream, "image/jpeg");
        }

        /// 新增小程序
        /// </summary>
        /// <returns></returns>
        [CheckPermission(LiteAppPermissionList.LiteAppEdit)]
        public ActionResult Add(long miniAppId = 0)
        {
            return View(miniAppId);
        }
    }
}