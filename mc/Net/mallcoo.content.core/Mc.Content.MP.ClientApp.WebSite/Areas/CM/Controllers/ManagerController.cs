using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Mc.Content.Entity.CM;
using Mc.Content.MP.Business.CM;
using Mc.Content.MP.WebSite.Controllers;
using Mc.Content.MP.WebSite.Util;
using Mc.Content.MP.Repository.CM;
using Mc.Content.Enum.CM;
using Mc.Content.MP.WebSite.Filters;
using Mc.MPUserIdentity.ContractModel;
using Microsoft.AspNetCore.Mvc;
using Mc.Content.Entity;

namespace Mc.Content.MP.WebSite.Areas.CM.Controllers
{
    [Area("CM")]
    public class ManagerController : BaseController
    {

        private static CMManagerRepo ManagerRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CMManagerRepo>();
            }
        }
        
        /// <summary>
        /// 客户经理列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMManagerList)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCCustomermanager")]
        public ActionResult List()
        {
            return View();
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMManagerList)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCCustomermanager")]
        public async Task<ActionResult> ListView(long mallID, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var list = await ManagerBusiness.GetListAsync(mallID, pageIndex, pageSize);
            var count = await ManagerBusiness.GetCountAsync(mallID);
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.CMManagerList = list;
            return View(list);
        }

        /// <summary>
        /// 编辑时数据绑定
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="CMManagerID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMManagerList)]
        public async Task<ActionResult> Edit(long mallID, long? CMManagerID)
        {
            CMManager result = new CMManager();
            if (CMManagerID > 0) {
                result = await ManagerRepo.GetAsync(t => t.ID == CMManagerID);
            }
            result.MallID = mallID;
            return View(result);
        }

        /// <summary>
        /// 新增/编辑 保存
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMManagerList)]
        public async Task<JsonResult> CMManagerSave(string postData)
        {
            var flag = false;
            var message="";
            var updateID = Identity.CMSUser.ID;
            var updateName = Identity.CMSUser.Name;

            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<CMManager>(postData, settings);
                    if (model.ID > 0)//编辑
                    {
                        
                        model.UpdatorID = updateID;
                        model.Updator = updateName;
                        model.UpdateTime = DateTime.Now;
                        flag = await ManagerBusiness.UpdateCMManagerAsync(model);
                    }
                    else//新增
                    {
                        var result = await ManagerRepo.GetAsync(x => x.CmsUserID == model.CmsUserID && x.MallID == model.MallID);
                        if (result != null)
                        {
                            flag = false;
                            message = "该账号已在客户经理列表中";
                            return Json(new { success = flag, message = message });
                        }
                        model.CreatorID = updateID;
                        model.Creator = updateName;
                        model.CreateTime = DateTime.Now;
                        flag = await ManagerBusiness.InsertCMManagerAsync(model);

                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMManagerList)]
        public async Task<JsonResult> UpdateStatus(long id, long status, int type=1)
        {
            var updateID = Identity.CMSUser.ID;
            var updateName = Identity.CMSUser.Name;
            var result = await ManagerBusiness.UpdateStatusAsync(id, status, type, updateID, updateName);
            return Json(result);

        }

        /// <summary>
        /// 查询用户信息
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.CMManagerList)]
        public JsonResult GetUserByName(string name,long mallID)
        {
            CMSUserSModel res = new CMSUserSModel();
            var result = CheckLoginUtil.GetUserByName(name);
            if (result.MallIDList!=null && !result.MallIDList.Contains(mallID)) {
                return Json(new { result = res, Code = 2, Message = "您输入的账号没有该商场权限" });
            }
            if (result.ID<=0) {
                return Json(new { result = res, Code = 3, Message = "未找到这个账号" });
            }
            return Json(new { result = result, Code = 1, Message = "" });
        }

        public ActionResult AppStoreIntroduce()
        {
            return View();
        }
    }
}