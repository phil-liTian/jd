using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Custom.Entity.CityMembership;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.Repository;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Enum;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class CityMembershipController : BaseController
    {

        /// <summary>
        /// 城市会员权益列表
        /// </summary>
        /// <returns></returns>
        //[CheckPermission(PermissionList.CityMembershipRightsList)]
        public ActionResult List(long mallid, long cmid)
        {
            ViewBag.CityMedalID = cmid;
            ViewBag.MallID = mallid;
            return View();
        }

        public async Task<ActionResult> ListView(long mallId, string name, long cityMedalID, Status? status, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {

            var listRet = await CityMembershipRightsBusiness.GetListByParameters(mallId, name, cityMedalID, status, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item2);
        }



        /// <summary>
        /// 城市会员权益内容编辑
        /// </summary>
        /// <returns></returns>
        //[CheckPermission(PermissionList.CityMembershipRightsEdit)]
        public async Task<ActionResult> Edit(long mallID,long cmid, long? id)
        {

            var cityMedalInfo = await CityMembershipRightsBusiness.GetCityMedalById(cmid);
            if (cityMedalInfo != null)
            {
                ViewBag.CityMedalID = cmid;
                ViewBag.CityMedalName = cityMedalInfo.Title;
                //ViewData["Category"] = articleCategory;
            }

            var customMemberRights = new CityMembershipRights() { MallID = mallID };
            if (id.HasValue && id.Value > 0)
            {
                customMemberRights = await CityMembershipRightsBusiness.GetCityMembershipRightsById(id.Value);
                //ViewData["SubCategory"] = await CustomMemberRightsBusiness.GetArticleSubCategory(mallID, customMemberRights.CategoryID);
                // 查询券的实时剩余库存
                if (customMemberRights.IsRewardCoupon)
                {
                    if (customMemberRights.CouponRuleList != null && customMemberRights.CouponRuleList.Count > 0)
                    {
                        var ruleidList = customMemberRights.CouponRuleList.Select(e =>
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
                                var inviteCoupon = customMemberRights.CouponRuleList.FirstOrDefault(e => e.RuleID == ruleCoupon.ID);
                                if (inviteCoupon != null)
                                {
                                    inviteCoupon.StoreCount = ruleCoupon.StoreCount;
                                    inviteCoupon.StoreOverCount = ruleCoupon.StoreOverGount;
                                    //inviteCoupon.RemainCount = ruleCoupon.PutInStoreOverGount;
                                     
                                 }
                            }
                        }
                    }
                }
                return View("EditV2", customMemberRights);
            }
            
             return View(customMemberRights);

        }



        /// <summary>
        /// 保存内容
        /// </summary>
        /// <param name="postData">提交数据</param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.CityMembershipRightsEdit)]
        [ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> SaveMembershipRight(CityMembershipRights sumbited)
        {
            var flag = false;

            try
            {
                //var sumbited = JsonConvert.DeserializeObject<Mc.Custom.Entity.CityMembership.CityMembershipRights>(postData);
                sumbited.MembershipRightNo = await CityMembershipRightsBusiness.GenerateMembershipRightNo(sumbited.MallID);
                var cindex = 1;
                #region 投放券
                if (sumbited.IsRewardCoupon)
                {
                    var putInCoupons = sumbited.CouponRuleList.Select(e =>
                    {
                        return new PutInCouponEntity
                        {
                            CardVoucherRuleID = e.RuleID,
                            EDMaxGet = e.PutInCount,
                            EPMaxGet = e.PutInCount,
                            IsEPMaxGetInfinite = true,
                            IsEDMaxGetInfinite = true,
                            PutInChannelID = 17,
                            StoreCount = e.PutInCount,
                            ThirdPartyID = sumbited.MembershipRightNo,
                            ThirdPartyItemID = (cindex++),
                            ThirdPartyName = sumbited.Title,
                            Type = (CouponCenter.Enum.CardVoucherType)e.Type
                        };
                    }).ToList();
                    // 券投放操作
                    var putInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
                    {
                        AddPutInCoupon = putInCoupons,
                        MallID = sumbited.MallID,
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
                            var putInCoupon = sumbited.CouponRuleList.FirstOrDefault(e => e.RuleID == putInData.CardVoucherRuleID);
                            putInCoupon.PutID = putInData.PutInID;
                        }
                    }
                    else
                    {
                        return Json(new { success = flag, err = $"券投放失败{putInRes.Message}" });
                    }
                }

                #endregion

                sumbited.Status = Status.Normal;
                sumbited.Content = Server.UrlDecode(sumbited.Content);
                sumbited.Creator = Identity.CMSUser.Name;
                sumbited.CreatorID = Identity.CMSUser.ID;
                sumbited.CreateTime = DateTime.Now;
                await CityMembershipRightsBusiness.Insert(sumbited);

                return Json(new { success = true });
  
      
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }
        /// <summary>
        /// 保存内容
        /// </summary>
        /// <param name="postData">提交数据</param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.CityMembershipRightsEdit)]
        [ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> SaveMembershipRightV2(CityMembershipRights sumbited)
        {
            var flag = false;

            if (sumbited.ID <= 0)
            {
                return Json(new { success = flag, err = "编辑的城市会员权益不存在" });
            }

            var rightInfo = await CityMembershipRightsBusiness.GetCityMembershipRightsById(sumbited.ID);
            if (rightInfo == null)
            {
                return Json(new { success = flag, err = "编辑的城市会员权益不存在" });
            }

            try
            {
                //var sumbited = JsonConvert.DeserializeObject<Mc.Custom.Entity.CityMembership.CityMembershipRights>(postData);

                #region 投放券
                // 券相关操作
                if (!sumbited.IsRewardCoupon)
                {
                    sumbited.CouponRuleList = new List<PutInCoupon>();
                }
                var cindex = 1;
                if (sumbited.CouponRuleList.Count > 0)
                {
                    // 调整库存
                    var updateCoupons = sumbited.CouponRuleList.Where(e => e.UpdatePutInCount.HasValue && e.UpdatePutInCount.Value != 0).ToList();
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
                                PutInChannelID = 17,
                                StoreCount = e.UpdatePutInCount.Value,
                                ThirdPartyID = rightInfo.MembershipRightNo,
                                ThirdPartyItemID = (cindex++),
                                ThirdPartyName = sumbited.Title,
                                Type = (CouponCenter.Enum.CardVoucherType)e.Type
                            };
                        }).ToList();
                        // 券投放操作
                        var updatePutInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
                        {
                            UpdatePutInCoupon = updatePutInCoupons,
                            MallID = sumbited.MallID,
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
                    var addCoupons = sumbited.CouponRuleList.Where(e => e.PutID <= 0).ToList();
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
                                PutInChannelID = 17,
                                StoreCount = e.PutInCount,
                                ThirdPartyID = rightInfo.MembershipRightNo,
                                ThirdPartyItemID = (cindex++),
                                ThirdPartyName = sumbited.Title,
                                Type = (CouponCenter.Enum.CardVoucherType)e.Type
                            };
                        }).ToList();
                        // 券投放操作
                        var putInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
                        {
                            AddPutInCoupon = putInCoupons,
                            MallID = sumbited.MallID,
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

                if (!sumbited.IsRewardGame)
                {
                    sumbited.RewardGameList = new List<RewardGame>();
                }
                if (!sumbited.IsRewardBonus)
                {
                    sumbited.RewardBonus = 0;
                }

                #endregion

                //rightInfo.CategoryID = sumbited.CategoryID;
                //rightInfo.CategoryName = sumbited.CategoryName;
                //rightInfo.SubCategoryID = sumbited.SubCategoryID;
                //rightInfo.SubCategoryIDs = sumbited.SubCategoryIDs;
                //rightInfo.SubCategoryName = sumbited.SubCategoryName;
                rightInfo.Title = sumbited.Title;
                rightInfo.TitleImage = sumbited.TitleImage;
                rightInfo.Content = Server.UrlDecode(sumbited.Content);
                rightInfo.CouponRuleList = sumbited.CouponRuleList;
                rightInfo.RewardGameList = sumbited.RewardGameList;
                rightInfo.RewardBonus = sumbited.RewardBonus;
                rightInfo.IsRewardBonus = sumbited.IsRewardBonus;
                rightInfo.IsRewardCoupon = sumbited.IsRewardCoupon;
                rightInfo.IsRewardGame = sumbited.IsRewardGame;
                rightInfo.Status = Status.Normal;
                rightInfo.Rank = sumbited.Rank;
                rightInfo.IsScanQRCode = sumbited.IsScanQRCode;

                rightInfo.UpdateTime = DateTime.Now;
                rightInfo.UpdatorID = Identity.CMSUser.ID;
                rightInfo.Updator = Identity.CMSUser.Name;

                await CityMembershipRightsBusiness.Update(rightInfo);

                return Json(new { success = true });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }

        }


        public async Task<JsonResult> UpdateMembershipRightStatus(long id, int status)
        {
            var photo = await CityMembershipRightsBusiness.GetCityMembershipRightsById(id);
            if (photo == null)
            {
                return JsonResult(new { success = false, message = "修改的权益已不存在!" });
            }
            photo.UpdatorID = Identity.CMSUser.ID;
            photo.Updator = Identity.CMSUser.Name;
            photo.UpdateTime = DateTime.Now;
            if (status == 1)
            {
                photo.Status = Mall.Enum.Status.Normal;
            }
            else if (status == 0)
            {
                photo.Status = Mall.Enum.Status.Freezed;
            }
            else if (status == -1)
            {
                photo.IsDel = true;
            }
            await CityMembershipRightsBusiness.Update(photo);
            return JsonResult(new { success = true });
        }

        #region 城市勋章

        /// <summary>
        /// 城市列表
        /// </summary>
        /// <returns></returns>
        //[CheckPermission(PermissionList.CityMedalList)]
        public ActionResult CityMedalList(long mallid = 10232)
        {
            return View();
        }

        public async Task<ActionResult> CityMedalListView(long mallId, string name, Status? status, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await CityMembershipRightsBusiness.GetCityMedalListByParameters(mallId, name, status, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item2);
        }

        /// <summary>
        /// 城市会员权益内容编辑
        /// </summary>
        /// <returns></returns>
        //[CheckPermission(PermissionList.CityMedalEdit)]
        public async Task<ActionResult> CityMedalEdit(long mallID, long? cmid)
        {
            var cityMedal = new CityMedal() { MallID = mallID };
            if (cmid.HasValue && cmid.Value > 0)
            {
                cityMedal = await CityMembershipRightsBusiness.GetCityMedalById(cmid.Value);
            }

            return View(cityMedal);
        }


        /// <summary>
        /// 保存内容
        /// </summary>
        /// <param name="postData">提交数据</param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.CityMedalEdit)]
        [ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> SaveCityMedal(CityMedal sumbited)
        {
            try
            {
                if (sumbited.ID > 0)
                {
                    sumbited.Updator = Identity.CMSUser.Name;
                    sumbited.UpdatorID = Identity.CMSUser.ID;
                    sumbited.UpdateTime = DateTime.Now;
                    await CityMembershipRightsBusiness.UpdateCityMedal(sumbited);
                }
                else
                {
                    sumbited.Creator = Identity.CMSUser.Name;
                    sumbited.CreatorID = Identity.CMSUser.ID;
                    sumbited.CreateTime = DateTime.Now;
                    await CityMembershipRightsBusiness.InsertCityMedal(sumbited);
                }

                return Json(new { success = true });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }


        public async Task<JsonResult> UpdateCityMedalStatus(long id, int status)
        {
            var photo = await CityMembershipRightsBusiness.GetCityMedalById(id);
            if (photo == null)
            {
                return JsonResult(new { success = false, message = "修改的城市勋章已不存在!" });
            }
            photo.UpdatorID = Identity.CMSUser.ID;
            photo.Updator = Identity.CMSUser.Name;
            photo.UpdateTime = DateTime.Now;
            if (status == 1)
            {
                photo.Status = Mall.Enum.Status.Normal;
            }
            else if (status == 0)
            {
                photo.Status = Mall.Enum.Status.Freezed;
            }
            else if (status == -1)
            {
                photo.IsDel = true;
            }
            await CityMembershipRightsBusiness.UpdateCityMedal(photo);
            return JsonResult(new { success = true });
        }


        #endregion


    }
}