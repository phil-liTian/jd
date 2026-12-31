using Mc.Incentive.Entity;
using Mc.Incentive.MP.Service;
using Mc.Incentive.MP.WebSite.Controllers;
using Mc.Incentive.MP.WebSite.Core;
using Mc.Incentive.MP.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mc.Incentive.MP.WebSite.Areas.Group.Controllers
{
    /// <summary>
    /// 复制满赠
    /// </summary>
    [Area("Group")]
    public class GiveGiftController : BaseController
    {
        /// <summary>
        /// 查询商场货商家数据
        /// </summary>
        private static MallOrShopService msSer = new MallOrShopService();

        /// <summary>
        /// 满赠基础规则
        /// </summary>
        private static IncentiveBaseRuleService baseRuleSer = new IncentiveBaseRuleService();

        private static readonly MallOrShopService mallOrShopService = new MallOrShopService();

        /// <summary>
        /// 高级规则
        /// </summary>
        private static IncentiveAdvancedRuleService incentiveSer = new IncentiveAdvancedRuleService();


        /// <summary>
        /// 复制跳转
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="baseId">基础规则ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.Group_Incentive_Edit)]
        public async Task<ActionResult> Edit(long mGroupID, long baseId)
        {
            ViewBag.IsGroup = "1";
            var baseRule = await baseRuleSer.GetByID(id: baseId);

            var checkedMallList = await CheckMallPluginUtil.GetCheckedMallLookupListAsync(mGroupID);
            ViewBag.GroupMallList = JsonConvert.SerializeObject(checkedMallList);

            #region 通过基础规则ID查询展示数据
            CopyIncentiveModel model = new CopyIncentiveModel();
            if (baseRule == null)
            {
                //跳转到错误页面
                return View("~/Views/Err/Index.cshtml");
            }
            model.BaseRule = baseRule;
            if (baseRule.RuleLevel == Enum.RuleLevelType.YeTai)
            {
                //已选择的业态数据
                model.ChoiceJoinYeTaiList = JsonConvert.SerializeObject(new { data = baseRule.JoinYeTaiList });
            }
            else if (baseRule.RuleLevel == Enum.RuleLevelType.Shop)
            {
                //已选择的商家
                model.ChoiceJoinShopList = JsonConvert.SerializeObject(new { data = baseRule.JoinShopList });
            }
            else if (baseRule.RuleLevel == Enum.RuleLevelType.Street) {
                //已选择的商家
                model.ChoiceJoinSheetList = JsonConvert.SerializeObject(new { data = baseRule.JoinStreetList });
            }
            model.ChoiceJoinMallList = JsonConvert.SerializeObject(baseRule.JoinMallList.Select(x => x.ID.ToString()));
            #endregion

            // 查询会员信息(集团本期不需要会员等级)

            // 查询商家以及业态信息
            model.JoinJsonList = JsonConvert.SerializeObject(new { });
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

            ViewBag.CopyIncentiveData = model;

            return View("~/Views/GiveGift/Edit.cshtml");
        }

        private async Task<dynamic> getShopAndYeTaiByMallID(long mallID)
        {
            var ShopList = await mallOrShopService.GetShopVerificationData(mallID);
            if (ShopList != null && ShopList.Item1 != null && ShopList.Item2 != null && ShopList.Item3 != null &&ShopList.Item4!=null)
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

        #region { 查询规则内容 }
        /// <summary>
        /// 查询规则内容
        /// </summary>
        /// <param name="mGroupID">集团ID</param>
        /// <param name="baseId">基础规则ID</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetRuleList(long mGroupID, long baseId)
        {
            //查询高级规则列表信息
            var seniorList = new List<IncentiveAdvancedRule>();
            var baseInceList = await incentiveSer.GetListForGroup_Async(groupID: mGroupID, ibrId: baseId);
            if (baseInceList != null && baseInceList.Count > 0)
            {
                #region 拼接返回值
                foreach (var item in baseInceList)
                {
                    var incentiveRule = new IncentiveAdvancedRule();
                    incentiveRule.ID = item.ID;
                    incentiveRule.ConsumeMoney = item.ConsumeMoney;
                    incentiveRule.ConsumeMoneyMax = item.ConsumeMoneyMax;
                    incentiveRule.ConsumeScore = item.ConsumeScore;
                    incentiveRule.ConsumeScoreMax = item.ConsumeScoreMax;
                    incentiveRule.ConsumeNumber = item.ConsumeNumber;
                    incentiveRule.ConsumeNumberMax = item.ConsumeNumberMax;
                    incentiveRule.IsAllCardType = item.IsAllCardType;
                    incentiveRule.IsSendCoupon = item.IsSendCoupon;
                    incentiveRule.IsSendLottery = item.IsSendLottery;
                    incentiveRule.IsSendScore = item.IsSendScore;
                    incentiveRule.IsSubtractScore = item.IsSubtractScore;
                    incentiveRule.JoinCardTypeList = item.JoinCardTypeList;
                    incentiveRule.JoinCount = item.JoinCount;
                    incentiveRule.HideJoinCount = item.HideJoinCount;
                    incentiveRule.JoinCountLimit = item.JoinCountLimit;
                    incentiveRule.JoinLimitCount = item.JoinLimitCount;
                    incentiveRule.MallID = item.MallID;
                    incentiveRule.GroupID = item.GroupID;
                    incentiveRule.Name = item.Name;
                    incentiveRule.JoinActivityTicket = item.JoinActivityTicket;
                    incentiveRule.ReceiveLimit = item.ReceiveLimit;
                    incentiveRule.ReceiveLimitCount = item.ReceiveLimitCount;
                    incentiveRule.SendScore = item.SendScore;
                    incentiveRule.State = item.State;
                    incentiveRule.SubtractScore = item.SubtractScore;
                    incentiveRule.Rank = item.Rank;
                    seniorList.Add(incentiveRule);
                }
                #endregion
            }
            var list = await incentiveSer.GetCopyRuleContentListForGroup(groupID: mGroupID, ibrId: baseId);
            if (list.Count > 0)
            {
                return Json(new { success = true, data = list, seniorData = seniorList });
            }
            else
            {
                return Json(new { success = false });
            }
        }

        #endregion

    }
}