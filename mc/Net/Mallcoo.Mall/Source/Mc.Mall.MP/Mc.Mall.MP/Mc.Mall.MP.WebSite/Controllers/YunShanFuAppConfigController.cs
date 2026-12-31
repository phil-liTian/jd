using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using Mc.Mall.MP.WebSite.Models.YunShanFu;
using System;
using System.Web.Mvc;
using Mc.OPService.ContractModel.YunShanFu;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class YunShanFuAppConfigController : BaseController
    {
        /// <summary>
        /// 
        /// </summary>
        [CheckPermission(PermissionList.YunShanFuAppConfigEdit)]
        public ActionResult Index()
        {
            var mallID = Identity.MallID;
            if (mallID <= 0)
            {
                Util.CommonBLL.GotoError(1, "mallID参数为空");
                return null;
            }

            var model = new AppConfigViewModel();
            var res = Mc.OPService.Client.APIClient.GetInstance.GetAppConfigs(new GetAppConfigsRequest
            {
                MallID = mallID
            });
            if (res.Code == OPService.Code.CodeEnum.Success && res.Data != null && res.Data.Count > 0)
            {
                model = ModelConvertJson.ConvertModel<YunShanFuAppConfigDto, AppConfigViewModel>(res.Data[0]);
            }

            model.IsAuthorized = model.ID > 0;
            return View(model);
        }

        /// <summary>
        /// 
        /// </summary>
        [CheckPermission(PermissionList.YunShanFuAppConfigEdit)]
        public ActionResult DoEdit(AppConfigViewModel model)
        {
            var flag = false;
            try
            {
                if (model == null)
                {
                    return Json(new { success = false, err = "参数有误" });
                }
                var request = ModelConvertJson.ConvertModel<AppConfigViewModel, SaveAppConfigRequest>(model);
                request.Updator = Identity.CMSUser.Name;
                request.UpdatorID = Identity.CMSUser.ID;

                var res = Mc.OPService.Client.APIClient.GetInstance.SaveAppConfig(request);
                if (res.Code != OPService.Code.CodeEnum.Success)
                {
                    return Json(new { success = flag, err = "保存失败：" + res.Message });
                }

                flag = true;
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
            return Json(new { success = flag });
        }

        /// <summary>
        /// 
        /// </summary>
        [CheckPermission(PermissionList.YunShanFuAppConfigEdit)]
        public ActionResult DoDel(long id, string appId)
        {
            var mallID = Identity.MallID;
            var flag = false;
            try
            {
                var res = Mc.OPService.Client.APIClient.GetInstance.UpdateAppConfigStatus(new UpdateAppConfigStatusRequest
                {
                    PlatForm = OPService.Enum.PlatForm.YunShanFu,
                    MallID = mallID,
                    ID = id,
                    AppID = appId,
                    Status = OPService.Enum.Status.Deleted,
                    Updator = Identity.CMSUser.Name,
                    UpdatorID = Identity.CMSUser.ID
                });
                if (res.Code != OPService.Code.CodeEnum.Success)
                {
                    return Json(new { success = flag, err = "删除失败：" + res.Message });
                }

                flag = true;
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
            return Json(new { success = flag });
        }
    }
}