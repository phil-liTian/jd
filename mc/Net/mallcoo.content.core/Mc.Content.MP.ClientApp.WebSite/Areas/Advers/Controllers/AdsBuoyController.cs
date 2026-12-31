using Mc.Content.Entity;
using Mc.Content.Entity.Ads;
using Mc.Content.MP.ClientApp.WebSite.Models;
using Mc.Content.MP.Repository.Ads;
using Mc.Content.MP.WebSite.Controllers;
using Mc.Content.MP.WebSite.Filters;
using Mc.Content.MP.WebSite.Util;
using Mc.Mall.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mc.Content.MP.ClientApp.WebSite.Areas.Advers.Controllers
{
    [Area("Advers")]
    public class AdsBuoyController : BaseController
    {
        #region 仓储
        private static AdsBuoyRepo adsBuoyRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AdsBuoyRepo>();
            }
        }
        private static AdsBuoyLogRepo adsBuoyLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AdsBuoyLogRepo>();
            }
        }
        #endregion

        /// <summary>
        /// 浮标广告配置
        /// </summary>
        /// <returns></returns>
       [CheckPermission(PermissionList.AdsBuoyList)]
        public async Task<ActionResult> BuoySettingIndex(long mallID)
        {
            var busyEn = await adsBuoyRepo.GetAsync(x => x.MallID == mallID);
            ViewBag.busyEn = busyEn;
            return View();
        }

        [CheckPermission(permission:PermissionList.AdsBuoyEdit)]
        public async Task<JsonResult> DoBuoyEdit(BusyItemModel busyItemModel)
        {
            var flag = true;
            try
            {
                long sysfResID = 0;
                if (!string.IsNullOrEmpty(busyItemModel.SysfunctionData))
                {
                    UpdateSysfunctionResRequest sysRequest = new UpdateSysfunctionResRequest();
                    List<SysfunctionResModel> updateList = new List<SysfunctionResModel>();
                    var sysfuncModel = JsonConvert.DeserializeObject<SysfunctionResModel>(busyItemModel.SysfunctionData, settings);
                    updateList.Add(sysfuncModel);
                    sysRequest.UpdateList = updateList;
                    var sysRes = Mc.Mall.Client.APIClient.GetInstance.UpdateSysfunctionRes(sysRequest);
                    if (sysRes.Code != 1)
                        return Json(new { success = !flag, err = "跳转连接获取失败" });
                    sysfResID = sysRes.Data[0];
                }
                if(busyItemModel.ID > 0)
                {
                    var model = new AdsBuoy();
                    model.ID = busyItemModel.ID;
                    model.MallID = busyItemModel.MallID;
                    model.IsShow = busyItemModel.IsShow;
                    model.ShowEnvironment = busyItemModel.ShowEnvironment;
                    model.ShowLocation = busyItemModel.ShowLocation;
                    model.Photo = busyItemModel.Photo;
                    model.SysfunctionResID = sysfResID;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.UpdateTime = DateTime.Now;
                    model.Updator = Identity.CMSUser.Name;
                    model.Desc = "";
                    var updateEn = await adsBuoyRepo.ModifyAdsBuoy(model);
                    if(updateEn == null || updateEn.ID< 1)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "修改失败，请稍后重试"
                        });
                    }
                }
                else
                {
                    var model = new AdsBuoy();
                    model.MallID = busyItemModel.MallID;
                    model.IsShow = busyItemModel.IsShow;
                    model.ShowEnvironment = busyItemModel.ShowEnvironment;
                    model.ShowLocation = busyItemModel.ShowLocation;
                    model.Photo = busyItemModel.Photo;
                    model.SysfunctionResID = sysfResID;
                    model.CreatorID = Identity.CMSUser.ID;
                    model.CreateTime = DateTime.Now;
                    model.Creator = Identity.CMSUser.Name;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.UpdateTime = DateTime.Now;
                    model.Updator = Identity.CMSUser.Name;
                    model.Desc = "";
                    await adsBuoyRepo.InsertAsync(model);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = !flag,
                    err = ex.Message
                });
            }
            return Json(new { success = flag });
        }



    }
}
