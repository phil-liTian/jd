using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Entity.Activity;
using Mc.Mall.Entity.PageBuild;
using Mc.Mall.Enum;
using Mc.Promotion.MP.Business;
using Mc.Promotion.MP.Repositor;
using Mc.Promotion.MP.Repository;
using Mc.Promotion.MP.Repository.MPHui;
using Mc.Promotion.MP.WebSite.Filter;
using Mc.Promotion.MP.WebSite.Models;
using Mc.Promotion.MP.WebSite.Util;
using Mc.PromotionMPl.ViewModel;
using Mc.QualificationDiscountService.Enum;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NPOI.SS.Formula.Functions;
using RabbitMQ.Client.Framing.Impl;
using StackExchange.Redis;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using static ICSharpCode.SharpZipLib.Zip.ExtendedUnixData;
using ActEntity = Mc.Promotion.ActivityEntity.Promotion;
using MemberPriceItem = Mc.Promotion.ActivityEntity.MemberPriceItem;


namespace Mc.Promotion.MP.WebSite.Controllers
{
    /// <summary>
    /// 活动
    /// </summary>
    public class ActivityController : BaseController
    {
        #region 仓储与构造
        private ActivityCycleSessionRepo actCycleSessionRepo;
        private PromotionSessionRepo promotionSessionRepo;
        private PromotionRepo promotionRepo;
        private PromotionOrderRepo promotionOrderRepo;
        private PromotionOrderLogRepo promotionOrderLogRepo;
        private ExportExcelRepo exportExcelRepo;
        private PromotionTaskRepo promotionTaskRepo;
        private PromotionRefundOrderRepo promotionRefundOrderRepo;
        private PromotionRefundOrderLogRepo promotionRefundOrderLogRepo;
        private PromotionCategoryRepo cgRepo;
        private ActivityInfoRepo activityInfoRepo;
        private MallConfigRepo mallConfigRepo;
        private ActivityCouponTaskRepo actCouponTaskRepo;
        private PromotionSignFieldRepo promotionSignFieldRepo;
        private PromotionSignRepo promotionSignRepo;
        private ActivityRemindRepo activityRemindRepo;
        private MallRepo mallRepo;
        /// <summary>
        /// 退款任务
        /// </summary>
        private ActivityRefundTaskRepo refundTaskRepo;
        /// <summary>
        /// 优惠核心
        /// </summary>
        private PromotionResetDiscountTaskRepo promotionDiscountTaskRepo;
        public ActivityController(ActivityCycleSessionRepo actCycleSessionRepo, PromotionSessionRepo promotionSessionRepo, PromotionRepo promotionRepo,
            PromotionOrderRepo promotionOrderRepo, PromotionOrderLogRepo promotionOrderLogRepo, PromotionTaskRepo promotionTaskRepo,
            PromotionRefundOrderRepo promotionRefundOrderRepo, PromotionRefundOrderLogRepo promotionRefundOrderLogRepo, ExportExcelRepo exportExcelRepo,
            PromotionCategoryRepo cgRepo, ActivityInfoRepo activityInfoRepo, MallConfigRepo mallConfigRepo, ActivityCouponTaskRepo actCouponTaskRepo,
            PromotionSignFieldRepo promotionSignFieldRepo, PromotionSignRepo promotionSignRepo, ActivityRemindRepo activityRemindRepo, MallRepo mallRepo,
            PromotionResetDiscountTaskRepo promotionDiscountTaskRepo, ActivityRefundTaskRepo refundTaskRepo)
        {
            this.actCycleSessionRepo = actCycleSessionRepo;
            this.promotionSessionRepo = promotionSessionRepo;
            this.promotionRepo = promotionRepo;
            this.promotionOrderRepo = promotionOrderRepo;
            this.promotionOrderLogRepo = promotionOrderLogRepo;
            this.promotionTaskRepo = promotionTaskRepo;
            this.promotionRefundOrderRepo = promotionRefundOrderRepo;
            this.promotionRefundOrderLogRepo = promotionRefundOrderLogRepo;
            this.exportExcelRepo = exportExcelRepo;
            this.cgRepo = cgRepo;
            this.activityInfoRepo = activityInfoRepo;
            this.mallConfigRepo = mallConfigRepo;
            this.actCouponTaskRepo = actCouponTaskRepo;
            this.promotionSignFieldRepo = promotionSignFieldRepo;
            this.promotionSignRepo = promotionSignRepo;
            this.activityRemindRepo = activityRemindRepo;
            this.mallRepo = mallRepo;
            this.promotionDiscountTaskRepo = promotionDiscountTaskRepo;
            this.refundTaskRepo = refundTaskRepo;
        }
        #endregion

        #region 活动新增、编辑
        /// <summary>
        /// 活动编辑
        /// </summary>
        /// <param name="id">ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionEdit)]
        public async Task<ActionResult> ActivityEdit(long? id, long mallID)
        {
            await promotionSessionRepo.ClearDirtyData(mallID);
            var isShowIsAntiBrushing = 0;//是否限制防刷验证，默认不展示
            var categoryEn = await cgRepo.GetParentCategory(mallid: mallID);
            if (categoryEn != null && categoryEn.ID > 0 && categoryEn.IsAntiBrushing)
            {
                isShowIsAntiBrushing = 1;
            }
            ViewBag.IsShowIsAntiBrushing = isShowIsAntiBrushing;
            var actSession = new PromotionSession();

            ViewBag.Category = await cgRepo.GetParentCategory(mallid: mallID);

            ViewBag.FlagId = Guid.NewGuid().ToString();
            ViewBag.mallID = Identity.MallID;
            ViewBag.mallName = Identity.MallName;
            ViewBag.usedForType = PromotionUsedForType.Activity;
            ViewBag.IsEffect = 0;
            var commpageUrl = $"{WebConfig.Site_Commpage}?mallID={ViewBag.mallID}&SceneID={WebConfig.Commpage_SceneID}&BusiType={WebConfig.Commpage_BusiType_Activity}";
            var couponConfig = await GetCouponConfig(mallID);
            if (couponConfig != null)
            {
                ViewBag.CouponCofnig = couponConfig.CouponSysType;
            }
            else
            {
                ViewBag.CouponCofnig = 1;  // 如果没有配置就默认用  猫酷的
            }

            if (!id.HasValue || id.Value == 0)//新增
            {
                ViewBag.isNew = 1;
            }
            else//编辑
            {
                ViewBag.isNew = 2;
                var model = await promotionRepo.GetActivity(id.Value);
                if (model == null)
                {
                    Util.CommonBLL.GotoError(2);
                }
                DateTime now = DateTime.Now;
                if (now >= model.StartTime && now <= model.EndTime)
                {
                    ViewBag.IsEffect = 1;//生效
                }
                ViewBag.promotion = model;

                List<VoucherBonusViewModel> rewardPlanList = null;
                ICouponService coupons = null;

                #region 券信息
                if (model.CouponSysType == 2)// 集团 印力
                {
                    //coupons = new GroupCouponService(model.MallID, model.RewardPlanList, Identity.CMSUser.ID, Identity.CMSUser.Name);

                }
                else // 猫酷 (model.CouponSysType == 1)
                {
                    coupons = new MallcooCouponService(model.RewardPlanList);
                }
                rewardPlanList = await CouponBusiness.Instance.GetCouponDetails(coupons);
                #endregion

                ViewBag.RewardPlanList = rewardPlanList;
                //场次券
                actSession = await promotionSessionRepo.GetByPromotionID(id.Value);

                if (model.SessionType == PromotionSessionType.Multi)
                {
                    await promotionSessionRepo.ResetPreDelForEdit(model.ID);
                    await promotionSessionRepo.ResetPreEdit(model.ID);
                }
                commpageUrl += $"&BusinessID={id.Value}";
                /* if (!string.IsNullOrEmpty(model.CommpageID))
                 {
                     commpageUrl += $"&ID={model.CommpageID}";
                 }*/
                if (model.SessionType == PromotionSessionType.Multi && model.MultiSessionType == 1)
                {
                    ViewBag.CycleItems = await GetCycleItems(model.MallID, model.ID);
                }
                ViewBag.ActInfo = await activityInfoRepo.GetByActID(id.Value);
            }

            commpageUrl = commpageUrl + $"&v={Util.CommonBLL.GetLongTime()}";
            ViewBag.ActSession = actSession;

            //积分比例
            var bonusScalerTuple = await mallConfigRepo.GetBonusScalerV2(mallID);
            ViewBag.BonusScaler = bonusScalerTuple.Item1;
            ViewBag.AmountScaler = (bonusScalerTuple.Item2 * 0.01).ToString("F2");

            ViewBag.CommPageUrl = commpageUrl;


            return View();
        }

        #endregion


        /// <summary>
        /// 在原活动保存前合并缺省的头图字段，避免旧调用清空多图。
        /// </summary>
        private async Task<string> PrepareActivityHeadPhotos(ActEntity model, string postData)
        {
            if (model == null || model.UsedForType != PromotionUsedForType.Activity)
                return null;
            var posted = JObject.Parse(postData);
            ActEntity original = null;
            if (model.ID > 0)
            {
                original = await promotionRepo.GetAsync(x => x.ID == model.ID && x.MallID == model.MallID);
            }
            return ActivityHeadPhotoHelper.Prepare(model, original,
                posted.GetValue(nameof(model.Photos), StringComparison.OrdinalIgnoreCase) != null,
                posted.GetValue(nameof(model.IsSupportCarousel), StringComparison.OrdinalIgnoreCase) != null,
                posted.GetValue(nameof(model.CarouselFrequency), StringComparison.OrdinalIgnoreCase) != null);
        }

        /// <summary>
        /// 处理请求中的用户身份：包含该字段时校验取值；未包含时置为 null，
        /// 由保存入口在编辑时用数据库原值补上，避免旧请求清空已配置的身份。
        /// </summary>
        private static string PrepareUserIdentity(ActEntity model, string postData)
        {
            if (!UserIdentityHelper.IsSubmitted(postData))
            {
                model.UserIdentityList = null;
                return null;
            }
            var error = UserIdentityHelper.Validate(model.UserIdentityList, out var identities);
            model.UserIdentityList = identities;
            return error;
        }

        #region 活动保存

        /// <summary>
        /// 保存活动信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.PromotionEdit)]
        [System.Web.Mvc.ValidateInput(false)]
        public async Task<JsonResult> DoActivityEdit(string postData, string rewardPlanData, string strArticle, string pact, string wxContent, string wxTitle, string signFieldData, bool isCopy, string actSessionData, string flagId, int totalCount = 0, List<ActivityCycleSessionModelList> cycleSessionItems = null, long mallID = 0, List<ActLabelItem> labelItems = null, string memberPriceList = "")
        {
            var flag = false;
            var err = "";
            List<string> errList_Voucher = new List<string>();//券投放错误信息
            if (!IsCanOperate(mallID))
            {
                return Json(new { success = flag, err = "账号没有操作该商场权限！" });
            }
            try
            {
                strArticle = System.Web.HttpUtility.UrlDecode(strArticle, System.Text.Encoding.UTF8);

                var model = Newtonsoft.Json.JsonConvert.DeserializeObject<ActEntity>(postData);
                model.Pact = pact;
                
                //解析会员优惠价数据并赋值
                if (!string.IsNullOrEmpty(memberPriceList))
                {
                    var decodedMemberPriceList = System.Web.HttpUtility.UrlDecode(memberPriceList, System.Text.Encoding.UTF8);
                    model.MemberPriceList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<MemberPriceItem>>(decodedMemberPriceList);
                }
                else
                {
                    model.MemberPriceList = null;
                }
                
                if (model.WeixinRelay != null)
                {
                    model.WeixinRelay.Content = wxContent;
                    model.WeixinRelay.Title = wxTitle;
                }
                if (model.AppletRelay != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.AppletRelay.Title))
                    {
                        model.AppletRelay.Title = model.AppletRelay.Title.Replace("\r\n", "");
                    }
                    if (!string.IsNullOrWhiteSpace(model.AppletRelay.Content))
                    {
                        model.AppletRelay.Content = model.AppletRelay.Content.Replace("\r\n", "");
                    }
                }
                if (model.MallID != mallID)
                {
                    return Json(new { success = flag, err = "商场与活动不匹配！" });
                }
                //优惠时间只选日期不到时分秒，默认结束时间、展示结束时间为23分59分
                if (model.UsedForType == PromotionUsedForType.Promotion)
                {
                    if (model.MemberLimit.IsGetLimit && model.MemberLimit.LimitType == 2 && model.MemberLimit.RegisterTimeEnd.HasValue)
                    {
                        model.MemberLimit.RegisterTimeEnd = model.MemberLimit.RegisterTimeEnd.Value.AddHours(23).AddMinutes(59).AddSeconds(59);
                    }
                }
                if (model.StartTime.AddYears(5) < model.EndTime)
                {
                    return Json(new { success = flag, err = "活动期限不能超过5年！" });
                }
                if ((model.ShowStartTime.HasValue && !model.ShowEndTime.HasValue) || (!model.ShowStartTime.HasValue && model.ShowEndTime.HasValue))
                {
                    return Json(new { success = flag, err = "展示时间要么都为空,要么都不为空！" });
                }
                var headPhotoError = await PrepareActivityHeadPhotos(model, postData);
                if (headPhotoError != null)
                {
                    return Json(new { success = false, err = headPhotoError });
                }
                var identityError = PrepareUserIdentity(model, postData);
                if (identityError != null)
                {
                    return Json(new { success = false, err = identityError });
                }
                if (string.IsNullOrWhiteSpace(model.Photo))
                {
                    return Json(new { success = flag, err = "请上传列表图片" });
                }
                if (string.IsNullOrEmpty(strArticle))
                {
                    if (model.UsedForType == PromotionUsedForType.Promotion)
                    {
                        return Json(new { success = flag, err = "请填写优惠详情" });
                    }
                    else if (model.UsedForType == PromotionUsedForType.Activity)
                    {
                        return Json(new { success = flag, err = "请填写活动详情" });
                    }
                }
                if (string.IsNullOrEmpty(model.Pact))
                {
                    if (model.UsedForType == PromotionUsedForType.Promotion)
                    {
                        return Json(new { success = flag, err = "请填写优惠规则" });
                    }
                    else if (model.UsedForType == PromotionUsedForType.Activity)
                    {
                        return Json(new { success = flag, err = "请填写活动规则" });
                    }
                }

                //富文本防Xss
                strArticle = CommonBLL.AnitXssForRichText(strArticle);
                if (isCopy)
                {
                    model.ID = 0;
                }

                //--------多场次相关---------//
                model.Version = 2;//多场次
                if (!model.IsNeedSign)
                {
                    model.SessionType = 0;
                }
                model.IsMultiSession = model.SessionType == PromotionSessionType.Multi;
                var sessionType = model.SessionType;
                PromotionSession actSession = null;
                List<RewardPlan> rewardPlanModel = null;
                RewardPlan rewardPlan = null;

                if (model.IsNeedSign)
                {
                    model.IsDeductionBonus = (model.PayType == PromotionPayType.AllBonus || model.PayType == PromotionPayType.Mixed) ? true : false;

                    if (sessionType == PromotionSessionType.Multi && string.IsNullOrEmpty(actSessionData))
                    {
                        return Json(new { success = false, err = "请填场次信息" });
                    }

                    actSession = Newtonsoft.Json.JsonConvert.DeserializeObject<PromotionSession>(actSessionData);

                    #region 场次券投放量计算及判断

                    if (!string.IsNullOrEmpty(rewardPlanData))
                    {
                        rewardPlanModel = JsonConvert.DeserializeObject<List<RewardPlan>>(rewardPlanData, settings);

                    }
                    model.RewardPlanList = rewardPlanModel;

                    rewardPlan = model.RewardPlanList.FirstOrDefault();//活动只能配置一张券
                    rewardPlan.UseNumber = totalCount;
                    #endregion
                }
                if (model.IsNeedSign && model.SessionType == PromotionSessionType.Multi && model.MultiSessionType == 1)
                {
                    return await DoActivityCycleEdit(model, strArticle, signFieldData, rewardPlan, cycleSessionItems, labelItems);
                }
                if (model.ID == 0)//新增
                {
                    if (model.IsNeedSign && model.SessionType != PromotionSessionType.Multi)
                    {
                        if (actSession.SessionEndTime.AddHours(-1) > DateTime.Now.AddYears(3))
                        {
                            return Json(new { success = false, err = "场次结束时间有效期不能大于三年" });
                        }

                        if (actSession.SessionStartTime < model.SignStartTime)
                        {
                            return Json(new { success = false, err = "场次开始时间不能早于报名开始时间" });
                        }
                    }
                    #region 新增
                    model.Article = strArticle;
                    model.CreateTime = DateTime.Now;
                    model.CreatorID = Identity.CMSUser.ID;
                    model.Creator = Identity.CMSUser.Name;
                    model.UpdateTime = model.CreateTime;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;
                    model.Status = Status.Freezed;
                    model.Version = 5;
                    model.IsMerchantCreation = false;
                    model.IsUseScope = true;
                    model.IsOpenScope = true;
                    model.ScopeType = 1;
                    model.ShopIDList = new List<long>();
                    model.CouponRuleIdList = new List<long>();
                    model.PromotionCoupons = new List<PromotionCoupon>();

                    if (model.IsWriteRI && !string.IsNullOrEmpty(signFieldData))
                    {
                        model.PSingleFieldList = new List<PromotionSignField>();
                        var signFields = JsonConvert.DeserializeObject<List<PromotionSignField>>(signFieldData);
                        var signFieldList = await promotionSignFieldRepo.GetList(model.MallID);
                        foreach (var sf in signFields)
                        {
                            var md = signFieldList.Find(x => x.ID == sf.ID);
                            if (md != null)
                            {
                                md.Desc = sf.Desc;
                                md.Icon = sf.Icon;
                                md.IsMust = sf.IsMust;
                                model.PSingleFieldList.Add(md);
                            }
                        }
                    }

                    await promotionRepo.InsertAsync(model);

                    await EditLabel(actEn: model, labelItems: labelItems);

                    var oldomcc = model.ToBsonDocument();

                    #region 场次券
                    if (model.IsNeedSign)
                    {
                        switch (sessionType)
                        {
                            case PromotionSessionType.Single:
                                await promotionSessionRepo.InsertSession(model, actSession, Identity.CMSUser.ID, Identity.CMSUser.Name);
                                break;
                            case PromotionSessionType.Multi:
                                {
                                    //根据FlagID更新PromotionID
                                    await promotionSessionRepo.UpdateByFlagID(model, flagId);
                                    //更新编辑数据
                                    await promotionSessionRepo.EditSessionForEdit(model.ID, flagId);
                                }
                                break;
                            case PromotionSessionType.Cycle:
                                await promotionSessionRepo.InsertSession(model, actSession, Identity.CMSUser.ID, Identity.CMSUser.Name);
                                break;
                            default:
                                break;
                        }
                    }
                    #endregion

                    #region 券投放

                    if (rewardPlanModel != null && rewardPlanModel.Count > 0 && model.UsedForType == PromotionUsedForType.Activity)
                    {
                        //报名人数
                        long countYes = await promotionSignRepo.GetCount(model.MallID, null, null, null, null, model.ID, isNormal: false);
                        if (countYes > rewardPlan.UseNumber)
                        {
                            return Json(new { success = flag, err = "投放量不能小于已发出的券的数量（" + countYes + "张）" });
                        }
                    }

                    if (rewardPlanModel != null && rewardPlanModel.Count > 0)  //有新增的券 才去调用 ，没有不调用
                    {
                        ICouponService coupon = null;

                        if (model.CouponSysType == 2)
                        {
                            //创建集团券
                           // coupon = new GroupCouponService(model.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
                        }
                        else
                        {
                            //创建猫酷券
                            coupon = new MallcooCouponService(model.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
                        }

                        var result = await CouponBusiness.Instance.PutInRewardPlanList(coupon, null, model);
                        if (result.code == 1)
                        {
                            model.RewardPlanList = result.newRewardPlan;
                        }
                        else
                        {
                            err = result.msg;
                        }
                    }

                    #endregion

                    if (!string.IsNullOrEmpty(err))
                    {
                        //如果新增投放出错,则把投放的数据置空，且把状态更改为冻结
                        await promotionRepo.ModifyActivitySomeStatus(id: model.ID);
                        return Json(new { success = flag, err = err });
                    }

                    model.Status = Status.Normal;
                    model.Version = 5;
                    await promotionRepo.UpdateAsync(t => t.ID == model.ID, model, oldomcc);

                    #region 根据活动ID查询场次信息 
                    var cacheSessionList = await promotionSessionRepo.GetListByMallIDPromotionID(mallId: model.MallID, promotionId: model.ID);
                    if (cacheSessionList != null && cacheSessionList.Count > 0)
                    {
                        foreach (var item in cacheSessionList)
                        {
                            var cacheKey = string.Format("HD_{0}_{1}", item.PromotionID, item.ID);
                            TimeSpan ts = DateTime.Now.Date.AddDays(1) - DateTime.Now;
                            if (ts.Ticks > 0)
                            {
                                //redis场次名额增加10%;
                                long remaindCount = item.RemainCount + (int)(item.RemainCount * 0.1);
                                //设置场次数量
                                Cache.PromotionCache.Instance.SetAsync(cacheKey, remaindCount, ts);
                            }
                        }
                    }
                    #endregion

                    flag = true;

                    #region 查看是否有优惠核心
                    if (!string.IsNullOrEmpty(model.CommpageID))
                    {
                        var setParam = new Park.DiscountService.ContractModel.DiscountCore.BaseConfigInfoRequest()
                        {
                            MallID = model.MallID,
                            BaseConfigInfoID = model.CommpageID,
                            BusinessID = model.ID.ToString()
                        };
                        try
                        {
                            var result = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.DiscountSetInfo(setParam);
                            if (result.Code != 1)
                            {
                                await promotionRepo.SetCommpageID(promotionID: model.ID, commpageID: "");
                                return Json(new { success = false, isGoToList = true, err = "设置参与权益限制失败" });
                            }
                        }
                        catch
                        {
                            // 设置优惠核心超时置为失败
                            await promotionRepo.SetCommpageID(promotionID: model.ID, commpageID: "");
                            return Json(new { success = false, isGoToList = true, err = "设置参与权益限制失败" });
                        }
                    }
                    #endregion

                    #endregion
                    await UpdateScope(actID: model.ID, mallID: model.MallID);
                }
                else//修改
                {
                    if (model.IsNeedSign && model.SessionType == PromotionSessionType.Multi)
                    {
                        // 查找场次数据
                        var isHasLessThanZeroRemaind = await promotionSessionRepo.IsHasRemainCountLessThanZero(model.MallID, activityID: model.ID);
                        if (isHasLessThanZeroRemaind)
                        {
                            return Json(new { success = flag, err = "券数量设置异常,请刷新页面重试" });
                        }
                    }

                    //报名人数不能小于已报名人数
                    if (model.UsedForType == PromotionUsedForType.Activity)
                    {
                        var auditStats = new List<AuditStatus> { AuditStatus.NotAudit, AuditStatus.AuditYes, AuditStatus.NoNeedAudit };
                        long signedCount = await promotionSignRepo.GetCount(model.MallID, auditStats, model.ID);
                        if (signedCount > 0 && model.IsNeedSign == false)
                        {
                            return Json(new { success = flag, err = "不能设置为不需要报名，已有" + signedCount + "人报名" });
                        }
                        if (signedCount > 0 && model.IsNeedSign && signedCount > rewardPlan.UseNumber)
                        {
                            return Json(new { success = flag, err = "报名人数不能小于已报名人数，已有" + signedCount + "人报名" });
                        }
                    }

                    //get
                    var orginModel = await promotionRepo.GetAsync(model.ID);
                    var oldomcc = orginModel.ToBsonDocument();

                    #region 券投放

                    if (rewardPlanModel != null && rewardPlanModel.Count > 0 && model.UsedForType == PromotionUsedForType.Activity)
                    {
                        //报名人数
                        long countYes = await promotionSignRepo.GetCount(model.MallID, null, null, AuditStatus.AuditYes, null, model.ID, isNormal: false);
                        if (countYes > rewardPlanModel[0].UseNumber)
                        {
                            return Json(new { success = flag, err = "投放量不能小于已发出的券的数量（" + countYes + "张）" });
                        }
                    }

                    if (rewardPlanModel != null && rewardPlanModel.Count > 0)  //有新增的券 才去调用 ，没有不调用
                    {
                        ICouponService coupon = null;

                        if (model.CouponSysType == 2)
                        {
                            //创建集团券
                            //coupon = new GroupCouponService(model.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
                        }
                        else
                        {
                            //创建猫酷券
                            coupon = new MallcooCouponService(model.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
                        }

                        //去投放
                        var result = await CouponBusiness.Instance.PutInRewardPlanList(coupon, orginModel, model);
                        if (result.code == 1)
                        {
                            model.RewardPlanList = result.newRewardPlan;
                        }
                        else
                        {
                            err = result.msg;
                        }

                    }
                    #endregion

                    if (!string.IsNullOrEmpty(err))
                    {
                        return Json(new { success = flag, err = err });
                    }

                    #region 场次券
                    if (model.IsNeedSign)
                    {
                        #region 修改redis数据

                        #region 先查询场次数据
                        if (sessionType == PromotionSessionType.Single)
                        {
                            #region 单场次

                            if (actSession.ID == 0)
                            {
                                await InsertSession(actSession);
                            }

                            //单场次需要比较前后差值看修改了多少
                            var sessionBeforeEn = await promotionSessionRepo.GetAsync(id: actSession.ID);
                            #region 查询场次Session
                            var cacheKey = string.Format("HD_{0}_{1}", sessionBeforeEn.PromotionID, sessionBeforeEn.ID);
                            //判断key是否存在
                            bool isKeyExist = Cache.PromotionCache.Instance.IsKeyExists(key: cacheKey);
                            if (isKeyExist)
                            {
                                #region 增减库存
                                int changeCount = actSession.TotalCount - sessionBeforeEn.TotalCount;
                                await Cache.PromotionCache.Instance.SetAsync(key: cacheKey, value: changeCount);
                                #endregion
                            }
                            else
                            {
                                #region 设置库存
                                TimeSpan ts = DateTime.Now.Date.AddDays(1) - DateTime.Now;//redis场次名额增加20%;
                                if (ts.Ticks > 0)
                                {
                                    long remaindCount = sessionBeforeEn.RemainCount + (int)(sessionBeforeEn.RemainCount * 0.2);
                                    Cache.PromotionCache.Instance.SetAsync(key: cacheKey, value: remaindCount, timeSpan: ts);
                                }
                                #endregion
                            }
                            #endregion

                            #endregion
                        }
                        else if (sessionType == PromotionSessionType.Multi)
                        {
                            #region 多场次
                            TimeSpan ts = DateTime.Now.Date.AddDays(1) - DateTime.Now;
                            //查询活动下所有的场次信息
                            var cacheSessionList = await promotionSessionRepo.GetListByMallIDPromotionID(mallId: model.MallID, promotionId: model.ID);
                            if (cacheSessionList != null && cacheSessionList.Count > 0)
                            {
                                //取到正常的Session数据
                                var normalSessionList = cacheSessionList.FindAll(x => x.IsPreDel == false);
                                if (normalSessionList != null && normalSessionList.Count > 0)
                                {
                                    #region 查看是否有库存修改
                                    foreach (var item in normalSessionList)
                                    {
                                        #region 查询场次Session
                                        var cacheKey = string.Format("HD_{0}_{1}", item.PromotionID, item.ID);
                                        //判断key是否存在
                                        bool isKeyExist = Cache.PromotionCache.Instance.IsKeyExists(key: cacheKey);
                                        #endregion
                                        if (isKeyExist)
                                        {
                                            if (item.IsPreEdit)
                                            {
                                                #region 增减库存
                                                await Cache.PromotionCache.Instance.SetAsync(key: cacheKey, value: item.ChangeCount);
                                                #endregion
                                            }
                                        }
                                        else
                                        {
                                            #region 找不到则新增缓存
                                            if (ts.Ticks > 0)
                                            {
                                                //redis场次名额增加20%;
                                                long remaindCount = item.RemainCount + (int)(item.RemainCount * 0.2);
                                                Cache.PromotionCache.Instance.SetAsync(key: cacheKey, value: remaindCount, timeSpan: ts);
                                            }
                                            #endregion
                                        }
                                    }
                                    #endregion
                                }
                            }
                            //查询flagId标记
                            var cacheSessionListFlag = await promotionSessionRepo.GetPromotionSessionByFlag(flagId: flagId, mallID: model.MallID);
                            if (cacheSessionListFlag != null && cacheSessionListFlag.Count > 0)
                            {
                                #region 新增
                                foreach (var item in cacheSessionListFlag)
                                {
                                    if (ts.Ticks > 0)
                                    {
                                        var cacheKey = string.Format("HD_{0}_{1}", item.PromotionID, item.ID);
                                        long remaindCount = item.RemainCount + (int)(item.RemainCount * 0.2);
                                        Cache.PromotionCache.Instance.SetAsync(key: cacheKey, value: remaindCount, timeSpan: ts);
                                    }
                                }
                                #endregion
                            }
                            #endregion
                        }
                        else if (sessionType == PromotionSessionType.Cycle)
                        {
                            #region 周期场次 (与单场次逻辑暂时一致，单开一条路省的混乱)

                            if (actSession.ID == 0)
                            {
                                await InsertSession(actSession);
                            }

                            //周期场次需要比较前后差值看修改了多少
                            var sessionBeforeEn = await promotionSessionRepo.GetAsync(id: actSession.ID);
                            #region 查询场次Session
                            var cacheKey = string.Format("HD_{0}_{1}", sessionBeforeEn.PromotionID, sessionBeforeEn.ID);
                            //判断key是否存在
                            bool isKeyExist = Cache.PromotionCache.Instance.IsKeyExists(key: cacheKey);
                            if (isKeyExist)
                            {
                                #region 增减库存
                                int changeCount = actSession.TotalCount - sessionBeforeEn.TotalCount;
                                await Cache.PromotionCache.Instance.SetAsync(key: cacheKey, value: changeCount);
                                #endregion
                            }
                            else
                            {
                                #region 设置库存
                                TimeSpan ts = DateTime.Now.Date.AddDays(1) - DateTime.Now;//redis场次名额增加20%;
                                if (ts.Ticks > 0)
                                {
                                    long remaindCount = sessionBeforeEn.RemainCount + (int)(sessionBeforeEn.RemainCount * 0.2);
                                    Cache.PromotionCache.Instance.SetAsync(key: cacheKey, value: remaindCount, timeSpan: ts);
                                }
                                #endregion
                            }
                            #endregion

                            #endregion
                        }
                        #endregion

                        #endregion


                        switch (sessionType)
                        {
                            case PromotionSessionType.Single:
                                //新增单场次
                                await promotionSessionRepo.UpdateInsertSession(model, actSession, Identity.CMSUser.ID, Identity.CMSUser.Name);
                                break;
                            case PromotionSessionType.Multi:
                                {
                                    //根据FlagID更新PromotionID
                                    await promotionSessionRepo.UpdateByFlagID(model, flagId);
                                    //删除已标的
                                    await promotionSessionRepo.DeleteSessionForEdit(model.MallID, model.ID);
                                    //更新编辑数据
                                    await promotionSessionRepo.EditSessionForEdit(model.ID, flagId);
                                }
                                break;
                            case PromotionSessionType.Cycle:
                                //新增周期场次
                                await promotionSessionRepo.UpdateInsertSession(model, actSession, Identity.CMSUser.ID, Identity.CMSUser.Name);
                                break;
                            default:
                                break;
                        }
                    }

                    #endregion

                    //不修改的部分
                    model.IsGiftPackage = orginModel.IsGiftPackage;
                    model.MallID = orginModel.MallID;
                    //model.MallName = orginModel.MallName;
                    model.UsedForType = orginModel.UsedForType;
                    model.Status = orginModel.Status;//此处的修改不变更状态
                    model.CreateTime = orginModel.CreateTime;
                    model.CreatorID = orginModel.CreatorID;
                    model.Version = orginModel.Version;
                    model.Creator = orginModel.Creator;
                    if (string.IsNullOrEmpty(model.CommpageID))
                    {
                        model.CommpageID = orginModel.CommpageID;
                    }
                    //update
                    model.Article = strArticle;
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;

                    model.IsUseScope = orginModel.IsUseScope;
                    model.IsOpenScope = orginModel.IsOpenScope;
                    model.ScopeType = orginModel.ScopeType;
                    model.ShopIDList = orginModel.ShopIDList;
                    model.CouponRuleIdList = orginModel.CouponRuleIdList;
                    model.PromotionCoupons = orginModel.PromotionCoupons;
                    model.UserIdentityList ??= orginModel.UserIdentityList; //请求未提交用户身份时保留原配置

                    if (!model.IsNeedFee)
                    {
                        model.PayType = PromotionPayType.Free;
                    }

                    if (model.IsWriteRI && !string.IsNullOrEmpty(signFieldData))
                    {
                        model.PSingleFieldList = new List<PromotionSignField>();
                        var signFields = JsonConvert.DeserializeObject<List<PromotionSignField>>(signFieldData);
                        var signFieldList = await promotionSignFieldRepo.GetList(model.MallID);
                        foreach (var sf in signFields)
                        {
                            var md = signFieldList.Find(x => x.ID == sf.ID);
                            if (md != null)
                            {
                                //md.Desc = sf.Desc;
                                md.Icon = sf.Icon;
                                md.IsMust = sf.IsMust;
                                model.PSingleFieldList.Add(md);
                            }
                        }
                    }
                    if (orginModel.Status == Status.Normal)
                    {
                        // 冻结状态才能修改周期循环
                        model.IsSignCycleLimit = orginModel.IsSignCycleLimit;
                        model.CycleLimitType = orginModel.CycleLimitType;
                        model.CycleSessionLimit = orginModel.CycleSessionLimit;
                        model.CyclePersionLimit = orginModel.CyclePersionLimit;
                    }

                    await promotionRepo.UpdateAsync(model.ID, model);

                    if ((!orginModel.IsSignLimit.HasValue && model.IsSignLimit.HasValue) || (orginModel.IsSignLimit.HasValue && !model.IsSignLimit.HasValue) ||
                    (orginModel.IsSignLimit.HasValue && model.IsSignLimit.HasValue && orginModel.IsSignLimit.Value != model.IsSignLimit.Value) ||
                        (orginModel.IsSignLimit.HasValue && model.IsSignLimit.HasValue && orginModel.IsSignLimit.Value && orginModel.IsSignLimit.Value == model.IsSignLimit.Value && orginModel.IsSignCycleLimit != model.IsSignCycleLimit))
                    {
                        await ActCycleLimitBusiness.ClearLimitByAct(mallID: orginModel.MallID, actID: orginModel.ID);
                        await ActCycleLimitBusiness.AddOperateRecord(oldEn: orginModel, newEn: model, userID: Identity.CMSUser.ID, userName: Identity.CMSUser.Name);
                    }

                    await EditLabel(actEn: model, labelItems: labelItems);

                    #region 查看是否有优惠核心
                    if (!string.IsNullOrEmpty(model.CommpageID))
                    {
                        var setParam = new Park.DiscountService.ContractModel.DiscountCore.BaseConfigInfoRequest()
                        {
                            MallID = model.MallID,
                            BaseConfigInfoID = model.CommpageID,
                            BusinessID = model.ID.ToString()
                        };
                        try
                        {
                            var result = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.DiscountSetInfo(setParam);
                            if (result.Code != 1)
                            {
                                return Json(new { success = false, isGoToList = true, err = "设置参与权益限制失败" });
                            }
                        }
                        catch
                        {
                            return Json(new { success = false, isGoToList = true, err = "设置参与权益限制超时,请重试" });
                        }
                    }
                    #endregion

                    flag = true;

                    #region 活动修改
                    try
                    {
                        // 查询父分类数据
                        var parentCategory = await cgRepo.GetParentCategory(mallid: model.MallID);
                        if (parentCategory != null && model.IsNeedSign)
                        {
                            // 报名提醒预计推送时间
                            var signEstimateTime = DateTime.Now;
                            if (parentCategory.SendTimeType == 1)
                            {
                                #region 活动前多少天
                                var parentPreTime = parentCategory.PreTime.Value;
                                signEstimateTime = model.SignStartTime.Value
                                                        .AddHours(parentPreTime.Hour)
                                                        .AddMinutes(parentPreTime.Minute)
                                                        .AddSeconds(parentPreTime.Second);
                                #endregion
                            }
                            else
                            {
                                #region 活动前多少小时
                                signEstimateTime = model.SignStartTime.Value.AddHours(-parentCategory.PreHours);
                                #endregion
                            }
                            // 修改报名提醒记录数据
                            await activityRemindRepo.ModifySignRemind(mallId: model.MallID, activityID: model.ID, estimateTime: signEstimateTime);
                        }
                    }
                    catch
                    {

                    }
                    #endregion


                    if (orginModel.IsUseScope)
                    {
                        await UpdateScope(actID: model.ID, mallID: model.MallID);
                    }
                }

                return Json(new { success = flag, err = err });
            }
            catch (Exception ex)
            {

                return Json(new { success = flag, err = ex.Message });
            }
        }

