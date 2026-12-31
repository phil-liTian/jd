using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.MG.ClientApp.WebSite.Controllers;
using Mc.Content.MG.ClientApp.WebSite.Filters;
using Mc.Content.MG.ClientApp.WebSite.Util;

namespace Mc.Content.MG.ClientApp.WebSite.Areas.CM.Controllers
{
    [Area("CM")]
    public class MessageController : BaseController
    {
        // GET: CM/Manager
        /// <summary>
        /// 客户留言列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMMessageList)]
        public ActionResult List(long mallID)
        {
            ViewBag.mallID = mallID;
            return View();
        }

        /// <summary>
        /// 留言列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="isComplete"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<JsonResult> GetCMMessageList(long mallID, int pageIndex = 1, int pageSize = 10)
        {
            var CMMessageList = new CMMessageResponse();
            try
            {
                CMMessageList = await Mc.Content.Client.APIClient.GetInstance.GetCMMessageList(new CMMessageRequest { MallID = mallID, UserID = Identity.CMSUser.ID, pageIndex= pageIndex, pageSize= pageSize });
            }
            catch (Exception e)
            {
            }

            return Json(new { result = CMMessageList.Data, Code = CMMessageList.Code, Message = CMMessageList.Message });
        }

        public async Task<JsonResult> readMessage(long mallID,long id)
        {
            var CMMessageList = new CMMessageResponse();
            try
            {
                CMMessageList = await Mc.Content.Client.APIClient.GetInstance.UpdateIsRead(new CMMessageRequest { MallID = mallID, ID = id });
            }
            catch (Exception e)
            {
            }

            return Json(new { result = CMMessageList.Data, Code = CMMessageList.Code, Message = CMMessageList.Message });
        }
    }
}