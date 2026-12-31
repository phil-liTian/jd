using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP.GroupBelong;
using Mc.CardVoucher.MP.Service;
using Mc.CardVoucher.MP.Service.Group;
using Mc.CardVoucher.MP.WebSite.Core;
using Mc.CardVoucher.MP.WebSite.Filters;
using Mc.MPUserIdentity.AuthService.Client.Mvc;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.MP.WebSite.Controllers
{
    /// <summary>
    /// 集团券分配管理 Controller
    /// </summary>
    public class GroupBelongController : BaseController
    {
        /// <summary>
        /// CMS相关服务
        /// </summary>
        private static CMSService cmsService = new CMSService();

        #region 集团券分配管理列表
        /// <summary>
        /// 集团券分配管理列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_Group_BelongList)]
        public ActionResult List()
        {
            ViewBag.Title = "集团券分配管理";
            return View();
        }

        /// <summary>
        /// 集团券分配管理列表
        /// </summary>
        /// <param name="param">分页查询入参</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_Group_BelongList)]
        public async Task<ActionResult> ListView(RuleBelongListView param)
        {
            var data = await GroupBelongService.GetInstance.GetBelongListPage(param);
            var pager = new Pager().GetJumperForAjax(param.PageIndex, param.PageSize, data.Count, "BL.PageSelect({0})");
            ViewBag.List = data.Data;
            ViewBag.pager = pager;
            return View();
        }

        #region 操作券模板库存

        /// <summary>
        /// 操作分配的券模板库存
        /// </summary>
        /// <param name="id">券模板ID</param>
        /// <param name="groupID">集团ID</param>
        /// <param name="storeCount">库存</param>
        /// <returns></returns>
        [IgnoreCheckMall]
        [CheckPermission(PermissionList.cv_Group_BelongEdit)]
        [HttpPost]
        public async Task<JsonResult> OperatingBelongStore(OperatingBelongStoreView param)
        {
            Result result = await GroupBelongService.GetInstance.OperatingBelongStore(param, currentUser.ID, currentUser.Name);

            return Json(result);
        }

        #endregion

        #endregion

        #region 集团券分配设置
        /// <summary>
        /// 集团券分配管理设置页面
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_Group_BelongEdit)]
        public ActionResult Setting()
        {
            ViewBag.Title = "集团券分配设置";
            return View();
        }

        /// <summary>
        /// 分配设置 - 接受分配商场分页列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_Group_BelongEdit)]
        public async Task<ActionResult> RuleDistribView(GetRuleDistribPageView param)
        {
            var data = await GroupBelongService.GetInstance.GetRuleDistribPage(param);
            ViewBag.pager = new Pager().GetJumperForAjax(param.PageIndex, param.PageSize, data.Count, "Setting.LoadBelongToMall({0})");
            ViewBag.List = data.Data;

            return View();
        }

        /// <summary>
        /// 保存分配
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_Group_BelongEdit)]
        public async Task<JsonResult> RuleDistribSave(RuleDistribSaveView param)
        {
            Result result = await GroupBelongService.GetInstance.RuleDistribSave(param, currentUser.ID, currentUser.Name);

            return Json(result);
        }
        #endregion
    }
}