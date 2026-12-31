using System.Data;
using System.Text.RegularExpressions;
using System.Web;
using Mallcoo.Incentive.Business;
using Mallcoo.PMS.Client;
using Mc.Coupon.API.ClientCode;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Incentive.Entity;
using Mc.Incentive.Entity.Rule.Model;
using Mc.Incentive.Enum;
using Mc.Incentive.MP.ContractModel;
using Mc.Incentive.MP.ContractModel.MP;
using Mc.Incentive.MP.Service;
using Mc.Incentive.MP.Service.RPCClient;
using Mc.Incentive.MP.WebSite.Core;
using Mc.Incentive.MP.WebSite.Filters;
using Mc.Incentive.Service.ContractModel.DTO.V1.Order;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mc.Incentive.MP.WebSite.Controllers
{
    public class IncentiveController : BaseController
    {
        #region Service
        /// <summary>
        /// 查询商场货商家数据
        /// </summary>
        private static MallOrShopService msSer = new MallOrShopService();

        /// <summary>
        /// 满赠基础规则
        /// </summary>
        private static IncentiveBaseRuleService baseRuleSer = new IncentiveBaseRuleService();

        /// <summary>
        /// 高级规则
        /// </summary>
        private static IncentiveAdvancedRuleService incentiveSer = new IncentiveAdvancedRuleService();

        /// <summary>
        /// 订单主表
        /// </summary>
        private static IncentiveOrderService orderSer = new IncentiveOrderService();

        /// <summary>
        /// 订单子项
        /// </summary>
        private static IncentiveOrderItemService orderItemSer = new IncentiveOrderItemService();

        /// <summary>
        /// 导出数据
        /// </summary>
        private static ExportExcelService userExportSer = new ExportExcelService();

        #endregion

        #region 基础规则

        #region 满赠列表
        /// <summary>
        /// 满赠列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.Incentive_List)]
        [CheckMaint("YYSCIncentive")]
        public ActionResult List(long mallId)
        {
            ViewBag.MallID = mallId;
            return View();
        }

        /// <summary>
        /// 满赠列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<ActionResult> ListView(SelRuleParam param)
        {
            var turpItem = await baseRuleSer.GetList_Async(levelType: param.LevelType, mallId: param.MallID, name: param.Name, startTime: param.StartTime, endTime: param.EndTime, pageIndex: param.PageIndex, pageSize: param.PageSize);

            ViewBag.MallID = param.MallID;
            ViewBag.List = turpItem.Item1;
            ViewBag.pager = new Pager().GetJumperForAjax(param.PageIndex, param.PageSize, (int)turpItem.Item2, param.JsFunc + "({0})");
            return View();
        }

        #endregion

        #region 满赠配置
        /// <summary>
        /// 获取商场的满赠配置
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.Incentive_List)]
        public async Task<JsonResult> GetConfig(long mallID)
        {
            IncentiveConfig config = await ConfigService.GetInstance.GetByMall(mallID);
            return Json(new { success = true, data = config });

        }

        /// <summary>
        /// 保存满赠配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.Incentive_List)]
        public async Task<JsonResult> SaveConfig(SaveConfigParam request)
        {
            MPResponse response = await ConfigService.GetInstance.Save(request, Identity.CMSUser.ID, Identity.CMSUser.Name);
            return Json(response);
        }
        #endregion

        #region 修改满赠状态

        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="ruleId">规则ID</param>
        /// <param name="status">状态</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.Incentive_Edit, PermissionList.Group_Incentive_Edit)]
        public async Task<JsonResult> ModifyStatus(long ruleId, StateType status)
        {
            bool isSuccess = await baseRuleSer.ModifyStatus(ruleId: ruleId, status: status, updateID: Identity.CMSUser.ID, updator: Identity.CMSUser.Name);
            if (isSuccess == true && status == StateType.Deleted)
            {
                var list = await incentiveSer.GetByBaseRuleID(ibrId: ruleId);
                if (list != null && list.Count > 0)
                {
                    var sendCouponList = list.FindAll(x => x.IsSendCoupon == true);
                    if (sendCouponList != null && sendCouponList.Count > 0)
                    {
                        Dictionary<string, long> specifiedPICMDic = new Dictionary<string, long>();

                        sendCouponList.ForEach(x =>
                        {
                            x.JoinCouponList.ForEach(p =>
                            {
                                if (p != null && !string.IsNullOrWhiteSpace(p.GUID) && !specifiedPICMDic.ContainsKey(p.GUID))
                                {
                                    specifiedPICMDic.Add(p.GUID, p.PICMID);
                                }
                            });
                        });

                        await incentiveSer.ResettingPutInStock(ruleId, Identity.CMSUser.ID, Identity.CMSUser.Name, specifiedPICMDic);
                    }
                }
            }
            return Json(new { success = isSuccess, mess = "修改失败" });
        }

        #endregion

        #region 编辑

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.Incentive_Edit)]
        [CheckMaint("YYSCIncentive")]
        public async Task<ActionResult> Edit(long mallID, long? ibrId)
        {
            ViewBag.MallID = mallID;
            var selShopListJson = JsonConvert.SerializeObject(new { data = "" });
            var selYeTaiListJson = JsonConvert.SerializeObject(new { data = "" });
            var selStreetListJson = JsonConvert.SerializeObject(new { data = "" });

            var isGroup = false;
            if (ibrId.HasValue && ibrId.Value > 0)
            {
                ViewBag.IBRID = ibrId.Value;
                var baseRule = await baseRuleSer.GetByID(id: ibrId.Value);
                ViewBag.BaseRule = baseRule;
                isGroup = baseRule.IsGroup();

                ViewBag.DetailUrl = WebConfig.Site_Client_Incentive_DetailUrl.Replace("{MallID}", mallID.ToString()).Replace("{ibrID}", ibrId.ToString());

                ViewBag.SelectedMallIDList = JsonConvert.SerializeObject(baseRule.JoinMallList.Select(x => x.ID.ToString()));
                if (isGroup && baseRule.GroupID > 0)
                {
                    var checkedMallList = await CheckMallPluginUtil.GetCheckedMallLookupListAsync(baseRule.GroupID);
                    ViewBag.GroupMallList = JsonConvert.SerializeObject(checkedMallList);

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
                }
                if (baseRule.RuleLevel == RuleLevelType.Shop)
                {
                    selShopListJson = JsonConvert.SerializeObject(new { data = baseRule.JoinShopList });
                }
                if (baseRule.RuleLevel == RuleLevelType.YeTai)
                {
                    selYeTaiListJson = JsonConvert.SerializeObject(new { data = baseRule.JoinYeTaiList });
                }
                if (baseRule.RuleLevel == RuleLevelType.Street)
                {
                    selStreetListJson = JsonConvert.SerializeObject(new { data = baseRule.JoinStreetList });
                }
                ViewBag.Title = "满赠活动编辑";
                //ViewBag.RuleList = await incentiveSer.GetRuleContentList(mallID: mallID, ibrId: ibrId.Value);
            }
            else
            {
                ViewBag.Title = "满赠活动新增";
                ViewBag.IBRID = 0;
            }

            ViewBag.JoinSelShopList = selShopListJson;
            ViewBag.JoinSelYeTaiList = selYeTaiListJson;
            ViewBag.JoinStreetList = selStreetListJson;

            if (!isGroup)
            {
                #region 查询会员信息

                var menberCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
                {
                    MallID = MallID
                });
                if (menberCard.Code == 1)
                {
                    ViewBag.MemberCardList = menberCard.Data;
                }

                #endregion

                #region 查询商家以及业态信息
                var ShopList = await msSer.GetShopVerificationData(mallID);
                if (ShopList != null && ShopList.Item1 != null && ShopList.Item2 != null && ShopList.Item3 != null && ShopList.Item4 != null)
                {
                    ViewBag.ShopList = JsonConvert.SerializeObject(new { data = ShopList.Item1, data2 = ShopList.Item2, data3 = ShopList.Item3, HaveCustCommercial = Convert.ToBoolean(ShopList.Item4) });
                }
                #endregion
            }

            return View();
        }

        private async Task<dynamic> getShopAndYeTaiByMallID(long mallID)
        {
            var ShopList = await msSer.GetShopVerificationData(mallID);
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
                HaveCustCommercial = false
            };
        }
        #endregion

        #region 保存编辑信息
        /// <summary>
        /// 保存基础信息
        /// </summary>
        /// <param name="strForm"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        public async Task<JsonResult> PostEdit(IncentiveBaseRule entity)
        {
            if (entity.ID > 0)
            {
                //修改
                var baseRuleEn = await baseRuleSer.GetByID(entity.ID);
                var ruleList = await incentiveSer.GetByBaseRuleID(ibrId: entity.ID);

                #region 判断基础规则的计算方式是否变更
                if (entity.IsConsumeQuota)
                {
                    if (entity.IsConsumeMoney)
                    {
                        var zoreList = ruleList.FindAll(x => x.ConsumeMoney <= 0);
                        if (zoreList != null && zoreList.Count > 0)
                        {
                            var nameList = zoreList.Select(o => o.Name).ToList();
                            var strName = string.Join(",", nameList);
                            return Json(new { success = false, mess = "计算方式发生变更,以下内容未填写:【" + strName + "】,满赠要求的消费额度未填写" });
                        }
                    }
                    if (entity.IsConsumeScore)
                    {
                        var zoreList = ruleList.FindAll(x => x.ConsumeScore <= 0);
                        if (zoreList != null && zoreList.Count > 0)
                        {
                            var nameList = zoreList.Select(o => o.Name).ToList();
                            var strName = string.Join(",", nameList);
                            return Json(new { success = false, mess = "计算方式发生变更,以下内容未填写:【" + strName + "】,满赠要求的消费积分未填写" });
                        }
                    }
                }

                if (entity.IsConsumeNumber)
                {
                    var zoreList = ruleList.FindAll(x => x.ConsumeNumber < 1);
                    if (zoreList != null && zoreList.Count > 0)
                    {
                        var nameList = zoreList.Select(o => o.Name).ToList();
                        var strName = string.Join(",", nameList);
                        return Json(new { success = false, mess = "计算方式发生变更,以下内容未填写:【" + strName + "】,满赠要求的消费笔数未填写" });
                    }
                }
                #endregion

                #region 判断是否支持额外参与机会开关发生变更
                if (!entity.IsExtraChance)
                {
                    var zeroList = ruleList.Where(x => x.JoinCountLimit != JoinCountLimitType.Infinite && x.JoinLimitCount == 0);
                    if (zeroList != null && zeroList.Count() > 0)
                    {
                        string nameBuilder = string.Join(",", zeroList.Select(x => x.Name));
                        return Json(new { success = false, mess = "不支持额外参与机会，不能设置基础机会为0，请修改参与规则【" + nameBuilder + "】后再保存" });
                    }
                }
                #endregion

                //活动已经展示或活动已经开始
                if ((baseRuleEn.State == StateType.Normal || baseRuleEn.State == StateType.Freezed) && (baseRuleEn.ShowBeginTime <= DateTime.Now || baseRuleEn.EnableBeginTime <= DateTime.Now))
                {
                    #region 活动已展示或已开始
                    if (entity.EnableBeginTime > baseRuleEn.EnableBeginTime || entity.EnableEndTime < baseRuleEn.EnableEndTime || entity.ShowBeginTime > baseRuleEn.ShowBeginTime || entity.ShowEndTime < baseRuleEn.ShowEndTime)
                    {
                        return Json(new { success = false, mess = "活动时间/活动展示时间：只可前后延长，不可缩短" });
                    }
                    //if ((entity.EnableBeginTime != baseRuleEn.EnableBeginTime && entity.EnableBeginTime < DateTime.Now) || (entity.ShowBeginTime != baseRuleEn.ShowBeginTime && entity.ShowBeginTime < DateTime.Now))
                    //{
                    //    return Json(new { success = false, mess = "活动时间/活动展示时间：延长的最早时间不可超过当前时间" });
                    //}
                    if (entity.WeekList.Count < baseRuleEn.WeekList.Count)
                    {
                        return Json(new { success = false, mess = "参与时段只可以增加不可以减少" });
                    }
                    foreach (var item in baseRuleEn.WeekList)
                    {
                        if (!entity.WeekList.Contains(item))
                        {
                            return Json(new { success = false, mess = "参与时段只可以增加不可以减少" });
                        }
                    }
                    if (baseRuleEn.IsSetDPTList)
                    {
                        if (entity.IsSetDPTList != true || baseRuleEn.DPTList.Count > entity.DPTList.Count)
                        {
                            return Json(new { success = false, mess = "每日参与时段只可以增加不可以减少" });
                        }
                        foreach (var item in baseRuleEn.DPTList)
                        {
                            var findDPTEn = entity.DPTList.Find(x => x.TimeBegin == item.TimeBegin && x.TimeEnd == item.TimeEnd);
                            if (findDPTEn == null)
                            {
                                return Json(new { success = false, mess = "已添加的每日参与时段不可以进行调整" });
                            }
                        }
                    }
                    baseRuleEn.PictureOne = entity.PictureOne;
                    baseRuleEn.Explain = entity.Explain;
                    baseRuleEn.Sort = entity.Sort;
                    baseRuleEn.ShowBeginTime = entity.ShowBeginTime;
                    baseRuleEn.ShowEndTime = entity.ShowEndTime;
                    baseRuleEn.EnableBeginTime = entity.EnableBeginTime;
                    baseRuleEn.EnableEndTime = entity.EnableEndTime;
                    baseRuleEn.WeekList = entity.WeekList;
                    baseRuleEn.IsSetDPTList = entity.IsSetDPTList;
                    baseRuleEn.DPTList = entity.DPTList;
                    baseRuleEn.ExtraChanceExplain = entity.ExtraChanceExplain;
                    baseRuleEn.UseRank = entity.UseRank;
                    baseRuleEn.UpdateID = Identity.CMSUser.ID;
                    baseRuleEn.UpdateName = Identity.CMSUser.Name;
                    baseRuleEn.UpdateTime = DateTime.Now;

                    //复制剔除掉状态异常的商户
                    baseRuleEn.JoinShopList = await msSer.JoinShopStatusNormal(baseRuleEn.JoinShopList);

                    if (ruleList.Any(x => x.State == StateType.Normal))
                    {
                        baseRuleEn.State = (baseRuleEn.State == StateType.Draft || baseRuleEn.State == StateType.Normal) ? StateType.Normal : baseRuleEn.State;
                    }
                    else
                    {
                        // 如果没有正常的子规则，就将基础规则设置为锁定
                        baseRuleEn.State = StateType.Draft;
                    }
                    await baseRuleSer.ModifyBaseRule(entity: baseRuleEn);

                    return Json(new { success = true });
                    #endregion
                }
                else
                {
                    if (!baseRuleEn.IsGroup())
                    {
                        entity.JoinMallList = baseRuleEn.JoinMallList;
                        if (!entity.JoinMallList.Any())
                        {
                            var mallInfo = await MallService.GetInstance.GetLookupByIDAsync(entity.MallID);
                            entity.JoinMallList = new List<Mc.Incentive.Entity.JoinMall>
                            {
                                new Mc.Incentive.Entity.JoinMall
                                {
                                    ID = entity.MallID,
                                    Name = mallInfo?.Name,
                                    Logo = mallInfo?.Logo
                                }
                            };
                        }
                    }
                    entity.UpdateID = Identity.CMSUser.ID;
                    entity.UpdateName = Identity.CMSUser.Name;
                    entity.UpdateTime = DateTime.Now;
                    if (ruleList.Any(x => x.State == StateType.Normal))
                    {
                        entity.State = (baseRuleEn.State == StateType.Draft || baseRuleEn.State == StateType.Normal) ? StateType.Normal : baseRuleEn.State;
                    }
                    else
                    {
                        // 如果没有正常的子规则，就将基础规则设置为锁定
                        entity.State = StateType.Draft;
                    }
                    await baseRuleSer.ModifyBaseRule(entity: entity);
                    return Json(new { success = true });
                }
            }
            else
            {
                if (entity.LevelType == LevelType.Mall)
                {
                    var mallInfo = await MallService.GetInstance.GetLookupByIDAsync(entity.MallID);
                    entity.JoinMallList = new List<Mc.Incentive.Entity.JoinMall>
                    {
                        new Mc.Incentive.Entity.JoinMall
                        {
                            ID = entity.MallID,
                            Name = mallInfo?.Name,
                            Logo = mallInfo?.Logo
                        }
                    };
                }
                entity.CreateID = Identity.CMSUser.ID;
                entity.CreateName = Identity.CMSUser.Name;
                entity.CreateTime = DateTime.Now;
                entity.UpdateID = Identity.CMSUser.ID;
                entity.UpdateName = Identity.CMSUser.Name;
                entity.UpdateTime = DateTime.Now;
                entity.State = Enum.StateType.Normal;
                await baseRuleSer.Insert_Async(entity: entity);
                return Json(new { success = true });
            }
        }
        #endregion

        #region 查询规则内容
        /// <summary>
        /// 查询规则内容
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="ibrId">基础规则ID</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetRuleList(long mallID, long ibrId)
        {
            bool isStart = false;
            var baseEntity = await baseRuleSer.GetByID(ibrId);
            if (baseEntity != null && baseEntity.ShowBeginTime <= DateTime.Now || baseEntity.EnableBeginTime <= DateTime.Now)
            {
                isStart = true;
            }
            var list = await incentiveSer.GetRuleContentList(mallID: mallID, ibrId: ibrId);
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

        #region 根据ID查询
        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="birid">基础规则ID</param>
        /// <returns></returns>

        public async Task<JsonResult> GetBaseRuleByID(long birid)
        {
            var baseRule = await baseRuleSer.GetByID(id: birid);
            return Json(new { success = true, data = baseRule });
        }
        #endregion

        #endregion

        #region 简介
        /// <summary>
        /// 简介
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public ActionResult Synopsis(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }
        #endregion


        #region 高级规则

        #region 查询高级规则
        /// <summary>
        /// 查询高级规则
        /// </summary>
        /// <param name="ruleId">ID</param>
        /// <returns></returns>
        public async Task<JsonResult> GetRuleById(long ruleId)
        {
            var getEn = await incentiveSer.GetById(ruleId);
            //卡券拼接数据
            List<RuleCouponModel> ruleCouponModelList = new List<RuleCouponModel>();
            //抽奖拼接数据
            List<LotteryModel> lotteryModelList = new List<LotteryModel>();
            if (getEn != null && getEn.JoinCouponList != null && getEn.JoinCouponList.Count > 0)
            {
                #region 查询卡券规则信息
                List<GetCouponRuleList_In> couponRuleList = new List<GetCouponRuleList_In>();
                GetCouponRuleList_In getCouponRuleList_In = null;
                GetCouponRuleListParam getCouponRuleListParam = new GetCouponRuleListParam();

                foreach (var item in getEn.JoinCouponList)
                {
                    getCouponRuleList_In = new GetCouponRuleList_In();
                    getCouponRuleList_In.CVRID = item.CVRID;
                    getCouponRuleList_In.PutInID = item.PICMID;
                    couponRuleList.Add(getCouponRuleList_In);
                }
                getCouponRuleListParam.GetCouponRuleInList = couponRuleList;
                var responseResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleListAsync(getCouponRuleListParam);

                if (responseResult.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    RuleCouponModel ruleCouponModel = null;
                    foreach (var item in responseResult.Data.GetCouponRuleOutList)
                    {
                        ruleCouponModel = new RuleCouponModel();
                        ruleCouponModel.ID = item.ID;
                        ruleCouponModel.MallOrShopName = (int)item.Verification == 2 ? "商场" : ((int)item.Verification == 3 ? "商家" : "");
                        if ((int)item.Verification == 3)
                        {
                            if (item.JoinShopList.Count > 0)
                            {
                                var shopNameList = item.JoinShopList.Select(x => HttpUtility.HtmlEncode(x.Name)).ToList();
                                ruleCouponModel.ShopName = string.Join(",", shopNameList);
                            }
                        }
                        //JoinCount
                        var joinCountEn = getEn.JoinCouponList.Find(x => x.PICMID == item.PutInID);
                        if (joinCountEn != null)
                        {
                            ruleCouponModel.SendCount = joinCountEn.SendCount;
                            ruleCouponModel.GUID = joinCountEn.GUID;
                        }

                        ruleCouponModel.IsPwdForVerify = item.IsPwdForVerify;
                        ruleCouponModel.PICMID = item.PutInID;
                        ruleCouponModel.Name = item.Name;
                        ruleCouponModel.RuleNo = item.RuleNo;
                        ruleCouponModel.Type = item.Type;
                        ruleCouponModel.StoreCount = item.StoreCount;
                        ruleCouponModel.StoreOverCount = item.StoreOverGount;
                        ruleCouponModel.PutStoreCount = item.PutInStoreCount;
                        ruleCouponModel.PutStoreOverCount = item.PutInStoreOverGount;
                        ruleCouponModelList.Add(ruleCouponModel);
                    }
                }
                #endregion 
            }
            if (getEn != null && getEn.JoinLotteryList != null && getEn.JoinLotteryList.Count > 0)
            {
                #region 查询抽奖数据
                var lotteryResult = await incentiveSer.GetLotteryList(getEn.JoinLotteryList, getEn.MallID);
                if (lotteryResult.Code == 1)
                {
                    if (lotteryResult.Data != null && lotteryResult.Data.Count > 0)
                    {
                        LotteryModel lotteryModel;
                        foreach (var lotteryItem in lotteryResult.Data)
                        {
                            lotteryModel = new LotteryModel();
                            lotteryModel.ID = lotteryItem.ID;
                            lotteryModel.DisplayTimeEnd = lotteryItem.DisplayTimeEnd.ToString("yyyy-MM-dd HH:mm:ss");
                            lotteryModel.LotteryName = lotteryItem.Name;
                            var lotteryEn = getEn.JoinLotteryList.Find(x => x.BIID == lotteryItem.ID);
                            if (lotteryEn != null)
                            {
                                lotteryModel.SendCount = lotteryEn.SendCount;
                                lotteryModel.Version = lotteryEn.Version;
                            }
                            lotteryModel.LotteryType = lotteryItem.Type;
                            lotteryModel.LotteryUrl = lotteryItem.Url;
                            lotteryModel.TypeName = lotteryItem.TypeStr;
                            lotteryModel.DisplayTimeBegin = lotteryItem.DisplayTimeBegin.ToString("yyyy-MM-dd HH:mm:ss");
                            lotteryModel.StatusDesc = lotteryItem.StatusStr;
                            lotteryModelList.Add(lotteryModel);
                        }
                    }
                }

                #endregion
            }

            return Json(new { data = getEn, data1 = ruleCouponModelList, data2 = lotteryModelList });
        }

        #endregion

        #region 保存高级规则信息

        /// <summary>
        /// 高级规则新增保存
        /// </summary>
        /// <param name="basicId"></param>
        /// <param name="strBaseForm"></param>
        /// <param name="strForm"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        public async Task<JsonResult> PostRuleAdd(long ibrId, IncentiveBaseRule entity, IncentiveAdvancedRule ruleEn, int joinCount)
        {
            if (ibrId > 0)
            {
                #region 满赠基础规则已经存在
                //IncentiveAdvancedRule ruleEn = JsonConvert.DeserializeObject<IncentiveAdvancedRule>(strForm, settings);
                ruleEn.IBRID = ibrId;
                ruleEn.StoreOverJoinCount = ruleEn.JoinCount;
                ruleEn.CreateID = Identity.CMSUser.ID;
                ruleEn.CreateName = Identity.CMSUser.Name;
                ruleEn.CreateTime = DateTime.Now;
                ruleEn.UpdateID = Identity.CMSUser.ID;
                ruleEn.UpdateName = Identity.CMSUser.Name;
                ruleEn.UpdateTime = DateTime.Now;
                ruleEn.State = Enum.StateType.Normal;
                if (entity.LevelType == LevelType.Group)
                {
                    ruleEn.JoinCardTypeList = new List<JoinCardType>();
                }
                if (ruleEn.ID > 0)
                {
                    #region 修改
                    //基础规则
                    var baseRuleEn = await baseRuleSer.GetByID(ibrId);
                    if ((baseRuleEn.State == StateType.Normal || baseRuleEn.State == StateType.Freezed) && (baseRuleEn.ShowBeginTime <= DateTime.Now || baseRuleEn.EnableBeginTime <= DateTime.Now))
                    {
                        //高级规则
                        var advancedRule = await incentiveSer.GetById(ruleId: ruleEn.ID);
                        #region 活动已展示或已开始
                        if (ruleEn.JoinCount != joinCount || ruleEn.HideJoinCount != advancedRule.HideJoinCount)
                        {
                            //修改参与名额（活动开始了也可以修改）
                            await incentiveSer.ModifyHideJoin(ruleEn.ID, ruleEn.HideJoinCount, Identity.CMSUser.ID, Identity.CMSUser.Name);

                            int addJoinCount = ruleEn.JoinCount - joinCount;
                            //先修改库存投放数据

                            if (advancedRule.IsSendCoupon)
                            {
                                #region 如果是卡券
                                var mess = "";
                                bool isSuccess = true;
                                //如果是减少名额，则先减少当前名额，然后再修改投放库存
                                if (addJoinCount < 0)
                                {
                                    var isModifySuccess = await incentiveSer.ModifyJoinCount(id: ruleEn.ID, addJoinCount: addJoinCount, ruleEn.HideJoinCount);
                                    if (!isModifySuccess)
                                    {
                                        return Json(new { success = false, mess = "参与名额的最小值不得小于当前已参与名额!", ibrId = ibrId });
                                    }
                                }
                                var couponList = CouponPutIn(baseRuleEn.IsGroup(), advancedRule.JoinCouponList, ruleID: ruleEn.ID, thirdName: advancedRule.Name, addCount: ruleEn.JoinCount, joinCount: joinCount);
                                //var result = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.OperatingPutInStoreCount(picList: couponList);
                                var result = await incentiveSer.OperatingPutInStoreCount(ruleEn.GroupID, ruleEn.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name, couponList);

                                if (result.Code != APIClientCode.Success || !string.IsNullOrEmpty(result.Data.FailKey))
                                {
                                    if (string.IsNullOrEmpty(mess))
                                    {
                                        mess = result.Message.ToString();
                                    }
                                    else
                                    {
                                        if (!mess.Contains(result.Message.ToString()))
                                        {
                                            mess += "," + result.Message.ToString();
                                        }
                                    }
                                    isSuccess = false;
                                }
                                if (isSuccess == false)
                                {
                                    #region 名额小于零时由于是先减少了名额,所以失败之后把减少的名额回滚
                                    if (addJoinCount < 0)
                                    {
                                        await incentiveSer.ModifyJoinCount(id: ruleEn.ID, addJoinCount: (0 - addJoinCount));
                                    }
                                    #endregion 

                                    return Json(new { success = false, mess = mess, ibrId = ibrId });
                                }
                                else
                                {
                                    #region 名额大于零时,先修改了投放库存,所以成功之后需把名额对应减少
                                    if (addJoinCount > 0)
                                    {
                                        var isModifySuccess = await incentiveSer.ModifyJoinCount(id: ruleEn.ID, addJoinCount: addJoinCount, ruleEn.HideJoinCount);
                                        //修改
                                        return Json(new { success = true, ibrId = ibrId });
                                    }
                                    #endregion 

                                    return Json(new { success = true, ibrId = ibrId });
                                }

                                #endregion
                            }
                            else
                            {
                                var isModifySuccess = await incentiveSer.ModifyJoinCount(id: ruleEn.ID, addJoinCount: addJoinCount, ruleEn.HideJoinCount);
                                if (!isModifySuccess)
                                {
                                    return Json(new { success = false, mess = "参与名额的最小值不得小于当前已参与名额!", ibrId = ibrId });
                                }
                                return Json(new { success = true, ibrId = ibrId });
                            }
                        }
                        else
                        {
                            return Json(new { success = false, mess = "活动已经展示或已开始,只能编辑参与名额", ibrId = ibrId });
                        }
                        #endregion
                    }
                    else
                    {
                        #region 活动未开始全部编辑

                        //判断是否包含卡券
                        if (ruleEn.IsSendCoupon)
                        {
                            #region 包含卡券则先投放卡券 是新增还是修改
                            bool isAllSuccess = true;//当次修改是否成功
                            string mess = "";//错误消息
                            var updateCouponList = ruleEn.JoinCouponList.FindAll(x => x.PICMID != 0);
                            var newCouponList = ruleEn.JoinCouponList.FindAll(x => x.PICMID == 0);

                            if (updateCouponList != null && updateCouponList.Count > 0)
                            {
                                #region 修改库存数据
                                var couponList = CouponPutInAll(entity.IsGroup(), updateCouponList, ruleID: ruleEn.ID, thirdName: ruleEn.Name, addCount: ruleEn.JoinCount, joinCount: joinCount);
                                if (couponList.Count > 0)
                                {
                                    //var result = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.OperatingPutInStoreCount(couponList);
                                    var result = await incentiveSer.OperatingPutInStoreCount(ruleEn.GroupID, ruleEn.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name, couponList);

                                    if (result.Code != APIClientCode.Success && !string.IsNullOrEmpty(result.Data.FailKey))
                                    {
                                        if (string.IsNullOrEmpty(mess))
                                        {
                                            mess = result.Message;
                                        }
                                        else
                                        {
                                            mess += "," + result.Message;
                                        }
                                        isAllSuccess = false;
                                    }
                                }
                                #endregion
                            }

                            #region 判断修改是否成功
                            if (isAllSuccess)
                            {
                                if (newCouponList != null && newCouponList.Count > 0)
                                {
                                    #region 新增库存
                                    foreach (var item in newCouponList)
                                    {
                                        item.GUID = Mc.Util.GUDIHelper.GetBy16();
                                    }
                                    var couponList = CouponPutIn(baseRuleEn.IsGroup(), newCouponList, ruleID: ruleEn.ID, thirdName: ruleEn.Name, addCount: ruleEn.JoinCount);

                                    var result = await incentiveSer.InitPutInV2(ruleEn.GroupID, ruleEn.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name, couponList);

                                    if (result.Code != APIClientCode.Success || !string.IsNullOrEmpty(result.Data.FailKey))
                                    {
                                        if (string.IsNullOrEmpty(mess))
                                        {
                                            mess = result.Message;
                                        }
                                        else
                                        {
                                            mess += "," + result.Message;
                                        }
                                        isAllSuccess = false;
                                    }

                                    foreach (var item in result.Data.ItemResult)
                                    {
                                        var putId = Convert.ToInt64(item.Value.PutInID);

                                        var findEn = ruleEn.JoinCouponList.Find(x => x.GUID == item.Key.Substring(ruleEn.ID.ToString().Length));
                                        ruleEn.JoinCouponList.Remove(findEn);
                                        findEn.PICMID = putId;
                                        ruleEn.JoinCouponList.Add(findEn);
                                    }

                                    #endregion 

                                    if (isAllSuccess)
                                    {
                                        #region 修改库存成功,有新增的库存 本身的数据

                                        await incentiveSer.ModifyAdvancedRule(entity: ruleEn);
                                        //把基础规则置为锁定状态
                                        await baseRuleSer.ModifyStatus(ibrId: ibrId, mallID: baseRuleEn.MallID, status: StateType.Draft);

                                        return Json(new { success = true, ibrId = ibrId });

                                        #endregion
                                    }
                                    else
                                    {
                                        mess = mess + ",编辑失败";
                                        return Json(new { success = false, mess = mess, ibrId = ibrId });
                                    }
                                }
                                else
                                {
                                    #region 修改库存成功,并且没有新增的库存 修改本身的数据

                                    await incentiveSer.ModifyAdvancedRule(entity: ruleEn);
                                    //把基础规则置为锁定状态
                                    await baseRuleSer.ModifyStatus(ibrId: ibrId, mallID: baseRuleEn.MallID, status: StateType.Draft);

                                    return Json(new { success = true, ibrId = ibrId });

                                    #endregion
                                }
                            }
                            else
                            {
                                #region 回滚数据

                                mess = mess + ",编辑失败";
                                return Json(new { success = false, mess = mess, ibrId = ibrId });

                                #endregion 
                            }
                            #endregion

                            #endregion
                        }
                        else
                        {
                            //直接修改满赠规则
                            await incentiveSer.ModifyAdvancedRule(entity: ruleEn);

                            //把基础规则置为锁定状态
                            await baseRuleSer.ModifyStatus(ibrId: ibrId, mallID: baseRuleEn.MallID, status: StateType.Draft);

                            return Json(new { success = true, ibrId = ibrId });
                        }

                        #endregion 
                    }
                    #endregion
                }
                else
                {
                    #region 增加 
                    await incentiveSer.Insert_Async(ruleEn);
                    string mess = ""; bool isSuccess = true;
                    #region 如果是券需投放库存
                    if (ruleEn.IsSendCoupon)
                    {
                        foreach (var item in ruleEn.JoinCouponList)
                        {
                            item.GUID = Mc.Util.GUDIHelper.GetBy16();
                        }
                        var couponList = CouponPutIn(entity.IsGroup(), ruleEn.JoinCouponList, ruleID: ruleEn.ID, thirdName: ruleEn.Name, addCount: ruleEn.JoinCount);
                        //var result = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.InitPutInV2(couponList);
                        var result = await incentiveSer.InitPutInV2(ruleEn.GroupID, ruleEn.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name, couponList);
                        if (result.Code != APIClientCode.Success || !string.IsNullOrEmpty(result.Data.FailKey))
                        {
                            if (string.IsNullOrEmpty(mess))
                            {
                                mess = result.Message;
                            }
                            else
                            {
                                mess += "," + result.Message;
                            }
                            isSuccess = false;
                        }
                        foreach (var item in result.Data.ItemResult)
                        {
                            //修改数据
                            var putId = Convert.ToInt64(item.Value.PutInID);
                            //修改list中的值
                            var findEn = ruleEn.JoinCouponList.Find(x => x.GUID == item.Key.Substring(ruleEn.ID.ToString().Length));
                            ruleEn.JoinCouponList.Remove(findEn);
                            findEn.PICMID = putId;
                            ruleEn.JoinCouponList.Add(findEn);
                        }

                        if (isSuccess)
                        {
                            await incentiveSer.ModifyByID(id: ruleEn.ID, couponList: ruleEn.JoinCouponList);
                        }
                        else
                        {
                            //删除新增数据
                            await incentiveSer.DelAdvanceRule(id: ruleEn.ID);
                        }
                    }

                    #endregion
                    if (isSuccess == false)
                    {
                        mess = mess + ",编辑失败";
                    }

                    if (isSuccess)
                    {
                        var baseRuleEn = await baseRuleSer.GetByID(ibrId);
                        if (baseRuleEn != null && ((baseRuleEn.EnableBeginTime > DateTime.Now && baseRuleEn.ShowBeginTime > DateTime.Now) || baseRuleEn.State != StateType.Normal && baseRuleEn.State != StateType.Freezed))
                        {
                            //把基础规则置为锁定状态
                            await baseRuleSer.ModifyStatus(ibrId: ibrId, mallID: baseRuleEn.MallID, status: StateType.Draft);
                        }
                    }

                    return Json(new { success = isSuccess, mess = mess, ibrId = ibrId });

                    #endregion
                }
                #endregion
            }
            else
            {
                #region 满赠规则不存在

                #region 新增基础规则
                if (entity.LevelType == LevelType.Mall)
                {
                    var mallInfo = await MallService.GetInstance.GetLookupByIDAsync(entity.MallID);
                    entity.JoinMallList = new List<Entity.JoinMall>
                    {
                        new Entity.JoinMall
                        {
                            ID = entity.MallID,
                            Name = mallInfo?.Name,
                            Logo = mallInfo?.Logo
                        }
                    };
                }
                //IncentiveBaseRule entity = JsonConvert.DeserializeObject<IncentiveBaseRule>(strBaseForm, settings);
                entity.CreateID = Identity.CMSUser.ID;
                entity.CreateName = Identity.CMSUser.Name;
                entity.CreateTime = DateTime.Now;
                entity.UpdateID = Identity.CMSUser.ID;
                entity.UpdateName = Identity.CMSUser.Name;
                entity.UpdateTime = DateTime.Now;
                entity.State = Enum.StateType.Draft;
                await baseRuleSer.Insert_Async(entity: entity);
                #endregion

                #region 新增高级规则
                //IncentiveAdvancedRule ruleEn = JsonConvert.DeserializeObject<IncentiveAdvancedRule>(strForm, settings);
                ruleEn.IBRID = entity.ID;
                ruleEn.StoreOverJoinCount = ruleEn.JoinCount;
                ruleEn.CreateID = Identity.CMSUser.ID;
                ruleEn.CreateName = Identity.CMSUser.Name;
                ruleEn.CreateTime = DateTime.Now;
                ruleEn.UpdateID = Identity.CMSUser.ID;
                ruleEn.UpdateName = Identity.CMSUser.Name;
                ruleEn.UpdateTime = DateTime.Now;
                ruleEn.State = Enum.StateType.Normal;
                if (entity.LevelType == LevelType.Group)
                {
                    ruleEn.JoinCardTypeList = new List<JoinCardType>();
                }
                await incentiveSer.Insert_Async(ruleEn);
                #endregion

                string mess = "";
                bool isSuccess = true;
                #region 如果是券需投放库存
                if (ruleEn.IsSendCoupon)
                {
                    foreach (var item in ruleEn.JoinCouponList)
                    {
                        item.GUID = Mc.Util.GUDIHelper.GetBy16();
                    }
                    var couponList = CouponPutIn(entity.IsGroup(), ruleEn.JoinCouponList, ruleID: ruleEn.ID, thirdName: ruleEn.Name, addCount: ruleEn.JoinCount);
                    var result = await incentiveSer.InitPutInV2(ruleEn.GroupID, ruleEn.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name, couponList);
                    if (result.Code != APIClientCode.Success || !string.IsNullOrEmpty(result.Data.FailKey))
                    {
                        if (string.IsNullOrEmpty(mess))
                        {
                            mess = result.Message;
                        }
                        else
                        {
                            mess += "," + result.Message;
                        }
                        isSuccess = false;
                    }

                    foreach (var item in result.Data.ItemResult)
                    {
                        //修改数据
                        var putId = Convert.ToInt64(item.Value.PutInID);
                        //修改list中的值
                        var findEn = ruleEn.JoinCouponList.Find(x => x.GUID == item.Key.Substring(ruleEn.ID.ToString().Length));
                        ruleEn.JoinCouponList.Remove(findEn);
                        findEn.PICMID = putId;
                        ruleEn.JoinCouponList.Add(findEn);
                    }

                }
                if (isSuccess)
                {
                    await incentiveSer.ModifyByID(id: ruleEn.ID, couponList: ruleEn.JoinCouponList);
                }
                else
                {
                    //删除新增数据
                    await incentiveSer.DelAdvanceRule(id: ruleEn.ID);
                }
                #endregion

                #endregion
                if (isSuccess == false)
                {
                    mess = mess + ",编辑失败";
                }
                return Json(new { success = isSuccess, mess = mess, ibrId = entity.ID });

            }
        }
        #endregion

        #region 删除高级规则信息
        /// <summary>
        /// 查询券规则信息
        /// </summary>
        /// <param name="ruleId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> DelAdvancedRule(long ruleId, long baseRuleId)
        {
            //基础规则
            var baseRuleEn = await baseRuleSer.GetByID(baseRuleId);
            #region 判断该活动是否已经开始
            if (baseRuleEn != null && (baseRuleEn.State == StateType.Normal || baseRuleEn.State == StateType.Freezed) && (baseRuleEn.ShowBeginTime <= DateTime.Now || baseRuleEn.EnableBeginTime <= DateTime.Now))
            {
                return Json(new { success = false, mess = "活动已展示或已开始,不能删除" });
            }
            #endregion

            #region 删除
            var delEn = await incentiveSer.FindAndDel(id: ruleId);
            if (delEn != null)
            {
                if (delEn.IsSendCoupon)
                {
                    var resetIDs = new Dictionary<string, long>();
                    foreach (var item in delEn.JoinCouponList)
                    {
                        resetIDs.Add(item.GUID, item.PICMID);
                    }

                    await incentiveSer.ResettingPutInStock(baseRuleId, Identity.CMSUser.ID, Identity.CMSUser.Name, resetIDs);
                }

                //判断当前满赠是否包含高级规则
                var ruleCount = await incentiveSer.GetCountByBaseRuleID(ibrId: baseRuleId);
                if (ruleCount == 0)
                {
                    //把满赠状态变更为草稿
                    await baseRuleSer.ModifyStatus(ibrId: baseRuleId, mallID: delEn.MallID, status: StateType.Draft);
                }
                return Json(new { success = true });
            }
            else
            {
                return Json(new { success = false, mess = "删除失败" });
            }
            #endregion

        }

        #endregion 

        /// <summary>
        /// 删除某一个奖券货某一个抽奖
        /// </summary>
        /// <param name="ruleId">高级规则ID</param>
        /// <param name="putID">抽奖ID或投放ID</param>
        /// <param name="isLotteryOrCoupon">true:抽奖；false:奖券</param>
        /// <returns></returns>
        public async Task<JsonResult> DelIncentiveByPutID(long baseRuleId, long ruleId, long putID, long mid, bool isLotteryOrCoupon)
        {
            var baseRuleEn = await baseRuleSer.GetByID(baseRuleId);
            if ((baseRuleEn.State == StateType.Normal || baseRuleEn.State == StateType.Freezed) && (baseRuleEn.ShowBeginTime <= DateTime.Now || baseRuleEn.EnableBeginTime <= DateTime.Now))
            {
                return Json(new { success = false, mess = "活动已经开始不能删除" });
            }
            //如果是券
            if (!isLotteryOrCoupon)
            {
                var advancedRule = await incentiveSer.GetById(ruleId);

                var relatedEn = (advancedRule == null || advancedRule.JoinCouponList.Count <= 0) ? null : advancedRule.JoinCouponList.Where(x => x.PICMID == putID).FirstOrDefault();

                if (relatedEn == null)
                {
                    return Json(new { success = false, mess = "数据不存在" });
                }

                var resetResult = await incentiveSer.ResettingPutInStock(baseRuleId, Identity.CMSUser.ID, Identity.CMSUser.Name, new Dictionary<string, long>() { { relatedEn.GUID, putID } });

                if (resetResult.Code != APIClientCode.Success)
                {
                    return Json(new { success = false, mess = resetResult.Message });
                }
                else
                {
                    var findOne = await incentiveSer.DelByPutID(id: ruleId, putID: putID, updateID: Identity.CMSUser.ID, updateName: Identity.CMSUser.Name, isLotteryOrCoupon: isLotteryOrCoupon);
                    if (findOne != null)
                    {
                        //判断是否存在赠送内容
                        if (findOne.IsSendScore == false && (findOne.JoinLotteryList == null || findOne.JoinLotteryList.Count < 1) && (findOne.JoinCouponList == null || findOne.JoinCouponList.Count < 1))
                        {
                            await incentiveSer.ModifyStatus(id: ruleId, statu: StateType.Draft);
                        }
                        if (findOne.JoinCouponList == null || findOne.JoinCouponList.Count < 1)
                        {
                            //修改
                            await incentiveSer.ModifyIsCheck(id: ruleId, isLottery: false);
                        }
                    }
                    //判断当前满赠是否包含高级规则
                    var ruleCount = await incentiveSer.GetCountByBaseRuleID(ibrId: baseRuleId);
                    if (ruleCount == 0)
                    {
                        //把满赠状态变更为草稿
                        await baseRuleSer.ModifyStatus(ibrId: baseRuleId, mallID: baseRuleEn.MallID, status: StateType.Draft);
                    }
                    return Json(new { success = findOne != null });
                }
            }
            else
            {
                var findOne = await incentiveSer.DelByPutID(id: ruleId, putID: putID, updateID: Identity.CMSUser.ID, updateName: Identity.CMSUser.Name, isLotteryOrCoupon: isLotteryOrCoupon);
                if (findOne != null)
                {
                    //判断是否存在赠送内容
                    if (findOne.IsSendScore == false && (findOne.JoinLotteryList == null || findOne.JoinLotteryList.Count < 1) && (findOne.JoinCouponList == null || findOne.JoinCouponList.Count < 1))
                    {
                        await incentiveSer.ModifyStatus(id: ruleId, statu: StateType.Draft);
                    }
                    if (findOne.JoinLotteryList == null || findOne.JoinLotteryList.Count < 1)
                    {
                        //修改
                        await incentiveSer.ModifyIsCheck(id: ruleId, isLottery: true);
                    }
                }
                //判断当前满赠是否包含高级规则
                var ruleCount = await incentiveSer.GetCountByBaseRuleID(ibrId: baseRuleId);
                if (ruleCount == 0)
                {
                    //把满赠状态变更为草稿
                    await baseRuleSer.ModifyStatus(ibrId: baseRuleId, mallID: baseRuleEn.MallID, status: StateType.Draft);
                }
                return Json(new { success = findOne != null });
            }
        }

        #endregion

        #region 券投放

        /// <summary>
        /// 新增券投放
        /// </summary>
        /// <param name="isGroup">是否集团版</param>
        /// <param name="couponList">券投放</param>
        /// <param name="ruleID">高级规则</param>
        /// <param name="thirdName">高级规则名称</param>
        /// <param name="addCount">参与名额</param>
        /// <param name="joinCount">之前参与名额</param>
        /// <returns></returns>
        private List<PutInCouponEntity> CouponPutIn(bool isGroup, List<JoinCoupon> couponList, long ruleID, string thirdName, int addCount = 0, int joinCount = 0)
        {
            var putList = new List<PutInCouponEntity>();
            foreach (var item in couponList)
            {
                var opeParam = new PutInCouponEntity();
                opeParam.CardVoucherRuleID = item.CVRID;
                opeParam.EPMaxGet = 0;
                opeParam.EDMaxGet = 0;
                opeParam.ID = item.PICMID;
                opeParam.IsEDMaxGetInfinite = true;
                opeParam.IsEPMaxGetInfinite = true;
                opeParam.PutInChannelID = isGroup ? 31 : 14;
                if (joinCount == 0)//新增
                {
                    opeParam.StoreCount = addCount * item.SendCount;
                }
                else //修改
                {
                    opeParam.StoreCount = (addCount - joinCount) * item.SendCount;
                }
                opeParam.ThirdPartyID = ruleID;
                opeParam.ThirdPartyName = thirdName;
                opeParam.ThirdPartyItemID = item.GUID;
                putList.Add(opeParam);
            }
            return putList;
        }

        /// <summary>
        /// 修改全部时投放
        /// </summary>
        /// <param name="isGroup">是否集团版</param>
        /// <param name="couponList"></param>
        /// <param name="ruleID"></param>
        /// <param name="thirdName"></param>
        /// <param name="addCount"></param>
        /// <param name="joinCount"></param>
        /// <returns></returns>
        private List<PutInCouponEntity> CouponPutInAll(bool isGroup, List<JoinCoupon> couponList, long ruleID, string thirdName, int addCount = 0, int joinCount = 0)
        {
            var putList = new List<PutInCouponEntity>();
            foreach (var item in couponList)
            {
                var opeParam = new PutInCouponEntity();

                opeParam.CardVoucherRuleID = item.CVRID;
                opeParam.EPMaxGet = 0;
                opeParam.EDMaxGet = 0;
                opeParam.ID = item.PICMID;
                opeParam.IsEDMaxGetInfinite = true;
                opeParam.IsEPMaxGetInfinite = true;
                opeParam.PutInChannelID = isGroup ? 31 : 14;
                opeParam.StoreCount = item.SendCount * addCount - item.BeforSendCount * joinCount;
                opeParam.ThirdPartyID = ruleID;
                opeParam.ThirdPartyName = thirdName;
                opeParam.ThirdPartyItemID = item.GUID;
                if (opeParam.StoreCount != 0)
                {
                    putList.Add(opeParam);
                }
            }
            return putList;
        }
        #endregion

        #region 参与记录
        /// <summary>
        /// 参与记录
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="ibirId">基础规则ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.Incentive_JoinRecord)]
        [CheckMaint("YYSCIncentive")]
        public ActionResult PartakeList(long mallId, long ibirId)
        {
            ViewBag.MallID = mallId;
            ViewBag.IBIRID = ibirId;
            return View();
        }

        /// <summary>
        /// 参与记录列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<ActionResult> PartakeListView(SelOrderParam param)
        {
            var turpItem = await orderSer.GetList_Async(param: param);

            #region 敏感数据处理
            if (turpItem.Item1 != null && turpItem.Item1.Count > 0)
            {
                foreach (var item in turpItem.Item1)
                {
                    item.Mobile = PrivacyDataBusiness.ReplaceMobile(Identity.CMSUser, item.Mobile, DataPermissionType.Query);
                }
            }
            #endregion

            ViewBag.List = turpItem.Item1;
            ViewBag.pager = new Pager().GetJumperForAjax(param.PageIndex, param.PageSize, (int)turpItem.Item2, param.JsFunc + "({0})");
            return View();
        }

        /// <summary>
        /// 参与记录查看
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="ibirId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public async Task<ActionResult> PartakeEdit(long orderId)
        {
            ViewBag.OrderItemRecord = await orderItemSer.GetRuleByOrderID(orderId: orderId, Identity.CMSUser);

            return View();
        }

        #region 补赠积分
        /// <summary>
        /// 补赠积分
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<JsonResult> SupplementScore(GetScoreOneParam param)
        {
            param.SendTime = DateTime.Now;
            param.OperatingID = Identity.CMSUser.ID;
            param.OperatingName = Identity.CMSUser.Name;
            param.OperatingMsg = "后台补赠积分";
            var scoreResult = await Mc.Incentive.Service.Client.APIClient.GetInstance.GetScoreOneAsync(param);
            if (scoreResult.Code != Incentive.Service.Code.ServiceCode.Success)
            {
                return Json(new { success = false, mess = scoreResult.Message });
            }
            else
            {
                if (scoreResult.Data.SendState == SendStateType.SendSuccess)
                {
                    return Json(new { success = true });
                }
                else
                {
                    return Json(new { success = false, mess = scoreResult.Data.SendMsg });
                }
            }
        }
        #endregion

        #region 补赠抽奖机会
        /// <summary>
        /// 补赠抽奖机会
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<JsonResult> SupplementLottery(GetLotteryOneParam param)
        {
            param.SendTime = DateTime.Now;
            param.OperatingID = Identity.CMSUser.ID;
            param.OperatingName = Identity.CMSUser.Name;
            param.OperatingMsg = "后台补赠抽奖机会";
            var lotteryResult = await Mc.Incentive.Service.Client.APIClient.GetInstance.GetLotteryOneAsync(param);
            if (lotteryResult.Code != Incentive.Service.Code.ServiceCode.Success)
            {
                return Json(new { success = false, mess = lotteryResult.Message });
            }
            else
            {
                if (lotteryResult.Data.SendState == SendStateType.SendSuccess)
                {
                    return Json(new { success = true });
                }
                else
                {
                    return Json(new { success = false, mess = lotteryResult.Data.SendMsg });
                }
            }
        }
        #endregion

        #region 补赠券
        /// <summary>
        /// 补赠券
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<JsonResult> SupplementCoupon(GetCouponOneParam param)
        {
            param.SendTime = DateTime.Now;
            param.OperatingID = Identity.CMSUser.ID;
            param.OperatingName = Identity.CMSUser.Name;
            param.OperatingMsg = "后台补赠券";
            var couponResult = await Mc.Incentive.Service.Client.APIClient.GetInstance.GetCouponOneAsync(param);
            if (couponResult.Code != Incentive.Service.Code.ServiceCode.Success)
            {
                return Json(new { success = false, mess = couponResult.Message });
            }
            else
            {
                if (couponResult.Data.SendState == SendStateType.SendSuccess)
                {
                    return Json(new { success = true });
                }
                else
                {
                    return Json(new { success = false, mess = couponResult.Data.SendMsg });
                }
            }
        }
        #endregion

        #region 一键补赠
        /// <summary>
        /// 一键补赠
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<JsonResult> SupplementAll(GetAllBySendParam param)
        {
            param.SendState = SendStateType.SendFail;
            param.SendTime = DateTime.Now;
            param.OperatingID = Identity.CMSUser.ID;
            param.OperatingName = Identity.CMSUser.Name;
            param.OperatingMsg = "后台补赠全部";
            bool success = true;
            string mess = "";
            var sendResult = await Mc.Incentive.Service.Client.APIClient.GetInstance.GetAllBySendAsync(param);
            if (sendResult.Code != Incentive.Service.Code.ServiceCode.Success)
            {
                return Json(new { success = false, mess = sendResult.Message });
            }
            else
            {
                var scoreList = sendResult.Data.GetAllBySendScoreList;
                if (scoreList != null && scoreList.Count > 0)
                {
                    foreach (var item in scoreList)
                    {
                        if (item.SendState != SendStateType.SendSuccess)
                        {
                            success = false;
                            if (!mess.Contains(item.SendMsg))
                            {
                                mess += "," + item.SendMsg;
                            }
                        }
                    }
                }
                var lotteryList = sendResult.Data.GetAllBySendLotteryList;
                if (lotteryList != null && lotteryList.Count > 0)
                {
                    foreach (var item in lotteryList)
                    {
                        if (item.SendState != SendStateType.SendSuccess)
                        {
                            success = false;
                            if (!mess.Contains(item.SendMsg))
                            {
                                mess += "," + item.SendMsg;
                            }
                        }
                    }
                }
                var couponList = sendResult.Data.GetAllBySendCouponList;
                if (couponList != null && couponList.Count > 0)
                {
                    foreach (var item in couponList)
                    {
                        if (item.SendState != SendStateType.SendSuccess)
                        {
                            success = false;
                            if (!mess.Contains(item.SendMsg))
                            {
                                mess += "," + item.SendMsg;
                            }
                        }
                    }
                }
                if (!string.IsNullOrEmpty(mess))
                {
                    mess = mess.Substring(1);
                }

                return Json(new { success = success, mess = mess });

            }
        }
        #endregion

        #region 导出参与记录
        /// <summary>
        /// 导出参与记录
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> ExportJoinRecord(SelOrderParam param)
        {
            var minute = WebConfig.Search_Minute;
            var result = await ExtraChanceService.GetInstance.ExportJoinRecord(param, minute, Identity.CMSUser.ID);
            return Json(result);
        }

        /// <summary>
        /// 是否Init类型
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private bool IsInt(string value)
        {
            return Regex.IsMatch(value, @"^[+-]?\d*$");
        }
        #endregion

        #endregion

        /// <summary>
        /// 修改权重排序
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> UpdateRank(IaRuleUpdateRankParam param)
        {
            var result = await incentiveSer.UpdateRank(param, Identity.CMSUser.ID, Identity.CMSUser.Name);
            return Json(result);
        }

    }
}