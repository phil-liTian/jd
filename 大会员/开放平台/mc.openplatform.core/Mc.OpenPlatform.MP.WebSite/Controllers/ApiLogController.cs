using Mc.OpenPlatform.MP.Service;
using Mc.OpenPlatform.MP.WebSite.Core;
using Mc.OpenPlatform.MP.WebSite.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Mc.OpenPlatform.Entity;

namespace Mc.OpenPlatform.MP.WebSite.Controllers
{
    public class ApiLogController : BaseController
    {
        protected static APILogService logService = RepositoryContainer.Resolve<APILogService>();

        /// <summary>
        /// 日志列表页面
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.op_ApiLog)]
        public ActionResult List()
        {
            return View();
        }
        /// <summary>
        /// 日志列表页面
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.op_ApiLog)]
        public async Task<ActionResult> ListView(string startTime, string endTime, string apiName, string appID, string publicKey, string sign, string traceId, string context, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            try
            {
                var turpItem = await logService.GetListEsAsync(startTime, endTime, apiName, appID, publicKey, sign, traceId, context, pageIndex, pageSize);
                ViewBag.List = turpItem.Item1;
                ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, turpItem.Item2, jsFunc + "({0})");
            }
            catch(Exception ex)
            {

            } 
            return View();
        }
    }
}