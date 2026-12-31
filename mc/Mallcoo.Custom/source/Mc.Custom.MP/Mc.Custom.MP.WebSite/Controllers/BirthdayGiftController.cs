using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Custom.Entity;
using Mc.Custom.Entity.BirthdayGift;
using Mc.Custom.Entity.CustomControl;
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

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class BirthdayGiftController : BaseController
    {
        #region 券投放规则列表页
        [CheckPermission(PermissionList.CustomBirthdayGiftCouponList)]
        public ActionResult Index(long mallID = 10232, long groupID = 6)

        {
            ViewBag.mallID = mallID;
            ViewBag.groupID = groupID;
            return View();
        }
        public async Task<ActionResult> IndexListView(long MallID, long? couponChannel, long? cGroupID, string name, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await BirthdayGiftBusiness.GetBirthdayGiftCouponList(MallID, couponChannel, cGroupID, name, pageIndex, pageSize);

            if (listRet.Item2 != null && listRet.Item2.Count > 0)
            {
                var ruleidList = listRet.Item2.Select(e =>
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
                        var inviteCoupon = listRet.Item2.FirstOrDefault(e => e.RuleID == ruleCoupon.ID);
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

            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item2);
        }
        #endregion

        #region 增加券规则
        [CheckPermission(PermissionList.CustomBirthdayGiftCouponAdd)]
        public ActionResult AddCoupon(long mallID)
        {
            ViewBag.MallID = mallID;

            return View();
        }
        #endregion

        #region 分组列表

        [CheckPermission(PermissionList.CustomBirthdayGiftCouponGroupList)]
        public async Task<ActionResult> GroupList(long mallID = 10232)
        {
            ViewBag.mallID = mallID;

            var cardResult = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallID
            });

            if (cardResult.Code == 1 && cardResult.Data != null)
            {
                ViewBag.CardLevelList = cardResult.Data;
            }

            return View();
        }

        public async Task<ActionResult> GroupListView(long MallID, long? couponChannel, long? cardID, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await BirthdayGiftBusiness.GetBirthdayGiftCouponGroupList(MallID, couponChannel, cardID, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item2);
        }

        #endregion

        #region 增加分组
        [CheckPermission(PermissionList.CustomBirthdayGiftCouponAddGroup)]
        public async Task<ActionResult> AddGroup(long mallID)
        {
            ViewBag.MallID = mallID;
            var cardResult = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallID
            });
            if (cardResult.Code == 1 && cardResult.Data != null)
            {
                ViewBag.CardLevelList = cardResult.Data;
            }
            return View();
        }
        //分组中券规则 选择页
        public async Task<ActionResult> SelectCouponView(long MallID, long? couponChannel, long? cGroupID, string name, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await BirthdayGiftBusiness.GetBirthdayGiftCouponList(MallID, couponChannel, cGroupID, name, pageIndex, pageSize);
            ViewBag.RuleList = listRet.Item2;
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item2);
        }
        #endregion

        #region 修改编辑分组
        [CheckPermission(PermissionList.CustomBirthdayGiftCouponEditGroup)]
        public async Task<ActionResult> EditGroup(long mallID, long cGroupID = 0)
        {
            ViewBag.MallID = mallID;
            //根据分组ID 获取分组
            var group = await BirthdayGiftBusiness.GetBirthdayGiftCouponGroupById(mallID, cGroupID);
            if (group == null)
            {
                var cmodel = new CouponGroup();
                return View(cmodel);
            }

            if (group.CouponInfoList != null && group.CouponInfoList.Count > 0)
            {
                var ruleidList = group.CouponInfoList.Select(e =>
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
                        var inviteCoupon = group.CouponInfoList.FirstOrDefault(e => e.RuleID == ruleCoupon.ID);
                        if (inviteCoupon != null)
                        {
                            inviteCoupon.PutInCount = ruleCoupon.PutInStoreCount;
                            inviteCoupon.RemainCount = ruleCoupon.PutInStoreOverGount;
                        }
                    }
                }
            }

            return View(group);
        }
        #endregion

        #region 更新券投放量
        [HttpPost]
        public async Task<JsonResult> UpdatePutInCount(long mallId, long ruleID, int putInCount)
        {
            var coupon = await BirthdayGiftBusiness.GetBirthdayGiftCouponById(ruleID);
            if (coupon == null)
            {
                return Json(new { success = false, err = "券投放规则不存在" });
            }

            coupon.UpdateTime = DateTime.Now;
            coupon.UpdatorID = Identity.CMSUser.ID;
            coupon.Updator = Identity.CMSUser.Name;
            coupon.UpdatePutInCount = putInCount;
            string operation = "减少投放";
            if (putInCount > 0)
            {
                operation = "增加投放";
            }
            coupon.Logs.Add(new GiftCouponRecordLog()
            {
                Operation = operation,
                PutInCount = putInCount,
                RewardCount = coupon.RewardCount,
                UpdateTime = DateTime.Now,
                Updator = Identity.CMSUser.Name,
                UpdatorID = Identity.CMSUser.ID
            });

            var updateCoupons = new List<BirthdayGiftCoupon> { coupon };

            var updatePutInCoupons = updateCoupons.Select(e =>
            {
                return new PutInCouponEntity
                {
                    ID = coupon.PutID,
                    CardVoucherRuleID = coupon.RuleID,
                    EDMaxGet = coupon.RemainCount + putInCount,
                    EPMaxGet = coupon.RemainCount + putInCount,
                    IsEPMaxGetInfinite = true,
                    IsEDMaxGetInfinite = true,
                    PutInChannelID = coupon.CouponChannel == 27 ? 19 : 20,
                    StoreCount = putInCount,
                    ThirdPartyID = coupon.CouponNo,
                    //ThirdPartyItemID = (cindex++),
                    //ThirdPartyName = model.Name,
                    Type = CouponCenter.Enum.CardVoucherType.Coupon

                };
            }).ToList();

            // 券投放操作
            var updatePutInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
            {
                UpdatePutInCoupon = updatePutInCoupons,
                MallID = mallId,
                UserID = Identity.CMSUser.ID,
                UserName = Identity.CMSUser.Name,
            });
            if (updatePutInRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
            {
                if (!string.IsNullOrEmpty(updatePutInRes.Data.FailKey))
                {
                    return Json(new { success = false, err = $"券投放失败{updatePutInRes.Message}" });
                }
                foreach (var putInData in updatePutInRes.Data.ItemResult.Values)
                {
                    var putInCoupon = updateCoupons.FirstOrDefault(e => e.RuleID == putInData.CardVoucherRuleID);
                    putInCoupon.RemainCount += putInCoupon.UpdatePutInCount.Value;
                    putInCoupon.PutInCount += putInCoupon.UpdatePutInCount.Value;
                    putInCoupon.StoreOverCount -= putInCoupon.UpdatePutInCount.Value;
                }
                await BirthdayGiftBusiness.UpdateMany(updateCoupons);//更新投放券信息

                foreach (BirthdayGiftCoupon bgc in updateCoupons)
                {
                    await UpdateGiftCoupon(mallId, ruleID, bgc);
                }

            }
            else
            {
                return Json(new { success = false, err = $"券投放库存修改失败{updatePutInRes.Message}" });
            }

            return Json(new { success = true });
        }
        #endregion

        #region 更新券限領量
        [HttpPost]
        public async Task<JsonResult> UpdateRewardCount(long mallId, long ruleID, int rewardCount)
        {
            var coupon = await BirthdayGiftBusiness.GetBirthdayGiftCouponById(ruleID);
            if (coupon == null)
            {
                return Json(new { success = false, err = "券投放规则不存在" });
            }
            coupon.UpdateTime = DateTime.Now;
            coupon.UpdatorID = Identity.CMSUser.ID;
            coupon.Updator = Identity.CMSUser.Name;
            coupon.RewardCount = rewardCount;
            if (rewardCount <= 0)
            {//修改为不限额，置空已领取数量
                coupon.ReceivedCount = 0;
            }
            coupon.Logs.Add(new GiftCouponRecordLog()
            {
                Operation = "更新限定月领取数量",
                PutInCount = coupon.PutInCount,
                RewardCount = coupon.RewardCount,
                UpdateTime = DateTime.Now,
                Updator = Identity.CMSUser.Name,
                UpdatorID = Identity.CMSUser.ID
            });

            await BirthdayGiftBusiness.Update(coupon);//更新投放券信息

            await UpdateGiftCoupon(mallId, ruleID, coupon);

            return Json(new { success = true });
        }
        #endregion

        #region 更新券图标
        [HttpPost]
        public async Task<JsonResult> UpdateIconUrl(long mallId, long ruleID, string iconUrl)
        {
            var coupon = await BirthdayGiftBusiness.GetBirthdayGiftCouponById(ruleID);
            if (coupon == null)
            {
                return Json(new { success = false, err = "券投放规则不存在" });
            }
            coupon.UpdateTime = DateTime.Now;
            coupon.UpdatorID = Identity.CMSUser.ID;
            coupon.Updator = Identity.CMSUser.Name;
            coupon.Icon = iconUrl;
            coupon.Logs.Add(new GiftCouponRecordLog()
            {
                Operation = "修改券图标",
                PutInCount = coupon.PutInCount,
                RewardCount = coupon.RewardCount,
                UpdateTime = DateTime.Now,
                Updator = Identity.CMSUser.Name,
                UpdatorID = Identity.CMSUser.ID
            });

            await BirthdayGiftBusiness.Update(coupon);//更新投放券信息

            await UpdateGiftCoupon(mallId, ruleID, coupon);


            return Json(new { success = true });
        }
        #endregion

        #region 删除 已有券分组
        [HttpPost]
        public async Task<JsonResult> DeleteGroupRow(long MallID, long GID)
        {
            var coupon = await BirthdayGiftBusiness.GetBirthdayGiftCouponGroupById(MallID, GID);
            if (coupon == null)
            {
                return Json(new { success = false, err = "分组不存在" });
            }
            coupon.UpdateTime = DateTime.Now;
            coupon.UpdatorID = Identity.CMSUser.ID;
            coupon.Updator = Identity.CMSUser.Name;
            coupon.IsDel = true;

            await BirthdayGiftBusiness.UpdateGroup(coupon);//更新投放券信息

            return Json(new { success = true });
        }
        #endregion

        #region 删除 投放券规则
        [HttpPost]
        public async Task<JsonResult> DeletePutInCouponRow(long MallID, long CID, long CouponChannel)
        {
            var coupon = await BirthdayGiftBusiness.GetBirthdayGiftCouponById(CID);
            if (coupon == null)
            {
                return Json(new { success = false, err = "券投放规则不存在" });
            }

            var group = await BirthdayGiftBusiness.GetBirthdayGiftGroupByCID(MallID, CID, CouponChannel);
            if (group.Count <= 0)
            {
                coupon.Logs.Add(new GiftCouponRecordLog()
                {
                    Operation = "删除券投放规则",
                    UpdateTime = DateTime.Now,
                    Updator = Identity.CMSUser.Name,
                    UpdatorID = Identity.CMSUser.ID
                });

                var updateCoupons = new List<BirthdayGiftCoupon> { coupon };

                var deletePutInCoupon = updateCoupons.Select(e =>
                {
                    return new PutInCouponEntity
                    {
                        ID = coupon.PutID,
                        CardVoucherRuleID = coupon.RuleID,
                        EDMaxGet = coupon.RemainCount,
                        EPMaxGet = coupon.RemainCount,
                        IsEPMaxGetInfinite = true,
                        IsEDMaxGetInfinite = true,
                        PutInChannelID = coupon.CouponChannel == 27 ? 19 : 20,
                        ThirdPartyID = coupon.CouponNo,
                        Type = CouponCenter.Enum.CardVoucherType.Coupon
                    };
                }).ToList();

                // 券投放操作
                var updatePutInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
                {
                    DeletePutInCoupon = deletePutInCoupon,
                    MallID = MallID,
                    UserID = Identity.CMSUser.ID,
                    UserName = Identity.CMSUser.Name,
                });
                if (updatePutInRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    if (!string.IsNullOrEmpty(updatePutInRes.Data.FailKey))
                    {
                        return Json(new { success = false, err = $"券投放删除失败{updatePutInRes.Message}" });
                    }
                    foreach (var putInData in updatePutInRes.Data.ItemResult.Values)
                    {
                        var putInCoupon = updateCoupons.FirstOrDefault(e => e.RuleID == putInData.CardVoucherRuleID);
              
                        putInCoupon.IsDel = true;
                    }
                    await BirthdayGiftBusiness.UpdateMany(updateCoupons);//更新投放券信息
                }
                else
                {
                    return Json(new { success = false, err = $"券投放删除失败{updatePutInRes.Message}" });
                }

                return Json(new { success = true });

            }
            return Json(new { success = false, err = "券投放规则使用中不能删除" });
            
        }
        #endregion

        #region 更新分组表中券信息
        /// <summary>
        /// 更新分组表中券信息
        /// </summary>
        public async Task UpdateGiftCoupon(long mallId, long ruleID, BirthdayGiftCoupon coupon)
        {
            var group = await BirthdayGiftBusiness.GetBirthdayGiftGroupByCID(mallId, ruleID, coupon.CouponChannel);
            if (group.Count > 0) // 
            {
                foreach (CouponGroup model in group)
                {
                    var coupong = model.CouponInfoList.FirstOrDefault(t => t.CouponRulesID == coupon.ID);
                    coupong.Icon = coupon.Icon;
                    coupong.RewardCount = coupon.RewardCount;
                    coupong.PutInCount = coupon.PutInCount;
                    coupong.RemainCount = coupon.RemainCount;

                    await BirthdayGiftBusiness.UpdateGroup(model);
                }
            }
        }
        #endregion


        #region 校验券是否存在，同渠道 只允许单一券规则
        [HttpPost]
        public async Task<JsonResult> CheckGiftCoupon(long mallId, long ruleID, long couponChannel)
        {
            //先获取券信息 ruleID 券ID
            var coupon = await BirthdayGiftBusiness.GetBirthdayGiftCouponByRuleId(mallId, ruleID, couponChannel);
            if (coupon == null)
            {
                return Json(new { success = true });
            }
            return Json(new { success = false, err = "券已存在" });
        }
        #endregion

        #region 校验券是否存在，校验同卡级中是否已包含
        [HttpPost]
        public async Task<JsonResult> CheckGiftCouponGroup(long mallId, long ID, long couponChannel, long cardID)
        {
            //先获取券信息 ruleID 券规则表ID
            var coupon = await BirthdayGiftBusiness.GetBirthdayGiftCouponById(ID);
            if (coupon == null)
            {
                return Json(new { success = false, err = "券投放规则不存在" });
            }
            // 校验同卡级中是否已包含
            var cardgroup = await BirthdayGiftBusiness.GetBirthdayGiftCouponByCardID(mallId, ID, couponChannel, cardID);
            if (cardgroup == null)
            {
                //var defaultSrc = CommonBLL.DynamicImagePath + WebConfig.img_folder + WebConfig.DefaultSrc;
                //if (!string.IsNullOrEmpty(coupon.Icon))
                //{
                //    //coupon.IconUrl = coupon.Icon;
                //    var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(coupon.Icon, 80, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                //    defaultSrc = string.IsNullOrEmpty(src) ? defaultSrc : src;
                //}
                //coupon.Icon = defaultSrc;
                //不冲突，可新增
                return Json(new { success = true, data = coupon });

            }
            return Json(new { success = false, err = "券已被添加" });
        }
        #endregion

        #region 保存券规则
        [HttpPost]
        [CheckPermission(PermissionList.CustomBirthdayGiftCouponPutIn)]
        public async Task<JsonResult> SaveGiftCoupon(string fromdata, long mallId)
        {
            var flag = false;

            if (string.IsNullOrWhiteSpace(fromdata))
                return Json(new { success = flag, err = "提交的数据为空" });
            try
            {
                var submits = JsonConvert.DeserializeObject<List<BirthdayGiftCoupon>>(fromdata);

                if (submits.Count > 0)
                {
                    // 新增投放券
                    var addCoupons = submits.Where(e => e.PutID <= 0).ToList();
                    if (addCoupons != null && addCoupons.Count > 0)
                    {
                        foreach (BirthdayGiftCoupon item in addCoupons)
                        {
                            item.Creator = Identity.CMSUser.Name;
                            item.CreatorID = Identity.CMSUser.ID;
                            item.CreateTime = DateTime.Now;
                            item.UpdateTime = DateTime.Now;
                            item.UpdatorID = Identity.CMSUser.ID;
                            item.Updator = Identity.CMSUser.Name;
                            var partyId = await BirthdayGiftBusiness.GenerateCouponNo(mallId);
                            item.CouponNo = long.Parse(partyId);

                            item.Logs = new List<GiftCouponRecordLog> {
                                new GiftCouponRecordLog {
                                    Operation = "初始投放",
                                    PutInCount = item.PutInCount,
                                    RewardCount = item.RewardCount,
                                    UpdateTime = DateTime.Now,
                                    Updator = Identity.CMSUser.Name,
                                    UpdatorID =Identity.CMSUser.ID
                                }
                            };
                        }

                        var putInCoupons = addCoupons.Select(e =>
                        {
                            return new PutInCouponEntity
                            {
                                CardVoucherRuleID = e.RuleID,
                                EDMaxGet = e.PutInCount,
                                EPMaxGet = e.PutInCount,
                                IsEPMaxGetInfinite = true,
                                IsEDMaxGetInfinite = true,
                                PutInChannelID = e.CouponChannel == 27 ? 19 : 20,
                                StoreCount = e.PutInCount,
                                ThirdPartyID = e.CouponNo,
                                //ThirdPartyItemID = (cindex++),
                                //ThirdPartyName = model.Name,
                                Type = CouponCenter.Enum.CardVoucherType.Coupon
                            };
                        }).ToList();
                        // 券投放操作
                        var putInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
                        {
                            AddPutInCoupon = putInCoupons,
                            MallID = mallId,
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

                            await BirthdayGiftBusiness.InsertBatch(submits);
                        }
                        else
                        {
                            return Json(new { success = flag, err = $"券投放失败{putInRes.Message}" });
                        }
                    }



                    return Json(new { success = true });

                }
                return Json(new { success = false });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }
        #endregion

        #region 保存 生日礼/升级礼 券分组
        [HttpPost]
        [CheckPermission(PermissionList.CustomBirthdayGiftCouponAddGroupSave)]
        public async Task<JsonResult> SaveCouponGroup(string fromdata, long mallId)
        {
            if (string.IsNullOrWhiteSpace(fromdata))
                return Json(new { success = false, err = "提交的数据为空" });
            try
            {
                var submitGroup = JsonConvert.DeserializeObject<CouponGroup>(fromdata);

                if (submitGroup.ID > 0)
                {
                    var group = await BirthdayGiftBusiness.GetBirthdayGiftCouponGroupById(mallId, submitGroup.ID);
                    if (group != null)
                    {
                        // 更新 分组信息
                        group.UpdateTime = DateTime.Now;
                        group.UpdatorID = Identity.CMSUser.ID;
                        group.Updator = Identity.CMSUser.Name;
                        group.CouponInfoList = submitGroup.CouponInfoList;
                        group.CardID = submitGroup.CardID;
                        group.CardTitle = submitGroup.CardTitle;
                        group.CouponChannel = submitGroup.CouponChannel;
                        group.GroupTitle = submitGroup.GroupTitle;

                        await BirthdayGiftBusiness.UpdateGroup(group);

                        return Json(new { success = true });
                    }
                }

                submitGroup.Creator = Identity.CMSUser.Name;
                submitGroup.CreatorID = Identity.CMSUser.ID;
                submitGroup.CreateTime = DateTime.Now;

                await BirthdayGiftBusiness.InsertGroup(submitGroup);

                return Json(new { success = true ,groupID = submitGroup.ID });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }
        #endregion


        #region 操作日志
        [HttpPost]
        public async Task<ActionResult> OperationLog(long mallId, long ruleId=0)
        {
            var coupon = await BirthdayGiftBusiness.GetBirthdayGiftCouponById(ruleId);
            if (coupon == null)
            {
                return Json(new { success = false, err = "券投放规则不存在" });
            }

            var result = JsonConvert.SerializeObject(new { success = true, data = coupon.Logs }, new JsonSerializerSettings()
            {
                DateFormatString = "yyyy-MM-dd HH:mm:ss"
            });
            return Content(result, "application/json", System.Text.Encoding.UTF8);
        }
        #endregion





        #region 券领取记录
        [CheckPermission(PermissionList.CustomBirthdayGiftCouponList)]
        public ActionResult ReceiveList(long mallID = 10232, long groupID = 6)

        {
            ViewBag.mallID = mallID;
            ViewBag.groupID = groupID;
            return View();
        }
        public async Task<ActionResult> ReceiveListView(long MallID, long? UID, long? CouponGroupID, long? CouponChannel, DateTime? ReceiveTimeStart, DateTime? ReceiveTimeEnd, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await BirthdayGiftBusiness.GetReceiveCouponRecordList(MallID, UID, CouponGroupID, CouponChannel, ReceiveTimeStart, ReceiveTimeEnd, pageIndex, pageSize);

            if (listRet.Item2 != null && listRet.Item2.Count > 0)
            {
                //var ruleidList = listRet.Item2.Select(e =>
                //{
                //    //return new GetCouponRuleList_In
                //    //{
                //    //    CVRID = e.RuleID,
                //    //    PutInID = e.PutID
                //    //};
                //}).ToList();
                //var rulesRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleListAsync(new GetCouponRuleListParam
                //{
                //    GetCouponRuleInList = ruleidList
                //});
                //if (rulesRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                //{
                //    foreach (var ruleCoupon in rulesRes.Data.GetCouponRuleOutList)
                //    {
                //        //var inviteCoupon = listRet.Item2.FirstOrDefault(e => e.RuleID == ruleCoupon.ID);
                //        //if (inviteCoupon != null)
                //        //{
                //        //    inviteCoupon.StoreCount = ruleCoupon.StoreCount;
                //        //    inviteCoupon.StoreOverCount = ruleCoupon.StoreOverGount;
                //        //    inviteCoupon.PutInCount = ruleCoupon.PutInStoreCount;
                //        //    inviteCoupon.RemainCount = ruleCoupon.PutInStoreOverGount;
                //        //}
                //    }
                //}
            }

            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item2);
        }

        /// <summary>
        /// 券领取记录导出
        /// </summary> 
        /// <returns></returns>
        [CheckPermission(PermissionList.CustomBirthdayGiftCouponList)]
        public async Task<JsonResult> ReceiveListDownLoad(long? MallID, long? UID, long? CouponGroupID, long? CouponChannel, DateTime? ReceiveTimeStart, DateTime? ReceiveTimeEnd)
        {

            if (!MallID.HasValue)
            {
                MallID = Identity.MallID;
            }
            var datas = await BirthdayGiftBusiness.GetReceiveCouponRecordList(MallID.Value, UID, CouponGroupID, CouponChannel, ReceiveTimeStart, ReceiveTimeEnd);

            var result_models = datas.Item2.Select(e => {
                var orderModel = new ReceiveCouponRecord
                {
                    RecordNo = e.RecordNo,
                    UID = e.UID,
                    CardNo = e.CardNo,
                    Mobile = e.Mobile,
                    CardTitle = e.CardTitle,
                    CouponVCode = e.CouponVCode,
                    CouponRulesID = e.CouponRulesID,
                    CouponGroupID = e.CouponGroupID,
                    CouponChannelStr = e.CouponChannel == 27 ? "生日礼遇" : "升级礼遇",
                    CreateTime = e.CreateTime //.ToString("yyyy-MM-dd HH:mm:ss"),
                };
                return orderModel;
            }).ToList();

            try
            {
                var upresult = await ExportUtil.DownloadCenter(Server, 20032, result_models, MallID.Value, Identity.CMSUser.ID, MallID.Value + UID + CouponGroupID + "" , string.Format("生日礼升级礼领取记录{0}.csv", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss")));
                return Json(new { success = upresult, message = upresult ? "已成功加入下载列表" : "未知异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (BaseCustomException ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "未知异常" }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion































    }
}