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
    public class ManagerController : BaseController
    {
        // GET: CM/Manager
        [CheckPermission(PermissionList.CMManagerIndex)]
        public async Task<ActionResult> Index(long mallID)
        {
            var CMMessageList = new CMMessageResponse
            {
                Data = null
            };
            try
            {
                CMMessageList = await Mc.Content.Client.APIClient.GetInstance.GetNoReadList(new CMMessageRequest { MallID = mallID, UserID = Identity.CMSUser.ID });
            }
            catch (Exception e)
            {
            }
            ViewBag.CMMessageList = CMMessageList.Data;

            ViewBag.mallID = mallID;
            return View();
        }
    }
}