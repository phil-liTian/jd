using Mc.ClientUser.Enum;
using Mc.Content.Entity;
using Mc.Content.Entity.Sales;
using Mc.Content.MP.Business.Sales;
using Mc.Content.MP.Repository;
using Mc.Content.MP.WebSite.Controllers;
using Mc.Content.MP.WebSite.Filters;
using Mc.Content.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Content.MP.WebSite.Areas.Sales.Controllers
{
    [Area("Sales")]
    [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
    public class SalesCashTypeController : BaseController
    {
        #region 实例化
        private static SPMallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SPMallConfigRepo>();
            }
        }
        #endregion

        #region 收银类别
        /// <summary>
        /// 获取页面位置配置列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(Util.PermissionList.SalesCashTypeList)]
        public async Task<ActionResult> List(long mallID)
        {
            await SalesCashTypeBusiness.InitData(mallID, Identity.CMSUser.ID, Identity.CMSUser.Name);

            var mallConfig = await mallConfigRepo.GetAsync(mallID);
            ViewBag.IsSaleDataNeedApprove = mallConfig != null ? mallConfig.IsSaleDataNeedApprove : false;
            ViewBag.IsSaleDataNeedPhoto = mallConfig != null ? mallConfig.IsSaleDataNeedPhoto : false;

            return View();
        }

        /// <summary>
        /// 获取页面位置配置列表视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(Util.PermissionList.SalesCashTypeList)]
        public async Task<ActionResult> ListView(long mallID, string jsFunc, string sortBy, string sortDirection, int pageIndex = 1, int pageSize = 10)
        {
            var list = await SalesCashTypeBusiness.GetAllListAsync(mallID);

            ViewBag.List = list;
            return View();
        }

        /// <summary>
        /// 页面位置配置编辑获取数据
        /// </summary>
        /// <returns></returns>
        [CheckPermission(Util.PermissionList.SalesCashTypeEdit)]
        public async Task<ActionResult> GetData(long id)
        {
            var entity = await SalesCashTypeBusiness.GetAsync(id);
            return JsonResult(new { data = entity });
        }

        /// <summary>
        /// 页面位置配置编辑
        /// </summary>
        /// <returns></returns>
        [CheckPermission(Util.PermissionList.SalesCashTypeEdit)]
        public ActionResult SalesCashTypeEdit()
        {
            return View();
        }

        /// <summary>
        /// 页面位置配置保存
        /// </summary>
        /// <returns></returns>
        [CheckPermission(Util.PermissionList.SalesCashTypeEdit)]
        //[ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> DoEdit(string formData)
        {
            var flag = true;
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<SalesCashType>(formData, settings);

                    if (model.ID > 0)//编辑
                    {
                        var entity = await SalesCashTypeBusiness.GetAsync(model.ID);
                        entity.Name = model.Name;
                        entity.IsRequire = model.IsRequire;
                        entity.UpdatorID = Identity.CMSUser.ID;
                        entity.Updator = Identity.CMSUser.Name;
                        entity.IsRequire = model.IsRequire;
                        entity.UpdateTime = DateTime.Now;

                        await SalesCashTypeBusiness.UpdateAsync(entity);
                    }
                    else//新增
                    {
                        model.CreatorID = Identity.CMSUser.ID;
                        model.Creator = Identity.CMSUser.Name;
                        await SalesCashTypeBusiness.InsertAsync(model);
                    }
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

        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(Util.PermissionList.SalesCashTypeEdit)]
        public async Task<ActionResult> ChangeStatus(long id, Mall.Enum.Status status)
        {
            var flag = false;

            try
            {
                flag = await SalesCashTypeBusiness.ChangeStatusAsync(id, status);
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 修改默认
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(Util.PermissionList.SalesCashTypeEdit)]
        public async Task<ActionResult> SetDefault(long mallID, long id)
        {
            var flag = false;

            try
            {
                flag = await SalesCashTypeBusiness.SetDefaultAsync(mallID, id);
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
        #endregion



    }
}