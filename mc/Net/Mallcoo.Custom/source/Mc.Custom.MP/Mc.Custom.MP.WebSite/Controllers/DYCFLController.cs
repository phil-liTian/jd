using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Custom.Entity.DYCFL;
using Mc.Custom.Enum;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Service.ContractModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Mc.Custom.Entity;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class DYCFLController : BaseController
    {
        /// <summary>
        /// 邀请活动列表
        /// </summary>
        /// <returns></returns>
        public ActionResult TicketActivityList(long mallid = 10008)
        {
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
        public async Task<ActionResult> TicketActivityListView(long mallId, string name, InviteStatus? status, DateTime? startTime, DateTime? endTime,
            string jsFunc, int pageIndex = 1, int pageSize = 10)
        {

            var listRet = await TicketActivityBusiness.GeInvitingActivityList(mallId, name, status, startTime, endTime, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item2);
        }

        public async Task<ActionResult> TicketActivity(long mallid, long? id)
        {
            var invite = new TicketActivity
            {
                MallID = mallid,
            };

            if (id.HasValue && id.Value > 0)
            {
                invite = await TicketActivityBusiness.GetInvitingActivityById(id.Value);
                // 查询券的实时剩余库存
                if (invite.CouponRuleList != null && invite.CouponRuleList.Count > 0)
                {
                    var ruleidList = invite.CouponRuleList.Select(e =>
                    {
                        return new GetCouponRuleList_In
                        {
                            CVRID = e.RuleID,
                            PutInID = e.PutID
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
                                inviteCoupon.PutInCount = ruleCoupon.PutInStoreCount;
                                inviteCoupon.RemainCount = ruleCoupon.PutInStoreOverGount;

                            }
                        }
                    }
                }
                return View("TicketActivityV2", invite);
            }
            return View(invite);
        }


        [HttpPost]
        [ValidateInput(false)]
        public async Task<JsonResult> DoTicketActivityEdit(TicketActivity model)
        {
            var flag = false;
            try
            {
                var cindex = 1;
                model.ActivityNo = await TicketActivityBusiness.GenerateActivityNo(model.MallID);
                if (true)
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
                            PutInChannelID = 16,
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
                            var putInCoupon = model.CouponRuleList.FirstOrDefault(e => e.RuleID == putInData.CardVoucherRuleID);
                            putInCoupon.PutID = putInData.PutInID;
                        }
                    }
                    else
                    {
                        return Json(new { success = flag, err = $"券投放失败{putInRes.Message}" });
                    }
                }

                model.UpdateTime = model.CreateTime = DateTime.Now;
                model.UpdatorID = model.CreatorID = Identity.CMSUser.ID;
                model.Updator = model.Creator = Identity.CMSUser.Name;
                await TicketActivityBusiness.Insert(model);
                if (model.Status == InviteStatus.OnLine)
                {
                    await TicketActivityBusiness.UpdateInvitingActivityOffline(model.MallID, model.ID);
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
        public async Task<JsonResult> DoTicketActivityEditV2(TicketActivity model)
        {
            var flag = false;
            try
            {
                var inviteInfo = await TicketActivityBusiness.GetInvitingActivityById(model.ID);
                if (inviteInfo == null)
                {
                    return Json(new { success = flag, err = "编辑的邀请活动不存在" });
                }
                model.ActivityNo = inviteInfo.ActivityNo;
                model.Creator = inviteInfo.Creator;
                model.CreatorID = inviteInfo.CreatorID;
                model.CreateTime = inviteInfo.CreateTime;
                model.UpdateTime = DateTime.Now;
                model.UpdatorID = Identity.CMSUser.ID;
                model.Updator = Identity.CMSUser.Name;
                var deleteCouponResult = await DeleteCoupon(model, inviteInfo);
                if (!deleteCouponResult.Item1)
                {
                    return Json(new { success = flag, err = deleteCouponResult.Item2 });
                }
                var cindex = 1;

                // 券相关操作
                if (model.CouponRuleList.Count > 0)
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
                                PutInChannelID = 16,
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
                                putInCoupon.RemainCount += putInCoupon.UpdatePutInCount.Value;
                                putInCoupon.PutInCount += putInCoupon.UpdatePutInCount.Value;
                            }
                        }
                        else
                        {
                            return Json(new { success = flag, err = $"券投放库存修改失败{updatePutInRes.Message}" });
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
                                PutInChannelID = 16,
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
                                putInCoupon.PutID = putInData.PutInID;
                            }
                        }
                        else
                        {
                            return Json(new { success = flag, err = $"券投放失败{putInRes.Message}" });
                        }
                    }
                }
                await TicketActivityBusiness.Update(model);
                flag = true;
                if (model.Status == InviteStatus.OnLine)
                {
                    await TicketActivityBusiness.UpdateInvitingActivityOffline(model.MallID, model.ID);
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
        private async Task<Tuple<bool, string>> DeleteCoupon(TicketActivity newActivity, TicketActivity oldActivity)
        {
            List<PutInCouponEntity> List = new List<PutInCouponEntity>();//删除券
            #region 处理数据
            if ( newActivity.CouponRuleList == null)
            {
                newActivity.CouponRuleList = new List<PutInCoupon>();
            }
            if ( oldActivity.CouponRuleList == null)
            {
                oldActivity.CouponRuleList = new List<PutInCoupon>();
            }
            #endregion
            if (oldActivity.CouponRuleList.Count > 0)
            {
                //旧数据
                var deleteCouponList = oldActivity.CouponRuleList.Except(newActivity.CouponRuleList, new PutInCouponComparer());
                List.AddRange(deleteCouponList.Select(item => new PutInCouponEntity()
                {
                    CardVoucherRuleID = item.RuleID,
                    ID = item.PutID,
                    PutInChannelID = 16,
                    ThirdPartyID = newActivity.ActivityNo,
                    ThirdPartyItemID = $"{newActivity.ActivityNo}_{item.RuleID}",
                    ThirdPartyName = $"{newActivity.Name}",
                    Type = CouponCenter.Enum.CardVoucherType.Coupon
                }));
            }
            if (List.Count > 0)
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


        [HttpPost]
        public async Task<JsonResult> ChangeInviteActivityStatus(long mallID, long? id, long? status)
        {
            if (id.HasValue && status.HasValue)
            {
                var inviteInfo = await TicketActivityBusiness.GetInvitingActivityById(id.Value);
                if (inviteInfo == null)
                {
                    return Json(new { success = false, err = "编辑的券活动不存在" });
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

                await TicketActivityBusiness.UpdateInvitingActivityStatus(inviteInfo);

                if (inviteInfo.Status == InviteStatus.OnLine)
                {
                    await TicketActivityBusiness.UpdateInvitingActivityOffline(mallID, id.Value);
                }

                return Json(new { success = true });

            }

            return Json(new { success = false });
        }


    }
}