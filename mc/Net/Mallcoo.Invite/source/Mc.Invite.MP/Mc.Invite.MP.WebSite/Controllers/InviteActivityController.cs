using Mallcoo.PMS.Client;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Invite.Entity.Invite;
using Mc.Invite.Enum;
using Mc.Invite.MP.Business;
using Mc.Invite.MP.WebSite.Filters;
using Mc.Invite.MP.WebSite.Util;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.MPUserIdentity.ContractModel;
using Mc.OA.MP.WebSite.Filters;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Invite.MP.WebSite.Controllers
{
    /// <summary>
    /// 邀请活动 标准产品
    /// </summary>
    //[CheckServiceMarketPermission(ServiceMarketPermissionList.InviteActivity)]
    [CheckMaint("YYSCInvite")]
    public class InviteActivityController : BaseController
    {
        #region 邀请活动列表页面 及导出方法
        /// <summary>
        /// 邀请活动列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.InviteActivityList)]
        public ActionResult List(long mallid = 10008)
        {
            ViewBag.mallID = mallid;
            return View();
        }

        /// <summary>
        /// partial页面
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="status"></param>
        /// <param name="keyword"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.InviteActivityList)]
        public async Task<ActionResult> ListView(long mallId, string name, InviteStatus? status, DateTime? startTime, DateTime? endTime,
            string jsFunc, int pageIndex = 1, int pageSize = 10)
        {

            var listRet = await InvitingActivityBusiness.GeInvitingActivityList(mallId, name, status, startTime, endTime, null, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item2);
        }


        [CheckPermission(PermissionList.InviteActivityList)]
        public async Task<ActionResult> ExportInviteList(long mallId, string name, InviteStatus? status, DateTime? startTime, DateTime? endTime)
        {

            #region 直接下载
            try
            {
                var inviteList = await InvitingActivityBusiness.GeInvitingActivityList(mallId, name, status, startTime, endTime,null, 0, 10);

                using (var stream = new ExportUtil().Export(GeInviteActivityTable(inviteList.Item2)))
                {
                    var fileName = string.Format("邀请活动{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }




        /// <summary>
        /// 导出邀请活动信息
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static DataTable GeInviteActivityTable(List<InvitingActivity> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("邀请活动名称", typeof(string));
            dt.Columns.Add("开始时间", typeof(string));
            dt.Columns.Add("结束时间", typeof(string));
            dt.Columns.Add("设置奖励", typeof(string));
            dt.Columns.Add("状态", typeof(string));

            if (list != null)
            {
                foreach (var invite in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["邀请活动名称"] = invite.Name;
                    dr["开始时间"] = invite.StartTime.ToString("yyyy-MM-dd HH:mm:ss");
                    dr["结束时间"] = invite.EndTime.ToString("yyyy-MM-dd HH:mm:ss");
                    dr["设置奖励"] = invite.txtRewardContent;
                    dr["状态"] = invite.Status.GetDesc();
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        #endregion

        #region 新增编辑 活动页面 及 新增修改方法
        /// <summary>
        /// 新增/编辑
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.InviteActivityEdit)]
        public async Task<ActionResult> EditInvite(long mallid, long? id)
        {
            var invite = new InvitingActivity
            {
                MallID = mallid,
                ShareContent = new ShareContent(),
                UserShareContent = new ShareContent(),
                FriendShareContent = new ShareContent()
            };

            if (id.HasValue && id.Value > 0)
            {
                invite = await InvitingActivityBusiness.GetInvitingActivityById(mallid, id.Value);
                if (invite.ShareContent == null)
                {
                    invite.ShareContent = new ShareContent();
                }
                if (invite.UserShareContent == null)
                {
                    invite.UserShareContent = new ShareContent();
                }
                if (invite.FriendShareContent == null)
                {
                    invite.FriendShareContent = new ShareContent();
                }
                // 旧版邀新奖励，不支持阶梯规则配置
                if (invite.InviteRewardRuleList == null)
                {
                    // 查询券的实时剩余库存
                    if (invite.IsRewardCoupon)
                    {
                        if (invite.CouponRuleList != null && invite.CouponRuleList.Count > 0)
                        {
                            var ruleidList = invite.CouponRuleList.Select(e =>
                            {
                                return new GetCouponRuleList_In
                                {
                                    CVRID = e.RuleID,
                                    //PutInID = e.PutID
                                };
                            }).ToList();
                            var rulesRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleListAsync(new GetCouponRuleListParam
                            {
                                GetCouponRuleInList = ruleidList
                            });
                            if (rulesRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                            {
                                foreach (var ruleCoupon in rulesRes.Data.GetCouponRuleOutList)
                                {
                                    var inviteCoupon = invite.CouponRuleList.FirstOrDefault(e => e.RuleID == ruleCoupon.ID);
                                    if (inviteCoupon != null)
                                    {
                                        inviteCoupon.StoreCount = ruleCoupon.StoreCount;
                                        inviteCoupon.StoreOverCount = ruleCoupon.StoreOverGount;
                                    }
                                }
                            }
                        }

                    }

                    return View("EditInviteV2", invite);
                }
                // 阶梯奖励规则，实时更新 券库存

                if (invite.InviteRewardRuleList.Count > 0)
                {
                    foreach (var ruleModel in invite.InviteRewardRuleList)
                    {
                        // 查询券的实时剩余库存
                        if (ruleModel.IsRewardCoupon)
                        {
                            if (ruleModel.CouponRuleList != null && ruleModel.CouponRuleList.Count > 0)
                            {
                                var ruleidList = ruleModel.CouponRuleList.Select(e =>
                                {
                                    return new GetCouponRuleList_In
                                    {
                                        CVRID = e.RuleID,
                                    };
                                }).ToList();
                                var rulesRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleListAsync(new GetCouponRuleListParam
                                {
                                    GetCouponRuleInList = ruleidList
                                });
                                if (rulesRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                                {
                                    foreach (var ruleCoupon in rulesRes.Data.GetCouponRuleOutList)
                                    {
                                        var inviteCoupon = ruleModel.CouponRuleList.FirstOrDefault(e => e.RuleID == ruleCoupon.ID);
                                        if (inviteCoupon != null)
                                        {
                                            inviteCoupon.StoreCount = ruleCoupon.StoreCount;
                                            inviteCoupon.StoreOverCount = ruleCoupon.StoreOverGount;
                                        }
                                    }
                                }
                            }

                        }
                    }
                }

                return View("EditInviteActivityV2", invite);
            }
            return View("EditInviteActivity", invite);

            //return View(invite);

        }

        [HttpPost]
        [ValidateInput(false)]
        [CheckPermission(PermissionList.InviteActivityEdit)]
        public async Task<JsonResult> DoInviteEdit(InvitingActivity model)
        {
            var flag = false;
            try
            {
                var cindex = 1;
                model.ActivityNo = await InvitingActivityBusiness.GenerateActivityNo(model.MallID);
                if (model.InviteRewardRuleList != null && model.InviteRewardRuleList.Count > 0)
                {
                    List<PutInCouponEntity> putInCouponList = new List<PutInCouponEntity>();
                    foreach (var ruleModel in model.InviteRewardRuleList)
                    {
                        ruleModel.InviteRewardRuleNo = await InvitingActivityBusiness.GenerateInviteRewardRuleNo(model.MallID);

                        if (ruleModel.IsRewardCoupon)
                        {
                            var putInCoupons = ruleModel.CouponRuleList.Select(e =>
                            {
                                e.ThirdPartyItemID = cindex++;
                                return new PutInCouponEntity
                                {
                                    CardVoucherRuleID = e.RuleID,
                                    EDMaxGet = e.PutInCount,
                                    EPMaxGet = e.PutInCount,
                                    IsEPMaxGetInfinite = true,
                                    IsEDMaxGetInfinite = true,
                                    PutInChannelID = 18,
                                    StoreCount = e.PutInCount,
                                    ThirdPartyID = ruleModel.InviteRewardRuleNo,
                                    ThirdPartyItemID = e.ThirdPartyItemID,
                                    ThirdPartyName = model.Name,
                                    Type = CouponCenter.Enum.CardVoucherType.Coupon
                                };
                            }).ToList();

                            putInCouponList.AddRange(putInCoupons);
                        }
                    }

                    if (putInCouponList != null && putInCouponList.Count > 0)
                    {
                        // 券投放操作
                        var putInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
                        {
                            AddPutInCoupon = putInCouponList,
                            MallID = model.MallID,
                            UserID = Identity.CMSUser.ID,
                            UserName = Identity.CMSUser.Name,
                        });
                        if (putInRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            if (!string.IsNullOrEmpty(putInRes.Data.FailKey))
                            {
                                return Json(new { success = flag, err = $"券投放失败{putInRes.Message}" });
                            }
                            foreach (var putInData in putInRes.Data.ItemResult)
                            {
                                foreach (var ruleModel in model.InviteRewardRuleList)
                                {
                                    if (ruleModel.CouponRuleList != null && ruleModel.CouponRuleList.Count > 0)
                                    {
                                        var putInCoupon = ruleModel.CouponRuleList.FirstOrDefault(e => ruleModel.InviteRewardRuleNo + e.ThirdPartyItemID == putInData.Key && e.RuleID == putInData.Value.CardVoucherRuleID);
                                        if (putInCoupon != null)
                                        {
                                            putInCoupon.PutID = putInData.Value.PutInID;
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            return Json(new { success = flag, err = $"券投放失败{putInRes.Message}" });
                        }
                    }
                   

                }
                else
                {
                    if (model.IsRewardCoupon)
                    {
                        var putInCoupons = model.CouponRuleList.Select(e =>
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
                                ThirdPartyID = model.ActivityNo,
                                ThirdPartyItemID = (cindex++),
                                ThirdPartyName = model.Name,
                                Type = CouponCenter.Enum.CardVoucherType.Coupon
                            };
                        }).ToList();
                        // 券投放操作
                        var putInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
                        {
                            AddPutInCoupon = putInCoupons,
                            MallID = model.MallID,
                            UserID = Identity.CMSUser.ID,
                            UserName = Identity.CMSUser.Name,
                        });
                        if (putInRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            if (!string.IsNullOrEmpty(putInRes.Data.FailKey))
                            {
                                return Json(new { success = flag, err = $"券投放失败{putInRes.Message}" });
                            }
                            foreach (var putInData in putInRes.Data.ItemResult.Values)
                            {
                                if (model.CouponRuleList != null && model.CouponRuleList.Count > 0)
                                {
                                    var putInCoupon = model.CouponRuleList.FirstOrDefault(e => e.RuleID == putInData.CardVoucherRuleID);
                                    if (putInCoupon != null)
                                    {
                                        putInCoupon.PutID = putInData.PutInID;
                                    }
                                }
                                
                            }
                        }
                        else
                        {
                            return Json(new { success = flag, err = $"券投放失败{putInRes.Message}" });
                        }
                    }
                }


                //受邀人
                if (model.IsRewardCouponFriends)
                {
                    var putInCoupons = model.CouponRuleListFriends.Select(e =>
                    {
                        e.ThirdPartyItemID = cindex++;
                        return new PutInCouponEntity
                        {
                            CardVoucherRuleID = e.RuleID,
                            EDMaxGet = e.PutInCount,
                            EPMaxGet = e.PutInCount,
                            IsEPMaxGetInfinite = true,
                            IsEDMaxGetInfinite = true,
                            PutInChannelID = 18,
                            StoreCount = e.PutInCount,
                            ThirdPartyID = model.ActivityNo,
                            ThirdPartyItemID = e.ThirdPartyItemID,
                            ThirdPartyName = model.Name,
                            Type = CouponCenter.Enum.CardVoucherType.Coupon
                        };
                    }).ToList();
                    // 券投放操作
                    var putInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
                    {
                        AddPutInCoupon = putInCoupons,
                        MallID = model.MallID,
                        UserID = Identity.CMSUser.ID,
                        UserName = Identity.CMSUser.Name,
                    });
                    if (putInRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        if (!string.IsNullOrEmpty(putInRes.Data.FailKey))
                        {
                            model.CouponRuleListFriends = null;
                            model.BusinessCode = int.Parse(WebConfig.EnterpriseBusinessCode);
                            model.UpdateTime = model.CreateTime = DateTime.Now;
                            model.UpdatorID = model.CreatorID = Identity.CMSUser.ID;
                            model.Updator = model.Creator = Identity.CMSUser.Name;
                            await InvitingActivityBusiness.Insert(model);

                            if (model.ActivityType == InviteActivityType.WXInvite && model.BusinessConfigId.HasValue)
                            {
                                //激活企微状态
                                await InvitingActivityBusiness.BusinessConfigUpdateStatus(model.BusinessConfigId.Value, model.ID,
                                     Identity.CMSUser.ID, Identity.CMSUser.Name, 1);
                            }

                            if (model.Status == InviteStatus.OnLine)
                            {
                                await InvitingActivityBusiness.UpdateInvitingActivityOffline(model.MallID, model.ID);
                            }

                            return Json(new { success = true, err = $"受邀请人券投放失败{putInRes.Message}" });
                        }
                        foreach (var putInData in putInRes.Data.ItemResult.Values)
                        {
                            if (model.CouponRuleListFriends != null && model.CouponRuleListFriends.Count > 0)
                            {
                                var putInCoupon = model.CouponRuleListFriends.FirstOrDefault(e => e.RuleID == putInData.CardVoucherRuleID);
                                if (putInCoupon != null)
                                {
                                    putInCoupon.PutID = putInData.PutInID;
                                }
                            }
                           
                        }
                    }
                    else
                    {
                        model.CouponRuleListFriends = null;
                        model.BusinessCode = int.Parse(WebConfig.EnterpriseBusinessCode);
                        model.UpdateTime = model.CreateTime = DateTime.Now;
                        model.UpdatorID = model.CreatorID = Identity.CMSUser.ID;
                        model.Updator = model.Creator = Identity.CMSUser.Name;
                        await InvitingActivityBusiness.Insert(model);

                        if (model.ActivityType == InviteActivityType.WXInvite && model.BusinessConfigId.HasValue)
                        {
                            //激活企微状态
                            await InvitingActivityBusiness.BusinessConfigUpdateStatus(model.BusinessConfigId.Value, model.ID,
                                 Identity.CMSUser.ID, Identity.CMSUser.Name, 1);
                        }

                        if (model.Status == InviteStatus.OnLine)
                        {
                            await InvitingActivityBusiness.UpdateInvitingActivityOffline(model.MallID, model.ID);
                        }

                        return Json(new { success = true, err = $"受邀请人券投放失败{putInRes.Message}" });
                    }
                }
                model.BusinessCode = int.Parse(WebConfig.EnterpriseBusinessCode);
                model.UpdateTime = model.CreateTime = DateTime.Now;
                model.UpdatorID = model.CreatorID = Identity.CMSUser.ID;
                model.Updator = model.Creator = Identity.CMSUser.Name;
                await InvitingActivityBusiness.Insert(model);

                if (model.ActivityType == InviteActivityType.WXInvite && model.BusinessConfigId.HasValue)
                {
                    //激活企微状态
                    await InvitingActivityBusiness.BusinessConfigUpdateStatus(model.BusinessConfigId.Value, model.ID,
                         Identity.CMSUser.ID, Identity.CMSUser.Name, 1);
                }

                if (model.Status == InviteStatus.OnLine)
                {
                    await InvitingActivityBusiness.UpdateInvitingActivityOffline(model.MallID, model.ID);
                }
                flag = true;
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        [HttpPost]
        [ValidateInput(false)]
        [CheckPermission(PermissionList.InviteActivityEdit)]
        public async Task<JsonResult> DoInviteEditV2(InvitingActivity model)
        {
            var flag = false;
            try
            {
                var inviteInfo = await InvitingActivityBusiness.GetInvitingActivityById(model.MallID, model.ID);
                if (inviteInfo == null)
                {
                    return Json(new { success = flag, err = "编辑的邀请活动不存在" });
                }

                if (inviteInfo.Status == InviteStatus.OnLine)
                {
                    return Json(new { success = flag, err = "邀请活动已上线不可编辑" });
                }

                model.ActivityNo = inviteInfo.ActivityNo;
                model.Creator = inviteInfo.Creator;
                model.CreatorID = inviteInfo.CreatorID;
                model.CreateTime = inviteInfo.CreateTime;
                model.UpdateTime = DateTime.Now;
                model.UpdatorID = Identity.CMSUser.ID;
                model.Updator = Identity.CMSUser.Name;
                model.ActivityType = inviteInfo.ActivityType;
                model.BusinessCode = int.Parse(WebConfig.EnterpriseBusinessCode);
                var deleteCouponResult = await DeleteCoupon(model, inviteInfo);
                if (!deleteCouponResult.Item1)
                {
                    return Json(new { success = flag, err = deleteCouponResult.Item2 });
                }
                var cindex = 1;
                if (model.InviteRewardRuleList != null && model.InviteRewardRuleList.Count > 0)
                {
                    List<PutInCouponEntity> updatePutInCouponList = new List<PutInCouponEntity>();
                    List<PutInCouponEntity> addPutInCouponList = new List<PutInCouponEntity>();

                    foreach (var ruleModel in model.InviteRewardRuleList)
                    {
                        if (string.IsNullOrEmpty(ruleModel.InviteRewardRuleNo))
                        {
                            ruleModel.InviteRewardRuleNo = await InvitingActivityBusiness.GenerateInviteRewardRuleNo(model.MallID);
                        }
                        // 券相关操作
                        if (!ruleModel.IsRewardCoupon || ruleModel.CouponRuleList == null)
                        {
                            ruleModel.CouponRuleList = new List<PutInCoupon>();
                        }
                        if (ruleModel.CouponRuleList != null && ruleModel.CouponRuleList.Count > 0)
                        {
                            // 调整库存
                            var updateCoupons = ruleModel.CouponRuleList.Where(e => e.UpdatePutInCount.HasValue && e.UpdatePutInCount.Value != 0).ToList();
                            if (updateCoupons != null && updateCoupons.Count > 0)
                            {
                                var updatePutInCoupons = updateCoupons.Select(e =>
                                {
                                    e.ThirdPartyItemID = cindex++;
                                    return new PutInCouponEntity
                                    {
                                        ID = e.PutID,
                                        CardVoucherRuleID = e.RuleID,
                                        EDMaxGet = e.RemainCount + e.UpdatePutInCount.Value,
                                        EPMaxGet = e.RemainCount + e.UpdatePutInCount.Value,
                                        IsEPMaxGetInfinite = true,
                                        IsEDMaxGetInfinite = true,
                                        PutInChannelID = 18,
                                        StoreCount = e.UpdatePutInCount.Value,
                                        ThirdPartyID = ruleModel.InviteRewardRuleNo,
                                        ThirdPartyItemID = e.ThirdPartyItemID,
                                        ThirdPartyName = model.Name,
                                        Type = CouponCenter.Enum.CardVoucherType.Coupon
                                    };
                                }).ToList();

                                updatePutInCouponList.AddRange(updatePutInCoupons);

                            }

                            //投放量不做调整
                            var unchangeCoupons = ruleModel.CouponRuleList.Where(e => (!e.UpdatePutInCount.HasValue || e.UpdatePutInCount == 0) && e.PutID > 0).ToList();
                            if (unchangeCoupons != null && unchangeCoupons.Count > 0)
                            {
                                foreach (var unchangeCouponInfo in unchangeCoupons)
                                {
                                    var dbRuleModel = inviteInfo.InviteRewardRuleList.FirstOrDefault(e => e.InviteRewardRuleNo == ruleModel.InviteRewardRuleNo);
                                    if (dbRuleModel != null)
                                    {
                                        var couponInfo = dbRuleModel.CouponRuleList.FirstOrDefault(e => e.RuleID == unchangeCouponInfo.RuleID);
                                        if (couponInfo != null)
                                        {
                                            unchangeCouponInfo.RemainCount = couponInfo.RemainCount;
                                            unchangeCouponInfo.PutInCount = couponInfo.PutInCount;
                                        }
                                    }
                                }
                            }

                            // 新增投放券
                            var addCoupons = ruleModel.CouponRuleList.Where(e => e.PutID <= 0).ToList();
                            if (addCoupons != null && addCoupons.Count > 0)
                            {
                                var putInCoupons = addCoupons.Select(e =>
                                {
                                    e.ThirdPartyItemID = cindex++;
                                    return new PutInCouponEntity
                                    {
                                        CardVoucherRuleID = e.RuleID,
                                        EDMaxGet = e.PutInCount,
                                        EPMaxGet = e.PutInCount,
                                        IsEPMaxGetInfinite = true,
                                        IsEDMaxGetInfinite = true,
                                        PutInChannelID = 18,
                                        StoreCount = e.PutInCount,
                                        ThirdPartyID = ruleModel.InviteRewardRuleNo,
                                        ThirdPartyItemID = e.ThirdPartyItemID,
                                        ThirdPartyName = model.Name,
                                        Type = CouponCenter.Enum.CardVoucherType.Coupon
                                    };
                                }).ToList();

                                addPutInCouponList.AddRange(putInCoupons);

                            }
                        }

                    }

                    //统一 投放券 处理
                    if (updatePutInCouponList.Count > 0 || addPutInCouponList.Count > 0)
                    {
                        // 券投放操作
                        var updatePutInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
                        {
                            UpdatePutInCoupon = updatePutInCouponList,
                            AddPutInCoupon = addPutInCouponList,
                            MallID = model.MallID,
                            UserID = Identity.CMSUser.ID,
                            UserName = Identity.CMSUser.Name,
                        });
                        if (updatePutInRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            if (!string.IsNullOrEmpty(updatePutInRes.Data.FailKey))
                            {
                                return Json(new { success = flag, err = $"券投放失败{updatePutInRes.Message}" });
                            }
                            foreach (var putInData in updatePutInRes.Data.ItemResult)
                            {
                                foreach (var ruleModel in model.InviteRewardRuleList)
                                {
                                    if (ruleModel.CouponRuleList != null && ruleModel.CouponRuleList.Count > 0)
                                    {
                                        var putInCoupon = ruleModel.CouponRuleList.FirstOrDefault(e => ruleModel.InviteRewardRuleNo + e.ThirdPartyItemID == putInData.Key && e.RuleID == putInData.Value.CardVoucherRuleID);
                                        if (putInCoupon != null)
                                        {
                                            if (putInCoupon.PutID <= 0)
                                            {
                                                putInCoupon.PutID = putInData.Value.PutInID;
                                            }
                                            else
                                            {
                                                putInCoupon.RemainCount += putInCoupon.UpdatePutInCount.Value;
                                                putInCoupon.PutInCount += putInCoupon.UpdatePutInCount.Value;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            return Json(new { success = flag, err = $"券投放失败{updatePutInRes.Message}" });
                        }
                    }

                }
                else
                {
                    //非 阶梯奖励 邀新
                    // 券相关操作
                    if (!model.IsRewardCoupon || model.CouponRuleList == null)
                    {
                        model.CouponRuleList = new List<PutInCoupon>();
                    }
                    if (model.CouponRuleList != null && model.CouponRuleList.Count > 0)
                    {
                        // 调整库存
                        var updateCoupons = model.CouponRuleList.Where(e => e.UpdatePutInCount.HasValue && e.UpdatePutInCount.Value != 0).ToList();
                        if (updateCoupons != null && updateCoupons.Count > 0)
                        {
                            var updatePutInCoupons = updateCoupons.Select(e =>
                            {
                                return new PutInCouponEntity
                                {
                                    ID = e.PutID,
                                    CardVoucherRuleID = e.RuleID,
                                    EDMaxGet = e.RemainCount + e.UpdatePutInCount.Value,
                                    EPMaxGet = e.RemainCount + e.UpdatePutInCount.Value,
                                    IsEPMaxGetInfinite = true,
                                    IsEDMaxGetInfinite = true,
                                    PutInChannelID = 18,
                                    StoreCount = e.UpdatePutInCount.Value,
                                    ThirdPartyID = model.ActivityNo,
                                    ThirdPartyItemID = (cindex++),
                                    ThirdPartyName = model.Name,
                                    Type = CouponCenter.Enum.CardVoucherType.Coupon
                                };
                            }).ToList();
                            // 券投放操作
                            var updatePutInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
                            {
                                UpdatePutInCoupon = updatePutInCoupons,
                                MallID = model.MallID,
                                UserID = Identity.CMSUser.ID,
                                UserName = Identity.CMSUser.Name,
                            });
                            if (updatePutInRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                            {
                                if (!string.IsNullOrEmpty(updatePutInRes.Data.FailKey))
                                {
                                    return Json(new { success = flag, err = $"券投放失败{updatePutInRes.Message}" });
                                }
                                foreach (var putInData in updatePutInRes.Data.ItemResult.Values)
                                {
                                    var putInCoupon = updateCoupons.FirstOrDefault(e => e.RuleID == putInData.CardVoucherRuleID);
                                    if (putInCoupon != null)
                                    {
                                        putInCoupon.RemainCount += putInCoupon.UpdatePutInCount.Value;
                                        putInCoupon.PutInCount += putInCoupon.UpdatePutInCount.Value;
                                    }
                                }
                            }
                            else
                            {
                                return Json(new { success = flag, err = $"券投放库存修改失败{updatePutInRes.Message}" });
                            }
                        }

                        //投放量不做调整
                        var unchangeCoupons = model.CouponRuleList.Where(e => (!e.UpdatePutInCount.HasValue || e.UpdatePutInCount == 0) && e.PutID > 0).ToList();
                        if (unchangeCoupons != null && unchangeCoupons.Count > 0)
                        {
                            foreach (var unchangeCouponInfo in unchangeCoupons)
                            {
                                var couponInfo = inviteInfo.CouponRuleList.FirstOrDefault(e => e.RuleID == unchangeCouponInfo.RuleID);
                                if (couponInfo != null)
                                {
                                    unchangeCouponInfo.RemainCount = couponInfo.RemainCount;
                                    unchangeCouponInfo.PutInCount = couponInfo.PutInCount;
                                }
                            }
                        }

                        // 新增投放券
                        var addCoupons = model.CouponRuleList.Where(e => e.PutID <= 0).ToList();
                        if (addCoupons != null && addCoupons.Count > 0)
                        {
                            var putInCoupons = addCoupons.Select(e =>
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
                                    ThirdPartyID = model.ActivityNo,
                                    ThirdPartyItemID = (cindex++),
                                    ThirdPartyName = model.Name,
                                    Type = CouponCenter.Enum.CardVoucherType.Coupon
                                };
                            }).ToList();
                            // 券投放操作
                            var putInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
                            {
                                AddPutInCoupon = putInCoupons,
                                MallID = model.MallID,
                                UserID = Identity.CMSUser.ID,
                                UserName = Identity.CMSUser.Name,
                            });
                            if (putInRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                            {
                                if (!string.IsNullOrEmpty(putInRes.Data.FailKey))
                                {
                                    return Json(new { success = flag, err = $"券投放失败{putInRes.Message}" });
                                }
                                foreach (var putInData in putInRes.Data.ItemResult.Values)
                                {
                                    var putInCoupon = addCoupons.FirstOrDefault(e => e.RuleID == putInData.CardVoucherRuleID);
                                    if (putInCoupon != null)
                                    {
                                        putInCoupon.PutID = putInData.PutInID;
                                    }
                                }
                            }
                            else
                            {
                                return Json(new { success = flag, err = $"券投放失败{putInRes.Message}" });
                            }
                        }
                    }
                }
                // 券相关操作
                if (!model.IsRewardCouponFriends || model.CouponRuleListFriends == null )
                {
                    model.CouponRuleListFriends = new List<PutInCoupon>();
                }
                //var cindexFriends = 1;
                if (model.CouponRuleListFriends != null && model.CouponRuleListFriends.Count > 0)
                {
                    List<PutInCouponEntity> updatePutInCouponList = new List<PutInCouponEntity>();
                    List<PutInCouponEntity> addPutInCouponList = new List<PutInCouponEntity>();

                    // 调整库存
                    var updateCoupons = model.CouponRuleListFriends.Where(e => e.UpdatePutInCount.HasValue && e.UpdatePutInCount.Value != 0).ToList();
                    if (updateCoupons != null && updateCoupons.Count > 0)
                    {
                        var updatePutInCoupons = updateCoupons.Select(e =>
                        {
                            e.ThirdPartyItemID = cindex++;
                            return new PutInCouponEntity
                            {
                                ID = e.PutID,
                                CardVoucherRuleID = e.RuleID,
                                EDMaxGet = e.RemainCount + e.UpdatePutInCount.Value,
                                EPMaxGet = e.RemainCount + e.UpdatePutInCount.Value,
                                IsEPMaxGetInfinite = true,
                                IsEDMaxGetInfinite = true,
                                PutInChannelID = 18,
                                StoreCount = e.UpdatePutInCount.Value,
                                ThirdPartyID = model.ActivityNo,
                                ThirdPartyItemID = e.ThirdPartyItemID,
                                ThirdPartyName = model.Name,
                                Type = CouponCenter.Enum.CardVoucherType.Coupon
                            };
                        }).ToList();

                        updatePutInCouponList.AddRange(updatePutInCoupons);

                    }

                    //投放量不做调整
                    var unchangeCoupons = model.CouponRuleListFriends.Where(e => (!e.UpdatePutInCount.HasValue || e.UpdatePutInCount == 0) && e.PutID > 0).ToList();
                    if (unchangeCoupons != null && unchangeCoupons.Count > 0)
                    {
                        foreach (var unchangeCouponInfo in unchangeCoupons)
                        {
                            var couponInfo = inviteInfo.CouponRuleListFriends.FirstOrDefault(e => e.RuleID == unchangeCouponInfo.RuleID);
                            if (couponInfo != null)
                            {
                                unchangeCouponInfo.RemainCount = couponInfo.RemainCount;
                                unchangeCouponInfo.PutInCount = couponInfo.PutInCount;
                            }
                        }
                    }

                    // 新增投放券
                    var addCoupons = model.CouponRuleListFriends.Where(e => e.PutID <= 0).ToList();
                    if (addCoupons != null && addCoupons.Count > 0)
                    {
                        var putInCoupons = addCoupons.Select(e =>
                        {
                            e.ThirdPartyItemID = cindex++;
                            return new PutInCouponEntity
                            {
                                CardVoucherRuleID = e.RuleID,
                                EDMaxGet = e.PutInCount,
                                EPMaxGet = e.PutInCount,
                                IsEPMaxGetInfinite = true,
                                IsEDMaxGetInfinite = true,
                                PutInChannelID = 18,
                                StoreCount = e.PutInCount,
                                ThirdPartyID = model.ActivityNo,
                                ThirdPartyItemID = e.ThirdPartyItemID,
                                ThirdPartyName = model.Name,
                                Type = CouponCenter.Enum.CardVoucherType.Coupon
                            };
                        }).ToList();

                        addPutInCouponList.AddRange(putInCoupons);

                    }

                    //统一券投放处理
                    if (updatePutInCouponList.Count > 0 || addPutInCouponList.Count > 0)
                    {
                        // 券投放操作
                        var updatePutInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
                        {
                            UpdatePutInCoupon = updatePutInCouponList,
                            AddPutInCoupon = addPutInCouponList,
                            MallID = model.MallID,
                            UserID = Identity.CMSUser.ID,
                            UserName = Identity.CMSUser.Name,
                        });
                        if (updatePutInRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            if (!string.IsNullOrEmpty(updatePutInRes.Data.FailKey))
                            {

                                await InvitingActivityBusiness.Update(model);

                                if (model.BusinessConfigId.HasValue && inviteInfo.BusinessConfigId.HasValue && inviteInfo.BusinessConfigId != model.BusinessConfigId)
                                {
                                    //冻结企微状态
                                    await InvitingActivityBusiness.BusinessConfigUpdateStatus(inviteInfo.BusinessConfigId.Value, inviteInfo.ID,
                                        Identity.CMSUser.ID, Identity.CMSUser.Name, 2);

                                    //激活企微状态
                                    await InvitingActivityBusiness.BusinessConfigUpdateStatus(model.BusinessConfigId.Value, model.ID,
                                         Identity.CMSUser.ID, Identity.CMSUser.Name, 1);
                                }
                                else if (model.BusinessConfigId.HasValue && !inviteInfo.BusinessConfigId.HasValue)
                                {
                                    //激活企微状态
                                    await InvitingActivityBusiness.BusinessConfigUpdateStatus(model.BusinessConfigId.Value, model.ID,
                                         Identity.CMSUser.ID, Identity.CMSUser.Name, 1);
                                }

                                flag = true;
                                if (model.Status == InviteStatus.OnLine)
                                {
                                    await InvitingActivityBusiness.UpdateInvitingActivityOffline(model.MallID, model.ID);
                                }

                                return Json(new { success = flag, err = $"受邀请人券投放失败{updatePutInRes.Message}" });
                            }
                            //受邀人券，投放成功
                            foreach (var putInData in updatePutInRes.Data.ItemResult)
                            {
                                if (model.CouponRuleListFriends != null && model.CouponRuleListFriends.Count > 0)
                                {
                                    var putInCoupon = model.CouponRuleListFriends.FirstOrDefault(e => model.ActivityNo + e.ThirdPartyItemID == putInData.Key && e.RuleID == putInData.Value.CardVoucherRuleID);
                                    if (putInCoupon != null)
                                    {
                                        if (putInCoupon.PutID <= 0)
                                        {
                                            putInCoupon.PutID = putInData.Value.PutInID;
                                        }
                                        else
                                        {
                                            putInCoupon.RemainCount += putInCoupon.UpdatePutInCount.Value;
                                            putInCoupon.PutInCount += putInCoupon.UpdatePutInCount.Value;
                                        }

                                    }
                                }
                            }
                        }
                        else
                        {


                            await InvitingActivityBusiness.Update(model);

                            if (model.BusinessConfigId.HasValue && inviteInfo.BusinessConfigId.HasValue && inviteInfo.BusinessConfigId != model.BusinessConfigId)
                            {
                                //冻结企微状态
                                await InvitingActivityBusiness.BusinessConfigUpdateStatus(inviteInfo.BusinessConfigId.Value, inviteInfo.ID,
                                    Identity.CMSUser.ID, Identity.CMSUser.Name, 2);

                                //激活企微状态
                                await InvitingActivityBusiness.BusinessConfigUpdateStatus(model.BusinessConfigId.Value, model.ID,
                                     Identity.CMSUser.ID, Identity.CMSUser.Name, 1);
                            }
                            else if (model.BusinessConfigId.HasValue && !inviteInfo.BusinessConfigId.HasValue)
                            {
                                //激活企微状态
                                await InvitingActivityBusiness.BusinessConfigUpdateStatus(model.BusinessConfigId.Value, model.ID,
                                     Identity.CMSUser.ID, Identity.CMSUser.Name, 1);
                            }

                            flag = true;
                            if (model.Status == InviteStatus.OnLine)
                            {
                                await InvitingActivityBusiness.UpdateInvitingActivityOffline(model.MallID, model.ID);
                            }

                            return Json(new { success = flag, err = $"受邀请人券投放库存修改失败{updatePutInRes.Message}" });
                        }

                    }

                }


                await InvitingActivityBusiness.Update(model);

                if (model.BusinessConfigId.HasValue && inviteInfo.BusinessConfigId.HasValue && inviteInfo.BusinessConfigId != model.BusinessConfigId)
                {
                    //冻结企微状态
                    await InvitingActivityBusiness.BusinessConfigUpdateStatus(inviteInfo.BusinessConfigId.Value, inviteInfo.ID,
                        Identity.CMSUser.ID, Identity.CMSUser.Name, 2);

                    //激活企微状态
                    await InvitingActivityBusiness.BusinessConfigUpdateStatus(model.BusinessConfigId.Value, model.ID,
                         Identity.CMSUser.ID, Identity.CMSUser.Name, 1);
                }
                else if (model.BusinessConfigId.HasValue && !inviteInfo.BusinessConfigId.HasValue)
                {
                    //激活企微状态
                    await InvitingActivityBusiness.BusinessConfigUpdateStatus(model.BusinessConfigId.Value, model.ID,
                         Identity.CMSUser.ID, Identity.CMSUser.Name, 1);
                }

                flag = true;
                if (model.Status == InviteStatus.OnLine)
                {
                    await InvitingActivityBusiness.UpdateInvitingActivityOffline(model.MallID, model.ID);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
        /// <summary>
        /// 删除券，调用券中心客户端
        /// </summary>
        /// <param name="List"></param>
        /// <returns></returns>
        private async Task<Tuple<bool, string>> DeleteCoupon(InvitingActivity newActivity, InvitingActivity oldActivity)
        {
            List<PutInCouponEntity> List = new List<PutInCouponEntity>();//删除券
            #region 处理数据
            if (oldActivity.InviteRewardRuleList == null)
            {
                oldActivity.InviteRewardRuleList = new List<InviteRewardRuleModel>();
            }
            if (newActivity.InviteRewardRuleList == null)
            {
                newActivity.InviteRewardRuleList = new List<InviteRewardRuleModel>();
            }
            if (!newActivity.IsRewardCoupon || newActivity.CouponRuleList == null)
            {
                newActivity.CouponRuleList = new List<PutInCoupon>();
            }
            if (!oldActivity.IsRewardCoupon || oldActivity.CouponRuleList == null)
            {
                oldActivity.CouponRuleList = new List<PutInCoupon>();
            }
            if (!newActivity.IsRewardCouponFriends || newActivity.CouponRuleListFriends == null)
            {
                newActivity.CouponRuleListFriends = new List<PutInCoupon>();
            }
            if (!oldActivity.IsRewardCouponFriends || oldActivity.CouponRuleListFriends == null)
            {
                oldActivity.CouponRuleListFriends = new List<PutInCoupon>();
            }
            #endregion
            if (oldActivity.InviteRewardRuleList != null && oldActivity.InviteRewardRuleList.Count > 0)
            {
                //被删除的规则
                var exceptList = oldActivity.InviteRewardRuleList.Except(newActivity.InviteRewardRuleList, new InviteRewardRuleComparer()).ToList();
                if (exceptList != null && exceptList.Count > 0)
                {

                    foreach (var ruleModel in exceptList)
                    {
                        // 券相关操作
                        if (ruleModel.IsRewardCoupon && ruleModel.CouponRuleList != null && ruleModel.CouponRuleList.Count > 0)
                        {
                            List.AddRange(ruleModel.CouponRuleList.Select(item => new PutInCouponEntity()
                            {
                                CardVoucherRuleID = item.RuleID,
                                ID = item.PutID,
                                PutInChannelID = 18,
                                ThirdPartyID = newActivity.ActivityNo,
                                ThirdPartyItemID = $"{ruleModel.InviteRewardRuleNo}_{item.RuleID}",
                                ThirdPartyName = $"{newActivity.Name}",
                                Type = CouponCenter.Enum.CardVoucherType.Coupon
                            }));
                        }
                    }
                }
                //没有被删除的老规则
                var oldInviteRewardRuleList = oldActivity.InviteRewardRuleList.Except(exceptList, new InviteRewardRuleComparer()).ToList();
                if (oldInviteRewardRuleList != null && oldInviteRewardRuleList.Count > 0)
                {
                    foreach (var oldRuleItem in oldInviteRewardRuleList)
                    {
                        var ruleItem = newActivity.InviteRewardRuleList.Find(x => x.InviteRewardRuleNo ==
                oldRuleItem.InviteRewardRuleNo);
                        if (!oldRuleItem.IsRewardCoupon || oldRuleItem.CouponRuleList == null)
                        {
                            oldRuleItem.CouponRuleList = new List<PutInCoupon>();
                        }
                        if (!ruleItem.IsRewardCoupon || ruleItem.CouponRuleList == null)
                        {
                            ruleItem.CouponRuleList = new List<PutInCoupon>();
                        }
                        //被删除的规则
                        var exceptCouponList = oldRuleItem.CouponRuleList.Except(ruleItem.CouponRuleList, new PutInCouponComparer()).ToList();
                        if (exceptCouponList.Count > 0)
                        {
                            List.AddRange(exceptCouponList.Select(item => new PutInCouponEntity()
                            {
                                CardVoucherRuleID = item.RuleID,
                                ID = item.PutID,
                                PutInChannelID = 18,
                                ThirdPartyID = newActivity.ActivityNo,
                                ThirdPartyItemID = $"{oldRuleItem.InviteRewardRuleNo}_{item.RuleID}",
                                ThirdPartyName = $"{newActivity.Name}",
                                Type = CouponCenter.Enum.CardVoucherType.Coupon
                            }));
                        }
                    }
                }
            }
            if (oldActivity.CouponRuleList != null && oldActivity.CouponRuleList.Count > 0)
            {
                //旧数据
                var deleteCouponList = oldActivity.CouponRuleList.Except(newActivity.CouponRuleList, new PutInCouponComparer());
                List.AddRange(deleteCouponList.Select(item => new PutInCouponEntity()
                {
                    CardVoucherRuleID = item.RuleID,
                    ID = item.PutID,
                    PutInChannelID = 18,
                    ThirdPartyID = newActivity.ActivityNo,
                    ThirdPartyItemID = $"{newActivity.ActivityNo}_{item.RuleID}",
                    ThirdPartyName = $"{newActivity.Name}",
                    Type = CouponCenter.Enum.CardVoucherType.Coupon
                }));
            }
            if (oldActivity.CouponRuleListFriends != null && oldActivity.CouponRuleListFriends.Count > 0)
            {
                //旧数据
                var deleteCouponList = oldActivity.CouponRuleListFriends.Except(newActivity.CouponRuleListFriends, new PutInCouponComparer());
                List.AddRange(deleteCouponList.Select(item => new PutInCouponEntity()
                {
                    CardVoucherRuleID = item.RuleID,
                    ID = item.PutID,
                    PutInChannelID = 18,
                    ThirdPartyID = newActivity.ActivityNo,
                    ThirdPartyItemID = $"{newActivity.ActivityNo}_{item.RuleID}",
                    ThirdPartyName = $"{newActivity.Name}",
                    Type = CouponCenter.Enum.CardVoucherType.Coupon
                }));
            }
            if (List != null && List.Count > 0)
            {
                var putInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
                {
                    DeletePutInCoupon = List,
                    MallID = oldActivity.MallID,
                    UserID = Identity.CMSUser.ID,
                    UserName = Identity.CMSUser.Name,
                });
                if (putInRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    if (!string.IsNullOrEmpty(putInRes.Data.FailKey))
                    {
                        return new Tuple<bool, string>(false, $"券删除失败{putInRes.Message}");
                    }
                }
                else
                {
                    return new Tuple<bool, string>(false, $"券删除失败{putInRes.Message}");
                }
                return new Tuple<bool, string>(true, "");
            }
            return new Tuple<bool, string>(true, "");
        }
        #endregion

        #region 邀请记录列表

        /// <summary>
        /// 邀请记录列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.InviteActivityList)]
        public ActionResult RecordList(long? iid, long mallid = 10008)
        {
            ViewBag.IID = iid;
            return View();
        }

        /// <summary>
        /// 邀请记录view
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="name">活动名称</param>
        /// <param name="status">邀请状态</param>
        /// <param name="iuid">邀请人ID</param>
        /// <param name="imobile">邀请人手机号</param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.InviteActivityList)]
        public async Task<ActionResult> RecordListView(long mallId, string name, RewardStatus? status, long? iuid, string imobile, int? inviteType, long? iid, DateTime? startDate, DateTime? endDate,
            string jsFunc, int pageIndex = 1, int pageSize = 10)
        {

            var listRet = await InvitingRecordBusiness.GeInvitingRecordList(mallId, name, status, iuid, imobile, inviteType, iid, startDate, endDate, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(ReplaceWithSpecialChars(listRet.Item2));
        }

        #endregion

        #region 邀请奖励详情页面

        /// <summary>
        /// 奖励详情
        /// </summary>
        /// <param name="rid"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.InviteActivityList)]
        public async Task<ActionResult> Reward(long mallId, long rid)
        {
            var record = await InvitingRecordBusiness.GetInvitingRecordByID(mallId, rid);
            ViewBag.Activity = await InvitingActivityBusiness.GetInvitingActivityById(mallId, record.ActivityID);
            ViewBag.RecordLogs = await InvitingRecordBusiness.GetInvitingRewardLogsByRID(mallId, rid);
            return View(ReplaceWithSpecialChars(record));
        }

        #endregion

        #region 邀请记录导出方法

        /// <summary>
        /// 记录导出
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="name"></param>
        /// <param name="status"></param>
        /// <param name="iuid"></param>
        /// <param name="imobile"></param>
        /// <param name="iid"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.InviteActivityList)]
        public async Task<ActionResult> ExportRecordList(long mallId, string name, RewardStatus? status, long? iuid, string imobile, int? inviteType, long? iid)
        {

            #region 直接下载
            try
            {
                var recordList = await InvitingRecordBusiness.GeInvitingRecordList(mallId, name, status, iuid, imobile, inviteType, iid);

                using (var stream = new ExportUtil().Export(GetRecordListTable(ReplaceWithSpecialChars(recordList.Item2, 2))))
                {
                    var fileName = string.Format("邀请活动奖励{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }

        public DataTable GetRecordListTable(List<InvitingRecord> records)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("邀请活动名称", typeof(string));
            dt.Columns.Add("邀请成功时间", typeof(string));
            dt.Columns.Add("邀请人ID", typeof(string));
            dt.Columns.Add("邀请人手机号", typeof(string));
            dt.Columns.Add("被邀请人ID", typeof(string));
            dt.Columns.Add("被邀请人手机号", typeof(string));
            dt.Columns.Add("已获奖励", typeof(string));
            dt.Columns.Add("奖励发放状态", typeof(string));

            if (records != null)
            {
                foreach (var record in records)
                {
                    DataRow dr = dt.NewRow();
                    dr["邀请活动名称"] = record.ActivityName;
                    dr["邀请成功时间"] = record.InviteTime.ToString("yyyy-MM-dd HH:mm:ss");
                    dr["邀请人ID"] = record.InviteUID;
                    dr["邀请人手机号"] = record.InviteMobile;

                    dr["被邀请人ID"] = record.BeInviteUID;
                    dr["被邀请人手机号"] = record.BeInviteMobile;

                    var reward = record.IsRewardBonus ? "积分+" : "";
                    reward += record.IsRewardGame ? "抽奖机会+" : "";
                    reward += record.IsRewardCoupon ? "券" : "";
                    dr["已获奖励"] = reward.TrimEnd('+');
                    dr["奖励发放状态"] = record.RewardStatus.GetDesc();
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        #endregion


        [HttpPost]
        public async Task<JsonResult> IsHasOnlineActivity(long mallID, long? id)
        {
            if (await InvitingActivityBusiness.IsHasOnlineActivity(mallID, id))
            {
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        [HttpPost]
        public async Task<JsonResult> ChangeInviteActivityStatus(long mallID, long? id, long? status)
        {
            if (id.HasValue && status.HasValue)
            {
                var inviteInfo = await InvitingActivityBusiness.GetInvitingActivityById(mallID, id.Value);
                if (inviteInfo == null)
                {
                    return Json(new { success = false, err = "编辑的邀请活动不存在" });
                }
                if (status.Value == 2)
                {
                    inviteInfo.Status = InviteStatus.OnLine;
                }
                else
                {
                    inviteInfo.Status = InviteStatus.offLine;
                }

                inviteInfo.UpdateTime = DateTime.Now;
                inviteInfo.UpdatorID = Identity.CMSUser.ID;
                inviteInfo.Updator = Identity.CMSUser.Name;

                await InvitingActivityBusiness.UpdateInvitingActivityStatus(inviteInfo);

                if (inviteInfo.Status == InviteStatus.OnLine)
                {
                    await InvitingActivityBusiness.UpdateInvitingActivityOffline(mallID, id.Value);
                }

                return Json(new { success = true });

            }

            return Json(new { success = false });
        }

        [HttpGet]
        [CheckPermission(PermissionList.InviteActivityEdit)]
        public async Task<ActionResult> GetInviteRecord(long mallId, long rid)
        {
            var record = await InvitingRecordBusiness.GetInvitingRecordByID(mallId, rid);
            if (record != null)
            {
                ViewBag.Report = Newtonsoft.Json.JsonConvert.SerializeObject(record, Newtonsoft.Json.Formatting.Indented);
            }
            return Json(record, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [CheckPermission(PermissionList.InviteActivityEdit)]
        public async Task<ActionResult> UpdateInviteRecord(long mallId, string json)
        {
            var report = Newtonsoft.Json.JsonConvert.DeserializeObject<InvitingRecord>(json);
            await InvitingRecordBusiness.UpdateInviteRecordAsync(report);

            report = await InvitingRecordBusiness.GetInvitingRecordByID(mallId, report.ID);
            if (report != null)
            {
                ViewBag.Report = Newtonsoft.Json.JsonConvert.SerializeObject(report, Newtonsoft.Json.Formatting.Indented);
            }
            return View();
        }


        /// <summary>
        /// 隐私字段
        /// </summary>
        /// <param name="orders"></param>
        /// <returns></returns>
        public List<InvitingRecord> ReplaceWithSpecialChars(List<InvitingRecord> orders, int? type = 1)
        {
            foreach (var item in orders)
            {
                item.InviteMobile = ReplaceWithSpecialChars(item.InviteMobile, 3, 4, isReplace: CheckDataPermission(DataPermissionList.Mobile, type));
                item.BeInviteMobile = ReplaceWithSpecialChars(item.BeInviteMobile, 3, 4, isReplace: CheckDataPermission(DataPermissionList.Mobile, type));
            }
            return orders;
        }

        /// <summary>
        /// 隐私字段
        /// </summary>
        /// <param name="orders"></param>
        /// <returns></returns>
        public InvitingRecord ReplaceWithSpecialChars(InvitingRecord record, int? type = 1)
        {
            record.InviteMobile = ReplaceWithSpecialChars(record.InviteMobile, 3, 4, isReplace: CheckDataPermission(DataPermissionList.Mobile, type));
            record.BeInviteMobile = ReplaceWithSpecialChars(record.BeInviteMobile, 3, 4, isReplace: CheckDataPermission(DataPermissionList.Mobile, type));
            return record;
        }


    }
}