        /// <summary>
        /// 保存活动信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.PromotionEdit)]
        [System.Web.Mvc.ValidateInput(false)]
        public async Task<JsonResult> DoActivityEditV2([FromBody] DoActivityEditRequest request)
        {
            List<ActivityCycleSessionModelList> cycleSessionItems = new List<ActivityCycleSessionModelList>();
            try
            {
                if (!string.IsNullOrEmpty(request.CycleSessionItemsStr))
                    cycleSessionItems = Newtonsoft.Json.JsonConvert.DeserializeObject<List<ActivityCycleSessionModelList>>(request.CycleSessionItemsStr);
            }
            catch
            {

            }
            return await DoActivityEditAI(request.PostData, request.RewardPlanData, request.StrArticle, request.Pact, request.WxContent, request.WxTitle, request.SignFieldData, request.IsCopy, request.ActSessionData,request.FlagId, request.TotalCount, cycleSessionItems, request.MallID, request.LabelItems);
        }

        /// <summary>
        /// 保存活动基本信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.PromotionEdit)]
        [System.Web.Mvc.ValidateInput(false)]
        public async Task<JsonResult> DoActivityBasicEditV2([FromBody] DoActivityEditRequest request)
        {
            try
            {
                bool flag = false;
                var model = Newtonsoft.Json.JsonConvert.DeserializeObject<ActEntity>(request.PostData);
                if (model.WeixinRelay != null)
                {
                    model.WeixinRelay.Content = request.WxContent;
                    model.WeixinRelay.Title = request.WxTitle;
                }
                if (model.AppletRelay != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.AppletRelay.Title))
                    {
                        model.AppletRelay.Title = model.AppletRelay.Title.Replace("\r\n", "");
                    }
                    if (!string.IsNullOrWhiteSpace(model.AppletRelay.Content))
                    {
                        model.AppletRelay.Content = model.AppletRelay.Content.Replace("\r\n", "");
                    }
                }
                if (model.MallID != request.MallID)
                {
                    return Json(new { success = false, err = "商场与活动不匹配！" });
                }
                if (model.StartTime.AddYears(5) < model.EndTime)
                {
                    return Json(new { success = flag, err = "活动期限不能超过5年！" });
                }
                if ((model.ShowStartTime.HasValue && !model.ShowEndTime.HasValue) || (!model.ShowStartTime.HasValue && model.ShowEndTime.HasValue))
                {
                    return Json(new { success = flag, err = "展示时间要么都为空,要么都不为空！" });
                }
                var headPhotoError = await PrepareActivityHeadPhotos(model, request.PostData);
                if (headPhotoError != null)
                {
                    return Json(new { success = false, err = headPhotoError });
                }
                var identityError = PrepareUserIdentity(model, request.PostData);
                if (identityError != null)
                {
                    return Json(new { success = false, err = identityError });
                }
                if (string.IsNullOrWhiteSpace(model.Photo))
                {
                    return Json(new { success = flag, err = "请上传列表图片" });
                }
                if (string.IsNullOrEmpty(model.Pact))
                {
                    return Json(new { success = flag, err = "请填写活动规则" });
                }
                //富文本防Xss
                request.StrArticle = CommonBLL.AnitXssForRichText(request.StrArticle);
                model.Version = 2;//多场次
                if (!model.IsNeedSign)
                {
                    model.SessionType = 0;
                }
                model.IsMultiSession = model.SessionType == PromotionSessionType.Multi;
                var sessionType = model.SessionType;
                var orginModel = await promotionRepo.GetAsync(model.ID);
                var oldomcc = orginModel.ToBsonDocument();
                //不修改的部分
                model.IsGiftPackage = orginModel.IsGiftPackage;
                model.MallID = orginModel.MallID;
                //model.MallName = orginModel.MallName;
                model.UsedForType = orginModel.UsedForType;
                model.Status = orginModel.Status;//此处的修改不变更状态
                model.CreateTime = orginModel.CreateTime;
                model.CreatorID = orginModel.CreatorID;
                model.Version = orginModel.Version;
                model.Creator = orginModel.Creator;
                model.RewardPlanList = orginModel.RewardPlanList;
                if (string.IsNullOrEmpty(model.CommpageID))
                {
                    model.CommpageID = orginModel.CommpageID;
                }
                //update
                model.Article = request.StrArticle;
                model.UpdateTime = DateTime.Now;
                model.UpdatorID = Identity.CMSUser.ID;
                model.Updator = Identity.CMSUser.Name;

                model.IsUseScope = orginModel.IsUseScope;
                model.IsOpenScope = orginModel.IsOpenScope;
                model.ScopeType = orginModel.ScopeType;
                model.ShopIDList = orginModel.ShopIDList;
                model.CouponRuleIdList = orginModel.CouponRuleIdList;
                model.PromotionCoupons = orginModel.PromotionCoupons;
                model.UserIdentityList ??= orginModel.UserIdentityList; //请求未提交用户身份时保留原配置

                if (!model.IsNeedFee)
                {
                    model.PayType = PromotionPayType.Free;
                }
                if (orginModel.Status == Status.Normal)
                {
                    // 冻结状态才能修改周期循环
                    model.IsSignCycleLimit = orginModel.IsSignCycleLimit;
                    model.CycleLimitType = orginModel.CycleLimitType;
                    model.CycleSessionLimit = orginModel.CycleSessionLimit;
                    model.CyclePersionLimit = orginModel.CyclePersionLimit;
                }

                await promotionRepo.UpdateAsync(model.ID, model);

                await EditLabel(actEn: model, labelItems: request.LabelItems);

