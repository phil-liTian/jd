using Mallcoo.Incentive.Business;
using Mc.Incentive.Enum;
using Mc.Incentive.MP.ContractModel;
using Mc.Incentive.MP.Service;
using Mc.Incentive.MP.WebSite.Areas.Group.Models;
using Mc.Incentive.MP.WebSite.Controllers;
using Mc.Incentive.MP.WebSite.Core;
using Mc.Incentive.MP.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mc.Incentive.MP.WebSite.Areas.Group.Controllers
{
    [Area("Group")]
    public class IncentiveController : BaseController
    {
        private static readonly IncentiveBaseRuleService baseRuleService = new IncentiveBaseRuleService();
        private static readonly IncentiveOrderService orderService = new IncentiveOrderService();
        private static readonly MallOrShopService mallOrShopService = new MallOrShopService();
        private static readonly IncentiveAdvancedRuleService incentiveSer = new IncentiveAdvancedRuleService();
        /// <summary>
        /// 订单子项
        /// </summary>
        private static IncentiveOrderItemService orderItemSer = new IncentiveOrderItemService();

        #region { 满赠列表 }

        /// <summary>
        /// 满赠列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.Group_Incentive_List)]
        public async Task<ActionResult> List(long mGroupID)
        {
            ViewBag.IsGroup = "1";
            ViewBag.MGroupID = mGroupID;
            ViewBag.MallList = await MallService.GetInstance.GetLookupAsync(mGroupID);
            return View();
        }

        /// <summary>
        /// 满赠列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<ActionResult> ListView(SelRuleParam param)
        {
            ViewBag.IsGroup = "1";
            var baseRuleTuples = param.MGroupID > 0 ? await baseRuleService.GetListForGroup_Async(param) : Tuple.Create(new List<Entity.IncentiveBaseRule>(), 0L);

            var permissionNameList = new List<PermissionList>
            {
                PermissionList.Group_Incentive_Edit,
                PermissionList.Group_Incentive_JoinRecord,
                PermissionList.Group_Incentive_Del
            };
            var model = new IncentiveListViewModel()
            {
                List = baseRuleTuples.Item1,
                AjaxPager = new Pager().GetJumperForAjax(param.PageIndex, param.PageSize, (int)baseRuleTuples.Item2, param.JsFunc + "({0})"),
                Permissions = CheckLoginUtil.GetNameListByPName(permissionNameList.ToArray())
            };
            return View(model);
        }

        #endregion

        #region { 查询规则内容 }

        /// <summary>
        /// 查询规则内容
        /// </summary>
        /// <param name="mGroupID">集团ID</param>
        /// <param name="ibrId">基础规则ID</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetRuleList(long mGroupID, long ibrId)
        {
            bool isStart = false;
            var baseEntity = await baseRuleService.GetByID(ibrId);
            if (baseEntity != null && baseEntity.ShowBeginTime <= DateTime.Now || baseEntity.EnableBeginTime <= DateTime.Now)
            {
                isStart = true;
            }
            var list = await incentiveSer.GetRuleContentListForGroup(groupID: mGroupID, ibrId: ibrId);
            if (list.Count > 0)
            {
                return Json(new { success = true, data = list, isStart = isStart });
            }
            else
            {
                return Json(new { success = false });
            }
        }
        #endregion

        #region { 编辑 }
        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="mGroupID"></param>
        /// <param name="ibrId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.Group_Incentive_Edit)]
        public async Task<ActionResult> Edit(long mGroupID, long? ibrId)
        {
            ViewBag.IsGroup = "1";
            ViewBag.MGroupID = mGroupID;
            var selShopListJson = JsonConvert.SerializeObject(new { data = "" });
            var selYeTaiListJson = JsonConvert.SerializeObject(new { data = "" });
            var selStreetListJson = JsonConvert.SerializeObject(new { data = "" });
            if (mGroupID > 0)
            {
                var checkedMallList = await CheckMallPluginUtil.GetCheckedMallLookupListAsync(mGroupID);
                ViewBag.GroupMallList = JsonConvert.SerializeObject(checkedMallList);
            }
            ViewBag.SelectedShopListGroup = JsonConvert.SerializeObject(Enumerable.Empty<string>());
            ViewBag.SelectedMallIDList = JsonConvert.SerializeObject(Enumerable.Empty<string>());
            if (ibrId.HasValue && ibrId.Value > 0)
            {
                ViewBag.DetailUrl = WebConfig.Site_Client_Incentive_DetailUrl.Replace("{ibrID}", ibrId.ToString());
                var baseRule = await baseRuleService.GetByID(id: ibrId.Value);
                ViewBag.SelectedMallIDList = JsonConvert.SerializeObject(baseRule.JoinMallList.Select(x => x.ID.ToString()));
                if (baseRule.RuleLevel == RuleLevelType.Shop)
                {
                    selShopListJson = JsonConvert.SerializeObject(new { data = baseRule.JoinShopList });
                }
                else if (baseRule.RuleLevel == RuleLevelType.YeTai)
                {
                    selYeTaiListJson = JsonConvert.SerializeObject(new { data = baseRule.JoinYeTaiList });
                }
                else if (baseRule.RuleLevel == RuleLevelType.Street)
                {
                    selStreetListJson = JsonConvert.SerializeObject(new { data = baseRule.JoinStreetList });
                }

                var selectedShopListGroup = new List<object>();
                foreach (var item in baseRule.JoinMallList)
                {
                    var shopAndYeTaiByMallID = new
                    {
                        ID = item.ID,
                        busines_shopList = await getShopAndYeTaiByMallID(item.ID)
                    };
                    selectedShopListGroup.Add(shopAndYeTaiByMallID);
                }
                ViewBag.SelectedShopListGroup = JsonConvert.SerializeObject(selectedShopListGroup);

                ViewBag.BaseRule = baseRule;
                ViewBag.IBRID = ibrId.Value;
                ViewBag.Title = "满赠活动编辑";
            }
            else
            {
                ViewBag.Title = "满赠活动新增";
                ViewBag.IBRID = 0;
            }
            ViewBag.JoinSelShopList = selShopListJson;
            ViewBag.JoinSelYeTaiList = selYeTaiListJson;
            ViewBag.JoinStreetList = selStreetListJson;

            return View("~/Views/Incentive/Edit.cshtml");
        }
        #endregion

        #region { 根据MallID查询商家以及业态信息 }

        [HttpPost]
        [ValidateInput(false)]
        public async Task<JsonResult> GetShopAndYeTai(long mallID)
        {
            ViewBag.IsGroup = "1";
            var result = await getShopAndYeTaiByMallID(mallID);
            return Json(result);
        }

        private async Task<dynamic> getShopAndYeTaiByMallID(long mallID)
        {
            var ShopList = await mallOrShopService.GetShopVerificationData(mallID);
            if (ShopList != null && ShopList.Item1 != null && ShopList.Item2 != null && ShopList.Item3 != null && ShopList.Item4 != null)
            {
                return new
                {
                    data = ShopList.Item1,
                    data2 = ShopList.Item2,
                    data3 = ShopList.Item3,
                    HaveCustCommercial = Convert.ToBoolean(ShopList.Item4)
                };
            }

            return new
            {
                data = Enumerable.Empty<ContractModel.MP.Shop>(),
                data2 = Enumerable.Empty<ContractModel.MP.MallCommercialType>(),
                data3 = Enumerable.Empty<ContractModel.MP.MallBlockModel>(),
                HaveCustCommercial = false
            };
        }
        #endregion

        #region 参与记录

        /// <summary>
        /// 参与记录
        /// </summary>
        /// <param name="mGroupID">集团ID</param>
        /// <param name="ibirId">基础规则ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.Group_Incentive_JoinRecord)]
        public async Task<ActionResult> PartakeList(long mGroupID, long ibirId)
        {
            ViewBag.IsGroup = "1";
            ViewBag.MGroupID = mGroupID;
            ViewBag.IBIRID = ibirId;
            ViewBag.MallList = await MallService.GetInstance.GetLookupAsync(mGroupID);

            return View("~/Views/Incentive/PartakeList.cshtml");
        }

        /// <summary>
        /// 参与记录列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<ActionResult> PartakeListView(SelOrderParam param)
        {
            ViewBag.IsGroup = "1";
            var orderTuples = await orderService.GetList_Async(param: param);
            #region 敏感数据处理
            if (orderTuples.Item1 != null && orderTuples.Item1.Count > 0)
            {
                foreach (var item in orderTuples.Item1)
                {
                    item.Mobile = PrivacyDataBusiness.ReplaceMobile(Identity.CMSUser, item.Mobile, DataPermissionType.Query);
                }
            }
            #endregion
            ViewBag.List = orderTuples.Item1;
            ViewBag.pager = new Pager().GetJumperForAjax(param.PageIndex, param.PageSize, (int)orderTuples.Item2, param.JsFunc + "({0})");

            return View("~/Views/Incentive/PartakeListView.cshtml");
        }

        /// <summary>
        /// 参与记录查看
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="ibirId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.Group_Incentive_JoinRecord)]
        public async Task<ActionResult> PartakeEdit(long orderId)
        {
            ViewBag.IsGroup = "1";
            ViewBag.OrderItemRecord = await orderItemSer.GetRuleByOrderID(orderId: orderId, Identity.CMSUser);

            return View("~/Views/Incentive/PartakeEdit.cshtml");
        }

        /// <summary>
        /// 导出参与记录
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.Group_Incentive_JoinRecord)]
        [HttpPost]
        public async Task<JsonResult> ExportJoinRecord(SelOrderParam param)
        {
            var minute = WebConfig.Search_Minute;
            var result = await ExtraChanceService.GetInstance.ExportJoinRecord(param, minute, Identity.CMSUser.ID);
            return Json(result);
        }
        #endregion
    }
}