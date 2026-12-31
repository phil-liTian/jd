using Mc.Custom.Entity.IMS;
using Mc.Custom.MP.Business.IMS;
using Mc.Custom.MP.WebSite.Util;
using Mc.Custom.MP.WebSite.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class IMSController : BaseController
    {
        Lazy<ToBMarketingNotifyBusiness> toBMarketingNotifyBusiness => new Lazy<ToBMarketingNotifyBusiness>();

        [CheckPermission(Util.PermissionList.IMS_ToBMarketingNotify)]
        [HttpGet]
        public async Task<ActionResult> ToBMarketingNotifyConfigEdit(long mallId, long id = 0)
        {
            IMSToBMarketingNotifyConfig entity;
            if (id > 0)
            {
                entity = await toBMarketingNotifyBusiness.Value.GetNotifyConfigAsync(id, mallId);
            }
            else
            {
                entity = new IMSToBMarketingNotifyConfig() { NotifyUsers = new List<IMSToBMarketingNotifyConfig.NotifyUserEntity>() };
            }
            return View(entity);
        }
        [CheckPermission(Util.PermissionList.IMS_ToBMarketingNotify)]
        [HttpPost]
        [ValidateInput(false)]
        public async Task<ActionResult> ToBMarketingNotifyConfigEdit(IMSToBMarketingNotifyConfig request)
        {
            if (request != null)
            {
                request.IsSendWeChat = request.IsSendSMS;
                request.CreatorID = Identity.CMSUser.ID;
                request.Creator = Identity.CMSUser.Name;
                await toBMarketingNotifyBusiness.Value.SaveNotifyConfigAsync(request);
            }
            return SuccessResponse;
        }
        [CheckPermission(Util.PermissionList.IMS_ToBMarketingNotify)]
        [HttpPost]
        public async Task<ActionResult> ToBMarketingNotifyConfigChangeStatus(IMSToBMarketingNotifyConfig request)
        {
            if (request != null)
            {
                request.CreatorID = Identity.CMSUser.ID;
                request.Creator = Identity.CMSUser.Name;
                await toBMarketingNotifyBusiness.Value.ChangeStatusAsync(request);
            }
            return SuccessResponse;
        }
        [CheckPermission(Util.PermissionList.IMS_ToBMarketingNotify)]
        public async Task<ActionResult> ToBMarketingNotifyConfigList(long mallId)
        {

            return View();
        }
        [CheckPermission(Util.PermissionList.IMS_ToBMarketingNotify)]
        public async Task<ActionResult> ToBMarketingNotifyConfigListView(long mallId, int pageIndex, int pageSize, string jsFunc)
        {
            var tuple = await toBMarketingNotifyBusiness.Value.GetNotifyConfigPageListAsync(mallId, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");

            ViewBag.DataList = tuple.Item1;
            ViewBag.pager = pager;
            return View();
        }
    }
}