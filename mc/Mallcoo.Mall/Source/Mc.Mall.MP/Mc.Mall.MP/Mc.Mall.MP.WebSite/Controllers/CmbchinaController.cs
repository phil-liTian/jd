using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using Mc.Mall.Entity;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using MongoDB.Bson;

namespace Mc.Mall.MP.WebSite.Controllers
{
    /// <summary>
    /// 招商银行（www.cmbchina.com）
    /// </summary>
    public class CmbchinaController : BaseController
    {
        #region 初始化
        private static CmbchinaAppAuthRepo repo
        {
            get
            {
                return RepositoryContainer.Resolve<CmbchinaAppAuthRepo>();
            }
        }
        #endregion

        /// <summary>
        /// 
        /// </summary>
        [CheckPermission(PermissionList.WeixinMpConfigEdit)]
        public ActionResult AuthInfo()
        {
            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        [CheckPermission(PermissionList.WeixinMpConfigEdit)]
        public async Task<ActionResult> DoEdit(CmbchinaAppAuth model)
        {

            var flag = false;
            try
            {
                if (model == null)
                {
                    return Json(new { success = false, err = "参数有误" });
                }

                var now = DateTime.Now;

                model.Updator = Identity.CMSUser.Name;
                model.UpdatorID = Identity.CMSUser.ID;
                model.UpdateTime = now;

                var originModel = await repo.GetAsync(t => t.MallID == model.MallID && t.Status == Enum.Status.Normal);
                if (originModel == null)
                {
                    model.ID = 0;
                    model.Creator = Identity.CMSUser.Name;
                    model.CreatorID = Identity.CMSUser.ID;
                    model.CreateTime = now;

                    await repo.InsertAsync(model);
                }
                else
                {
                    var oldBson = model.ToBsonDocument();
                    originModel.AppID = model.AppID;
                    originModel.AppSecrect = model.AppSecrect;
                    originModel.Updator = model.Updator;
                    originModel.UpdatorID = model.UpdatorID;
                    originModel.UpdateTime = model.UpdateTime;

                    await repo.UpdateAsync(t => t.ID == originModel.ID, originModel, oldBson);
                }

                flag = true;
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
            return Json(new { success = flag });
        }

        public static async Task<Models.CmbchinaAuthInfoViewModel> GetAuthInfo(long mallID)
        {
            var model = await repo.GetAsync(t => t.MallID == mallID & t.Status == Enum.Status.Normal);

            var vm = new Mc.Mall.MP.WebSite.Models.CmbchinaAuthInfoViewModel
            {
                ID = model?.ID,
                AppID = model?.AppID,
                AppSecrect = model?.AppSecrect,
                IsAuthorized = !string.IsNullOrWhiteSpace(model?.AppID)
            };
            return vm;
        }

        /// <summary>
        /// 
        /// </summary>
        [CheckPermission(PermissionList.WeixinMpConfigEdit)]
        public async Task<ActionResult> DoDel(CmbchinaAppAuth model)
        {

            var flag = false;
            try
            {
                if (model == null || model.ID <= 0)
                {
                    return Json(new { success = false, err = "参数有误" });
                }
                var isExists = await repo.ExistsAsync(t => t.MallID == model.MallID && t.ID==model.ID && t.Status == Enum.Status.Normal);
                if (!isExists)
                {
                    return Json(new { success = false, err = "找不到数据" });
                }

                var now = DateTime.Now;
                var userName = Identity.CMSUser.Name;
                var userID = Identity.CMSUser.ID;

                await repo.DeleteAsync(model.ID, userID, userName);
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