using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using System.Collections.Generic;
using System.Web.Mvc;

namespace Mc.Mall.MP.WebSite.Controllers
{
    /// <summary>
    /// 支付宝小程序
    /// </summary>
    public class AlipayMiniController : BaseController
    {
        [CheckPermission(PermissionList.AlipayMiniAuthList)]
        public ActionResult List(long mallID)
        {
            ViewBag.AlipayMiniAuthUrl = GetAlipayMiniAuthorizationUrl(mallID);
            return View();
        }

        private string GetAlipayMiniAuthorizationUrl(long mallID)
        {
            var stateModel = new Mc.OPService.ContractModel.Ali.AuthStateModel
            {
                MallID = mallID,
                AppType = OPService.Enum.AliAppBizType.Mini
            };
            var stateJson = Newtonsoft.Json.JsonConvert.SerializeObject(stateModel);
            var stateBase64 = StringHelper.ConvertToBase64(stateJson);

            return $"{WebConfig.AlipayMiniAuthorizationUrl}&state={stateBase64}";
        }

        [CheckPermission(PermissionList.AlipayMiniAuthList)]
        public ActionResult ListView(long mallID)
        {
            var res = Mc.OPService.Client.APIClient.GetInstance.GetAppAuthList(new OPService.ContractModel.Ali.GetAppAuthListRequest
            {
                // 支付宝小程序
                AppTypes = new List<OPService.Enum.AliAppBizType> { OPService.Enum.AliAppBizType.Mini },
                MallID = mallID
            });
            if (res.Code == OPService.Code.CodeEnum.Success && res.Data != null)
            {
                ViewBag.List = res.Data;
            }

            return View();
        }
    }
}