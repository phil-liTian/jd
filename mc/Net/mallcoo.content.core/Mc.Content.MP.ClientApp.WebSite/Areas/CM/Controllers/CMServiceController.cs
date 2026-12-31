using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Mc.Content.Enum.CM;
using Mc.Content.MP.Business.CM;
using Mc.Content.MP.WebSite.Controllers;
using Mc.Content.MP.WebSite.Filters;
using Mc.Content.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Content.MP.WebSite.Areas.CM.Controllers
{
    [Area("CM")]
    public class CMServiceController : BaseController
    {
        // GET: CM/CMService
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult List()
        {
            return View();
        }

        [CheckPermission(PermissionList.CMServiceList)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCCustomermanager")]
        public async Task<ActionResult> ListView(long mallID, string jsFunc, long? CmsUserID, string Mobile, long? UserID, long? MallCardNo, ServiceStatus? Status,
            DateTime? StartTime, DateTime? EndTime, int pageIndex = 1, int pageSize = 10)
        {
            var list = await CMServiceBusiness.GetListAsync(Identity.CMSUser.ID, mallID, CmsUserID, Mobile, UserID, MallCardNo, Status, StartTime, EndTime, pageIndex, pageSize);
            var count = await CMServiceBusiness.GetCountAsync(Identity.CMSUser.ID, mallID, CmsUserID, Mobile, UserID, MallCardNo, Status, StartTime, EndTime);
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.CMServiceList = list;
            return View(list);
        }

        /// <summary>
        /// 获取变更记录列表
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetChangeRecordList(long id,long mallID)
        {
            var code = 1;
            var mes = "";
            var result = await CMChangeRecordBusiness.GetListAsync(id, mallID);
            return Json(new { result = result, Code = code, Message = mes });

        }
    }
}