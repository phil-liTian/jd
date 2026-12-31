using Mc.Incentive.Entity;
using Mc.Incentive.MP.ContractModel.MP.ExtraChance;
using Mc.Incentive.MP.Service;
using Mc.Incentive.MP.WebSite.Controllers;
using Mc.Incentive.MP.WebSite.Core;
using Mc.Incentive.MP.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Incentive.MP.WebSite.Areas.Group.Controllers
{
    [Area("Group")]
    public class ExtraChanceController : BaseController
    {
        #region 额外参与机会列表
        /// <summary>
        /// 额外参与机会列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.Group_ExtraChance_List)]
        public ActionResult List()
        {
            ViewBag.IsGroup = "1";
            ViewBag.MGroupID = MGroupID;
            return View("~/Views/ExtraChance/List.cshtml");
        }

        /// <summary>
        /// 额外参与机会列表分页展示
        /// </summary>
        /// <param name="search">查询条件DTO</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.Group_ExtraChance_List)]
        public async Task<ActionResult> ListView(ExtraChanceSearch search)
        {
            ViewBag.IsGroup = "1";
            ExtraChancePageModel ecPageModel = await ExtraChanceService.GetInstance.SearchList(search, Identity.CMSUser);

            ViewBag.List = ecPageModel.ExtraChanceModelList;
            ViewBag.pager = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, (int)ecPageModel.Count, "List.getList({0})");
            return View("~/Views/ExtraChance/ListView.cshtml");
        }

        /// <summary>
        /// 额外参与机会使用明细列表
        /// </summary>
        /// <param name="eciID">额外参与机会表主键ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.Group_ExtraChance_List)]
        public async Task<ActionResult> UseInfoView(long eciID)
        {
            ViewBag.IsGroup = "1";
            ViewBag.IsGroupMode = true;
            List<ExtraChanceUseRecord> recordList = await ExtraChanceService.GetInstance.GetRecordListByECIID(eciID);
            return View("~/Views/ExtraChance/UseInfoView.cshtml", recordList);
        }
        #endregion
    }
}