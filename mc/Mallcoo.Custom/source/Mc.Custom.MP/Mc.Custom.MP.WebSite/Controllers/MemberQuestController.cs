using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Custom.Entity.MemberQuest;
using Mc.Custom.Entity.MemberQuest.ContractModel;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class MemberQuestController : BaseController
    {
        // GET: Quest
        [CheckPermission(PermissionList.MemberQuestList)]
        public ActionResult List(long mallID)
        {
            if (!CheckMallPermission(mallID))
            {
                CommonBLL.GotoError();
            }
            //ViewBag.MallList = MallBusiness.GetMallList(mallID);
            ViewBag.MallID = mallID;
            return View();
        }
        [CheckPermission(PermissionList.MemberQuestList)]
        public async Task<PartialViewResult> ListView(long mallID, string questName, Mall.Enum.Status? status, Custom.Enum.MemberQuest.MemberQuestType? questType, string jsFunc = "List.getList", int pageSize = 10, int pageIndex = 1)
        {
            if (!CheckMallPermission(mallID))
            {
                CommonBLL.GotoError();
            }
            var tuple = await MemberQuestBusiness.GetConfigList(mallID, pageSize, pageIndex, questName, status, questType);
            ViewBag.Pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            return PartialView(tuple.Item1);
        }

        [CheckPermission(PermissionList.MemberQuestEdit)]
        public ActionResult Add(long mallID)
        {
            if (!CheckMallPermission(mallID))
            {
                CommonBLL.GotoError();
            }
            return View(new MemberQuestConfigAddRequest() { MallID = mallID });
        }
        //[CheckPermission(PermissionList.MemberQuestEdit)]
        //public ActionResult AddV2(long mallID)
        //{
        //    if (!CheckMallPermission(mallID))
        //    {
        //        CommonBLL.GotoError();
        //    }
        //    return View(new MemberQuestConfigAddRequest() { MallID = mallID });
        //}
        [CheckPermission(PermissionList.MemberQuestEdit)]
        [CheckPermission(PermissionList.MemberQuestEditV3)]
        public async Task<ActionResult> AddV3(long mallID)
        {
            if (!CheckMallPermission(mallID))
            {
                CommonBLL.GotoError();
            }
            var cardTypes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallID
            });
            if (cardTypes.Code == 1 && cardTypes.Data != null)
            {
                ViewBag.MallCardTypes = cardTypes.Data.ToDictionary(o => o.ID, p => p.Title);
            }
            return View(new MemberQuestConfigAddRequest() { MallID = mallID });
        }
        [CheckPermission(PermissionList.MemberQuestEdit)]
        [HttpPost]
        public async Task<ActionResult> Add(MemberQuestConfigAddRequest requestModel)
        {
            if (requestModel.MallID == 0)
            {
                return Json(new { code = 0, msg = "参数错误" });
            }
            if (!CheckMallPermission(requestModel.MallID))
            {
                //CommonBLL.GotoError();
                return Json(new { code = 0, msg = "无操作权限" });
            }
            if (requestModel.IsRewardCoupon)
            {
                requestModel.CouponRuleList = JsonConvert.DeserializeObject<List<PutInCoupon>>(requestModel.CouponRuleListStr);
            }
            if (requestModel.IsRewardGame)
            {
                requestModel.RewardGameList = JsonConvert.DeserializeObject<List<RewardGame>>(requestModel.RewardGameListStr);
            }
            switch (requestModel.QuestClearType)
            {
                case Enum.MemberQuest.MemberQuestClearType.ConsumeNum:
                    if (requestModel.ConsumeNum < 1)
                    {
                        return Json(new { code = 0, msg = "参数错误" });
                    }
                    break;
                case Enum.MemberQuest.MemberQuestClearType.ConsumeAmount:
                    if (requestModel.Amount <= 0)
                    {
                        return Json(new { code = 0, msg = "参数错误" });
                    }
                    break;
            }
            var configModel = requestModel.GetConfig();
            configModel.Creator = Identity.CMSUser.Name;
            configModel.CreatorID = Identity.CMSUser.ID;
            configModel.Updator = Identity.CMSUser.Name;
            configModel.UpdatorID = Identity.CMSUser.ID;
            configModel.CreateTime = DateTime.Now;
            configModel.UpdateTime = DateTime.Now;
            configModel.Status = Mall.Enum.Status.Freezed;

            var cindex = 1;
            if (configModel.IsRewardCoupon)
            {
                var putInCoupons = configModel.CouponRuleList.Select(e =>
                {
                    return new PutInCouponEntity
                    {
                        CardVoucherRuleID = e.RuleID,
                        EDMaxGet = e.PutInCount,
                        EPMaxGet = e.PutInCount,
                        IsEPMaxGetInfinite = true,
                        IsEDMaxGetInfinite = true,
                        PutInChannelID = 18,
                        StoreCount = e.PutInCount,
                        ThirdPartyID = configModel.ID,
                        ThirdPartyItemID = (cindex++),
                        ThirdPartyName = configModel.QuestName,
                        Type = CouponCenter.Enum.CardVoucherType.Coupon
                    };
                }).ToList();
                // 券投放操作
                var putInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
                {
                    AddPutInCoupon = putInCoupons,
                    MallID = configModel.MallID,
                    UserID = Identity.CMSUser.ID,
                    UserName = Identity.CMSUser.Name,
                });
                if (putInRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    if (!string.IsNullOrEmpty(putInRes.Data.FailKey))
                    {
                        return Json(new { code = 0, msg = $"券投放失败{putInRes.Message}" });
                    }
                    foreach (var putInData in putInRes.Data.ItemResult.Values)
                    {
                        var putInCoupon = configModel.CouponRuleList.FirstOrDefault(e => e.RuleID == putInData.CardVoucherRuleID);
                        putInCoupon.PutID = putInData.PutInID;
                    }
                }
                else
                {
                    return Json(new { code = 0, msg = $"券投放失败{putInRes.Message}" });
                }
            }

            await MemberQuestBusiness.AddConfig(configModel);
            return Json(new { code = 1 });
        }
        //[CheckPermission(PermissionList.MemberQuestEdit)]
        //public async Task<ActionResult> Edit(long mallID, long id)
        //{
        //    if (!CheckMallPermission(mallID))
        //    {
        //        CommonBLL.GotoError();
        //    }
        //    var model = await MemberQuestBusiness.Find(mallID, id);
        //    if (model == null)
        //    {
        //        CommonBLL.GotoError();
        //    }
        //    if (model.Status != Mall.Enum.Status.Deleted)
        //    {
        //        return View(model);
        //    }
        //    else
        //    {
        //        return RedirectToAction("Detail");
        //    }
        //}
        //[CheckPermission(PermissionList.MemberQuestEdit)]
        //[HttpPost]
        //public async Task<ActionResult> Edit(MemberQuestConfigEditRequest requestModel)
        //{
        //    if (!CheckMallPermission(requestModel.MallID))
        //    {
        //        //CommonBLL.GotoError();
        //        return Json(new { code = 0, msg = "无操作权限" });
        //    }
        //    var configModel = requestModel.GetConfig();
        //    configModel.Updator = Identity.CMSUser.Name;
        //    configModel.UpdatorID = Identity.CMSUser.ID;
        //    configModel.UpdateTime = DateTime.Now;
        //    await MemberQuestBusiness.UpdateConfig(requestModel.MallID, configModel);
        //    return Json(new { code = 1 });
        //}

        [CheckPermission(PermissionList.MemberQuestList)]
        public async Task<ActionResult> Detail(long mallID, long id)
        {
            if (!CheckMallPermission(mallID))
            {
                CommonBLL.GotoError();
            }
            var model = await MemberQuestBusiness.Find(mallID, id);
            if (model == null)
            {
                CommonBLL.GotoError();
            }
            if (model.IsRestrictMallCardTypeID == true)
            {
                var cardTypes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
                {
                    MallID = mallID
                });
                if (cardTypes.Code == 1 && cardTypes.Data != null)
                {
                    ViewBag.MallCardTypes = string.Join(",", cardTypes.Data.Where(o => model.MallCardTypeIDs.Contains(o.ID)).Select(o => o.Title));
                }
            }
            return View(model);
        }

        [CheckPermission(PermissionList.MemberQuestList)]
        public async Task<ActionResult> DetailV2(long mallID, long id)
        {
            if (!CheckMallPermission(mallID))
            {
                CommonBLL.GotoError();
            }
            var model = await MemberQuestBusiness.Find(mallID, id);
            if (model == null)
            {
                CommonBLL.GotoError();
            }
            if (model.IsRestrictMallCardTypeID == true)
            {
                var cardTypes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
                {
                    MallID = mallID
                });
                if (cardTypes.Code == 1 && cardTypes.Data != null)
                {
                    ViewBag.MallCardTypes = string.Join(",", cardTypes.Data.Where(o => model.MallCardTypeIDs.Contains(o.ID)).Select(o => o.Title));
                }
            }
            return View(model);
        }

        [CheckPermission(PermissionList.MemberQuestEdit)]
        [HttpPost]
        public async Task<ActionResult> ChangeStatus(MemberQuestConfigChangeStatusRequest request)
        {
            if (!CheckMallPermission(request.MallID))
            {
                //CommonBLL.GotoError();
                return Json(new { code = 0, msg = "无操作权限" });
            }
            //判断营销规则ID是否重复
            if (request.Status == Mall.Enum.Status.Normal)
            {
                if (!await MemberQuestBusiness.CheckRuleID(request.MallID, request.ID))
                {

                    return Json(new { code = -1, msg = "该任务营销规则ID与其他启用中的任务重复！" });

                }
            }
            if (request.Status.HasValue && request.Status.Value == Mall.Enum.Status.Deleted)
            {
                request.IsShow = false;
            }
            var result = await MemberQuestBusiness.ChangeConfigStatus(request, Identity.CMSUser.Name, Identity.CMSUser.ID);
            if (result)
            {
                return Json(new { code = 1 });
            }
            else
            {
                return Json(new { code = 0, msg = "更新数据失败" });
            }
        }

        [CheckPermission(PermissionList.MemberQuestList)]
        public ActionResult HistoryList(long mallID)
        {
            if (!CheckMallPermission(mallID))
            {
                CommonBLL.GotoError();
            }
            ViewBag.MallID = mallID;
            return View();
        }
        [CheckPermission(PermissionList.MemberQuestList)]
        public async Task<PartialViewResult> HistoryListView(long mallID, long? questID, string questName, Custom.Enum.MemberQuest.MemberQuestType? questType, string jsFunc = "List.getList", int pageSize = 10, int pageIndex = 1)
        {
            if (!CheckMallPermission(mallID))
            {
                CommonBLL.GotoError();
            }
            var tuple = await MemberQuestBusiness.GetUserHistoryList(mallID, pageSize, pageIndex, questID, questName, questType);
            ViewBag.Pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            return PartialView(tuple.Item1);
        }
    }
}