                return Json(new { success = true, err = "", pid = model.ID });
            }
            catch(Exception ex)
            {
                return Json(new { success = false, err = ex.Message, pid = 0 });
            }

        }


        public async Task<JsonResult> DoActivityEditAI(string postData, string rewardPlanData, string strArticle, string pact, string wxContent, string wxTitle, string signFieldData, bool isCopy, string actSessionData, string flagId, int totalCount = 0, List<ActivityCycleSessionModelList> cycleSessionItems = null, long mallID = 0, List<ActLabelItem> labelItems = null)
        {
            var flag = false;
            var err = "";
            List<string> errList_Voucher = new List<string>();//券投放错误信息
            if (!IsCanOperate(mallID))
            {
                return Json(new { success = flag, err = "账号没有操作该商场权限！" });
            }
            try
            {
                strArticle = System.Web.HttpUtility.UrlDecode(strArticle, System.Text.Encoding.UTF8);

                var model = Newtonsoft.Json.JsonConvert.DeserializeObject<ActEntity>(postData);
                model.Pact = pact;
                if (model.WeixinRelay != null)
                {
                    model.WeixinRelay.Content = wxContent;
                    model.WeixinRelay.Title = wxTitle;
                }
                if (model.AppletRelay != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.AppletRelay.Title))
                    {
                        model.AppletRelay.Title = model.AppletRelay.Title.Replace("\r\n", "");
                    }
                    if (!string.IsNullOrWhiteSpace(model.AppletRelay.Content))
                    {
                        model.AppletRelay.Content = model.AppletRelay.Content.Replace("\r\n", "");
                    }
                }
                if (model.MallID != mallID)
                {
                    return Json(new { success = flag, err = "商场与活动不匹配！" });
                }
                //优惠时间只选日期不到时分秒，默认结束时间、展示结束时间为23分59分
                if (model.UsedForType == PromotionUsedForType.Promotion)
                {
                    if (model.MemberLimit.IsGetLimit && model.MemberLimit.LimitType == 2 && model.MemberLimit.RegisterTimeEnd.HasValue)
                    {
                        model.MemberLimit.RegisterTimeEnd = model.MemberLimit.RegisterTimeEnd.Value.AddHours(23).AddMinutes(59).AddSeconds(59);
                    }
                }
                if (model.StartTime.AddYears(5) < model.EndTime)
                {
                    return Json(new { success = flag, err = "活动期限不能超过5年！" });
                }
                if ((model.ShowStartTime.HasValue && !model.ShowEndTime.HasValue) || (!model.ShowStartTime.HasValue && model.ShowEndTime.HasValue))
                {
                    return Json(new { success = flag, err = "展示时间要么都为空,要么都不为空！" });
                }
                var headPhotoError = await PrepareActivityHeadPhotos(model, postData);
                if (headPhotoError != null)
                {
                    return Json(new { success = false, err = headPhotoError });
                }
                var identityError = PrepareUserIdentity(model, postData);
                if (identityError != null)
                {
                    return Json(new { success = false, err = identityError });
                }
                if (string.IsNullOrWhiteSpace(model.Photo))
                {
                    return Json(new { success = flag, err = "请上传列表图片" });
                }
                if (string.IsNullOrEmpty(strArticle))
                {
                    if (model.UsedForType == PromotionUsedForType.Promotion)
                    {
                        return Json(new { success = flag, err = "请填写优惠详情" });
                    }
                    else if (model.UsedForType == PromotionUsedForType.Activity)
                    {
                        return Json(new { success = flag, err = "请填写活动详情" });
                    }
                }
                if (string.IsNullOrEmpty(model.Pact))
                {
                    if (model.UsedForType == PromotionUsedForType.Promotion)
                    {
                        return Json(new { success = flag, err = "请填写优惠规则" });
                    }
                    else if (model.UsedForType == PromotionUsedForType.Activity)
                    {
                        return Json(new { success = flag, err = "请填写活动规则" });
                    }
                }

                //富文本防Xss
                strArticle = CommonBLL.AnitXssForRichText(strArticle);
                if (isCopy)
                {
                    model.ID = 0;
                }

                //--------多场次相关---------//
                model.Version = 2;//多场次
                if (!model.IsNeedSign)
                {
                    model.SessionType = 0;
                }
                model.IsMultiSession = model.SessionType == PromotionSessionType.Multi;
                var sessionType = model.SessionType;
                PromotionSession actSession = null;
                List<RewardPlan> rewardPlanModel = null;
                RewardPlan rewardPlan = null;

                if (model.IsNeedSign)
                {
                    model.IsDeductionBonus = (model.PayType == PromotionPayType.AllBonus || model.PayType == PromotionPayType.Mixed) ? true : false;

                    if (sessionType == PromotionSessionType.Multi && string.IsNullOrEmpty(actSessionData))
                    {
                        return Json(new { success = false, err = "请填场次信息" });
                    }

                    actSession = Newtonsoft.Json.JsonConvert.DeserializeObject<PromotionSession>(actSessionData);

                    #region 场次券投放量计算及判断

                    if (!string.IsNullOrEmpty(rewardPlanData))
                    {
                        rewardPlanModel = JsonConvert.DeserializeObject<List<RewardPlan>>(rewardPlanData, settings);

                    }
                    model.RewardPlanList = rewardPlanModel;

                    rewardPlan = model.RewardPlanList.FirstOrDefault();//活动只能配置一张券
                    rewardPlan.UseNumber = totalCount;
                    #endregion
                }
                if (model.IsNeedSign && model.SessionType == PromotionSessionType.Multi && model.MultiSessionType == 1)
                {
                    return await DoActivityCycleEdit(model, strArticle, signFieldData, rewardPlan, cycleSessionItems, labelItems);
                }
                if (model.ID == 0)//新增
                {
                    if (model.IsNeedSign && model.SessionType != PromotionSessionType.Multi)
                    {
                        if (actSession.SessionEndTime.AddHours(-1) > DateTime.Now.AddYears(3))
                        {
                            return Json(new { success = false, err = "场次结束时间有效期不能大于三年" });
                        }

                        if (actSession.SessionStartTime < model.SignStartTime)
                        {
                            return Json(new { success = false, err = "场次开始时间不能早于报名开始时间" });
                        }
                    }
                    #region 新增
                    model.Article = strArticle;
                    model.CreateTime = DateTime.Now;
                    model.CreatorID = Identity.CMSUser.ID;
                    model.Creator = Identity.CMSUser.Name;
                    model.UpdateTime = model.CreateTime;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;
                    model.Status = Status.Freezed;
                    model.Version = 5;
                    model.IsMerchantCreation = false;
                    model.IsUseScope = true;
                    model.IsOpenScope = true;
                    model.ScopeType = 1;
                    model.ShopIDList = new List<long>();
                    model.CouponRuleIdList = new List<long>();
                    model.PromotionCoupons = new List<PromotionCoupon>();

                    if (model.IsWriteRI && !string.IsNullOrEmpty(signFieldData))
                    {
                        model.PSingleFieldList = new List<PromotionSignField>();
                        var signFields = JsonConvert.DeserializeObject<List<PromotionSignField>>(signFieldData);
                        var signFieldList = await promotionSignFieldRepo.GetList(model.MallID);
                        foreach (var sf in signFields)
                        {
                            var md = signFieldList.Find(x => x.ID == sf.ID);
                            if (md != null)
                            {
                                md.Desc = sf.Desc;
                                md.Icon = sf.Icon;
                                md.IsMust = sf.IsMust;
                                model.PSingleFieldList.Add(md);
                            }
                        }
                    }

                    await promotionRepo.InsertAsync(model);

                    await EditLabel(actEn: model, labelItems: labelItems);

                    var oldomcc = model.ToBsonDocument();

                    #region 场次券
                    if (model.IsNeedSign)
                    {
                        switch (sessionType)
                        {
                            case PromotionSessionType.Single:
                                await promotionSessionRepo.InsertSession(model, actSession, Identity.CMSUser.ID, Identity.CMSUser.Name);
                                break;
                            case PromotionSessionType.Multi:
                                {
                                    //根据FlagID更新PromotionID
                                    await promotionSessionRepo.UpdateByFlagID(model, flagId);
                                    //更新编辑数据
                                    await promotionSessionRepo.EditSessionForEdit(model.ID, flagId);
                                }
                                break;
                            case PromotionSessionType.Cycle:
                                await promotionSessionRepo.InsertSession(model, actSession, Identity.CMSUser.ID, Identity.CMSUser.Name);
                                break;
                            default:
                                break;
                        }
                    }
                    #endregion

                    #region 券投放

                    if (rewardPlanModel != null && rewardPlanModel.Count > 0 && model.UsedForType == PromotionUsedForType.Activity)
                    {
                        //报名人数
                        long countYes = await promotionSignRepo.GetCount(model.MallID, null, null, null, null, model.ID, isNormal: false);
                        if (countYes > rewardPlan.UseNumber)
                        {
                            return Json(new { success = flag, err = "投放量不能小于已发出的券的数量（" + countYes + "张）" });
                        }
                    }

                    if (rewardPlanModel != null && rewardPlanModel.Count > 0)  //有新增的券 才去调用 ，没有不调用
                    {
                        ICouponService coupon = null;

                        if (model.CouponSysType == 2)
                        {
                            //创建集团券
                            // coupon = new GroupCouponService(model.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
                        }
                        else
                        {
                            //创建猫酷券
                            coupon = new MallcooCouponService(model.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
                        }

                        var result = await CouponBusiness.Instance.PutInRewardPlanList(coupon, null, model);
                        if (result.code == 1)
                        {
                            model.RewardPlanList = result.newRewardPlan;
                        }
                        else
                        {
                            err = result.msg;
                        }
                    }

                    #endregion

                    if (!string.IsNullOrEmpty(err))
                    {
                        //如果新增投放出错,则把投放的数据置空，且把状态更改为冻结
                        await promotionRepo.ModifyActivitySomeStatus(id: model.ID);
                        return Json(new { success = flag, err = err });
                    }

                    //model.Status = Status.Normal;
                    model.Version = 5;
                    await promotionRepo.UpdateAsync(t => t.ID == model.ID, model, oldomcc);

                    #region 根据活动ID查询场次信息 
                    var cacheSessionList = await promotionSessionRepo.GetListByMallIDPromotionID(mallId: model.MallID, promotionId: model.ID);
                    if (cacheSessionList != null && cacheSessionList.Count > 0)
                    {
                        foreach (var item in cacheSessionList)
                        {
                            var cacheKey = string.Format("HD_{0}_{1}", item.PromotionID, item.ID);
                            TimeSpan ts = DateTime.Now.Date.AddDays(1) - DateTime.Now;
                            if (ts.Ticks > 0)
                            {
                                //redis场次名额增加10%;
                                long remaindCount = item.RemainCount + (int)(item.RemainCount * 0.1);
                                //设置场次数量
                                Cache.PromotionCache.Instance.SetAsync(cacheKey, remaindCount, ts);
                            }
                        }
                    }
                    #endregion

                    flag = true;

                    #region 查看是否有优惠核心
                    if (!string.IsNullOrEmpty(model.CommpageID))
                    {
                        var setParam = new Park.DiscountService.ContractModel.DiscountCore.BaseConfigInfoRequest()
                        {
                            MallID = model.MallID,
                            BaseConfigInfoID = model.CommpageID,
                            BusinessID = model.ID.ToString()
                        };
                        try
                        {
                            var result = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.DiscountSetInfo(setParam);
                            if (result.Code != 1)
                            {
                                await promotionRepo.SetCommpageID(promotionID: model.ID, commpageID: "");
                                return Json(new { success = false, isGoToList = true, err = "设置参与权益限制失败" });
                            }
                        }
                        catch
                        {
                            // 设置优惠核心超时置为失败
                            await promotionRepo.SetCommpageID(promotionID: model.ID, commpageID: "");
                            return Json(new { success = false, isGoToList = true, err = "设置参与权益限制失败" });
                        }
                    }
                    #endregion

                    #endregion
                    await UpdateScope(actID: model.ID, mallID: model.MallID);
                }
                else//修改
                {
                    if (model.IsNeedSign && model.SessionType == PromotionSessionType.Multi)
                    {
                        // 查找场次数据
                        var isHasLessThanZeroRemaind = await promotionSessionRepo.IsHasRemainCountLessThanZero(model.MallID, activityID: model.ID);
                        if (isHasLessThanZeroRemaind)
                        {
                            return Json(new { success = flag, err = "券数量设置异常,请刷新页面重试" });
                        }
                    }

                    //报名人数不能小于已报名人数
                    if (model.UsedForType == PromotionUsedForType.Activity)
                    {
                        var auditStats = new List<AuditStatus> { AuditStatus.NotAudit, AuditStatus.AuditYes, AuditStatus.NoNeedAudit };
                        long signedCount = await promotionSignRepo.GetCount(model.MallID, auditStats, model.ID);
                        if (signedCount > 0 && model.IsNeedSign == false)
                        {
                            return Json(new { success = flag, err = "不能设置为不需要报名，已有" + signedCount + "人报名" });
                        }
                        if (signedCount > 0 && model.IsNeedSign && signedCount > rewardPlan.UseNumber)
                        {
                            return Json(new { success = flag, err = "报名人数不能小于已报名人数，已有" + signedCount + "人报名" });
                        }
                    }

                    //get
                    var orginModel = await promotionRepo.GetAsync(model.ID);
                    var oldomcc = orginModel.ToBsonDocument();

                    #region 券投放

                    if (rewardPlanModel != null && rewardPlanModel.Count > 0 && model.UsedForType == PromotionUsedForType.Activity)
                    {
                        //报名人数
                        long countYes = await promotionSignRepo.GetCount(model.MallID, null, null, AuditStatus.AuditYes, null, model.ID, isNormal: false);
                        if (countYes > rewardPlanModel[0].UseNumber)
                        {
                            return Json(new { success = flag, err = "投放量不能小于已发出的券的数量（" + countYes + "张）" });
                        }
                    }

                    if (rewardPlanModel != null && rewardPlanModel.Count > 0)  //有新增的券 才去调用 ，没有不调用
                    {
                        ICouponService coupon = null;

                        if (model.CouponSysType == 2)
                        {
                            //创建集团券
                            //coupon = new GroupCouponService(model.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
                        }
                        else
                        {
                            //创建猫酷券
                            coupon = new MallcooCouponService(model.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
                        }

                        //去投放
                        var result = await CouponBusiness.Instance.PutInRewardPlanList(coupon, orginModel, model);
                        if (result.code == 1)
                        {
                            model.RewardPlanList = result.newRewardPlan;
                        }
                        else
                        {
                            err = result.msg;
                        }

                    }
                    #endregion

                    if (!string.IsNullOrEmpty(err))
                    {
                        return Json(new { success = flag, err = err });
                    }

                    #region 场次券
                    if (model.IsNeedSign)
                    {
                        #region 修改redis数据

                        #region 先查询场次数据
                        if (sessionType == PromotionSessionType.Single)
                        {
                            #region 单场次

                            if (actSession.ID == 0)
                            {
                                await InsertSession(actSession);
                            }

                            //单场次需要比较前后差值看修改了多少
                            var sessionBeforeEn = await promotionSessionRepo.GetAsync(id: actSession.ID);
                            #region 查询场次Session
                            var cacheKey = string.Format("HD_{0}_{1}", sessionBeforeEn.PromotionID, sessionBeforeEn.ID);
                            //判断key是否存在
                            bool isKeyExist = Cache.PromotionCache.Instance.IsKeyExists(key: cacheKey);
                            if (isKeyExist)
                            {
                                #region 增减库存
                                int changeCount = actSession.TotalCount - sessionBeforeEn.TotalCount;
                                await Cache.PromotionCache.Instance.SetAsync(key: cacheKey, value: changeCount);
                                #endregion
                            }
                            else
                            {
                                #region 设置库存
                                TimeSpan ts = DateTime.Now.Date.AddDays(1) - DateTime.Now;//redis场次名额增加20%;
                                if (ts.Ticks > 0)
                                {
                                    long remaindCount = sessionBeforeEn.RemainCount + (int)(sessionBeforeEn.RemainCount * 0.2);
                                    Cache.PromotionCache.Instance.SetAsync(key: cacheKey, value: remaindCount, timeSpan: ts);
                                }
                                #endregion
                            }
                            #endregion

                            #endregion
                        }
                        else if (sessionType == PromotionSessionType.Multi)
                        {
                            #region 多场次
                            TimeSpan ts = DateTime.Now.Date.AddDays(1) - DateTime.Now;
                            //查询活动下所有的场次信息
                            var cacheSessionList = await promotionSessionRepo.GetListByMallIDPromotionID(mallId: model.MallID, promotionId: model.ID);
                            if (cacheSessionList != null && cacheSessionList.Count > 0)
                            {
                                //取到正常的Session数据
                                var normalSessionList = cacheSessionList.FindAll(x => x.IsPreDel == false);
                                if (normalSessionList != null && normalSessionList.Count > 0)
                                {
                                    #region 查看是否有库存修改
                                    foreach (var item in normalSessionList)
                                    {
                                        #region 查询场次Session
                                        var cacheKey = string.Format("HD_{0}_{1}", item.PromotionID, item.ID);
                                        //判断key是否存在
                                        bool isKeyExist = Cache.PromotionCache.Instance.IsKeyExists(key: cacheKey);
                                        #endregion
                                        if (isKeyExist)
                                        {
                                            if (item.IsPreEdit)
                                            {
                                                #region 增减库存
                                                await Cache.PromotionCache.Instance.SetAsync(key: cacheKey, value: item.ChangeCount);
                                                #endregion
                                            }
                                        }
                                        else
                                        {
                                            #region 找不到则新增缓存
                                            if (ts.Ticks > 0)
                                            {
                                                //redis场次名额增加20%;
                                                long remaindCount = item.RemainCount + (int)(item.RemainCount * 0.2);
                                                Cache.PromotionCache.Instance.SetAsync(key: cacheKey, value: remaindCount, timeSpan: ts);
                                            }
                                            #endregion
                                        }
                                    }
                                    #endregion
                                }
                            }
                            //查询flagId标记
                            var cacheSessionListFlag = await promotionSessionRepo.GetPromotionSessionByFlag(flagId: flagId, mallID: model.MallID);
                            if (cacheSessionListFlag != null && cacheSessionListFlag.Count > 0)
                            {
                                #region 新增
                                foreach (var item in cacheSessionListFlag)
                                {
                                    if (ts.Ticks > 0)
                                    {
                                        var cacheKey = string.Format("HD_{0}_{1}", item.PromotionID, item.ID);
                                        long remaindCount = item.RemainCount + (int)(item.RemainCount * 0.2);
                                        Cache.PromotionCache.Instance.SetAsync(key: cacheKey, value: remaindCount, timeSpan: ts);
                                    }
                                }
                                #endregion
                            }
                            #endregion
                        }
                        else if (sessionType == PromotionSessionType.Cycle)
                        {
                            #region 周期场次 (与单场次逻辑暂时一致，单开一条路省的混乱)

                            if (actSession.ID == 0)
                            {
                                await InsertSession(actSession);
                            }

                            //周期场次需要比较前后差值看修改了多少
                            var sessionBeforeEn = await promotionSessionRepo.GetAsync(id: actSession.ID);
                            #region 查询场次Session
                            var cacheKey = string.Format("HD_{0}_{1}", sessionBeforeEn.PromotionID, sessionBeforeEn.ID);
                            //判断key是否存在
                            bool isKeyExist = Cache.PromotionCache.Instance.IsKeyExists(key: cacheKey);
                            if (isKeyExist)
                            {
                                #region 增减库存
                                int changeCount = actSession.TotalCount - sessionBeforeEn.TotalCount;
                                await Cache.PromotionCache.Instance.SetAsync(key: cacheKey, value: changeCount);
                                #endregion
                            }
                            else
                            {
                                #region 设置库存
                                TimeSpan ts = DateTime.Now.Date.AddDays(1) - DateTime.Now;//redis场次名额增加20%;
                                if (ts.Ticks > 0)
                                {
                                    long remaindCount = sessionBeforeEn.RemainCount + (int)(sessionBeforeEn.RemainCount * 0.2);
                                    Cache.PromotionCache.Instance.SetAsync(key: cacheKey, value: remaindCount, timeSpan: ts);
                                }
                                #endregion
                            }
                            #endregion

                            #endregion
                        }
                        #endregion

                        #endregion


                        switch (sessionType)
                        {
                            case PromotionSessionType.Single:
                                //新增单场次
                                await promotionSessionRepo.UpdateInsertSession(model, actSession, Identity.CMSUser.ID, Identity.CMSUser.Name);
                                break;
                            case PromotionSessionType.Multi:
                                {
                                    //根据FlagID更新PromotionID
                                    await promotionSessionRepo.UpdateByFlagID(model, flagId);
                                    //删除已标的
                                    await promotionSessionRepo.DeleteSessionForEdit(model.MallID, model.ID);
                                    //更新编辑数据
                                    await promotionSessionRepo.EditSessionForEdit(model.ID, flagId);
                                }
                                break;
                            case PromotionSessionType.Cycle:
                                //新增周期场次
                                await promotionSessionRepo.UpdateInsertSession(model, actSession, Identity.CMSUser.ID, Identity.CMSUser.Name);
                                break;
                            default:
                                break;
                        }
                    }

                    #endregion

                    //不修改的部分
                    model.IsGiftPackage = orginModel.IsGiftPackage;
                    model.MallID = orginModel.MallID;
                    //model.MallName = orginModel.MallName;
                    model.UsedForType = orginModel.UsedForType;
                    model.Status = orginModel.Status;//此处的修改不变更状态
                    model.CreateTime = orginModel.CreateTime;
                    model.CreatorID = orginModel.CreatorID;
                    model.Version = orginModel.Version;
                    model.Creator = orginModel.Creator;
                    if (string.IsNullOrEmpty(model.CommpageID))
                    {
                        model.CommpageID = orginModel.CommpageID;
                    }
                    //update
                    model.Article = strArticle;
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;

                    model.IsUseScope = orginModel.IsUseScope;
                    model.IsOpenScope = orginModel.IsOpenScope;
                    model.ScopeType = orginModel.ScopeType;
                    model.ShopIDList = orginModel.ShopIDList;
                    model.CouponRuleIdList = orginModel.CouponRuleIdList;
                    model.PromotionCoupons = orginModel.PromotionCoupons;
                    model.UserIdentityList ??= orginModel.UserIdentityList; //请求未提交用户身份时保留原配置

                    if (!model.IsNeedFee)
                    {
                        model.PayType = PromotionPayType.Free;
                    }

                    if (model.IsWriteRI && !string.IsNullOrEmpty(signFieldData))
                    {
                        model.PSingleFieldList = new List<PromotionSignField>();
                        var signFields = JsonConvert.DeserializeObject<List<PromotionSignField>>(signFieldData);
                        var signFieldList = await promotionSignFieldRepo.GetList(model.MallID);
                        foreach (var sf in signFields)
                        {
                            var md = signFieldList.Find(x => x.ID == sf.ID);
                            if (md != null)
                            {
                                //md.Desc = sf.Desc;
                                md.Icon = sf.Icon;
                                md.IsMust = sf.IsMust;
                                model.PSingleFieldList.Add(md);
                            }
                        }
                    }
                    if (orginModel.Status == Status.Normal)
                    {
                        // 冻结状态才能修改周期循环
                        model.IsSignCycleLimit = orginModel.IsSignCycleLimit;
                        model.CycleLimitType = orginModel.CycleLimitType;
                        model.CycleSessionLimit = orginModel.CycleSessionLimit;
                        model.CyclePersionLimit = orginModel.CyclePersionLimit;
                    }

                    await promotionRepo.UpdateAsync(model.ID, model);

                    if ((!orginModel.IsSignLimit.HasValue && model.IsSignLimit.HasValue) || (orginModel.IsSignLimit.HasValue && !model.IsSignLimit.HasValue) ||
                    (orginModel.IsSignLimit.HasValue && model.IsSignLimit.HasValue && orginModel.IsSignLimit.Value != model.IsSignLimit.Value) ||
                        (orginModel.IsSignLimit.HasValue && model.IsSignLimit.HasValue && orginModel.IsSignLimit.Value && orginModel.IsSignLimit.Value == model.IsSignLimit.Value && orginModel.IsSignCycleLimit != model.IsSignCycleLimit))
                    {
                        await ActCycleLimitBusiness.ClearLimitByAct(mallID: orginModel.MallID, actID: orginModel.ID);
                        await ActCycleLimitBusiness.AddOperateRecord(oldEn: orginModel, newEn: model, userID: Identity.CMSUser.ID, userName: Identity.CMSUser.Name);
                    }

                    await EditLabel(actEn: model, labelItems: labelItems);

                    #region 查看是否有优惠核心
                    if (!string.IsNullOrEmpty(model.CommpageID))
                    {
                        var setParam = new Park.DiscountService.ContractModel.DiscountCore.BaseConfigInfoRequest()
                        {
                            MallID = model.MallID,
                            BaseConfigInfoID = model.CommpageID,
                            BusinessID = model.ID.ToString()
                        };
                        try
                        {
                            var result = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.DiscountSetInfo(setParam);
                            if (result.Code != 1)
                            {
                                return Json(new { success = false, isGoToList = true, err = "设置参与权益限制失败" });
                            }
                        }
                        catch
                        {
                            return Json(new { success = false, isGoToList = true, err = "设置参与权益限制超时,请重试" });
                        }
                    }
                    #endregion

                    flag = true;

                    #region 活动修改
                    try
                    {
                        // 查询父分类数据
                        var parentCategory = await cgRepo.GetParentCategory(mallid: model.MallID);
                        if (parentCategory != null && model.IsNeedSign)
                        {
                            // 报名提醒预计推送时间
                            var signEstimateTime = DateTime.Now;
                            if (parentCategory.SendTimeType == 1)
                            {
                                #region 活动前多少天
                                var parentPreTime = parentCategory.PreTime.Value;
                                signEstimateTime = model.SignStartTime.Value
                                                        .AddHours(parentPreTime.Hour)
                                                        .AddMinutes(parentPreTime.Minute)
                                                        .AddSeconds(parentPreTime.Second);
                                #endregion
                            }
                            else
                            {
                                #region 活动前多少小时
                                signEstimateTime = model.SignStartTime.Value.AddHours(-parentCategory.PreHours);
                                #endregion
                            }
                            // 修改报名提醒记录数据
                            await activityRemindRepo.ModifySignRemind(mallId: model.MallID, activityID: model.ID, estimateTime: signEstimateTime);
                        }
                    }
                    catch
                    {

                    }
                    #endregion


                    if (orginModel.IsUseScope)
                    {
                        await UpdateScope(actID: model.ID, mallID: model.MallID);
                    }
                }

                return Json(new { success = flag, err = err , pid = model.ID});
            }
            catch (Exception ex)
            {

                return Json(new { success = flag, err = ex.Message });
            }
        }

        #endregion

        #region 报名记录

        /// <summary>
        /// 活动报名列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionSignList)]
        public async Task<ActionResult> SignList(long? activityId)
        {
            bool isSign = false;
            if (activityId.HasValue)
            {
                DateTime nowTime = DateTime.Now;
                var entity = await promotionRepo.GetAsync(x => x.ID == activityId.Value);
                if (entity == null)
                {
                    return JsonError("活动不存在了,或者已经被删除");
                }
                ViewBag.promotion = entity;

                //审核通过人数
                long countYes = await promotionSignRepo.GetCount(entity.MallID, null, null, AuditStatus.AuditYes, null, entity.ID);
                ViewBag.AuditYesCount = countYes;
                //报名人数
                long count = await promotionSignRepo.GetCount(entity.MallID, null, null, null, null, entity.ID, isNormal: false);
                ViewBag.Count = count;
                //审核未通过人数
                long countNo = await promotionSignRepo.GetCount(entity.MallID, null, null, AuditStatus.AuditNo, null, entity.ID, isNormal: false);
                ViewBag.AuditNoCount = countNo;
                //待审核人数仅统计明确的待审核状态，不包含无审核状态的历史报名
                long countNotAudit = await promotionSignRepo.GetCount(entity.MallID, null, null, AuditStatus.NotAudit, null, entity.ID, isNormal: false);
                ViewBag.NotAuditCount = countNotAudit;

                var isPermissions = Util.CheckLoginUtil.IsHasPermission(Util.PermissionList.PromotionList);
                if (!isPermissions || entity.Status != Status.Normal || entity.IsDeductionBonus || entity.IsNeedCardType)
                {
                    isSign = false;
                }
                else
                {
                    isSign = true;
                }
                if (entity.IsNeedSign && (entity.SignStartTime >= nowTime || entity.SignEndTime <= nowTime))
                {
                    isSign = false;
                }

                //增加一个有效剩余库存 在需要报名时使用
                var effectiveCount = 0;
                if (entity.IsNeedSign)
                {
                    var sessionList = await promotionSessionRepo.GetListByMallIDPromotionID(mallId: entity.MallID, promotionId: entity.ID);
                    if (sessionList != null && sessionList.Count > 0)
                    {
                        var effectiveSessionList = sessionList.FindAll(x => x.SessionEndTime > DateTime.Now);
                        if (effectiveSessionList != null && effectiveSessionList.Count > 0)
                        {
                            effectiveCount = effectiveSessionList.Sum(o => o.RemainCount);
                        }
                    }
                }
                ViewBag.EffectiveCount = effectiveCount;
                if (entity.IsNeedSign && !entity.TotalCountLimit.HasValue && entity.RewardPlanList != null && entity.RewardPlanList.Count == 1)
                {
                    if (entity.SessionType == PromotionSessionType.Multi && entity.MultiSessionType == 1)
                    {
                        effectiveCount = effectiveCount > 0 ? effectiveCount : 0;
                        var cycleSessionList = await actCycleSessionRepo.GetSessionListByActivityID(mallId: entity.MallID, activityID: entity.ID);
                        var remark = $"{cycleSessionList.Sum(o => o.TotalCount)}人，剩余名额{cycleSessionList.Sum(o => o.RemainCount) + effectiveCount},有效名额{effectiveCount}";
                        ViewBag.ActRemark = remark;
                    }
                    else
                    {
                        long c = entity.IsAudit ? countYes : count;
                        var remark = entity.RewardPlanList[0].UseNumber + "人,剩余名额" + ((entity.RewardPlanList[0].UseNumber - c) > 0 ? (entity.RewardPlanList[0].UseNumber - c) : 0) + "人,有效名额" + (effectiveCount > 0 ? effectiveCount : 0) + "人";
                        ViewBag.ActRemark = remark;
                    }
                }
            }

            ViewBag.isSign = isSign;
            ViewBag.mallID = Identity.MallID;

            return View();
        }

        /// <summary>
        /// 活动报名列表
        /// </summary>
        /// <param name="MallId">商场ID</param>
        /// <param name="startTime">活动开始时间</param>
        /// <param name="endTime">活动结束时间</param>
        /// <param name="Name">活动名称</param>
        /// <param name="ID">活动ID</param>
        /// <param name="Status">状态</param>
        /// <param name="sf">排序字段 (_id[默认])</param>
        /// <param name="sd">排序方式 desc(倒序)[默认] asc(正序)</param>
        /// <param name="jsFunc"></param>
        /// <param name="PageIndex">页数</param>
        /// <param name="PageSize">数量</param>       
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionSignList)]
        public async Task<ActionResult> SignListView(long mallID, DateTime? startTime, DateTime? endTime, DateTime? sessionStartTime, DateTime? sessionEndTime, AuditStatus? auditStatus, bool? IsConsumed, long? promotionID, bool IsAudit, string sf, string sd, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            long count = 0;

            sf = string.IsNullOrEmpty(sf) ? "_id" : sf;
            sd = string.IsNullOrEmpty(sd) ? "desc" : sd;

            ViewBag.SortFiled = sf;
            ViewBag.SortDirection = sd;
            var list = await promotionSignRepo.GetList(mallID, startTime, endTime, auditStatus, IsConsumed, promotionID, sf, sd, pageIndex, pageSize, sessionStartTime, sessionEndTime, isNormal: false);
            ViewBag.List = list;
            count = await promotionSignRepo.GetCount(mallID, startTime, endTime, auditStatus, IsConsumed, promotionID, isNormal: false, sessionStartTime: sessionStartTime, sessionEndTime: sessionEndTime);
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.IsAudit = IsAudit;
            var _promotionID = 0l;
            if (list.Any())
            {
                var entity = await promotionRepo.GetAsync(x => x.ID == list[0].PromotionID);
                ViewBag.promotion = entity;
                _promotionID = entity.ID;
            }
            if (list != null && list.Count > 0)
            {
                var signIdList = list.Select(o => o.ID).ToList();
                var orderList = await promotionOrderRepo.GetOrderListBySignIdList(mallID: mallID, promotionId: _promotionID, signIdList: signIdList);
                if(orderList != null && orderList.Count > 0)
                {
                    foreach(var item in orderList)
                    {
                        if (!string.IsNullOrEmpty(item.IDCard))
                        {
                            item.IDCard = GetCardChart(item.IDCard);
                        }
                    }
                    ViewBag.OrderList = orderList;
                }
            }

            ViewBag.mallID = mallID;
            ViewBag.promotionID = promotionID;

            return View();
        }

        /// <summary>
        /// 查询活动报名记录列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionSignList)]
        public async Task<JsonResult> GetSignListByAI([FromBody] GetSignListRequest request)
        {
            var list = await promotionSignRepo.GetList(request.MallID, request.StartTime, request.EndTime, null, request.IsConsumed, request.PromotionID, "_id", "desc", request.PageIndex, request.PageSize, request.SessionStartTime, request.SessionEndTime, isNormal: false);
            return Json(new { success = true, data = list });
        }

        private string GetCardChart(string idCard)
        {
            if (string.IsNullOrEmpty(idCard))
            {
                return "";
            }
            else
            {
                try
                {
                    var idCardArr = idCard.Split(';');
                    if (idCardArr.Length == 1 && idCard.Length == 18)
                    {
                        return $"{idCard.Substring(0, 4)}****{idCard.Substring(idCard.Length - 4)}";
                    }
                    else
                    {
                        return GetDZCardHideChart(idCardArr);
                    }
                }
                catch
                {
                    return idCard;
                }
            }
        }
        /// <summary>
        /// 定制以分号隔开
        /// </summary>
        /// <param name="idCardArr"></param>
        /// <returns></returns>
        private string GetDZCardHideChart(string[] idCardArr)
        {
            var idCardStr = string.Empty;
            for (var i = 0; i < idCardArr.Length; i++)
            {
                int chartLength = idCardArr[i].Length / 3;
                if (string.IsNullOrEmpty(idCardStr))
                {
                    idCardStr = chartLength > 0 ? $"{idCardArr[i].Substring(0, chartLength)}****{idCardArr[i].Substring(idCardArr[i].Length - chartLength)}" : idCardArr[i];
                }
                else
                {
                    idCardStr += chartLength > 0 ? $";{idCardArr[i].Substring(0, chartLength)}****{idCardArr[i].Substring(idCardArr[i].Length - chartLength)}" : $";{idCardArr[i]}";
                }
            }
            return idCardStr;
        }

        #region 导出活动报名数据到excel
        /// <summary>
        /// 导出活动报名数据到excel
        /// </summary>
        /// <param name="MallId">商场ID</param>
        /// <param name="startTime">活动开始时间</param>
        /// <param name="endTime">活动结束时间</param>
        /// <param name="Name">活动名称</param>
        /// <param name="ID">活动ID</param>
        /// <param name="Status">状态</param>
        /// <param name="sf">排序字段 (_id[默认])</param>
        /// <param name="sd">排序方式 desc(倒序)[默认] asc(正序)</param>
        /// <param name="PageIndex">页数</param>
        /// <param name="PageSize">数量</param>       
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionSignList)]
        public async Task ExportSign1(long mallID, DateTime? startTime, DateTime? endTime, DateTime? sessionStartTime, DateTime? sessionEndTime, AuditStatus? auditStatus, bool? IsConsumed, long? promotionID, bool IsAudit, string sf, string sd)
        {
            try
            {
                //int pageIndex = 1;
                //int pageSize = 999999;

                long count = 0;

                sf = string.IsNullOrEmpty(sf) ? "_id" : sf;
                sd = string.IsNullOrEmpty(sd) ? "desc" : sd;

                count = await promotionSignRepo.GetCount(mallID, startTime, endTime, auditStatus, IsConsumed, promotionID, isNormal: false);

                var list = new List<PromotionSign>();
                if (count > 0)
                {
                    #region 每页1000条数据查询 
                    var pageSize = 1000;
                    //共有多少页
                    int totalPageSize = ((int)count - 1) / pageSize + 1;
                    for (var i = 1; i <= totalPageSize; i++)
                    {
                        var searchPageList = await promotionSignRepo.GetList(mallID: mallID, startTime: startTime, endTime: endTime, auditStatus: auditStatus, IsConsumed: IsConsumed, promotionID: promotionID,
                     sf: sf, sd: sd, pageIndex: i, pageSize: pageSize, sessionStartTime: sessionStartTime, sessionEndTime: sessionEndTime, isNormal: false);
                        if (searchPageList != null && searchPageList.Count > 0)
                        {
                            list.AddRange(searchPageList);
                        }
                    }

                    #endregion
                }

                Func<string, string> newFilesName = x =>
                {
                    Regex reg = new Regex("[a-zA-Z0-9\u4E00-\u9FA5\uf900-\ufa2d]");
                    string str = "";
                    foreach (var item in x)
                    {
                        if (reg.IsMatch(item.ToString()))
                        {
                            str += item;
                        }
                    }
                    return str;
                };
                if (list != null && list.Count() > 0)
                {
                    var title = "";
                    ActEntity p = null;
                    if (promotionID.HasValue)
                    {
                        p = await promotionRepo.GetAsync(x => x.ID == promotionID.Value, t => new { t.Name, t.PSingleFieldList });
                        if (p != null && !string.IsNullOrEmpty(p.Name))
                        {
                            title = p.Name;
                        }
                    }
                    //导出Excel文件
                    string fileName = string.Format("{0}({1}).xls", newFilesName(title), DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    DataTable dt = GetSignDataTable(list, IsAudit, p);


                    NpoiHelper.RenderToBrowser(dt, System.Web.HttpContext.Current, fileName);
                }
                else
                {
                    Response.WriteAsync("<script>alert('没有可以导出的数据')</script>");
                    //Response.End();
                }
            }
            catch (Exception ex)
            {
                Response.WriteAsync("<script>alert('导出失败')</script>");
                //Response.End();
            }
        }

        private DataTable GetSignDataTable(List<PromotionSign> list, bool IsAudit, ActEntity prom)
        {
            var table = new DataTable();
            table.Columns.Add("用户ID", typeof(string));
            table.Columns.Add("会员卡号", typeof(string));
            table.Columns.Add("会员姓名", typeof(string));
            table.Columns.Add("用户手机号", typeof(string));

            if (prom != null && prom.PSingleFieldList != null)
            {
                foreach (var sf in prom.PSingleFieldList)
                {
                    table.Columns.Add("【" + sf.Desc + "】", typeof(string));
                }
            }
            table.Columns.Add("报名时间", typeof(string));
            table.Columns.Add("场次时间", typeof(string));
            if (IsAudit)
            {
                table.Columns.Add("审核状态", typeof(string));
            }
            table.Columns.Add("是否签到", typeof(string));
            table.Columns.Add("报名来源", typeof(string));
            table.Columns.Add("最后操作", typeof(string));

            var actSessionTime = string.Empty;

            foreach (var model in list)
            {
                DataRow row = table.NewRow();
                row["用户ID"] = model.UID;
                row["会员卡号"] = model.CardNo;
                row["会员姓名"] = model.UserName;
                row["用户手机号"] = model.Mobile;

                if (prom.PSingleFieldList != null && model.PSingleFieldValueList != null)
                {
                    foreach (var sf in prom.PSingleFieldList)
                    {
                        var sfv = model.PSingleFieldValueList.Find(x => x.Desc == sf.Desc);
                        if (sfv != null)
                        {
                            if (sf.Type == MallCardFieldsType.Photo)
                            {
                                row["【" + sf.Desc + "】"] = GetExportPhotoUrls(sfv.Value);
                            }
                            else
                            {
                                row["【" + sf.Desc + "】"] = sfv.Value;
                            }
                        }
                    }
                }
                row["报名时间"] = model.SignTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");

                if (model.Version == 2)
                {
                    actSessionTime = string.Format("{0} {1}~{2}",
                        model.SessionStartTime.ToString("yyyy-MM-dd"),
                        model.SessionStartTime.ToString("HH:mm"),
                        model.SessionEndTime.ToString("HH:mm"));
                }
                row["场次时间"] = actSessionTime;

                if (IsAudit)
                {
                    row["审核状态"] = model.AuditStatus.HasValue ? DataDict.AuditStatusTypeDict[model.AuditStatus.Value] : "";
                }
                row["是否签到"] = model.IsConsumed ? "是" : "否";

                row["报名来源"] = model.SignSource == SignSource.LineDown ? "线下报名" : "线上报名";
                row["最后操作"] = model.SignSource == SignSource.LineDown ? model.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss") + "; " + model.Updator : "";

                table.Rows.Add(row);
            }

            return table;
        }

        /// <summary>
        /// 报名图片字段导出转换：支持逗号分隔的多图。
        /// 存储值可能为相对图片key（sp_mall开头）、完整链接、或域名斜杠损坏的残缺链接
        /// （如 https:/i1.mallcoo.cnsp_mallxxx）。逐图提取key后经 GetPhotoByUrl 重建完整URL，
        /// 再以逗号拼接返回。
        /// </summary>
        private static string GetExportPhotoUrls(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }
            var urlList = new List<string>();
            foreach (var seg in value.Split(','))
            {
                var item = seg == null ? string.Empty : seg.Trim();
                if (item.Length == 0)
                {
                    continue;
                }
                // 值中已带域名（含斜杠丢失的残缺域名）时，提取 mallcoo.cn 之后的图片key
                var domainIdx = item.LastIndexOf("mallcoo.cn", StringComparison.OrdinalIgnoreCase);
                if (domainIdx >= 0)
                {
                    item = item.Substring(domainIdx + "mallcoo.cn".Length).TrimStart('/');
                }
                if (item.Length == 0)
                {
                    continue;
                }
                var url = item;
                try { url = Mc.Web.Util.ImageUtility.GetPhotoByUrl(item); } catch { }
                if (!string.IsNullOrEmpty(url))
                {
                    urlList.Add(url);
                }
            }
            return string.Join(",", urlList);
        }
        #endregion

        #endregion


        #region 多场次循环周期

        /// <summary>
        /// 多场次循环周期数据保存
        /// </summary>
        /// <returns></returns>
        private async Task<JsonResult> DoActivityCycleEdit(ActEntity activity, string article, string signFieldData, RewardPlan rewardPlan, List<ActivityCycleSessionModelList> cycleSessionItems = null,
            List<ActLabelItem> labelItems = null)
        {
            ActEntity orginModel = new ActEntity();
            var flag = true;
            var mess = "";
            if (cycleSessionItems == null || cycleSessionItems.Count < 1)
            {
                return Json(new { success = false, err = "循环周期场次信息不能为空" });
            }
            var findList = cycleSessionItems.FindAll(x => x.IsDel == false);
            if (findList == null || findList.Count < 1)
            {
                return Json(new { success = false, err = "循环周期场次信息不能为空" });
            }


            activity.Article = article;
            activity.UpdateTime = DateTime.Now;
            activity.UpdatorID = Identity.CMSUser.ID;
            activity.Updator = Identity.CMSUser.Name;
            activity.IsMerchantCreation = false;
            activity.IsUseScope = true;
            activity.IsOpenScope = true;
            activity.ScopeType = 1;
            activity.ShopIDList = new List<long>();
            activity.CouponRuleIdList = new List<long>();
            activity.PromotionCoupons = new List<PromotionCoupon>();
            if (activity.IsWriteRI && !string.IsNullOrEmpty(signFieldData))
            {
                activity.PSingleFieldList = new List<PromotionSignField>();
                var signFields = JsonConvert.DeserializeObject<List<PromotionSignField>>(signFieldData);
                var signFieldList = await promotionSignFieldRepo.GetList(activity.MallID);
                foreach (var sf in signFields)
                {
                    var md = signFieldList.Find(x => x.ID == sf.ID);
                    if (md != null)
                    {
                        if (activity.ID < 1)
                        {
                            md.Desc = sf.Desc;
                        }
                        md.Icon = sf.Icon;
                        md.IsMust = sf.IsMust;
                        activity.PSingleFieldList.Add(md);
                    }
                }
            }

            if (activity.ID < 1)
            {
                activity.CreatorID = Identity.CMSUser.ID;
                activity.Creator = Identity.CMSUser.Name;
                activity.CreateTime = DateTime.Now;
                activity.Status = Status.Freezed;
                activity.Version = 5;

                await promotionRepo.InsertAsync(activity);
                await EditLabel(actEn: activity, labelItems: labelItems);
                await UpdateScope(actID: activity.ID, mallID: activity.MallID);

                #region 查看是否有优惠核心
                if (!string.IsNullOrEmpty(activity.CommpageID))
                {
                    var setParam = new Park.DiscountService.ContractModel.DiscountCore.BaseConfigInfoRequest()
                    {
                        MallID = activity.MallID,
                        BaseConfigInfoID = activity.CommpageID,
                        BusinessID = activity.ID.ToString()
                    };
                    try
                    {
                        var result = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.DiscountSetInfo(setParam);
                        if (result.Code != 1)
                        {
                            await promotionRepo.SetCommpageID(promotionID: activity.ID, commpageID: "");
                            return Json(new { success = false, isGoToList = true, err = "设置参与权益限制失败" });
                        }
                    }
                    catch
                    {
                        // 设置优惠核心超时置为失败
                        await promotionRepo.SetCommpageID(promotionID: activity.ID, commpageID: "");
                        return Json(new { success = false, isGoToList = true, err = "设置参与权益限制失败" });
                    }
                }
                #endregion
                activity.RewardPlanList = new List<RewardPlan>();
                if (activity.IsNeedSign)
                {
                    var cycleSessionCount = await ExtractAssigned(actID: activity.ID, mallID: activity.MallID, cycleSessionItemList: cycleSessionItems);
                    // 需要报名  投放券
                    var putCouponResult = await CouponActivityService.Instance.CouponCyclePutIn(mallID: activity.MallID, userID: Identity.CMSUser.ID, userName: Identity.CMSUser.Name, oldModel: null, newModel: activity,
                                                                                  rewardPlan: rewardPlan, opType: 1, operateCount: cycleSessionCount);
                    if (putCouponResult.code != 1)
                    {
                        return Json(new { success = false, err = putCouponResult.msg });
                    }
                    else
                    {
                        activity.RewardPlanList = putCouponResult.newRewardPlan;
                        await promotionRepo.ModifyActivity(id: activity.ID, rewardPlans: putCouponResult.newRewardPlan);
                        // 操作多场次周期性场次数据
                        await OperateSession(act: activity, cycleSessionItemList: cycleSessionItems);
                    }
                }
            }
            else
            {
                orginModel = await promotionRepo.GetAsync(activity.ID);

                if (orginModel.Status != Status.Freezed)
                {
                    if (orginModel.TimeStamp != activity.TimeStamp)
                    {
                        return Json(new { success = false, err = "多场次循环周期非冻结情况下禁止修改报名最长时段" });
                    }
                }
                if (orginModel.Status == Status.Normal)
                {
                    // 冻结状态才能修改周期循环
                    activity.IsSignCycleLimit = orginModel.IsSignCycleLimit;
                    activity.CycleLimitType = orginModel.CycleLimitType;
                    activity.CycleSessionLimit = orginModel.CycleSessionLimit;
                    activity.CyclePersionLimit = orginModel.CyclePersionLimit;
                }
                //不修改的部分
                activity.IsGiftPackage = orginModel.IsGiftPackage;
                activity.MallID = orginModel.MallID;
                activity.UsedForType = orginModel.UsedForType;
                activity.Status = orginModel.Status;//此处的修改不变更状态
                activity.CreateTime = orginModel.CreateTime;
                activity.CreatorID = orginModel.CreatorID;
                activity.Version = orginModel.Version;
                activity.Creator = orginModel.Creator;
                if (string.IsNullOrEmpty(activity.CommpageID))
                {
                    activity.CommpageID = orginModel.CommpageID;
                }
                activity.Article = article;
                activity.UpdateTime = DateTime.Now;
                activity.UpdatorID = Identity.CMSUser.ID;
                activity.Updator = Identity.CMSUser.Name;

                #region 判断是否修改库存
                if (orginModel.IsNeedSign != activity.IsNeedSign)
                {
                    return Json(new { success = false, err = "多场次循环周期是否需要报名不能被修改" });
                }
                // 多场次周期只能在冻结才能更改库存数据
                if (orginModel.Status == Status.Freezed)
                {
                    // 总名额是否有调整  【已经限制了修改时，只会有两种情况，1、单纯修改场次；2、删除了券再新增了券】
                    var cycleSessionCount = await ExtractAssigned(actID: activity.ID, mallID: activity.MallID, cycleSessionItemList: cycleSessionItems);
                    if (cycleSessionCount != 0)
                    {
                        var oldRewardPlan = new RewardPlan();
                        // 说明有名额调整  需要调用券接口数据
                        var opType = 2;
                        if (orginModel.RewardPlanList == null || orginModel.RewardPlanList.Count < 1)
                        {
                            opType = 1;
                        }
                        else
                        {
                            oldRewardPlan = orginModel.RewardPlanList[0];
                            if (rewardPlan.CardVoucherID != oldRewardPlan.CardVoucherID)
                            {
                                opType = 4;
                            }
                        }
                        // 先判断场次是否可以修改
                        var isCanEdit = await IsCanModifySession(act: activity, cycleSessionItemList: cycleSessionItems);
                        if (!isCanEdit)
                        {
                            return Json(new { success = false, err = "多场次循环周期剩余总名额不足" });
                        }
                        // 需要报名  投放券
                        var putCouponResult = await CouponActivityService.Instance.CouponCyclePutIn(mallID: activity.MallID, userID: Identity.CMSUser.ID, userName: Identity.CMSUser.Name, oldModel: activity, newModel: activity,
                                                                                      rewardPlan: rewardPlan, opType: opType, operateCount: cycleSessionCount);
                        if (putCouponResult.code != 1)
                        {
                            return Json(new { success = false, err = putCouponResult.msg });
                        }
                        else
                        {
                            activity.RewardPlanList = putCouponResult.newRewardPlan;
                            await promotionRepo.ModifyActivity(id: activity.ID, rewardPlans: putCouponResult.newRewardPlan);
                            // 操作多场次周期性场次数据
                            await OperateSession(act: activity, cycleSessionItemList: cycleSessionItems);
                        }
                    }
                    else
                    {
                        // 操作多场次周期性场次数据
                        await OperateSession(act: activity, cycleSessionItemList: cycleSessionItems);
                    }
                }
                #endregion
                await promotionRepo.UpdateAsync(activity.ID, activity);

                if ((!orginModel.IsSignLimit.HasValue && activity.IsSignLimit.HasValue) || (orginModel.IsSignLimit.HasValue && !activity.IsSignLimit.HasValue) ||
                    (orginModel.IsSignLimit.HasValue && activity.IsSignLimit.HasValue && orginModel.IsSignLimit.Value != activity.IsSignLimit.Value) ||
                    (orginModel.IsSignLimit.HasValue && activity.IsSignLimit.HasValue && orginModel.IsSignLimit.Value && orginModel.IsSignLimit.Value == activity.IsSignLimit.Value && orginModel.IsSignCycleLimit != activity.IsSignCycleLimit))
                {
                    await ActCycleLimitBusiness.ClearLimitByAct(mallID: orginModel.MallID, actID: orginModel.ID);
                    await ActCycleLimitBusiness.AddOperateRecord(oldEn: orginModel, newEn: activity, userID: Identity.CMSUser.ID, userName: Identity.CMSUser.Name);
                }

                await EditLabel(actEn: activity, labelItems: labelItems);
                #region 查看是否有优惠核心
                if (!string.IsNullOrEmpty(activity.CommpageID))
                {
                    var setParam = new Park.DiscountService.ContractModel.DiscountCore.BaseConfigInfoRequest()
                    {
                        MallID = activity.MallID,
                        BaseConfigInfoID = activity.CommpageID,
                        BusinessID = activity.ID.ToString()
                    };
                    try
                    {
                        var result = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.DiscountSetInfo(setParam);
                        if (result.Code != 1)
                        {
                            return Json(new { success = false, isGoToList = true, err = "设置参与权益限制失败" });
                        }
                    }
                    catch
                    {
                        return Json(new { success = false, isGoToList = true, err = "设置参与权益限制超时,请重试" });
                    }
                }
                #endregion

                flag = true;

                #region 活动修改
                try
                {
                    // 查询父分类数据
                    var parentCategory = await cgRepo.GetParentCategory(mallid: activity.MallID);
                    if (parentCategory != null && activity.IsNeedSign)
                    {
                        // 报名提醒预计推送时间
                        var signEstimateTime = DateTime.Now;
                        if (parentCategory.SendTimeType == 1)
                        {
                            #region 活动前多少天
                            var parentPreTime = parentCategory.PreTime.Value;
                            signEstimateTime = activity.SignStartTime.Value
                                                    .AddHours(parentPreTime.Hour)
                                                    .AddMinutes(parentPreTime.Minute)
                                                    .AddSeconds(parentPreTime.Second);
                            #endregion
                        }
                        else
                        {
                            #region 活动前多少小时
                            signEstimateTime = activity.SignStartTime.Value.AddHours(parentCategory.PreHours);
                            #endregion
                        }
                        // 修改报名提醒记录数据
                        await activityRemindRepo.ModifySignRemind(mallId: activity.MallID, activityID: activity.ID, estimateTime: signEstimateTime);
                    }
                }
                catch
                {

                }
                #endregion
                if (orginModel.IsUseScope)
                {
                    await UpdateScope(actID: activity.ID, mallID: activity.MallID);
                }
            }

            return Json(new { success = flag, err = mess, pid=activity.ID });

        }
        #endregion

        #region 修改标签
        private async Task EditLabel(ActEntity actEn, List<ActLabelItem> labelItems = null)
        {
            try
            {
                var actInfoEn = new ActivityInfo()
                {
                    MallID = actEn.MallID,
                    ActID = actEn.ID,
                    ActLabelList = labelItems == null ? new List<ActLabelItem>() : labelItems,
                    UpdateTime = DateTime.Now,
                    Updator = Identity.CMSUser.Name,
                    Remark = "",
                    UpdatorID = Identity.CMSUser.ID
                };
                var actInfo = await activityInfoRepo.GetByActID(actID: actEn.ID);
                if (actInfo != null && actInfo.ID > 0)
                {
                    actInfoEn.ID = actInfo.ID;
                    await activityInfoRepo.ModifyActInfo(actInfoEn);
                }
                else
                {
                    await activityInfoRepo.InsertAsync(actInfoEn);
                }
            }
            catch
            {

            }
        }
        #endregion

        #region 循环周期场次是否可以修改
        private async Task<bool> IsCanModifySession(ActEntity act, List<ActivityCycleSessionModelList> cycleSessionItemList)
        {
            bool isEdit = true;
            if (cycleSessionItemList != null && cycleSessionItemList.Count > 0)
            {
                var modelList = cycleSessionItemList.SelectMany(x => x.SessionList).ToList();
                // 找到之前的且未删除的   修改的
                var modifyCycleSessionList = modelList.FindAll(x => x.SessionID > 0 && !x.IsDel);
                if (modifyCycleSessionList != null && modifyCycleSessionList.Count > 0)
                {
                    var sessionIdList = modifyCycleSessionList.Select(o => o.SessionID).ToList();
                    var modifySessionList = await actCycleSessionRepo.GetSessionListByIDList(sessionIdList);
                    foreach (var item in modifySessionList)
                    {
                        var findEn = modifyCycleSessionList.Find(x => x.SessionID == item.ID);
                        if (findEn == null || -findEn.SingleOperateCount > item.SingleCount || -findEn.CycleOperateTotalCount > item.RemainCount)
                        {
                            isEdit = false;
                            break;
                        }
                    }
                }
            }
            return isEdit;
        }
        #endregion

        /// <summary>
        /// InsertSession
        /// </summary>
        /// <param name="actSession"></param>
        /// <returns></returns>
        private async Task InsertSession(PromotionSession actSession)
        {
            actSession.RemainCount = actSession.TotalCount;
            actSession.CreateTime = DateTime.Now;
            actSession.Creator = Identity.CMSUser.Name;
            actSession.CreatorID = Identity.CMSUser.ID;
            actSession.Desc = string.Empty;

            await promotionSessionRepo.InsertAsync(actSession);
        }

        #region 修改活动适用范围 
        private async Task UpdateScope(long actID, long mallID)
        {
            try
            {
                var actEn = await promotionRepo.GetByID(id: actID);
                if (actEn != null && actEn.ID > 0)
                {
                    if (actEn.RewardPlanList != null && actEn.RewardPlanList.Count > 0)
                    {
                        // 获取券模板ID集合
                        var couponIDList = actEn.RewardPlanList.Select(o => o.CardVoucherID).ToList();
                        // 查询券接口
                        // 判断是否有券为商家核销，如果是 则范围类型改为商家并且筛选出所有的商家集合
                        actEn.CouponRuleIdList = couponIDList;
                        var couponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetJoinShopByRulesAsync(new Coupon.API.ContractModel.DTO.V1.Rule.GetJoinShopByRulesRequest()
                        {
                            MallID = mallID,
                            RuleIDList = couponIDList
                        });
                        if (couponResult != null && couponResult.Code == Coupon.API.ClientCode.APIClientCode.Success && couponResult.Data != null)
                        {
                            var couponData = couponResult.Data.FirstOrDefault();
                            if (couponData.Verification == CouponCenter.Enum.VerificationType.ShopVerification)
                            {
                                actEn.ScopeType = 2;
                                actEn.PromotionCoupons = new List<PromotionCoupon>()
                                {
                                    new PromotionCoupon()
                                    {
                                        CouponRuleID = couponIDList.FirstOrDefault(),
                                        ShopIDList = couponData.JoinShopList.Select(o => o.ID).ToList(),
                                        IsMallCoupon = false
                                    }
                                };
                                actEn.ShopIDList = couponData.JoinShopList.Select(o => o.ID).ToList();
                            }
                            else
                            {
                                actEn.ScopeType = 1;
                                actEn.PromotionCoupons = new List<PromotionCoupon>()
                                {
                                    new PromotionCoupon()
                                    {
                                        CouponRuleID = couponIDList.FirstOrDefault(),
                                        ShopIDList = new List<long>(),
                                        IsMallCoupon = true
                                    }
                                };
                                actEn.ShopIDList = new List<long>();
                            }
                        }
                    }
                    else
                    {
                        actEn.CouponRuleIdList = new List<long>();
                        actEn.ScopeType = 1;
                        actEn.PromotionCoupons = new List<PromotionCoupon>();
                        actEn.ShopIDList = new List<long>();
                    }
                    await promotionRepo.ModifyCouponScope(actEn: actEn);
                }
            }
            catch
            {
                // 若失败 怎么处理 actCouponTaskRepo
                var model = new ActivityCouponTask()
                {
                    MallID = mallID,
                    ActID = actID,
                    TryCount = 0,
                    Status = PromotionTaskStatus.Queue,
                    CreateTime = DateTime.Now
                };
                await actCouponTaskRepo.InsertAsync(model);
            }
        }
        #endregion

        #region 订单

        #region 订单列表
        /// <summary>
        /// 订单列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ActivityOrderList)]
        public ActionResult OrderList(long? acitivityID,long mallID)
        {
            ViewBag.AfferentActivityID = acitivityID;
            return View();
        }

        /// <summary>
        /// 订单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="orderNo"></param>
        /// <param name="mobile"></param>
        /// <param name="promotionPayChanel"></param>
        /// <param name="promotionOrderStatus"></param>
        /// <param name="promotionSignStatus"></param>
        /// <param name="promotionID"></param>
        /// <param name="promotionName"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ActivityOrderList)]
        [HttpPost]
        public async Task<ActionResult> OrderListView(long? mallID, DateTime? startTime, DateTime? endTime, string orderNo = "", string mobile = "",
         PayType? promotionPayChanel = null, PromotionOrderStatus? promotionOrderStatus = null, PromotionSignStatus? promotionSignStatus = null,
         long? promotionID = null, string promotionName = "", PromotionCouponStatus? promotionCouponStatus = null, PromotionRefundStatus? promotionRefundStatus = null,
          string jsFunc = "", int pageIndex = 1, int pageSize = 10, int organizer = 0, string organizerName = "")
        {

            var orderList = await promotionOrderRepo.GetList(mallID, startTime, endTime, orderNo, mobile, promotionPayChanel, promotionOrderStatus,
                promotionSignStatus, promotionID, promotionName, promotionCouponStatus, pageIndex: pageIndex, pageSize: pageSize, promotionRefundStatus: promotionRefundStatus,
                organizer: organizer, organizerName: organizerName);

            var count = await promotionOrderRepo.GetCount(mallID, startTime, endTime, orderNo, mobile, promotionPayChanel, promotionOrderStatus, promotionSignStatus,
                 promotionID, promotionName, promotionCouponStatus, promotionRefundStatus: promotionRefundStatus, organizer: organizer, organizerName: organizerName);

            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            var sessionList = new List<PromotionSession>();
            if(orderList != null && orderList.Count > 0)
            {
                var sessionIdList = orderList.Select(o => o.SessionID).Distinct().ToList();
                sessionList = await promotionSessionRepo.GetListByIds(sessionIdList);
            }

            ViewBag.OrderList = orderList;
            ViewBag.PSessionList = sessionList;
            ViewBag.pager = pager;

            var desensitizationModel = IsHasOperatePermission();
            ViewBag.DesensitizationModelView = desensitizationModel;

            return View();
        }
        /// <summary>
        /// AI查询订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ActivityOrderList)]
        [HttpPost]
        public async Task<JsonResult> GetOrderListView([FromBody] GetOrderListRequest request)
        {
            var orderList = await promotionOrderRepo.GetList(request.MallID, request.StartTime, request.EndTime, request.OrderNo, request.Mobile, request.PromotionPayChanel, request.PromotionOrderStatus,
                request.PromotionSignStatus, request.PromotionID, request.PromotionName, request.PromotionCouponStatus, pageIndex: request.PageIndex, pageSize: request.PageSize, promotionRefundStatus: request.PromotionRefundStatus,
                organizer: request.Organizer, organizerName: request.OrganizerName);
            var sessionList = new List<PromotionSession>();
            if (orderList != null && orderList.Count > 0)
            {
                var sessionIdList = orderList.Select(o => o.SessionID).Distinct().ToList();
                sessionList = await promotionSessionRepo.GetListByIds(sessionIdList);
            }

            return Json(new { success = true, data = orderList ,sessionData= sessionList });
        }

        #endregion

        #region 订单日志
        /// <summary>
        /// 订单日志
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ActivityOrderList)]
        [HttpPost]
        public async Task<ActionResult> OrderLogListView(string orderNo, long mallID)
        {
            if (!IsCanOperate(mallID))
            {
                ViewBag.OrderLogList = new List<PromotionOrderLog>();
                return View();
            }
            var orderLogList = await promotionOrderLogRepo.GetList(orderNo);

            ViewBag.OrderLogList = orderLogList;

            return View();
        }
        #endregion

        #region 订单导出

        [CheckPermission(PermissionList.ActivityOrderListExport)]
        public async Task<JsonResult> ExportOrderList(long? mallID, DateTime? startTime, DateTime? endTime, string orderNo = "", string mobile = "",
         PayType? promotionPayChanel = null, PromotionOrderStatus? promotionOrderStatus = null, PromotionSignStatus? promotionSignStatus = null,
         long? promotionID = null, string promotionName = "", PromotionCouponStatus? promotionCouponStatus = null, PromotionRefundStatus? promotionRefundStatus = null)
        {
            #region 参数判断
            if (!mallID.HasValue || mallID.Value < 1)
            {
                return Json(new { success = false, mess = "参数错误" });
            }
            #endregion

            #region 查询是否有数据可以导出
            var isExists = await promotionOrderRepo.IsExists(mallID, startTime, endTime, orderNo, mobile, promotionPayChanel, promotionOrderStatus,
                promotionSignStatus, promotionID, promotionName, promotionCouponStatus, promotionRefundStatus: promotionRefundStatus);
            if (!isExists)
            {
                return Json(new { success = false, mess = "没有可以导出的数据" });
            }
            var orderCount = await promotionOrderRepo.IsExistsCount(mallID, startTime, endTime, orderNo, mobile, promotionPayChanel, promotionOrderStatus,
                promotionSignStatus, promotionID, promotionName, promotionCouponStatus);
            #endregion
            if (orderCount > 100000)
            {
                return Json(new { success = false, mess = "数据超过10w，请分批导出" });
            }

            #region 搜索下载条件数据

            var exportModel = new ActivityOrderExportModel()
            {
                MallID = mallID.Value,
                StartTime = startTime,
                EndTime = endTime,
                OrderNo = orderNo,
                Mobile = mobile,
                PromotionID = promotionID,
                PayChannel = promotionPayChanel.HasValue ? (int)promotionPayChanel.Value : 0,
                PromotionOrderStatus = promotionOrderStatus,
                PromotionSignStatus = promotionSignStatus,
                PromotionName = promotionName,
                PromotionCouponStatus = promotionCouponStatus,
                PromotionRefundStatus = promotionRefundStatus
            };
            var queryString = JsonConvert.SerializeObject(exportModel);
            #endregion

            #region 每间隔5分钟可导出一次 5分钟之内不让导出
            bool flag = await exportExcelRepo.SearchByTimeSlotV2(Identity.CMSUser.ID, queryString, 5, exportExcelType: ExportExcelType.ActivityOrderList);
            if (flag) //直接返回
            {
                return Json(new { success = true, mess = "5分钟内已下载过,请去下载中心下载" });
            }
            #endregion

            #region 若在5分钟之外则存储查询条件，待任务处理
            ExportExcel exportexcel = new ExportExcel();
            exportexcel.UID = Identity.CMSUser.ID;
            exportexcel.MallID = mallID.Value;
            exportexcel.ExportExcelType = ExportExcelType.ActivityOrderList;
            exportexcel.FilterExp = queryString;
            exportexcel.ExportExcelStatus = ExportExcelStatus.Queue;
            exportexcel.ExportInTime = DateTime.Now;
            exportexcel.ExportType = (int)ExportExcelType.ActivityOrderList;
            await exportExcelRepo.InsertAsync(exportexcel);
            #endregion

            return Json(new { success = true, mess = "请等待一段时间后去下载中心下载" });
        }
        #endregion

        #region 补券或取消订单
        /// <summary>
        /// 补券或取消订单
        /// </summary>
        /// <param name="orderID">订单ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="type">1:补券Or2:取消订单</param>
        /// <returns></returns>
        public async Task<JsonResult> ReplenishOrRetreatCoupon(string ids, long mallID, int type)
        {
            List<PromotionErrModel> dealWithResult = new List<PromotionErrModel>();
            if (string.IsNullOrEmpty(ids))
            {
                return Json(new { success = false, err = "请选择数据" });
            }
            List<long> idlist = new List<long>();
            try
            {
                idlist = ids.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(long.Parse).ToList();
            }
            catch (Exception)
            {
                return Json(new { success = false, err = "数据格式不正确，请重试" });
            }
            if (idlist.Count > 0)
            {
                #region 循环操作数据
                PromotionErrModel errModel;
                int errCount = 0;
                for (int i = 0; i < idlist.Count; i++)
                {
                    errModel = new PromotionErrModel();
                    var orderID = idlist[i];
                    #region 判断订单
                    var orderEn = await promotionOrderRepo.GetAsync(id: orderID);
                    if (orderEn == null || orderEn.ID < 1)
                    {
                        errModel.DealWithDesc = "订单不存在";
                        errModel.IsDealWith = false;
                        errModel.OrderID = orderID;
                        dealWithResult.Add(errModel);
                        errCount++;
                        continue;
                    }
                    if (orderEn.MallID != mallID)
                    {
                        errModel.DealWithDesc = "订单与商场不匹配";
                        errModel.IsDealWith = false;
                        errModel.OrderID = orderID;
                        dealWithResult.Add(errModel);
                        errCount++;
                        continue;
                    }
                    if (orderEn.OrderStatus != PromotionOrderStatus.Payed || orderEn.CouponStatus != PromotionCouponStatus.SendFaile)
                    {
                        string mess = string.Format("订单【{0}】,订单状态【{1}】,发券状态【{2}】不能重新发券",
                            orderEn.OrderNo, orderEn.OrderStatus.Description(), orderEn.CouponStatus.Description());
                        errModel.DealWithDesc = mess;
                        errModel.IsDealWith = false;
                        errModel.OrderID = orderID;
                        errModel.OrderNo = orderEn.OrderNo;
                        dealWithResult.Add(errModel);
                        errCount++;
                        continue;
                    }
                    //查询活动
                    var activityEn = await promotionRepo.GetActivity(id: orderEn.PromotionID);
                    if (activityEn == null)
                    {
                        errModel.DealWithDesc = "活动信息不存在";
                        errModel.IsDealWith = false;
                        errModel.OrderID = orderID;
                        errModel.OrderNo = orderEn.OrderNo;
                        dealWithResult.Add(errModel);
                        errCount++;
                        continue;
                    }
                    //查询场次数据判断场次时间
                    var sessionEn = await promotionSessionRepo.GetAsync(id: orderEn.SessionID);
                    if (sessionEn == null || sessionEn.ID < 1)
                    {
                        errModel.DealWithDesc = "场次信息不存在";
                        errModel.IsDealWith = false;
                        errModel.OrderID = orderID;
                        errModel.OrderNo = orderEn.OrderNo;
                        dealWithResult.Add(errModel);
                        errCount++;
                        continue;
                    }
                    if (sessionEn.SessionEndTime.AddMinutes(-5) <= DateTime.Now)
                    {
                        errModel.DealWithDesc = "场次结束前5分钟之内不能补券";
                        errModel.IsDealWith = false;
                        errModel.OrderID = orderID;
                        errModel.OrderNo = orderEn.OrderNo;
                        dealWithResult.Add(errModel);
                        errCount++;
                        continue;
                    }
                    #endregion

                    if (type == 1)
                    {
                        #region 补券
                        var turpItem = await promotionOrderRepo.RetreatOrReplenishOrder(orderID: orderID, type: 1, modifies: 1);
                        if (turpItem == null || turpItem.Item1 == null)
                        {
                            string mess = string.Format("订单【{0}】已执行其他任务,不能重复执行");
                            //return Json(new { success = false, mess = mess });
                            errModel.DealWithDesc = mess;
                            errModel.IsDealWith = false;
                            errModel.OrderID = orderID;
                            errModel.OrderNo = orderEn.OrderNo;
                            dealWithResult.Add(errModel);
                            errCount++;
                            continue;
                        }
                        await promotionOrderLogRepo.InsertAsync(entity: turpItem.Item2);
                        //增加补券任务
                        await promotionTaskRepo.ReplenishCouponTask(promotionID: orderEn.PromotionID, order: orderEn, signID: orderEn.SignID);

                        errModel.DealWithDesc = "成功";
                        errModel.IsDealWith = true;
                        errModel.OrderID = orderID;
                        errModel.OrderNo = orderEn.OrderNo;
                        dealWithResult.Add(errModel);
                        #endregion
                    }
                    else
                    {
                        #region 取消订单
                        var operateDesc = "";

                        #region 判断需要退什么更改状态是否成功
                        if (activityEn.PayType == PromotionPayType.Mixed || activityEn.PayType == PromotionPayType.AllMoney)
                        {

                            #region 混合 退金额+退积分+库存
                            var turpItem = await promotionOrderRepo.RetreatOrReplenishOrder(orderID: orderID, type: 1, modifies: 2);
                            if (turpItem == null || turpItem.Item1 == null)
                            {
                                string mess = string.Format("订单【{0}】已执行其他任务,不能重复执行", orderEn.OrderNo);
                                errModel.DealWithDesc = mess;
                                errModel.IsDealWith = false;
                                errModel.OrderID = orderID;
                                errModel.OrderNo = orderEn.OrderNo;
                                dealWithResult.Add(errModel);
                                errCount++;
                                continue;
                            }
                            operateDesc = string.Format("手动取消订单-->订单编号:{0},金额退款中", orderEn.OrderNo);
                            turpItem.Item2.OperateDesc = operateDesc;
                            await promotionOrderLogRepo.InsertAsync(entity: turpItem.Item2);

                            #endregion
                        }
                        else if (activityEn.PayType == PromotionPayType.AllBonus)
                        {
                            #region 全积分 退积分+库存
                            var turpItem = await promotionOrderRepo.RetreatOrReplenishOrder(orderID: orderID, type: 1, modifies: 3);
                            if (turpItem == null || turpItem.Item1 == null)
                            {
                                string mess = string.Format("订单【{0}】已执行其他任务,不能重复执行");
                                errModel.DealWithDesc = mess;
                                errModel.IsDealWith = false;
                                errModel.OrderID = orderID;
                                errModel.OrderNo = orderEn.OrderNo;
                                dealWithResult.Add(errModel);
                                errCount++;
                                continue;
                            }
                            operateDesc = string.Format("手动取消订单-->订单编号:{0},积分退还中", orderEn.OrderNo);
                            turpItem.Item2.OperateDesc = operateDesc;
                            await promotionOrderLogRepo.InsertAsync(entity: turpItem.Item2);

                            #endregion
                        }
                        else
                        {
                            #region 退库存
                            var turpItem = await promotionOrderRepo.RetreatOrReplenishOrder(orderID: orderID, type: 1, modifies: 4);
                            if (turpItem == null || turpItem.Item1 == null)
                            {
                                string mess = string.Format("订单【{0}】已执行其他任务,不能重复执行");
                                errModel.DealWithDesc = mess;
                                errModel.IsDealWith = false;
                                errModel.OrderID = orderID;
                                errModel.OrderNo = orderEn.OrderNo;
                                dealWithResult.Add(errModel);
                                errCount++;
                                continue;
                            }
                            operateDesc = string.Format("手动取消订单-->订单编号:{0},库存退还中", orderEn.OrderNo);
                            turpItem.Item2.OperateDesc = operateDesc;
                            await promotionOrderLogRepo.InsertAsync(entity: turpItem.Item2);

                            #endregion
                        }
                        #endregion

                        #region 增加退单以及退的任务
                        var refundOrderNo = IdBuilder.CreateRefundOrderId(orderEn.UserID);
                        //增加任务
                        await promotionTaskRepo.RefundTask(promotion: activityEn, order: orderEn, signID: orderEn.SignID, refundOrderNo: refundOrderNo,isRefundStock:orderEn.IsRefundStock);
                        //增加退单与订单
                        await AddRefundOrderWithLog(promotion: activityEn, order: orderEn, refundOrderNo: refundOrderNo, reason: "手动取消订单",
                            operateDesc: operateDesc);
                        #endregion

                        errModel.DealWithDesc = "成功";
                        errModel.IsDealWith = true;
                        errModel.OrderID = orderID;
                        errModel.OrderNo = orderEn.OrderNo;
                        dealWithResult.Add(errModel);

                        #endregion
                    }
                }
                #endregion

                if (type == 1)
                {
                    return Json(new { success = true, allSuccess = (errCount == 0), data = dealWithResult, mess = "补券任务已添加,请等待任务执行" });
                }
                else
                {
                    return Json(new { success = true, allSuccess = (errCount == 0), data = dealWithResult, mess = "订单已取消,退还任务已添加,请等待任务执行" });
                }
            }
            else
            {
                return Json(new { success = false, mess = "参数错误" });
            }
        }

        #endregion

        #endregion

        #region 活动列表导出
        /// <summary>
        /// 活动列表导出
        /// </summary>
        /// <param name="usedForType"></param>
        /// <param name="mallID"></param>
        /// <param name="status"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <param name="Name"></param>
        /// <param name="ID"></param>
        /// <param name="CategoryID"></param>
        /// <param name="SubCategoryID"></param>
        /// <param name="NotShowInList"></param>
        /// <param name="Plane"></param>
        /// <param name="SessionType"></param>
        /// <param name="sf"></param>
        /// <param name="sd"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<JsonResult> ExportActivityList(PromotionUsedForType usedForType, long mallID, Mc.Mall.Enum.Status? status, DateTime? StartTime, DateTime? EndTime, string Name, long? ID, long? CategoryID, long? SubCategoryID, bool? NotShowInList, int? Plane, int? SessionType, string sf, string sd, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            sf = string.IsNullOrEmpty(sf) ? "_id" : sf;
            sd = string.IsNullOrEmpty(sd) ? "desc" : sd;
            #region 参数判断
            if (mallID < 1)
            {
                return Json(new { success = false, mess = "参数错误" });
            }
            #endregion
            #region 查询是否有数据可以导出
            var isExists = await promotionRepo.IsExists(usedForType, mallID, status, StartTime, EndTime, Name, ID, CategoryID, SubCategoryID, NotShowInList, Plane, SessionType, "", sf, sd);
            if (!isExists)
            {
                return Json(new { success = false, mess = "没有可以导出的数据" });
            }
            var orderCount = await promotionRepo.ActivityCount(usedForType, mallID, status, StartTime, EndTime, Name, ID, CategoryID, SubCategoryID, NotShowInList, Plane, SessionType, "", sf, sd);
            #endregion
            if (orderCount > 100000)
            {
                return Json(new { success = false, mess = "数据超过10w，请分批导出" });
            }
            #region 搜索下载条件数据
            var exportModel = new ActivityExportModel();
            exportModel.MallID = mallID;
            exportModel.CategoryID = CategoryID.HasValue?CategoryID.Value : 0;
            exportModel.SubCategoryID = SubCategoryID.HasValue?SubCategoryID.Value : 0;
            exportModel.ShowList = NotShowInList;
            exportModel.StartTime = StartTime;
            exportModel.EndTime = EndTime;
            exportModel.ActID = ID.HasValue?ID.Value : 0;
            exportModel.Name = Name;
            exportModel.Status = status.HasValue ? (int)status.Value : -1;
            exportModel.Plane = Plane.HasValue ? Plane.Value : -1;
            exportModel.SessionType = SessionType.HasValue? SessionType.Value : 0;
            exportModel.SortFiled = sf;
            exportModel.SortType = sd;
            var queryString = JsonConvert.SerializeObject(exportModel);
            #endregion
            #region 每间隔5分钟可导出一次 5分钟之内不让导出
            bool flag = await exportExcelRepo.SearchByTimeSlotV3(Identity.CMSUser.ID, queryString, 5, exportExcelType: 20089);
            if (flag) //直接返回
            {
                return Json(new { success = true, mess = "5分钟内已下载过,请去下载中心下载" });
            }
            #endregion

            #region 若在5分钟之外则存储查询条件，待任务处理
            ExportExcel exportexcel = new ExportExcel();
            exportexcel.UID = Identity.CMSUser.ID;
            exportexcel.MallID = mallID;
            //exportexcel.ExportExcelType = ExportExcelType.ActivityOrderList;
            exportexcel.FilterExp = queryString;
            exportexcel.ExportExcelStatus = ExportExcelStatus.Queue;
            exportexcel.ExportInTime = DateTime.Now;
            exportexcel.ExportType = 20089;
            await exportExcelRepo.InsertAsync(exportexcel);
            #endregion

            return Json(new { success = true, mess = "请等待一段时间后去下载中心下载" });

        }
        #endregion


        #region 退单

        #region 活动退单

        /// <summary>
        /// 退单列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ActivityRefundOrderList)]
        public async Task<ActionResult> RefundOrderList(string orderNo)
        {
            ViewBag.AfferentOrderNo = orderNo;
            return View();
        }


        /// <summary>
        /// 退单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="refundOrderNo"></param>
        /// <param name="mobile"></param>
        /// <param name="promotionPayChanel"></param>
        /// <param name="promotionRefundOrderStatus"></param>
        /// <param name="promotionSignStatus"></param>
        /// <param name="promotionID"></param>
        /// <param name="promotionName"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ActivityRefundOrderList)]
        [HttpPost]
        public async Task<ActionResult> RefundOrderListView(long? mallID, DateTime? startTime, DateTime? endTime, string refundOrderNo = "", string mobile = "",
         PayType? promotionPayChanel = null, PromotionRefundOrderStatus? promotionRefundOrderStatus = null, PromotionSignStatus? promotionSignStatus = null, long? promotionID = null, string promotionName = "",
         string orderNo = "", string selType = "", string jsFunc = "", int pageIndex = 1, int pageSize = 10, int organizer = 0, string organizerName = "")
        {

            var refundOrderList = await promotionRefundOrderRepo.GetList(mallID, startTime, endTime, refundOrderNo, mobile, promotionPayChanel, promotionRefundOrderStatus,
                promotionSignStatus, promotionID, promotionName, orderNo: orderNo, selType: selType, pageIndex: pageIndex, pageSize: pageSize, organizer: organizer, organizerName: organizerName);

            var count = await promotionRefundOrderRepo.GetCount(mallID, startTime, endTime, refundOrderNo, mobile, promotionPayChanel, promotionRefundOrderStatus, promotionSignStatus, promotionID, promotionName, orderNo: orderNo, selType: selType, organizer: organizer, organizerName: organizerName);

            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            if (refundOrderList != null && refundOrderList.Count > 0)
            {
                var sessionIdList = refundOrderList.Select(o => o.SessionID).Distinct().ToList();
                var sessionList = await promotionSessionRepo.GetListByIds(sessionIdList);
                ViewBag.RefundSessionList = sessionList;
            }
            ViewBag.RefundOrderList = refundOrderList;
            ViewBag.pager = pager;

            var desensitizationModel = IsHasOperatePermission();
            ViewBag.DesensitizationModelView = desensitizationModel;

            return View();
        }


        /// <summary>
        /// 退单日志
        /// </summary>
        /// <param name="refundOrderNo"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ActivityRefundOrderList)]
        [HttpPost]
        public async Task<ActionResult> RefundOrderLogListView(string refundOrderNo)
        {
            var orderLogList = await promotionRefundOrderLogRepo.GetList(refundOrderNo);

            ViewBag.RefundOrderLogList = orderLogList;

            return View();
        }


        /// <summary>
        /// 导出-退单日志列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="refundOrderNo"></param>
        /// <param name="mobile"></param>
        /// <param name="promotionPayChanel"></param>
        /// <param name="promotionRefundOrderStatus"></param>
        /// <param name="promotionSignStatus"></param>
        /// <param name="promotionID"></param>
        /// <param name="promotionName"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ActivityRefundOrderListExport)]
        public async Task ExportRefundOrder(long? mallID, DateTime? startTime, DateTime? endTime, string refundOrderNo = "", string mobile = "",
        PayType? promotionPayChanel = null, PromotionRefundOrderStatus? promotionRefundOrderStatus = null,
         PromotionSignStatus? promotionSignStatus = null, long? promotionID = null, string promotionName = "", string orderNo = "", string selType = "",
         int organizer = 0, string organizerName = "")
        {
            try
            {
                int pageIndex = 1;
                int pageSize = 999999;

                var orderList = await promotionRefundOrderRepo.GetList(mallID, startTime, endTime, refundOrderNo, mobile, promotionPayChanel, promotionRefundOrderStatus,
                promotionSignStatus, promotionID, promotionName, orderNo: orderNo, selType: selType, pageIndex: pageIndex, pageSize: pageSize, organizer: organizer, organizerName: organizerName);

                if (orderList != null && orderList.Count() > 0)
                {
                    var sessionIdList = orderList.Select(o => o.SessionID).Distinct().ToList();
                    var sessionList = await promotionSessionRepo.GetListByIds(sessionIdList);
                    //导出Excel文件
                    string fileName = string.Format("{0}({1}).xls", "活动退单", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    DataTable dt = GetRefundOrderDataTable(orderList, sessionList);


                    NpoiHelper.RenderToBrowser(dt, System.Web.HttpContext.Current, fileName);
                }
                else
                {
                    Response.WriteAsync("<script>alert('没有可以导出的数据')</script>");
                    
                }
            }
            catch (Exception ex)
            {
                Response.WriteAsync("<script>alert('导出失败')</script>");
            }
        }

        private DataTable GetRefundOrderDataTable(List<PromotionRefundOrder> list, List<PromotionSession> sessions)
        {
            var desensitizationModel = IsHasOperatePermission(true);

            var table = new DataTable();
            table.Columns.Add("订单号", typeof(string));
            table.Columns.Add("退单号", typeof(string));
            table.Columns.Add("活动ID", typeof(string));
            table.Columns.Add("活动名称", typeof(string));
            table.Columns.Add("活动主办方", typeof(string));
            table.Columns.Add("主办方名称", typeof(string));
            table.Columns.Add("用户名", typeof(string));
            table.Columns.Add("手机号", typeof(string));
            table.Columns.Add("场次名称", typeof(string));
            table.Columns.Add("场次时间", typeof(string));
            table.Columns.Add("报名时间", typeof(string));
            table.Columns.Add("退款时间", typeof(string));
            table.Columns.Add("退款审核通过时间", typeof(string));
            table.Columns.Add("退款金额", typeof(string));
            table.Columns.Add("退还积分", typeof(string));
            table.Columns.Add("支付方式", typeof(string));
            table.Columns.Add("退单状态", typeof(string));
            table.Columns.Add("退单说明", typeof(string));
            table.Columns.Add("退款原因", typeof(string));

            foreach (var model in list)
            {
                DataRow row = table.NewRow();
                var sessionTime = "";
                var name = "";
                if (sessions != null && sessions.Count > 0)
                {
                    var refundSessionEn = sessions.Find(x => x.ID == model.SessionID);
                    if (refundSessionEn != null && refundSessionEn.ID > 0)
                    {
                        sessionTime = refundSessionEn.SessionStartTime.ToString("yyyy-MM-dd HH:mm") + "~" + refundSessionEn.SessionEndTime.ToString("HH:mm");

                        name = refundSessionEn.Name;
                    }
                }
                row["订单号"] = model.OrderNo;
                row["退单号"] = model.RefundOrderNo;
                row["活动ID"] = model.PromotionID;
                row["活动名称"] = model.PromotionName;
                row["活动主办方"] = model.IsMerchantCreation ? "商户" : "商场";
                row["主办方名称"] = model.IsMerchantCreation ? model.ShopName : (string.IsNullOrEmpty(model.MallName) ? "--" : model.MallName);
                row["用户名"] = CommonBLL.ReplaceWithSpecialChars(model.UserName, 1, 0, isReplace: desensitizationModel.IsSName);
                row["手机号"] = CommonBLL.ReplaceWithSpecialChars(model.Mobile, 3, 4, isReplace: desensitizationModel.IsSMobile);
                row["场次名称"] = name;
                row["场次时间"] = sessionTime;
                row["报名时间"] = model.SignTime.HasValue ? model.SignTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["退款时间"] = model.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["退款审核通过时间"] = model.RefundAuditPassTime.HasValue ? model.RefundAuditPassTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["退款金额"] = model.Amount.ToString("F2");
                row["退还积分"] = model.Bonus;
                row["支付方式"] = DataDict.PromotionPayTypeDict.Keys.Contains(model.PayType) ? DataDict.PromotionPayTypeDict[model.PayType] : "";
                row["退单状态"] = DataDict.PromotionRefundOrderStatusDict.Keys.Contains(model.RefundOrderStatus) ? DataDict.PromotionRefundOrderStatusDict[model.RefundOrderStatus] : "";
                var refundDesc = "--";
                if (model.BonusStatus == PromotionBonusStatus.ReturnFaile)
                {
                    refundDesc = "退还积分失败";
                }
                if (model.RefundStatus == PromotionPayState.RefundFaile)
                {
                    refundDesc = "退还金额失败";
                }
                if (model.RefundOrderStatus == PromotionRefundOrderStatus.RefundAuditReject || model.RefundOrderStatus == PromotionRefundOrderStatus.Refunding)
                {
                    if (!string.IsNullOrEmpty(model.Desc))
                    {
                        refundDesc = model.Desc;
                    }
                }
                row["退单说明"] = refundDesc;
                row["退款原因"] = model.Reason;

                table.Rows.Add(row);
            }

            return table;
        }

        #endregion

        #endregion

        #region 多场次
        [CheckPermission(PermissionList.PromotionEdit)]
        public async Task<ActionResult> CycleSessionList(long pid, long mallid)
        {
            var cycleSessions = new List<ActivityCycleSessionModelList>();
            ActivityCycleSessionModelList model;
            var activityCycleSessionList = new List<ActivityCycleSessionModel>();
            var _totalCount = 0;//场次总名额
            var sessionList = await actCycleSessionRepo.GetSessionListByActivityID(mallId: mallid, activityID: pid);
            if (sessionList != null && sessionList.Count > 0)
            {
                var cycleIDList = sessionList.Select(o => o.ID).ToList();
                var cycleSessionList = await promotionSessionRepo.GetSessionListByCyclIDList(actID: pid, cycleIDList: cycleIDList, mallID: mallid);

                var groupSessionList = sessionList.GroupBy(x => x.WeekIdStr);
                foreach (var groupItem in groupSessionList)
                {
                    activityCycleSessionList = new List<ActivityCycleSessionModel>();
                    model = new ActivityCycleSessionModelList();
                    model.WeekNameList = GetWeekNameStr(groupItem.Key);
                    model.WeekIdStr = groupItem.Key;
                    model.WeekList = GetWeekIdList(groupItem.Key);
                    model.CycleActID = Guid.NewGuid().ToString("N");// await AutoIncrementedBusiness.GetIncValue("Activity", "ActivityCycleSessionID");
                    var sessions = groupItem.ToList();
                    foreach (var item in sessions)
                    {
                        var useRemindCount = item.RemainCount;
                        var remaindCount = 0;
                        var sessionCycleList = cycleSessionList.FindAll(x => x.CycleSessionID == item.ID);
                        if (sessionCycleList != null && sessionCycleList.Count > 0)
                        {
                            useRemindCount += sessionCycleList.Sum(x => x.RemainCount);
                            remaindCount = sessionCycleList.Sum(x => x.RemainCount);
                        }
                        activityCycleSessionList.Add(new ActivityCycleSessionModel()
                        {
                            Name = item.Name,
                            ActivityCycleID = Guid.NewGuid().ToString("N"),
                            SessionID = item.ID,
                            SessionTime = item.SessionTime, //item.SessionStartTime.ToString("HH:mm") + "~" + item.SessionEndTime.ToString("HH:mm"),
                            EnterTime = item.EnterTime, //item.EnterStartTime.ToString("HH:mm") + "~" + item.EnterEndTime.ToString("HH:mm"),
                            SingleCount = item.SingleCount,
                            CycleTotalCount = item.TotalCount,
                            CycleRemainCount = item.RemainCount,
                            UseRemaindCount = useRemindCount,
                            NotUseCount = remaindCount
                        });
                        _totalCount += item.TotalCount;
                    }
                    model.SessionList = activityCycleSessionList;
                    cycleSessions.Add(model);
                }
            }
            cycleSessions = cycleSessions.OrderBy(x => x.WeekIdStr).ToList();
            ViewBag.CycleItems = cycleSessions;

            //var sessionTupleItem = ExtractAssigned(cycleSessions);
            ViewBag.totalCount = 0;
            ViewBag.CycleSumTotalCount = _totalCount;
            ViewBag.IsCanModify = "0";// 不能修改
            if (pid > 0)
            {
                var actEn = await promotionRepo.GetActivity(id: pid);
                if (actEn != null && actEn.ID > 0)
                {
                    if (actEn.Status == Status.Freezed)
                    {
                        ViewBag.IsCanModify = "1";
                    }
                }
            }

            var delUseCount = 0;
            var delCycleSession = await actCycleSessionRepo.GetDelSessionListByActivityID(mallId: mallid, activityID: pid);
            if (delCycleSession != null && delCycleSession.Count > 0)
            {
                var totalCount = delCycleSession.Sum(o => o.TotalCount);
                var remaindCount = delCycleSession.Sum(o => o.RemainCount);
                delUseCount = totalCount - remaindCount;
            }
            ViewBag.delUseCount = delUseCount;

            return PartialView("CycleSessionList", cycleSessions);
        }

        #endregion


        #region 商户活动审核列表
        /// <summary>
        /// 商户活动审核列表
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> MerchantList(long mallID)
        {
            var categorylist = await cgRepo.GetList(mallID, PromotionUsedForType.Activity, false);
            ViewBag.categorylist = categorylist;
            ViewBag.mallID = mallID;

            return View();
        }
        /// <summary>
        /// 商户审核列表
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> MerchantListView(Models.MerchantListRequest request)
        {
            var tupleItem = await promotionRepo.GetMerchantList(mallID: request.MallID, categoryID: request.CategoryID, subCategoryID: request.SubCategoryID,
                shopName: request.ShopName, startTime: request.StartTime, endTime: request.EndTime, name: request.Name, actID: request.ActID, examineStatus: request.ExamineStatus,
                actType: request.ActType, sessionType: request.SessionType, pageIndex: request.PageIndex, pageSize: request.PageSize);
            ViewBag.ActList = tupleItem.Item1;
            ViewBag.pager = new Pager().GetJumperForAjax(request.PageIndex, request.PageSize, (int)tupleItem.Item2, request.JsFunc + "({0})");
            return View();
        }

        #endregion

        #region 商户活动审核
        /// <summary>
        /// 商户活动审核
        /// </summary>
        /// <param name="actID">活动ID</param>
        /// <param name="auditStatus">状态【1、通过；2、驳回】</param>
        /// <param name="remark">驳回原因</param>
        /// <returns></returns>
        public async Task<JsonResult> ChangeMerchant(long actID, int auditStatus, string remark)
        {
            if (actID < 1 || auditStatus < 1 || auditStatus > 2)
            {
                return Json(new { success = false, mess = "参数错误" });
            }
            if (auditStatus == 2)
            {
                if (remark.Length > 50)
                {
                    return Json(new { success = false, mess = "驳回理由最多限制50个字" });
                }
            }
            var isSuccess = await promotionRepo.ChangeMerchantReviewStatus(actID: actID, auditStatus: auditStatus, remark: remark);
            if (isSuccess)
            {
                return Json(new { success = true });
            }
            else
            {
                return Json(new { success = false, mess = "审核失败,请刷新后重试" });
            }
        }

        #endregion

        #region 驳回理由修改
        public async Task<JsonResult> ChangeRemarkt(long actID, string remark)
        {
            if (actID < 1 && string.IsNullOrEmpty(remark))
            {
                return Json(new { success = false, mess = "参数错误" });
            }

            if (remark.Length > 50)
            {
                return Json(new { success = false, mess = "驳回理由最多限制50个字" });
            }
            var isSuccess = await promotionRepo.ChangeMerchantRemark(actID: actID, remark: remark);
            if (isSuccess)
            {
                return Json(new { success = true });
            }
            else
            {
                return Json(new { success = false, mess = "驳回理由修改失败,请刷新后再试" });
            }
        }
        #endregion

        #region 操作多场次
        private async Task OperateSession(ActEntity act, List<ActivityCycleSessionModelList> cycleSessionItemList)
        {
            bool isEdit = false;
            var modelList = new List<ActivityCycleSessionModel>();
            if (cycleSessionItemList != null && cycleSessionItemList.Count > 0)
            {
                var guid = Guid.NewGuid().ToString().Replace("-", "");
                modelList = cycleSessionItemList.SelectMany(x => x.SessionList).ToList();
                isEdit = modelList.Exists(x => x.SessionID > 0);
                if (!isEdit)
                {
                    var actSessionList = new List<ActivityCycleSession>();
                    var addList = modelList.FindAll(x => x.IsDel == false);
                    if (addList != null && addList.Count > 0)
                    {
                        foreach (var item in addList)
                        {
                            actSessionList.Add(
                                new ActivityCycleSession()
                                {
                                    Name = item.Name,
                                    MallID = act.MallID,
                                    MallName = act.MallName,
                                    PromotionID = act.ID,
                                    PromotionName = act.Name,
                                    SessionTime = item.SessionTime,
                                    EnterTime = item.EnterTime,
                                    TotalCount = item.CycleTotalCount,
                                    RemainCount = item.CycleRemainCount,
                                    SingleCount = item.SingleCount,
                                    WeekList = item.WeekList,
                                    WeekIdStr = item.WeekIdStr.StartsWith("-") ? item.WeekIdStr.Substring(1) : item.WeekIdStr,
                                    
                                });
                        }
                        await actCycleSessionRepo.InsertBatchAsync(actSessionList);
                    }
                }
                else
                {
                    // 找之前存在且删除的数据
                    var delCycleSessionList = modelList.FindAll(x => x.SessionID > 0 && x.IsDel);
                    if (delCycleSessionList != null && delCycleSessionList.Count > 0)
                    {
                        foreach (var item in delCycleSessionList)
                        {
                            var delEn = await actCycleSessionRepo.DelCycleSessionByID(cycleSessionID: item.SessionID, userID: Identity.CMSUser.ID, userName: Identity.CMSUser.Name);
                            if (delEn != null && delEn.ID > 0)
                            {
                                var findDelCycleSessions = await promotionSessionRepo.GetDelCycleSession(sessionId: item.SessionID, userID: Identity.CMSUser.ID, userName: Identity.CMSUser.Name);
                                await promotionSessionRepo.DelCycleSession(sessionId: item.SessionID, userID: Identity.CMSUser.ID, userName: Identity.CMSUser.Name);
                                if (findDelCycleSessions != null && findDelCycleSessions.Count > 0)
                                {
                                    var remaindCount = findDelCycleSessions.Sum(o => o.RemainCount);
                                    if (remaindCount > 0)
                                    {
                                        await actCycleSessionRepo.ModifyCycleSessionRemaindCountByID(cycleSessionID: item.SessionID, count: remaindCount);
                                    }
                                }
                            }
                        }
                    }
                    // 找到新增的
                    var newAddCycleSessionList = modelList.FindAll(x => x.SessionID == 0 && !x.IsDel);
                    if (newAddCycleSessionList != null && newAddCycleSessionList.Count > 0)
                    {
                        var actSessionList = new List<ActivityCycleSession>();
                        foreach (var item in newAddCycleSessionList)
                        {
                            actSessionList.Add(
                                 new ActivityCycleSession()
                                 {
                                     Name = item.Name,
                                     MallID = act.MallID,
                                     MallName = act.MallName,
                                     PromotionID = act.ID,
                                     PromotionName = act.Name,
                                     SessionTime = item.SessionTime,
                                     EnterTime = item.EnterTime,
                                     TotalCount = item.CycleTotalCount,
                                     RemainCount = item.CycleRemainCount,
                                     SingleCount = item.SingleCount,
                                     WeekList = item.WeekList,
                                     WeekIdStr = item.WeekIdStr.StartsWith("-") ? item.WeekIdStr.Substring(1) : item.WeekIdStr,
                                 });
                        }
                        await actCycleSessionRepo.InsertBatchAsync(actSessionList);
                    }
                    // 找到之前的且未删除的   修改的
                    var modifyCycleSessionList = modelList.FindAll(x => x.SessionID > 0 && !x.IsDel);
                    if (modifyCycleSessionList != null && modifyCycleSessionList.Count > 0)
                    {
                        foreach (var item in modifyCycleSessionList)
                        {
                            await actCycleSessionRepo.ModifyCycleSession(sessionID: item.SessionID, singleOperateCount: item.SingleOperateCount, totalOperateCount: item.CycleOperateTotalCount, userID: Identity.CMSUser.ID, userName: Identity.CMSUser.Name,cycleName: item.Name);
                        }
                    }
                }
            }
        }
        #endregion

        private async Task<int> ExtractAssigned(long actID, long mallID, List<ActivityCycleSessionModelList> cycleSessionItemList = null)
        {
            bool isEdit = false;
            var totalCount = 0;
            var modelList = new List<ActivityCycleSessionModel>();
            if (cycleSessionItemList != null && cycleSessionItemList.Count > 0)
            {
                modelList = cycleSessionItemList.SelectMany(x => x.SessionList).ToList();
                isEdit = modelList.Exists(x => x.SessionID > 0);
                if (!isEdit)
                {
                    totalCount = modelList.FindAll(x => x.IsDel == false).Sum(x => x.CycleTotalCount);
                }
                else
                {
                    // 找之前存在且删除的数据
                    var delCycleSessionList = modelList.FindAll(x => x.SessionID > 0 && x.IsDel);
                    if (delCycleSessionList != null && delCycleSessionList.Count > 0)
                    {
                        // 存在问题   若是先增减库存了 再删除 所以需要先算剩余 再减去操作数量  等于 实际剩余数量
                        var delCount = delCycleSessionList.Sum(x => x.CycleRemainCount);
                        delCount -= delCycleSessionList.Sum(x => x.CycleOperateTotalCount);

                        totalCount -= delCount;

                        // 删除还需要加上场次剩余
                        var cycleIDList = delCycleSessionList.Select(o => o.SessionID).ToList();
                        var sessionList = await promotionSessionRepo.GetSessionByCycleID(mallID: mallID, promotionID: actID, cycleIDList: cycleIDList);
                        if (sessionList != null && sessionList.Count > 0)
                        {
                            var remaindCount = sessionList.Sum(x => x.RemainCount);
                            totalCount -= remaindCount;
                        }
                    }
                    // 找到新增的
                    var newAddCycleSessionList = modelList.FindAll(x => x.SessionID == 0 && !x.IsDel);
                    if (newAddCycleSessionList != null && newAddCycleSessionList.Count > 0)
                    {
                        totalCount += newAddCycleSessionList.Sum(x => x.CycleTotalCount);
                    }
                    // 找到之前的且未删除的
                    var modifyCycleSessionList = modelList.FindAll(x => x.SessionID > 0 && !x.IsDel);
                    if (modifyCycleSessionList != null && modifyCycleSessionList.Count > 0)
                    {
                        totalCount += modifyCycleSessionList.Sum(x => x.CycleOperateTotalCount);
                    }
                }
            }
            return totalCount;
        }

        #region 积分换算比例配置

        /// <summary>
        /// 积分换算比例配置
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ActivityBonusScalerEdit)]
        [HttpPost]
        public async Task<ActionResult> BonusScalerEdit(long mallId, int scaler, int amount)
        {
            var flag = false;

            try
            {
                flag = await mallConfigRepo.UpdateBonusScalerV2(mallId, scaler, amount);
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
        #endregion

        /// <summary>
        /// 报名审核通过
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPost]
        //[CheckPermission(PermissionList.PromotionSignList)]
        public async Task<JsonResult> ChangeEnabledStatus_MAR(string ids)
        {
            bool success = false;
            string err = "错误，操作失败！";

            if (string.IsNullOrEmpty(ids))
            {
                return Json(new { success = false, err = "请选择数据" });
            }
            List<long> idlist = new List<long>();

            try
            {
                idlist = ids.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(long.Parse).ToList();
            }
            catch (Exception)
            {
                return Json(new { success = false, err = "数据格式不正确，请重试" });
            }

            //判断是否超过审核上限
            for (int i = 0; i < idlist.Count; i++)
            {
                long id = idlist[i];
                var promotionSign = await promotionSignRepo.GetAsync(x => x.ID == id);
                if (promotionSign != null)
                {
                    if (promotionSign.SessionEndTime.AddMinutes(-5) <= DateTime.Now)
                    {
                        return Json(new { success = false, err = "场次活动即将结束或已结束，从结束前5分钟开始不能进行审核通过操作" });
                    }
                    if (promotionSign.AuditStatus.HasValue && promotionSign.AuditStatus.Value != AuditStatus.NotAudit)
                    {
                        if (idlist.Count == 1)
                        {
                            err = "此报名记录审核中，刷新页面再试试";
                        }
                        continue;
                    }
                    var promotion = await promotionRepo.GetAsync(x => x.ID == promotionSign.PromotionID);
                    if (promotion == null)
                    {
                        return Json(new { success = success, err = "活动不存在" });
                    }
                    if (promotion.IsNeedSign && !promotion.TotalCountLimit.HasValue && promotion.RewardPlanList != null && promotion.RewardPlanList.Count == 1)//新版活动
                    {
                        long countYes = await promotionSignRepo.GetCount(promotion.MallID, null, null, AuditStatus.AuditYes, null, promotion.ID);
                        var sheng = promotion.RewardPlanList[0].UseNumber - countYes;
                        if (sheng <= 0)
                        {
                            return Json(new { success = success, err = "活动名额已满" });
                        }
                    }
                    var promotionOrder = await promotionOrderRepo.GetAsync(x => x.MallID == promotionSign.MallID && x.PromotionID == promotionSign.PromotionID && x.SessionID == promotionSign.SessionID && x.UserID == promotionSign.UID && x.SignID == promotionSign.ID);
                    if (promotionOrder == null)
                    {
                        return Json(new { success = success, err = "活动订单不存在" });
                    }
                    // 把报名记录改为审核通过
                    var modifyEn = await promotionSignRepo.ModifySignStatus(id: id, currentStatus: AuditStatus.NotAudit, afterStatus: AuditStatus.AuditYes);
                    if (modifyEn == null || modifyEn.ID < 1)
                    {
                        if (idlist.Count == 1)
                        {
                            err = "此报名记录审核中，刷新页面再试试";
                        }
                        continue;
                    }
                    try
                    {
                        //新增发券任务
                        await promotionTaskRepo.InsertSendCouponTask(promotion, promotionOrder, promotionSign.ID);
                        // 修改手动审核通过时间
                        await promotionOrderRepo.ModifyOrderAuditTime(orderID: promotionOrder.ID);

                        //更改报名状态
                        await promotionSignRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == promotionSign.ID,
                            update: (PromotionSignRepo.Update.Set("AuditStatus", AuditStatus.AuditYes).
                            Set(nameof(PromotionSign.AuditTime), DateTime.Now).
                            Set(nameof(PromotionSign.AuditOperatorID), Identity.CMSUser.ID).
                            Set(nameof(PromotionSign.AuditOperator), Identity.CMSUser.Name)),
                            mallID: promotionSign.MallID, UpdatorID: Identity.CMSUser.ID, Updator: Identity.CMSUser.Name);
                    }
                    catch (Exception ex)
                    {
                        return Json(new { success = false, err = "发券失败！" });
                        throw;
                    }
                    #region 审核成功通知消息队列
                    try
                    {
                        Mc.PromotionMQ.Client.ActivitySignMQ.GetInstance.Publish(new FixedActivitySignMQModel
                        {
                            IsAudit = true,
                            MallID = promotion.MallID,
                            PromotionID = promotion.ID,
                            PromotionName = promotion.Name,
                            SignTime = promotionSign.SignTime,
                            UID = promotionSign.UID,
                            BusinessTaskID = promotionOrder.BusinessTaskID,
                            BusinessShareID = promotionOrder.BusinessShareID,
                            SignedCount = 1,//selectSessionList.Sum(o => o.Count),
                            OrderID = promotionOrder.ID
                        }); ;
                    }
                    catch (Exception ex) { }
                    #endregion
                }
                err = "";
                success = true;
            }
            return Json(new { success = success, err = err });
        }


        /// <summary>
        /// 报名审核不通过
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPost]
        //[CheckPermission(PermissionList.PromotionSignList)]
        public async Task<JsonResult> ChangeDisabledStatus_MAR(long mallid, string ids, string remark = "")
        {
            bool success = false;
            string err = "错误，操作失败！";
            if (string.IsNullOrEmpty(remark))
            {
                remark = "您的报名申请已被驳回，详情请咨询商场客服";
            }
            else
            {
                remark = HttpUtility.UrlDecode(remark, System.Text.Encoding.UTF8);
            }
            if (string.IsNullOrEmpty(ids))
            {
                return Json(new { success = false, err = "请选择数据" });
            }
            try
            {
                List<long> idlist = new List<long>();
                try
                {
                    idlist = ids.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(long.Parse).ToList();
                }
                catch (Exception)
                {
                    return Json(new { success = false, err = "数据格式不正确，请重试" });
                }
                // 退订的都是同一个活动，不会跨活动所以可以放在最外面
                var promotion = new Mc.Promotion.ActivityEntity.Promotion();
                var discountResetList = new List<DiscountResetModel>();
                var parentOList = new List<DiscountModel>();
                for (int i = 0; i < idlist.Count; i++)
                {
                    long id = idlist[i];
                    var promotionSign = await promotionSignRepo.GetAsync(x => x.ID == id);
                    if (promotionSign != null)
                    {
                        if (promotion == null || promotion.ID < 1)
                        {
                            promotion = await promotionRepo.GetAsync(x => x.ID == promotionSign.PromotionID);
                        }
                        if (promotion == null)
                        {
                            return Json(new { success = success, err = "活动不存在" });
                        }
                        if (promotionSign.AuditStatus.HasValue && promotionSign.AuditStatus.Value != AuditStatus.NotAudit)
                        {
                            if (idlist.Count == 1)
                            {
                                err = "此报名记录审核中，刷新页面再试试";
                            }
                            continue;
                        }
                        var promotionOrder = await promotionOrderRepo.GetAsync(x => x.MallID == promotionSign.MallID && x.PromotionID == promotionSign.PromotionID && x.SessionID == promotionSign.SessionID && x.UserID == promotionSign.UID && x.SignID == promotionSign.ID);
                        if (promotionOrder == null)
                        {
                            return Json(new { success = success, err = "活动订单不存在" });
                        }
                        // 把报名记录改为审核不通过
                        var modifyEn = await promotionSignRepo.ModifySignStatus(id: id, currentStatus: AuditStatus.NotAudit, afterStatus: AuditStatus.AuditNo);
                        if (modifyEn == null || modifyEn.ID < 1)
                        {
                            if (idlist.Count == 1)
                            {
                                err = "此报名记录审核中，刷新页面再试试";
                            }
                            continue;
                        }
                        // 增加审核不通过原因
                        await promotionOrderRepo.SetRefundRemark(orderId: promotionOrder.ID, mallID: mallid, actID: promotion.ID, remark: remark);
                        #region 订单是否有父类订单
                        if (promotion.IsJoinDiscount.HasValue && promotion.IsJoinDiscount.Value == true && !string.IsNullOrEmpty(promotion.CommpageID) &&
                           !string.IsNullOrEmpty(promotionOrder.RightsID) && !string.IsNullOrEmpty(promotionOrder.SerialNo))
                        {
                            var isHasParentOrderNo = !string.IsNullOrEmpty(promotionOrder.ParentOrderNo);
                            if (!isHasParentOrderNo)
                            {
                                #region 如果没有直接退
                                discountResetList.Add(new DiscountResetModel()
                                {
                                    BusinessID = promotion.ID.ToString(),
                                    BusiType = BusiType.Activity,
                                    MallID = promotion.MallID,
                                    RightsID = promotionOrder.RightsID,
                                    SerialNo = promotionOrder.SerialNo,
                                    SceneType = SceneType.Preferential,
                                    UserID = promotionSign.UID
                                });
                                #endregion
                            }
                            else
                            {
                                var parentOrder = parentOList.Find(x => x.ParentOrderNo == promotionOrder.ParentOrderNo);
                                if (parentOrder == null)
                                {
                                    #region 不存在
                                    // 查询主订单数据
                                    var parentOrderEn = await promotionOrderRepo.GetOrderByOrderNo(orderNo: promotionOrder.ParentOrderNo);
                                    // 查询已经退款的子订单数量
                                    var count = await promotionOrderRepo.GetResetOrderCount(parentOrderNo: promotionOrder.ParentOrderNo);
                                    parentOList.Add(new DiscountModel()
                                    {
                                        ParentOrderNo = promotionOrder.ParentOrderNo,
                                        RecieveCount = parentOrderEn == null ? 0 : parentOrderEn.SignIDList.Count,
                                        ResetCount = count + 1,
                                        UserID = promotionSign.UID,
                                        BusinessID = promotion.ID.ToString(),
                                        RightsID = promotionOrder.RightsID,
                                        SerialNo = promotionOrder.SerialNo
                                    });
                                    #endregion 
                                }
                                else
                                {
                                    #region 存在时
                                    //parentOList.Remove(parentOrder);
                                    //parentOrder.ResetCount += 1;
                                    //parentOList.Add(parentOrder);
                                    parentOrder.ResetCount += 1;
                                    #endregion
                                }
                            }
                        }
                        #endregion

                        #region 增加退的任务以及增加退单日志
                        var refundOrderNo = IdBuilder.CreateRefundOrderId(promotionOrder.UserID);
                        await promotionTaskRepo.InsertRefundTask(promotion, promotionOrder, promotionSign.ID, refundOrderNo: refundOrderNo);
                        await RefundOrderWithLog(promotion, promotionOrder, refundOrderNo: refundOrderNo);
                        #endregion


                        //更新报名记录
                        await promotionSignRepo.UpdateManyAsync(filterExp: x => x.ID == promotionSign.ID,
                            update: (PromotionSignRepo.Update.Set("AuditStatus", AuditStatus.AuditNo).
                            Set(nameof(PromotionSign.AuditTime), DateTime.Now).
                            Set(nameof(PromotionSign.AuditOperatorID), Identity.CMSUser.ID).
                            Set(nameof(PromotionSign.AuditOperator), Identity.CMSUser.Name)), mallID: mallid, UpdatorID: Identity.CMSUser.ID, Updator: Identity.CMSUser.Name);
                        try
                        { 
                            //发消息
                            var mall = await mallRepo.GetAsync(x => x.ID == promotion.MallID, includeFieldExp: t => new { t.Address });
                            Dictionary<string, string> parameters = new Dictionary<string, string>();
                            parameters.Add("activityAddress", mall != null ? mall.Address : "");
                            parameters.Add("activityTime", string.Format("{0:F}", promotion.StartTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")));
                            parameters.Add("activityId", promotion.ID.ToString());
                            parameters.Add("activityName", promotion.Name);
                            var msgReq = new MessageCenter2.Client.Std.contract.SendMessageRequest
                            {
                                Event = "activitysignFail",
                                Module = "activity",
                                MallId = promotion.MallID,
                                Parameters = parameters,
                                UserAuth = new MessageCenter2.Client.Std.contract.UserAuth { UserId = promotionSign.UID },
                            };
                            var result = MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync(msgReq);

                        }
                        catch
                        {

                        }
                    }
                }

                #region 判断退订的订单数据是否满足一批次都被退了 如果是 则退优惠核心
                #region 查询是否有满足一批次都退订的
                if (parentOList != null && parentOList.Count > 0)
                {
                    var satisfyConditionList = parentOList.FindAll(x => x.ResetCount >= x.RecieveCount);
                    if (satisfyConditionList != null && satisfyConditionList.Count > 0)
                    {
                        foreach (var item in satisfyConditionList)
                        {
                            discountResetList.Add(new DiscountResetModel()
                            {
                                BusinessID = item.BusinessID,
                                BusiType = BusiType.Activity,
                                MallID = promotion.MallID,
                                RightsID = item.RightsID,
                                SceneType = SceneType.Preferential,
                                SerialNo = item.SerialNo,
                                UserID = item.UserID
                            });
                        }
                    }
                }
                #endregion

                #region 查看是否有需要退订的 有则退优惠核心
                if (discountResetList != null && discountResetList.Count > 0)
                {
                    foreach (var item in discountResetList)
                    {
                        await ReceiveRollBack(mallID: item.MallID, businessID: item.BusinessID, userID: item.UserID,
                                              commPageRightID: item.RightsID, commPageGuid: item.SerialNo);
                    }
                }
                #endregion

                #endregion

                success = true;
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = "发生错误，请重试！" });
            }

            return Json(new { success = success, err = err });
        }

        #region 退款审核 
        #region 审核不通过
        /// <summary>
        /// 退款审核 不通过
        /// </summary>
        /// <param name="refundId"></param>
        /// <param name="orderId"></param>
        /// <param name="activityId"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<JsonResult> RefundAuditReject(long refundId, long orderId, long activityId, long mallID, string reason)
        {
            #region 查询订单的状态
            var orderEn = await promotionOrderRepo.GetOrderData(orderId: orderId, activityId: activityId);
            if (orderEn.RefundStatus == Mc.Mall.Enum.PromotionRefundStatus.Refunding)
            {
                return Json(new { success = false, mess = "退款进行中" });
            }
            if (orderEn.RefundStatus == Mc.Mall.Enum.PromotionRefundStatus.Refunded)
            {
                return Json(new { success = false, mess = "退款已完成" });
            }
            #endregion

            #region 报名记录
            var signEn = await promotionSignRepo.GetAsync(orderEn.SignID);
            if (signEn == null || signEn.ID < 1)
            {
                return Json(new { success = false, mess = "报名记录不存在" });
            }
            #endregion

            #region 查询任务状态
            var refundTaskEn = await refundTaskRepo.GetTaskData(orderID: orderEn.ID, activityID: orderEn.PromotionID, sessionID: orderEn.SessionID,
                                                                signID: orderEn.SignID, userID: orderEn.UserID, refundTaskNo: orderEn.RefundTaskNo);
            if (refundTaskEn != null && refundTaskEn.ID > 0)
            {
                return Json(new { success = false, mess = "退款任务进行中,无法再次审核" });
            }
            #endregion

            #region 修改退单状态
            var refundOrderEn = await promotionRefundOrderRepo.ModifyAuditStatus(refundId: refundId, mallID: mallID, reason: reason);
            if (refundOrderEn == null || refundOrderEn.ID < 1)
            {
                return Json(new { success = false, mess = "参数错误1" });
            }
            #endregion

            #region 修改订单状态  待审核改为未退款
            var modifyEn = await promotionOrderRepo.ModifyAuditRefundStatus(orderId: orderId, reason: reason);
            if (modifyEn == null || modifyEn.ID < 1)
            {
                return Json(new { success = false, mess = "非退款审核状态" });
            }
            #endregion

            #region 增加日志

            #region 订单日志记录
            var orderLog = new PromotionOrderLog()
            {
                OrderNo = orderEn.OrderNo,
                PayCenterOrderID = orderEn.PayCenterOrderID,
                PromotionID = orderEn.PromotionID,
                PromotionName = orderEn.PromotionName,
                SessionID = orderEn.SessionID,
                UserID = orderEn.UserID,
                OperateDesc = $"后台操作-->退款审核驳回{reason}"
            };
            await promotionOrderLogRepo.InsertAsync(orderLog);
            #endregion

            #region 退单处理、订单状态变更
            var refundOrderLog = new PromotionRefundOrderLog()
            {
                MallID = refundOrderEn.MallID,
                RefundOrderNo = refundOrderEn.RefundOrderNo,
                PayCenterRefundOrderID = refundOrderEn.PayCenterRefundOrderID,
                PromotionID = refundOrderEn.PromotionID,
                PromotionName = refundOrderEn.PromotionName,
                SessionID = refundOrderEn.SessionID,
                UserID = refundOrderEn.UserID,
                OperateDesc = $"后台操作-->退款审核驳回[{reason}]"
            };
            await promotionRefundOrderLogRepo.InsertAsync(refundOrderLog);
            #endregion

            #endregion

            #region 券状态解冻
            var freezeRequest = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.FreezeAndThawParam()
            {
                ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Activity,
                ChangePeopleID = orderEn.UserID,
                ChangePeople = "后台审核不通过",
                ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.MiniWeixin,
                CouponID = signEn.CouponID,
                IsFreeze = false,
                MallID = orderEn.MallID,
                UserID = orderEn.UserID
            };
            var freezeResult = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.FreezeAndThaw(freezeRequest);
            if (freezeResult.Code != Coupon.API.ClientCode.APIClientCode.Success)
            {
                return Json(new { success = false, mess = freezeResult.Message });
            }
            #endregion

            return Json(new { success = true, mess = "退款审核不通过" });

        }

        #endregion

        #region 审核通过
        /// <summary>
        /// 退款审核 通过
        /// </summary>
        /// <param name="refundId"></param>
        /// <param name="orderId"></param>
        /// <param name="activityId"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<JsonResult> RefundAuditPass(long refundId, long orderId, long activityId, long mallID)
        {
            #region 查询订单的状态
            var orderEn = await promotionOrderRepo.GetOrderData(orderId: orderId, activityId: activityId);
            if (orderEn.RefundStatus == Mc.Mall.Enum.PromotionRefundStatus.Refunding)
            {
                return Json(new { success = false, mess = "退款进行中,无需再次审批" });
            }
            if (orderEn.RefundStatus == Mc.Mall.Enum.PromotionRefundStatus.Refunded)
            {
                return Json(new { success = false, mess = "退款已完成,无需再次审批" });
            }
            #endregion

            #region 报名记录
            var signEn = await promotionSignRepo.GetAsync(orderEn.SignID);
            if (signEn == null || signEn.ID < 1)
            {
                return Json(new { success = false, mess = "报名记录不存在" });
            }
            #endregion

            #region 修改退单状态 -- 从待审核改为审核通过待退款
            var refundOrderEn = await promotionRefundOrderRepo.AuditSuccess(refundId: refundId, mallID: mallID);
            if (refundOrderEn == null || refundOrderEn.ID < 1)
            {
                return Json(new { success = false, mess = "参数错误" });
            }
            #endregion

            var refundTaskNo = IdBuilder.CreateRefundTaskNo(orderEn.UserID);

            #region 修改订单状态  待审核改为退款中
            var modifyEn = await promotionOrderRepo.AuditSuccess(orderId: orderId, refundTaskNo: refundTaskNo);
            if (modifyEn == null || modifyEn.ID < 1)
            {
                return Json(new { success = false, mess = "非退款审核状态" });
            }
            #endregion

            #region 查询活动数据
            var promotionEn = await promotionRepo.GetActivity(id: activityId);
            #endregion

            #region 增加退款任务
            var refundTask = new ActivityRefundTask()
            {
                TaskNo = IdBuilder.CreateInitiativeRefundOrderId(orderEn.UserID),
                OrderID = orderEn.ID,
                PromotionID = orderEn.PromotionID,
                SessionID = orderEn.SessionID,
                SignID = orderEn.SignID,
                UserID = orderEn.UserID,
                IsExpire = false,
                RefundTaskNo = refundTaskNo,
                TryCount = 3,
                RetryOverCount = 3,
                Status = Mc.Mall.Enum.PromotionTaskStatus.Queue,
                IsEmpower = orderEn.IsEmpower
            };
            if (orderEn.PayType == Mc.Mall.Enum.PromotionPayType.AllBonus)
            {
                refundTask.ActionType = ActionType.RefundCoupon | ActionType.RefundBonus | ActionType.RefundStock;
                refundTask.ActionTypeDesc = "退券|退积分|退库存";
            }
            else if (orderEn.PayType == Mc.Mall.Enum.PromotionPayType.AllMoney)
            {
                refundTask.ActionType = ActionType.RefundCoupon | ActionType.RefundAmount | ActionType.RefundStock;
                refundTask.ActionTypeDesc = "退券|退钱|退库存";
            }
            else if (orderEn.PayType == Mc.Mall.Enum.PromotionPayType.Mixed)
            {
                refundTask.ActionType = ActionType.RefundCoupon | ActionType.RefundAmount | ActionType.RefundBonus | ActionType.RefundStock;
                refundTask.ActionTypeDesc = "退券|退钱|退积分|退库存";
            }
            else if (orderEn.PayType == Mc.Mall.Enum.PromotionPayType.Free)
            {
                refundTask.ActionType = ActionType.RefundCoupon | ActionType.RefundStock;
                refundTask.ActionTypeDesc = "退券|退库存";
            }
            refundTask.IsRefundStock = orderEn.IsRefundStock;
            await refundTaskRepo.InsertAsync(refundTask);
            #endregion

            #region 增加日志

            #region 订单日志记录
            var orderLog = new PromotionOrderLog()
            {
                OrderNo = orderEn.OrderNo,
                PayCenterOrderID = orderEn.PayCenterOrderID,
                PromotionID = orderEn.PromotionID,
                PromotionName = orderEn.PromotionName,
                SessionID = orderEn.SessionID,
                UserID = orderEn.UserID,
                OperateDesc = "后台操作-->退款审核通过"
            };
            await promotionOrderLogRepo.InsertAsync(orderLog);
            #endregion

            #region 退单处理、订单状态变更
            var refundOrderLog = new PromotionRefundOrderLog()
            {
                MallID = refundOrderEn.MallID,
                RefundOrderNo = refundOrderEn.RefundOrderNo,
                PayCenterRefundOrderID = refundOrderEn.PayCenterRefundOrderID,
                PromotionID = refundOrderEn.PromotionID,
                PromotionName = refundOrderEn.PromotionName,
                SessionID = refundOrderEn.SessionID,
                UserID = refundOrderEn.UserID,
                OperateDesc = "后台操作-->退款审核通过"
            };
            await promotionRefundOrderLogRepo.InsertAsync(refundOrderLog);
            #endregion

            #endregion

            return Json(new { success = true, mess = "退款审核通过" });
        }

        #endregion

        #region 退款重试
        public async Task<JsonResult> RepeatOrder(long refundId, long orderId, long activityId, long mallID)
        {
            #region 查询订单的状态
            var orderEn = await promotionOrderRepo.GetOrderData(orderId: orderId, activityId: activityId);
            if (orderEn.RefundStatus == Mc.Mall.Enum.PromotionRefundStatus.Refunded)
            {
                return Json(new { success = false, mess = "退款已完成" });
            }
            #endregion

            #region 查询已过期的退单任务
            var refundTaskEn = await refundTaskRepo.GetTaskData(orderID: orderEn.ID, activityID: orderEn.PromotionID, sessionID: orderEn.SessionID,
                                                               signID: orderEn.SignID, userID: orderEn.UserID, refundTaskNo: orderEn.RefundTaskNo);
            if (refundTaskEn == null || refundTaskEn.ID < 1)
            {
                return Json(new { success = false, mess = "没有退款无需重试" });
            }
            if (refundTaskEn.RetryOverCount > 0)
            {
                return Json(new { success = false, mess = "任务还在进行中,无需重试" });
            }
            #endregion

            #region 查询退单
            var refundOrderEn = await promotionRefundOrderRepo.GetAsync(id: refundId);
            if (refundOrderEn == null || refundOrderEn.ID < 1)
            {
                return Json(new { success = false, mess = "退单不存在" });
            }
            #endregion

            #region 退单处理、订单状态变更
            var refundOrderLog = new PromotionRefundOrderLog()
            {
                MallID = refundOrderEn.MallID,
                RefundOrderNo = refundOrderEn.RefundOrderNo,
                PayCenterRefundOrderID = refundOrderEn.PayCenterRefundOrderID,
                PromotionID = refundOrderEn.PromotionID,
                PromotionName = refundOrderEn.PromotionName,
                SessionID = refundOrderEn.SessionID,
                UserID = refundOrderEn.UserID,
                OperateDesc = $"后台操作--> 手动退款重试"
            };
            await promotionRefundOrderLogRepo.InsertAsync(refundOrderLog);
            #endregion

            #region 增加退款任务
            var refundTask = new ActivityRefundTask()
            {
                TaskNo = IdBuilder.CreateInitiativeRefundOrderId(orderEn.UserID),
                OrderID = orderEn.ID,
                PromotionID = orderEn.PromotionID,
                SessionID = orderEn.SessionID,
                SignID = orderEn.SignID,
                UserID = orderEn.UserID,
                IsExpire = false,
                RefundTaskNo = orderEn.RefundTaskNo,
                TryCount = 3,
                RetryOverCount = 3,
                Status = Mc.Mall.Enum.PromotionTaskStatus.Queue,
                ActionType = refundTaskEn.ActionType,
                ActionTypeDesc = refundTaskEn.ActionTypeDesc,
                IsRefundStock = refundTaskEn.IsRefundStock,
            };
            await refundTaskRepo.InsertAsync(refundTask);
            #endregion

            #region 退单是否可以重试更改为false
            await promotionRefundOrderRepo.UpdateIsRepeat(id: refundId);
            #endregion

            return Json(new { success = true, mess = "重试成功,请等待" });
        }
        #endregion
        #endregion


        #region  活动多场次

        /// <summary>
        /// 场次列表
        /// </summary>
        /// <param name="pid"></param>
        /// <param name="mallid"></param>
        /// <param name="flagId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="jsFunc"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionEdit)]
        public async Task<ActionResult> SessionListView(long pid, long mallid, string flagId, int pageIndex, int pageSize, string jsFunc)
        {
            if (pid > 0)
            {

            }
            else
            {
                if (!string.IsNullOrEmpty(flagId))
                {

                }
                else
                {
                    ViewBag.Page = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, 0, jsFunc + "({0})");
                    return PartialView("SessionListView", null);
                }
            }

            var list = await promotionSessionRepo.GetList(mallid, pid, flagId, pageIndex, pageSize, PromotionSessionType.Multi);
            ViewBag.IsCanModify = "0";// 不能修改
            if (pid > 0)
            {
                var actEn = await promotionRepo.GetActivity(id: pid);
                if (actEn != null && actEn.ID > 0)
                {
                    if (actEn.Status == Status.Freezed)
                    {
                        ViewBag.IsCanModify = "1";
                    }
                }
            }
            else
            {
                // 新增时能修改
                ViewBag.IsCanModify = "1";
            }

            var count = await promotionSessionRepo.GetCount(mallid, pid, flagId, PromotionSessionType.Multi);
            ViewBag.Page = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.totalCount = await promotionSessionRepo.GetSessionTotalCount(pid, flagId, mallid);
            ViewBag.OperateCount = await promotionSessionRepo.GetSessionChangeCount(mallID: mallid, promotionID: pid, flagId: flagId);
            ViewBag.SessionCount = count;
            return PartialView("SessionListView", list);
        }

        #region 

        private async Task<List<ActivityCycleSessionModelList>> GetCycleItems(long mallid, long pid)
        {
            var cycleSessions = new List<ActivityCycleSessionModelList>();
            ActivityCycleSessionModelList model;
            var activityCycleSessionList = new List<ActivityCycleSessionModel>();
            ActivityCycleSessionModel cycleModel;
            var sessionList = await actCycleSessionRepo.GetSessionListByActivityID(mallId: mallid, activityID: pid);
            if (sessionList != null && sessionList.Count > 0)
            {
                var groupSessionList = sessionList.GroupBy(x => x.WeekIdStr);
                foreach (var groupItem in groupSessionList)
                {
                    model = new ActivityCycleSessionModelList();
                    model.WeekNameList = GetWeekNameStr(groupItem.Key);
                    model.WeekIdStr = groupItem.Key;
                    model.WeekList = GetWeekIdList(groupItem.Key);
                    model.CycleActID = Guid.NewGuid().ToString("N");// await AutoIncrementedBusiness.GetIncValue("Activity", "ActivityCycleSessionID");
                    var sessions = groupItem.ToList();
                    foreach (var item in sessions)
                    {
                        activityCycleSessionList.Add(new ActivityCycleSessionModel()
                        {
                            SessionID = item.ID,
                            SessionTime = item.SessionTime, // item.SessionStartTime.ToString("HH:mm") + "~" + item.SessionEndTime.ToString("HH:mm"),
                            EnterTime = item.EnterTime,  //item.EnterStartTime.ToString("HH:mm") + "~" + item.EnterEndTime.ToString("HH:mm"),
                            SingleCount = item.SingleCount,
                            CycleTotalCount = item.TotalCount,
                            CycleRemainCount = item.RemainCount,
                        });
                    }
                    cycleSessions.Add(model);
                }
            }
            cycleSessions = cycleSessions.OrderBy(x => x.WeekNameList).ToList();
            return cycleSessions;
        }

        private string GetWeekNameStr(string weekIdStr)
        {
            if (weekIdStr.StartsWith("-"))
            {
                weekIdStr = weekIdStr.Substring(1);
            }
            var name = "";
            var arr = weekIdStr.Split('-');
            foreach (var item in arr)
            {
                name += "、" + GetWeekName(item);
            }
            if (name.IndexOf('、') == 0)
            {
                name = name.Substring(1);
            }
            return name;
        }

        private List<int> GetWeekIdList(string weekIdStr)
        {
            if (weekIdStr.StartsWith("-"))
            {
                weekIdStr = weekIdStr.Substring(1);
            }
            var weekIdList = new List<int>();
            var arr = weekIdStr.Split('-');
            foreach (var item in arr)
            {
                weekIdList.Add(int.Parse(item));
            }
            return weekIdList;
        }

        private string GetWeekName(string weekId)
        {
            var weekName = "";
            switch (weekId)
            {
                case "1":
                    weekName = "周一";
                    break;
                case "2":
                    weekName = "周二";
                    break;
                case "3":
                    weekName = "周三";
                    break;
                case "4":
                    weekName = "周四";
                    break;
                case "5":
                    weekName = "周五";
                    break;
                case "6":
                    weekName = "周六";
                    break;
                case "7":
                    weekName = "周日";
                    break;
            }
            return weekName;
        }
        #endregion 
        /// <summary>
        /// 场次添加
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionEdit)]
        public async Task<ActionResult> AddSession(long mallId, long pid, string flagId, string postData, string signStartTime = "")
        {
            var actSession = Newtonsoft.Json.JsonConvert.DeserializeObject<PromotionSession>(postData);

            if (actSession != null && !string.IsNullOrEmpty(actSession.FlagID))
            {
                //判断是否有相同场次
                var isExists = await promotionSessionRepo.IsExistsSession(mallId, pid, flagId, actSession.SessionStartDate, actSession.SessionStartTime, actSession.SessionEndTime);
                if (isExists)
                {
                    return JsonError("已存在相同场次，请重新添加");
                }
                if (!string.IsNullOrEmpty(signStartTime))
                {
                    var signTime = DateTime.Now;
                    if (DateTime.TryParse(signStartTime, out signTime))
                    {
                        if (actSession.SessionStartTime < signTime)
                        {
                            return JsonError("场次开始时间不能早已报名开始时间");
                        }
                    }
                }
                await InsertSession(actSession);

                return JsonSuccess("操作成功!", actSession.ID);
            }

            return JsonError();
        }


        /// <summary>
        /// 场次导入
        /// </summary>
        /// <param name="pid"></param>
        /// <param name="mallId"></param>
        /// <param name="flagId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionEdit)]
        public async Task<ActionResult> ImportSession(long mallId, long pid, string flagId, string signStartTime = "")
        {
            string filePath = "";
            try
            {
                if (string.IsNullOrEmpty(flagId))
                {
                    return JsonError("参数错误");
                }

                var list = new List<PromotionSession>();
                var upLoadFile = Request.Form.Files[0];

                if (upLoadFile == null)
                    return Json(new { success = false, err = "未找到要导出的文件" });

                var fileDirectory = Server.MapPath("Temp");
                if(!Directory.Exists(fileDirectory))
                {
                    Directory.CreateDirectory(fileDirectory);
                }
                filePath = Server.MapPath(string.Format("{0}/{1}{2}{3}", fileDirectory, DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), upLoadFile.FileName));
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await upLoadFile.CopyToAsync(stream);
                }

                #region 导入
                var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(filePath, "Sheet1", true);
                if (dt == null)
                {
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                    return JsonError("表格数据格式有误，无法读取到相关的数据,请查看表的格式或者修改下面的表名再上传");
                }

                int n = 4;
                var sb = new StringBuilder();
                var columns = new List<string> { "Date", "StartTime1", "Endtime1", "StartTime2", "Endtime2", "TotalCount","Name" };
                for (var i = 0; i < columns.Count; i++)
                {
                    if (!columns.Contains(dt.Columns[i].ColumnName))
                    {
                        return JsonError(("列" + dt.Columns[i].ColumnName.Replace("#", ".") + "不存在，请下载最新模板\n"));
                    }
                }

                for (int i = 2; i < dt.Rows.Count; i++)
                {
                    var model = new PromotionSession();
                    model.MallID = mallId;

                    var row = dt.Rows[i];

                    #region 非空判断
                    if (string.IsNullOrEmpty(row["Date"].ToString()))
                    {
                        sb.AppendFormat("第{0}行的Date没填写\n", n);
                    }
                    else
                    {
                        model.SessionStartDate = Convert.ToDateTime(row["Date"]);
                        model.SessionEndDate = model.SessionStartDate;
                    }

                    if (string.IsNullOrEmpty(row["StartTime1"].ToString()))
                    {
                        sb.AppendFormat("第{0}行StartTime1没填写\n", n);
                    }
                    else
                    {
                        model.SessionStartTime = Convert.ToDateTime(row["Date"] + " " + row["StartTime1"]);
                    }

                    if (!string.IsNullOrEmpty(signStartTime))
                    {
                        var signTime = DateTime.Now;
                        if (DateTime.TryParse(signStartTime, out signTime))
                        {
                            if (model.SessionStartTime < signTime)
                            {
                                sb.AppendFormat("第{0}行场次开始时间不能早已报名开始时间\n", n);
                            }
                        }
                    }

                    if (string.IsNullOrEmpty(row["Endtime1"].ToString()))
                    {
                        sb.AppendFormat("第{0}行的Endtime1没填写\n", n);
                    }
                    else
                    {
                        model.SessionEndTime = Convert.ToDateTime(row["Date"] + " " + row["Endtime1"]);
                    }

                    if (string.IsNullOrEmpty(row["StartTime2"].ToString()))
                    {
                        sb.AppendFormat("第{0}行的StartTime2没填写\n", n);
                    }
                    else
                    {
                        model.EnterStartTime = Convert.ToDateTime(row["Date"] + " " + row["StartTime2"]);
                    }

                    if (string.IsNullOrEmpty(row["Endtime2"].ToString()))
                    {
                        sb.AppendFormat("第{0}行的Endtime2没填写\n", n);
                    }
                    else
                    {
                        model.EnterEndTime = Convert.ToDateTime(row["Date"] + " " + row["Endtime2"]);
                    }

                    if (string.IsNullOrEmpty(row["TotalCount"].ToString()))
                    {
                        sb.AppendFormat("第{0}行的TotalCount没填写\n", n);
                    }
                    else
                    {
                        model.TotalCount = Convert.ToInt32(row["TotalCount"].ToString());
                    }

                    if (string.IsNullOrEmpty(row["Name"].ToString()))
                    {
                        model.Name = "";
                    }
                    else
                    {
                        model.Name = row["Name"].ToString();
                        if(model.Name.Length > 15)
                        {
                            model.Name = model.Name.Substring(0, 15);
                        }
                    }
                    #endregion

                    n++;

                    if (sb.Length == 0)
                    {
                        model.FlagID = flagId;
                        model.IsMultiSession = true;
                        model.SessionType = PromotionSessionType.Multi;
                        list.Add(model);
                    }
                }

                #region 重复场次判断

                if (list.Count > 0)
                {
                    int listCount = list.Count();
                    int groupCount = list.GroupBy(r => new { r.SessionStartDate, r.SessionStartTime, r.SessionEndTime }).Count();
                    if (groupCount < listCount)
                    {
                        sb.AppendFormat("上传数据中出现重复场次（场次日期+场次开始时间+场次结束时间）\n");
                    }

                    foreach (var session in list)
                    {
                        var isExists = await promotionSessionRepo.IsExistsSession(mallId, pid, flagId, session.SessionStartDate, session.SessionStartTime, session.SessionEndTime);
                        if (isExists)
                        {
                            sb.AppendFormat("第{0}行的场次已存在\n", list.IndexOf(session) + 4);
                        }
                    }
                }
                #endregion


                if (sb.ToString() != "")
                {
                    return JsonError(sb.ToString());
                }

                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
                #endregion

                if (list == null || list.Count <= 0)
                {
                    return JsonError("没有要导入的数据");
                }
                else
                {
                    return await SessionTimeVerification(list);
                }
            }
            catch (Exception ex)
            {
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
                throw;
            }
        }

        /// <summary>
        /// 根据id 删除场次
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionEdit)]
        public async Task<ActionResult> DeleteSession(int id, long mallID)
        {
            if (id <= 0)
            {
                return JsonError();
            }

            var existsSign = await promotionSignRepo.ExistsSign(id);
            if (existsSign)
            {
                return JsonError("该场次已存在报名信息不能删除");
            }
            var promotionSessionEn = await promotionSessionRepo.GetAsync(id);
            if (promotionSessionEn == null || promotionSessionEn.ID < 1)
            {
                return JsonError("场次信息不存在");
            }
            if (promotionSessionEn.TotalCount != promotionSessionEn.RemainCount)
            {
                return JsonError("该场次已存在报名信息不能删除");
            }
            var model = await promotionSessionRepo.PreDeleteSession(id);
            if (model.PromotionID > 0)
            {
                return JsonSuccess(msg: "删除成功", obj: model.RemainCount);
            }
            else
            {
                return JsonSuccess(msg: "删除成功", obj: model.TotalCount);
            }
        }


        /// <summary>
        /// 根据ids批量删除场次
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionEdit)]
        public async Task<ActionResult> DelSessionBatch(string ids, long mallID)
        {
            if (string.IsNullOrEmpty(ids))
            {
                return Json(new { success = false, err = "请选择数据" });
            }
            List<long> idlist = new List<long>();
            try
            {
                idlist = ids.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(long.Parse).ToList();
            }
            catch (Exception)
            {
                return Json(new { success = false, err = "数据格式不正确，请重试" });
            }
            if (idlist.Exists(x => x < 1))
            {
                return Json(new { success = false, err = "数据格式不正确，请重试" });
            }
            var list = await promotionSessionRepo.GetListByIdsAMallID(ids: idlist, mallID: mallID);
            if (list == null || list.Count < 1)
                return Json(new { success = false, err = "找不到记录" });
            if (list.Exists(x => x.TotalCount > x.RemainCount))
                return Json(new { success = false, err = "删除场次存在已报名信息不能删除" });
            await promotionSessionRepo.PreDeleteSessionMany(sids: idlist, mallID: mallID);

            return JsonSuccess(msg: "删除成功");
        }

        [CheckPermission(PermissionList.PromotionEdit)]
        public async Task<ActionResult> ClearSession(long mallid, int pid, string flagId)
        {
            if (string.IsNullOrEmpty(flagId))
            {
                return JsonError("参数出错");
            }

            await promotionSessionRepo.ClearSession(mallid, pid, flagId);

            return JsonSuccess("删除成功");
        }

        #region 导出报名记录
        /// <summary>
        /// 导出报名记录
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">活动ID</param>
        /// <param name="startTime">报名开始时间</param>
        /// <param name="endTime">报名结束时间</param>
        /// <param name="sessionStartTime">场次开始时间</param>
        /// <param name="sessionEndTime">场次结束时间</param>
        /// <param name="auditStatus">报名状态</param>
        /// <param name="IsConsumed">入场券是否已经核销</param>
        /// <param name="IsAudit">是否展示审核状态</param>
        /// <param name="sf">排序字段 (_id[默认])</param>
        /// <param name="sd">排序方式 desc(倒序)[默认] asc(正序)</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionSignListExport)]
        public async Task<JsonResult> ExportSign(long mallID, long promotionID, DateTime? startTime, DateTime? endTime, DateTime? sessionStartTime, DateTime? sessionEndTime,
            AuditStatus? auditStatus, bool? IsConsumed, bool IsAudit, string sf, string sd)
        {
            #region 参数判断
            sf = string.IsNullOrEmpty(sf) ? "_id" : sf;
            sd = string.IsNullOrEmpty(sd) ? "desc" : sd;
            if (mallID < 1 || promotionID < 1)
            {
                return Json(new { success = false, mess = "参数错误" });
            }
            #endregion

            #region 查询是否有可导出的数据
            long count = await promotionSignRepo.GetCount(mallID, startTime, endTime, auditStatus, IsConsumed, promotionID, isNormal: false, sessionStartTime: sessionStartTime, sessionEndTime: sessionEndTime);
            if (count < 1)
            {
                return Json(new { success = false, mess = "没有可以导出的数据" });
            }
            #endregion

            #region 搜集下载条件数据
            PrmotionSignExportModel signExportModel = new PrmotionSignExportModel()
            {
                MallID = mallID,
                PromotionID = promotionID,
                StartTime = startTime,
                EndTime = endTime,
                SessionStartTime = sessionStartTime,
                SessionEndTime = sessionEndTime,
                AuditStatus = auditStatus,
                IsConsumed = IsConsumed,
                IsAudit = IsAudit,
                SF = sf,
                SD = sd,
                IsNormal = false
            };
            var queryString = JsonConvert.SerializeObject(signExportModel);
            #endregion

            #region 每间隔5分钟可导出一次 5分钟之内不让导出
            bool flag = await exportExcelRepo.SearchByTimeSlot(Identity.CMSUser.ID, queryString, 5);
            if (flag) //直接返回
            {
                return Json(new { success = true, mess = "5分钟内已下载过,请去下载中心下载" });
            }
            #endregion

            #region 若在5分钟之外则存储查询条件，待任务处理
            ExportExcel exportexcel = new ExportExcel();
            exportexcel.UID = Identity.CMSUser.ID;
            exportexcel.MallID = mallID;
            exportexcel.ExportExcelType = ExportExcelType.SignRecordList;
            exportexcel.FilterExp = queryString;
            exportexcel.ExportExcelStatus = ExportExcelStatus.Queue;
            exportexcel.ExportInTime = DateTime.Now;
            await exportExcelRepo.InsertAsync(exportexcel);
            #endregion

            return Json(new { success = true, mess = "请等待一段时间后去下载中心下载" });
        }
        #endregion

        /// <summary>
        /// 根据id 编辑场次
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionEdit)]
        public async Task<ActionResult> EditSession(int sid, int num)
        {
            if (sid <= 0)
            {
                return JsonError("参数错误");
            }

            var result = await promotionSessionRepo.PreEditSession(sid, num);
            if (result == false)
            {
                return JsonError("编辑失败，减少数量不能大于剩余数量");
            }

            return JsonSuccess("编辑成功");
        }


        

        #endregion

        #region 活动拷贝
        /// <summary>
        /// 活动拷贝
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionEdit)]
        public async Task<ActionResult> ActivityCopy(long? id)
        {
            ViewBag.FlagId = Guid.NewGuid().ToString();

            ViewBag.mallID = Identity.MallID;
            ViewBag.usedForType = PromotionUsedForType.Activity;
            ViewBag.isCopy = true;
            ViewBag.mallName = Identity.MallName;
            var model = await promotionRepo.GetActivity(id.Value);
            if (model == null || model.Version < 2)
            {
                Util.CommonBLL.GotoError(2);
            }
            var categoryEn = await cgRepo.GetParentCategory(mallid: model.MallID);
            var isShowIsAntiBrushing = 0;
            if (categoryEn != null && categoryEn.ID > 0 && categoryEn.IsAntiBrushing)
            {
                isShowIsAntiBrushing = 1;
            }
            ViewBag.IsShowIsAntiBrushing = isShowIsAntiBrushing;
            model.CommpageID = "";
            var commpageUrl = $"{WebConfig.Site_Commpage}?mallID={ViewBag.mallID}&SceneID={WebConfig.Commpage_SceneID}&BusiType={WebConfig.Commpage_BusiType_Activity}";
            model.StartTime = new DateTime();
            model.EndTime = new DateTime();
            model.NoPassTime = null;
            model.IsAudit = false;
            model.SignStartTime = null;
            ViewBag.promotion = model;
            ViewBag.RewardPlanList = new List<VoucherBonusViewModel>();


            var bonusScalerTuple = await mallConfigRepo.GetBonusScalerV2(Identity.MallID);
            ViewBag.BonusScaler = bonusScalerTuple.Item1;
            ViewBag.AmountScaler = (bonusScalerTuple.Item2 * 0.01).ToString("F2");

            ViewBag.Category = await cgRepo.GetParentCategory(mallid: model.MallID);

            ViewBag.CommPageUrl = commpageUrl;
            return View("ActivityEdit");
        }

        #endregion


        #region 退钱退积分
        /// <summary>
        /// 退钱退积分
        /// </summary>
        /// <param name="orderID">订单ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="type">退类型(1:退钱；2:退积分；)</param>
        /// <returns></returns>
        public async Task<JsonResult> RetreatGoods(string ids, long mallID, int type)
        {
            #region ids判断
            List<PromotionErrModel> dealWithResult = new List<PromotionErrModel>();
            if (string.IsNullOrEmpty(ids))
            {
                return Json(new { success = false, err = "请选择数据" });
            }
            List<long> idlist = new List<long>();
            try
            {
                idlist = ids.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(long.Parse).ToList();
            }
            catch (Exception)
            {
                return Json(new { success = false, err = "数据格式不正确，请重试" });
            }
            #endregion

            if (idlist.Count > 0 && type > 0 && type < 3)
            {
                #region 参数
                PromotionErrModel errModel;
                int errCount = 0;
                #endregion

                #region 循环退
                for (var i = 0; i < idlist.Count; i++)
                {
                    #region 参数判断
                    var orderID = idlist[i];
                    errModel = new PromotionErrModel();
                    #region 查询订单
                    var orderEn = await promotionOrderRepo.GetAsync(id: orderID);
                    if (orderEn == null || orderEn.ID < 1)
                    {
                        errModel.DealWithDesc = "订单不存在";
                        errModel.IsDealWith = false;
                        errModel.OrderID = orderID;
                        dealWithResult.Add(errModel);
                        errCount++;
                        continue;
                    }
                    #endregion

                    #region 与商场是否匹配
                    if (orderEn.MallID != mallID)
                    {
                        errModel.DealWithDesc = "订单与商场不匹配";
                        errModel.IsDealWith = false;
                        errModel.OrderID = orderID;
                        dealWithResult.Add(errModel);
                        errCount++;
                        continue;
                    }
                    #endregion

                    #region 查询活动
                    var activityEn = await promotionRepo.GetActivity(id: orderEn.PromotionID);
                    if (activityEn == null)
                    {
                        errModel.DealWithDesc = "活动信息不存在";
                        errModel.IsDealWith = false;
                        errModel.OrderID = orderID;
                        errModel.OrderNo = orderEn.OrderNo;
                        dealWithResult.Add(errModel);
                        errCount++;
                        continue;
                    }
                    #endregion

                    #region 查询场次数据
                    var sessionEn = await promotionSessionRepo.GetAsync(id: orderEn.SessionID);
                    if (sessionEn == null || sessionEn.ID < 1)
                    {
                        errModel.DealWithDesc = "场次信息不存在";
                        errModel.IsDealWith = false;
                        errModel.OrderID = orderID;
                        errModel.OrderNo = orderEn.OrderNo;
                        dealWithResult.Add(errModel);
                        errCount++;
                        continue;
                    }
                    #endregion

                    #region 通过type判断是退钱还是退积分
                    var operateDesc = "";
                    if (type == 1)
                    {
                        #region 退钱

                        #region 订单状态+支付状态不能被退款
                        if (orderEn.OrderStatus != PromotionOrderStatus.AuditFaile || orderEn.PayStatus != PromotionPayState.RefundFaile)
                        {
                            errModel.DealWithDesc = string.Format("订单{0}的订单状态{1}退款状态{2}", orderEn.OrderNo, orderEn.OrderStatus.Description(), orderEn.PayStatus.Description());
                            errModel.IsDealWith = false;
                            errModel.OrderID = orderID;
                            errModel.OrderNo = orderEn.OrderNo;
                            dealWithResult.Add(errModel);
                            errCount++;
                            continue;
                        }
                        #endregion

                        #region 退款订单日志
                        var turpItem = await promotionOrderRepo.RetreatOrReplenishOrder(orderID: orderID, type: 2, modifies: 2);
                        if (turpItem == null || turpItem.Item1 == null)
                        {
                            string mess = string.Format("订单【{0}】已执行其他任务,不能重复执行");
                            errModel.DealWithDesc = mess;
                            errModel.IsDealWith = false;
                            errModel.OrderID = orderID;
                            errModel.OrderNo = orderEn.OrderNo;
                            dealWithResult.Add(errModel);
                            errCount++;
                            continue;
                        }
                        operateDesc = string.Format("手动退款-->订单编号:{0},金额退款中", orderEn.OrderNo);
                        turpItem.Item2.OperateDesc = operateDesc;
                        await promotionOrderLogRepo.InsertAsync(entity: turpItem.Item2);

                        #endregion

                        #endregion
                    }
                    else if (type == 2)
                    {
                        #region 退积分

                        #region 订单状态+支付状态不能被退款
                        if (orderEn.OrderStatus != PromotionOrderStatus.AuditFaile || orderEn.BonusStatus != PromotionBonusStatus.ReturnFaile)
                        {
                            errModel.DealWithDesc = string.Format("订单{0}的订单状态{1}退还积分状态{2}", orderEn.OrderNo, orderEn.OrderStatus.Description(), orderEn.BonusStatus.Description());
                            errModel.IsDealWith = false;
                            errModel.OrderID = orderID;
                            errModel.OrderNo = orderEn.OrderNo;
                            dealWithResult.Add(errModel);
                            errCount++;
                            continue;
                        }
                        #endregion

                        #region 退还积分订单日志
                        var turpItem = await promotionOrderRepo.RetreatOrReplenishOrder(orderID: orderID, type: 2, modifies: 3);
                        if (turpItem == null || turpItem.Item1 == null)
                        {
                            string mess = string.Format("订单【{0}】已执行其他任务,不能重复执行", orderEn.OrderNo);
                            errModel.DealWithDesc = mess;
                            errModel.IsDealWith = false;
                            errModel.OrderID = orderID;
                            errModel.OrderNo = orderEn.OrderNo;
                            dealWithResult.Add(errModel);
                            errCount++;
                            continue;
                        }

                        operateDesc = string.Format("手动退还积分-->订单编号:{0},积分退还中", orderEn.OrderNo);
                        turpItem.Item2.OperateDesc = operateDesc;
                        await promotionOrderLogRepo.InsertAsync(entity: turpItem.Item2);

                        #endregion

                        #endregion
                    }
                    #endregion

                    #region 到退钱退积分

                    #region 通过订单查找退单

                    var refundOrderEn = await promotionRefundOrderRepo.GetByOrderID(mallID: mallID, orderID: orderID);
                    if (refundOrderEn != null)
                    {
                        #region 把退单中的积分或者金额状态更改为退还中
                        await promotionRefundOrderRepo.ModifyRefundOrderBonusOrAmountStatus(refundOrderId: refundOrderEn.ID, type: type);
                        #endregion

                        var refundOrderLogEn = AddRefundOrderLog(promotion: activityEn, refundOrder: refundOrderEn, order: orderEn, operateDesc: operateDesc);
                        //增加任务
                        await promotionTaskRepo.RefundTask(promotion: activityEn, order: orderEn, signID: orderEn.SignID, refundOrderNo: refundOrderEn.RefundOrderNo);
                        if (type == 1)
                        {
                            refundOrderLogEn.RefundStatusNew = PromotionPayState.Refunding;
                        }
                        else if (type == 2)
                        {
                            refundOrderLogEn.BonusStatusNew = PromotionBonusStatus.Returning;
                        }
                        await promotionRefundOrderLogRepo.InsertAsync(refundOrderLogEn);
                    }

                    #endregion

                    #endregion

                    #region 拼接返回
                    errModel.DealWithDesc = "成功";
                    errModel.IsDealWith = true;
                    errModel.OrderID = orderID;
                    errModel.OrderNo = orderEn.OrderNo;
                    dealWithResult.Add(errModel);
                    #endregion 

                    #endregion
                }
                #endregion

                if (type == 1)
                {
                    return Json(new { success = true, allSuccess = (errCount == 0), data = dealWithResult, mess = "退款任务已添加,请等待任务执行" });
                }
                else if (type == 2)
                {
                    return Json(new { success = true, allSuccess = (errCount == 0), data = dealWithResult, mess = "退还积分任务已添加,请等待任务执行" });
                }
                else
                {
                    return Json(new { success = false, mess = "参数错误" });
                }
            }
            else
            {
                return Json(new { success = false, mess = "参数错误" });
            }

        }
        #endregion

        #region 私有

        #region private
        private async Task<Coupon.API.ContractModel.DTO.V1.CouponConfigModel> GetCouponConfig(long mallId)
        {
            var parm = new Mc.Coupon.API.ContractModel.DTO.V1.GetCouponConfigParam();
            parm.mallID = mallId;

            var result = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponConfigAsync(parm);
            if (result.Code == Coupon.API.ClientCode.APIClientCode.Success)
            {
                return result.Data;
            }
            else
            {
                return null;
            }
        }

        #endregion
        #region 增加退单及退单日志
        /// <summary>
        /// 增加退单日志
        /// </summary>
        /// <param name="promotion">活动</param>
        /// <param name="order">订单</param>
        /// <returns></returns>
        private async Task RefundOrderWithLog(ActEntity promotion, PromotionOrder order, string refundOrderNo)
        {
            PromotionRefundOrder refundOrder = new PromotionRefundOrder();
            refundOrder.MallID = promotion.MallID;
            refundOrder.OrderID = order.ID;
            refundOrder.OrderNo = order.OrderNo;
            refundOrder.RefundOrderNo = refundOrderNo;// IdBuilder.CreateRefundOrderId(order.UserID);// Mc.Util.GUDIHelper.GetBy32();
            refundOrder.PromotionID = promotion.ID;
            refundOrder.PromotionName = promotion.Name;
            refundOrder.SessionID = order.SessionID;
            refundOrder.UserID = order.UserID;
            refundOrder.UserName = order.UserName;
            refundOrder.Mobile = order.Mobile;
            refundOrder.Bonus = order.Bonus;
            refundOrder.Amount = order.Amount;
            refundOrder.PayType = order.PayType;
            refundOrder.RefundOrderStatus = PromotionRefundOrderStatus.Refunding;
            if (order.PayType == PromotionPayType.AllBonus || order.PayType == PromotionPayType.Mixed)
            {
                refundOrder.BonusStatus = PromotionBonusStatus.None;
            }
            if (order.PayType == PromotionPayType.AllMoney || order.PayType == PromotionPayType.Mixed)
            {
                refundOrder.RefundStatus = PromotionPayState.Refunding;
            }
            refundOrder.IsRefundStock = order.PayType == PromotionPayType.Free ? true : false;
            refundOrder.UpdatorID = Identity.CMSUser.ID;
            refundOrder.Updator = Identity.CMSUser.Name;
            refundOrder.Reason = "后台人工审核不通过";
            await promotionRefundOrderRepo.InsertAsync(refundOrder);

            PromotionRefundOrderLog refundOrderLog = new PromotionRefundOrderLog();
            refundOrderLog.RefundOrderID = refundOrder.ID;
            refundOrderLog.MallID = promotion.MallID;
            refundOrderLog.RefundOrderNo = refundOrder.RefundOrderNo;
            refundOrderLog.PromotionID = promotion.ID;
            refundOrderLog.PromotionName = promotion.Name;
            refundOrderLog.SessionID = order.SessionID;
            refundOrderLog.UserID = order.UserID;
            refundOrderLog.RefundOrderStatusOld = PromotionRefundOrderStatus.Refunding;
            if (order.PayType == PromotionPayType.AllBonus || order.PayType == PromotionPayType.Mixed)
            {
                refundOrderLog.BonusStatusNew = PromotionBonusStatus.None;
            }
            if (order.PayType == PromotionPayType.AllMoney || order.PayType == PromotionPayType.Mixed)
            {
                refundOrderLog.RefundStatusNew = PromotionPayState.Refunding;
            }
            refundOrderLog.OperateDesc = string.Format("人工审核-->退单编号:{0},退单状态修改为{1}", refundOrderLog.RefundOrderNo, refundOrderLog.RefundStatusNew.Description());

            await promotionRefundOrderLogRepo.InsertAsync(refundOrderLog);
        }

        #endregion
        private async Task AddRefundOrderWithLog(ActEntity promotion, PromotionOrder order, string refundOrderNo, string reason, string operateDesc)
        {
            PromotionRefundOrder refundOrder = new PromotionRefundOrder();
            refundOrder.MallID = promotion.MallID;
            refundOrder.OrderID = order.ID;
            refundOrder.OrderNo = order.OrderNo;
            refundOrder.RefundOrderNo = refundOrderNo;
            refundOrder.PromotionID = promotion.ID;
            refundOrder.PromotionName = promotion.Name;
            refundOrder.SessionID = order.SessionID;
            refundOrder.UserID = order.UserID;
            refundOrder.UserName = order.UserName;
            refundOrder.Mobile = order.Mobile;
            refundOrder.Bonus = order.Bonus;
            refundOrder.Amount = order.Amount;
            refundOrder.PayType = order.PayType;
            refundOrder.RefundOrderStatus = PromotionRefundOrderStatus.Refunding;

            if (order.PayType == PromotionPayType.AllBonus)
            {
                refundOrder.BonusStatus = PromotionBonusStatus.Returning;
            }
            if (order.PayType == PromotionPayType.AllMoney)
            {
                refundOrder.RefundStatus = PromotionPayState.Refunding;
            }
            if (order.PayType == PromotionPayType.Mixed)
            {
                refundOrder.RefundStatus = PromotionPayState.Refunding;
                refundOrder.BonusStatus = PromotionBonusStatus.None;
            }

            refundOrder.IsRefundStock = order.PayType == PromotionPayType.Free ? true : false;
            refundOrder.UpdatorID = Identity.CMSUser.ID;
            refundOrder.Updator = Identity.CMSUser.Name;
            refundOrder.Reason = reason;
            await promotionRefundOrderRepo.InsertAsync(refundOrder);

            PromotionRefundOrderLog refundOrderLog = new PromotionRefundOrderLog();
            refundOrderLog.RefundOrderID = refundOrder.ID;
            refundOrderLog.MallID = promotion.MallID;
            refundOrderLog.RefundOrderNo = refundOrder.RefundOrderNo;
            refundOrderLog.PromotionID = promotion.ID;
            refundOrderLog.PromotionName = promotion.Name;
            refundOrderLog.SessionID = order.SessionID;
            refundOrderLog.UserID = order.UserID;
            refundOrderLog.RefundOrderStatusOld = PromotionRefundOrderStatus.Refunding;
            if (order.PayType == PromotionPayType.AllBonus || order.PayType == PromotionPayType.Mixed)
            {
                refundOrderLog.BonusStatusNew = PromotionBonusStatus.Returning;
            }
            if (order.PayType == PromotionPayType.AllMoney || order.PayType == PromotionPayType.Mixed)
            {
                refundOrderLog.RefundStatusNew = PromotionPayState.Refunding;
            }
            refundOrderLog.OperateDesc = operateDesc;

            await promotionRefundOrderLogRepo.InsertAsync(refundOrderLog);
        }

        /// <summary>
        /// SessionTimeVerification
        /// </summary>
        /// <param name="list"></param>
        /// <param name="pid"></param>
        /// <param name="mallid"></param>
        /// <param name="flagId"></param>
        /// <returns></returns>
        private async Task<ActionResult> SessionTimeVerification(List<PromotionSession> list)
        {
            foreach (var item in list)
            {
                await InsertSession(item);
            }

            return JsonSuccess();
        }

        #region 回滚领取的优惠核心
        /// <summary>
        /// 回滚领取的优惠核心
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="businessID">业务ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="commPageRightID">优惠核心回滚ID</param>
        /// <param name="commPageGuid">唯一值</param>
        /// <returns></returns>
        private async Task ReceiveRollBack(long mallID, string businessID, long userID, string commPageRightID, string commPageGuid)
        {
            var rollBackRequest = new Park.DiscountService.ContractModel.DiscountCore.RollbackRequest()
            {
                MallID = mallID,
                BusiType = BusiType.Activity,
                SceneID = SceneType.Preferential,
                BusinessID = businessID,
                SerialNo = commPageGuid,
                UID = userID,
                RightsID = commPageRightID
            };
            try
            {
                var result = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.DiscountRollBack(rollBackRequest);
                if (result.Code != 1)
                {
                    result = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.DiscountRollBack(rollBackRequest);
                    if (!(result.Code == 1 && result.Data != null && result.Data.IsSuc))
                    {
                        #region 第二次回滚失败
                        await CommPageResetTask(mallID: mallID, busiType: BusiType.Activity.GetValue(),
                                                sceneID: SceneType.Preferential.GetValue(),
                                                businessID: businessID,
                                                serialNo: commPageGuid, userID: userID, rightsID: commPageRightID);
                        #endregion
                    }
                }
            }
            catch
            {
                #region 回滚超时
                await CommPageResetTask(mallID: mallID, busiType: BusiType.Activity.GetValue(),
                                                sceneID: SceneType.Preferential.GetValue(),
                                                businessID: businessID,
                                                serialNo: commPageGuid, userID: userID, rightsID: commPageRightID);
                #endregion
            }
        }

        #endregion

        #region 增加回滚任务
        /// <summary>
        /// 增加回滚任务
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="busiType">类型</param>
        /// <param name="sceneID">场景ID</param>
        /// <param name="businessID">业务ID</param>
        /// <param name="serialNo">唯一值</param>
        /// <param name="userID">用户ID</param>
        /// <param name="rightsID">回滚ID</param>
        /// <returns></returns>
        private async Task CommPageResetTask(long mallID, int busiType, int sceneID, string businessID, string serialNo,
                                             long userID, string rightsID)
        {
            var discountTask = new PromotionResetDiscountTask()
            {
                MallID = mallID,
                BusiType = busiType,
                SceneID = sceneID,
                BusinessID = businessID,
                SerialNo = serialNo,
                UserID = userID,
                RightsID = rightsID,
                Status = PromotionTaskStatus.Queue,
                TryCount = 3,
                RetryOverCount = 3,
                CreateTime = DateTime.Now
            };
            await promotionDiscountTaskRepo.InsertAsync(discountTask);
        }

        #endregion


        private PromotionRefundOrderLog AddRefundOrderLog(ActEntity promotion, PromotionRefundOrder refundOrder, PromotionOrder order, string operateDesc)
        {
            PromotionRefundOrderLog refundOrderLog = new PromotionRefundOrderLog();
            refundOrderLog.RefundOrderID = refundOrder.ID;
            refundOrderLog.MallID = promotion.MallID;
            refundOrderLog.RefundOrderNo = refundOrder.RefundOrderNo;
            refundOrderLog.PromotionID = promotion.ID;
            refundOrderLog.PromotionName = promotion.Name;
            refundOrderLog.SessionID = order.SessionID;
            refundOrderLog.UserID = order.UserID;
            refundOrderLog.RefundOrderStatusOld = PromotionRefundOrderStatus.Refunding;
            refundOrderLog.BonusStatusOld = refundOrder.BonusStatus;
            refundOrderLog.RefundStatusOld = refundOrder.RefundStatus;
            refundOrderLog.OperateDesc = operateDesc;

            //await promotionRefundOrderLogRepo.InsertAsync(refundOrderLog);
            return refundOrderLog;
        }

        #endregion 

    }
}
