using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Mc.Content.Entity;
using Mc.Content.Entity.CM;
using Mc.Content.MP.Business.CM;
using Mc.Content.MP.Repository.CM;
using Mc.Content.MP.WebSite.Controllers;
using Mc.Content.MP.WebSite.Filters;
using Mc.Content.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Content.MP.WebSite.Areas.CM.Controllers
{
    [Area("CM")]
    public class MessageController : BaseController
    {
        private static CMMessageRepo cmMessageRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CMMessageRepo>();
            }
        }
        // GET: CM/CMMessage
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 客户留言消息
        /// </summary>
        /// <returns></returns>
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCCustomermanager")]
        public ActionResult List()
        {
            return View();
        }

        /// <summary>
        /// 获取留言列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="jsFunc"></param>
        /// <param name="ManagerID"></param>
        /// <param name="Mobile"></param>
        /// <param name="UserID"></param>
        /// <param name="MallCardNo"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMCustomerList)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCCustomermanager")]
        public async Task<ActionResult> ListView(long mallID, string jsFunc, long? ManagerID, string Mobile, long? UserID, long? MallCardNo, 
            DateTime? StartTime, DateTime? EndTime, int pageIndex = 1, int pageSize = 10)
        {
            CMMessage model = new CMMessage();
            var list = await CMMessageBusiness.GetListAsync(Identity.CMSUser.ID,mallID, ManagerID, Mobile, UserID, MallCardNo,  StartTime, EndTime, pageIndex, pageSize);
            var count = await CMMessageBusiness.GetCountAsync(Identity.CMSUser.ID,mallID, ManagerID, Mobile, UserID, MallCardNo,  StartTime, EndTime);
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.CMMessageList = list;
            return View(list);
        }
    }
}