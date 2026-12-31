using Mc.OpenPlatform.MP.Service;
using Mc.OpenPlatform.MP.WebSite.Core;
using Mc.OpenPlatform.MP.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.WebSite.Controllers
{
    /// <summary>
    /// 开放平台接口调用量
    /// </summary>
    public class OpenAPICallStatController : BaseController
    {
        /// <summary>
        /// 调用量页面
        /// </summary>
        [CheckPermission(PermissionList.op_ApiLog)]
        public ActionResult List()
        {
            return View();
        }

        /// <summary>
        /// 调用量列表
        /// </summary>
        [CheckPermission(PermissionList.op_ApiLog)]
        public async Task<ActionResult> ListView(string startTime, string endTime, string apiName, string appID, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var page = await new OpenAPICallStatService().GetPageAsync(startTime, endTime, appID, apiName, pageIndex, pageSize);
            ViewBag.List = page.List;
            ViewBag.CallCount = page.CallCount;
            ViewBag.LastSealedHour = page.LastSealedHour;
            ViewBag.RangeText = page.RangeText;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, page.RecordCount, jsFunc + "({0})");
            return View();
        }
    }
}
