using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Custom.Entity.Discount;
using Mc.Custom.Entity.TGL;
using Mc.Custom.Entity.TGL.SportData;
using Mc.Custom.Entity.XC;
using Mc.Custom.Enum;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Models.Member;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Code;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class TGLController : BaseController<TGLBusiness>
    {
        #region 太古里 首页配置页面
        // GET: 太古里 首页配置页面
        public async Task<ActionResult> HomeConfig(long mallid = 10232)
        {
            ViewBag.MallID = mallid;
            var entity = await baseBusiness.GetHome(mallid);
            if (entity == null)
            {
                entity = new TGLHomeConfig();
                entity.MallID = mallid;
            }
            return View(entity);
        }

        [HttpPost]
        public async Task<ActionResult> SaveHome(string postData)
        {
            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交的数据为空" });
            var entity = JsonConvert.DeserializeObject<TGLHomeConfig>(postData);

            if (entity.ID == 0)
            {
                entity.CreateTime = DateTime.Now;
                entity.Creator = Identity.CMSUser.Name;
                entity.CreatorID = Identity.CMSUser.ID;
                var ressave = await baseBusiness.SaveHome(entity);
                return Json(new { success = ressave });
            }
            else
            {
                entity.UpdateTime = DateTime.Now;
                entity.Updator = Identity.CMSUser.Name;
                entity.UpdatorID = Identity.CMSUser.ID;
            }

            var res = await baseBusiness.UpdateHome(entity);
            return Json(new { success = res });
        }

        // GET: 前滩太古里 首页定制组件配置
        public async Task<ActionResult> AssemblyConfig(long mallid = 10232)
        {
            ViewBag.MallID = mallid;
            var entity = await baseBusiness.GetHome(mallid);
            if (entity == null)
            {
                entity = new TGLHomeConfig();
                entity.MallID = mallid;
            }
            return View(entity);
        }

        // GET: 前滩太古里 首页定制组件配置
        public async Task<ActionResult> ComponentsConfig(long mallid = 10232)
        {
            ViewBag.MallID = mallid;
            var entity = await baseBusiness.GetComponentsConfig(mallid);
            if (entity == null)
            {
                entity = new TGLComponentsConfig();
                entity.MallID = mallid;
            }
            return View(entity);
        }
        #endregion 太古里 首页配置页面

        #region 保存组件内容
        //[CheckPermission(PermissionList.CityMembershipRightsEdit)]
        [ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> SaveComponentConfig(Entity.TGL.TGLComponentsConfig sumbited)
        {
            var result = await baseBusiness.SaveComponentConfig(sumbited);
            return Json(new { success = result.Item1, err = result.Item2 });
        }
        #endregion

        #region 太古里 娃娃机

        [CheckPermission(Util.PermissionList.TGLDollMachine)]
        public async Task<ActionResult> DollMachineConfigList(long mallid)
        {
            var config = await baseBusiness.DollMachineConfigList(mallid);
            ViewBag.config = config;
            return View();
        }
        [HttpPost]
        [CheckPermission(Util.PermissionList.TGLDollMachine)]
        public async Task<JsonResult> SaveDollMachineConfig(DollMachineConfig entity)
        {
            var result = await baseBusiness.SaveDollMachineConfig(entity.ID, entity);
            return Json(new { success = result.Item1, msg = result.Item2 });
        }

        [CheckPermission(Util.PermissionList.TGLDollMachine)]
        public async Task<ActionResult> DollMachineRecordIndex(long mallid)
        {
            var cardsResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallid
            });
            ViewBag.Cards = new List<KV<string, int>>();
            if (cardsResult.Code == 1 && cardsResult.Data != null)
            {
                ViewBag.Cards = cardsResult.Data.Select(x => new KV<string, int> { key = x.Title, value = (int)x.CardLevel }).ToList();
            }
            ViewBag.Mallid = mallid;
            return View();
        }
        [HttpPost]
        [CheckPermission(Util.PermissionList.TGLDollMachine)]
        public async Task<ActionResult> DollMachineRecordList(long mallId, string UserName, string Mobile, string CardNo, int? CardLevel, DateTime? OperationTimebegin, DateTime? OperationTimeend, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var data = await baseBusiness.SearchDollMachineRecord(mallId, UserName, Mobile, CardNo, CardLevel, OperationTimebegin, OperationTimeend, pageIndex, pageSize);
            var list = data.Item1;
            var count = (int)data.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.list = list;
            ViewBag.pager = pager;
            return View();
        }


        [CheckPermission(Util.PermissionList.TGLDollMachine)]
        public async Task<ActionResult> DownloadDollMachineRecord(long mallId, string UserName, string Mobile, string CardNo, int? CardLevel, DateTime? OperationTimebegin, DateTime? OperationTimeend)
        {
            var data = await baseBusiness.SearchDollMachineRecord(mallId, UserName, Mobile, CardNo, CardLevel, OperationTimebegin, OperationTimeend);

            #region 直接下载
            try
            {
                var upresult = await ExportUtil.DownloadCenter(Server, 20000, data.Item1, mallId, Identity.CMSUser.ID, mallId + UserName + Mobile + CardNo + CardLevel, string.Format("抓娃娃扣除积分记录{0}.csv", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss")));
                return Json(new { success = upresult, message = upresult ? "已成功加入下载列表" : "未知异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (BaseCustomException ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }

        #endregion 太古里 娃娃机


        #region 太古里 定制 滚屏广告
        //[CheckPermission(Util.PermissionList.TGLDollMachine)]
        public async Task<ActionResult> ADConfigList(long mallid)
        {
            ViewBag.mallID = mallid;
            return View();
        }
        [HttpPost]
        //[CheckPermission(Util.PermissionList.TGLDollMachine)]
        public async Task<ActionResult> ADConfigListView(long mallId, string Title, int? Status, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var data = await baseBusiness.GetADConfigList(mallId, Title, Status, pageIndex, pageSize);
            var count = (int)data.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(data.Item1);
        }

        public async Task<ActionResult> ADConfigEdit(long mallid = 10232, long fid = 0)
        {
            ViewBag.MallID = mallid;

            ADConfig entity = new ADConfig();
            entity.MallID = mallid;

            if (fid > 0)
            {
                entity = await baseBusiness.GetADConfig(fid);
            }

            // 查询对应的Funcs
            var mallModule = await CustomModuleBusiness.GetMallModuleByMallID(mallid);
            var funcList = new List<Entity.ModuleFunc>();
            if (mallModule != null && mallModule.MallModuleList != null)
            {
                funcList = mallModule.MallModuleList.FirstOrDefault(e => e.Url.Contains("tgl/adconfiglist"))?.FuncList;
            }
            if (funcList == null)
            {
                funcList = new List<Entity.ModuleFunc>();
            }
            ViewBag.FuncList = funcList;

            return View(entity);
        }

        #region 广告位编辑

        public async Task<JsonResult> SaveADConfig(string postData)
        {
            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交的数据为空" });
            try
            {
                var model = JsonConvert.DeserializeObject<ADConfig>(postData);
                if (!CheckMallPermission(model.MallID))
                {
                    return Json(new { success = false, message = "您无权限操作该商场" });
                }
                if (model.ID > 0)// 编辑
                {
                    var focusPhoto = await baseBusiness.GetADConfig(model.ID);

                    focusPhoto.Title = model.Title;
                    focusPhoto.Remark = model.Remark;
                    focusPhoto.Rank = model.Rank;
                    focusPhoto.UpdatorID = Identity.CMSUser.ID;
                    focusPhoto.Updator = Identity.CMSUser.Name;
                    focusPhoto.UpdateTime = DateTime.Now;
                    focusPhoto.FuncCode = model.FuncCode;
                    focusPhoto.FuncName = model.FuncName;

                    focusPhoto.ImageUrl = model.ImageUrl;

                    focusPhoto.JumpUrl = model.JumpUrl;
                    focusPhoto.JumpUrlTitle = model.JumpUrlTitle;
                    focusPhoto.JumpUrlRes = model.JumpUrlRes;
                    focusPhoto.WeAppAppId = model.WeAppAppId;
                    focusPhoto.WeAppExtraData = model.WeAppExtraData;
                    focusPhoto.WeAppPath = model.WeAppPath;

                    await baseBusiness.UpdateADConfig(focusPhoto);
                }
                else
                {
                    model.Creator = Identity.CMSUser.Name;
                    model.CreatorID = Identity.CMSUser.ID;
                    model.CreateTime = DateTime.Now;
                    model.Status = Mall.Enum.Status.Normal;
                    await baseBusiness.InsertADConfig(model);
                }
                return Json(new { success = true, aid = model.ID });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public async Task<JsonResult> UpdateFocusPhotoStatus(long id, int status)
        {
            var photo = await baseBusiness.GetADConfig(id);
            if (photo == null)
            {
                return JsonResult(new { success = false, message = "修改的信息已不存在!" });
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
            await baseBusiness.UpdateFocusPhotoStatus(photo);
            return JsonResult(new { success = true });
        }

        #endregion

        #endregion

        #region 智能跑道

        #region 新增编辑 跑步奖励配置
        /// <summary>
        /// 新增/编辑
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.TGLEditSportConfig)]
        public async Task<ActionResult> EditSportConfig(long mallid, long? id)
        {
            var sportConfig = new TGLSportConfig();
            if (id.HasValue && id.Value > 0)
            {
                sportConfig = await baseBusiness.GetSportConfigByID(id.Value);
            }
            else
            {
                sportConfig = await baseBusiness.GetSportConfigByMallID(mallid);
            }
            if (sportConfig == null)
            {
                sportConfig = new TGLSportConfig
                {
                    MallID = mallid,
                    SportRewardRuleList = new List<SportRewardRuleModel>()
                };
            }
            // 阶梯奖励规则，实时更新 券库存
            if (sportConfig.SportRewardRuleList != null && sportConfig.SportRewardRuleList.Count > 0)
            {
                foreach (var ruleModel in sportConfig.SportRewardRuleList)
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
            ViewBag.MallID = mallid;
            return View(sportConfig);

        }

        [HttpPost]
        [ValidateInput(false)]
        [CheckPermission(PermissionList.TGLSaveSportConfig)]
        public async Task<JsonResult> DoSportConfigEdit(TGLSportConfig model)
        {
            var flag = false;
            try
            {
                var cindex = 1;
                var inviteInfo = await baseBusiness.GetSportConfigByMallID(model.MallID);
                if (inviteInfo == null)
                {
                    //新增奖励配置 
                    if (model.SportRewardRuleList != null && model.SportRewardRuleList.Count > 0)
                    {
                        foreach (var ruleModel in model.SportRewardRuleList)
                        {
                            ruleModel.SportRewardRuleNo = await baseBusiness.GenerateSportRewardRuleNo(model.MallID);

                            if (ruleModel.IsRewardCoupon)
                            {
                                var putInCoupons = ruleModel.CouponRuleList.Select(e =>
                                {
                                    return new PutInCouponEntity
                                    {
                                        CardVoucherRuleID = e.RuleID,
                                        EDMaxGet = e.PutInCount,
                                        EPMaxGet = e.PutInCount,
                                        IsEPMaxGetInfinite = true,
                                        IsEDMaxGetInfinite = true,
                                        PutInChannelID = 42,
                                        StoreCount = e.PutInCount,
                                        ThirdPartyID = ruleModel.SportRewardRuleNo,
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
                                        var putInCoupon = ruleModel.CouponRuleList.FirstOrDefault(e => e.RuleID == putInData.CardVoucherRuleID);
                                        putInCoupon.PutID = putInData.PutInID;
                                    }
                                }
                                else
                                {
                                    return Json(new { success = flag, err = $"券投放失败{putInRes.Message}" });
                                }
                            }

                        }

                    }
                }
                else
                {
                    var deleteCouponResult = await DeleteCoupon(model, inviteInfo);
                    if (!deleteCouponResult.Item1)
                    {
                        return Json(new { success = flag, err = deleteCouponResult.Item2 });
                    }
                    if (model.SportRewardRuleList != null && model.SportRewardRuleList.Count > 0)
                    {
                        foreach (var ruleModel in model.SportRewardRuleList)
                        {
                            if (string.IsNullOrEmpty(ruleModel.SportRewardRuleNo))
                            {
                                ruleModel.SportRewardRuleNo = await baseBusiness.GenerateSportRewardRuleNo(model.MallID);
                            }
                            // 券相关操作
                            if (!ruleModel.IsRewardCoupon)
                            {
                                ruleModel.CouponRuleList = new List<PutInCoupon>();
                            }
                            if (ruleModel.CouponRuleList.Count > 0)
                            {
                                // 调整库存
                                var updateCoupons = ruleModel.CouponRuleList.Where(e => e.UpdatePutInCount.HasValue && e.UpdatePutInCount.Value != 0).ToList();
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
                                            PutInChannelID = 42,
                                            StoreCount = e.UpdatePutInCount.Value,
                                            ThirdPartyID = ruleModel.SportRewardRuleNo,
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
                                var addCoupons = ruleModel.CouponRuleList.Where(e => e.PutID <= 0).ToList();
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
                                            PutInChannelID = 42,
                                            StoreCount = e.PutInCount,
                                            ThirdPartyID = ruleModel.SportRewardRuleNo,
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

                        }

                    }

                }

                await baseBusiness.SaveSportConfig(model);
                flag = true;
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
        /// <param name = "List" ></ param >
        /// < returns ></ returns >
        private async Task<Tuple<bool, string>> DeleteCoupon(TGLSportConfig newActivity, TGLSportConfig oldActivity)
        {
            List<PutInCouponEntity> List = new List<PutInCouponEntity>();//删除券
            #region 处理数据
            if (oldActivity.SportRewardRuleList == null)
            {
                oldActivity.SportRewardRuleList = new List<SportRewardRuleModel>();
            }
            if (newActivity.SportRewardRuleList == null)
            {
                newActivity.SportRewardRuleList = new List<SportRewardRuleModel>();
            }
            #endregion
            if (oldActivity.SportRewardRuleList.Count > 0)
            {
                //被删除的规则
                var exceptList = oldActivity.SportRewardRuleList.Except(newActivity.SportRewardRuleList, new InviteRewardRuleComparer()).ToList();
                if (exceptList.Count > 0)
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
                                PutInChannelID = 42,
                                ThirdPartyID = ruleModel.SportRewardRuleNo,
                                ThirdPartyItemID = $"{ruleModel.SportRewardRuleNo}_{item.RuleID}",
                                ThirdPartyName = $"{newActivity.Name}",
                                Type = CouponCenter.Enum.CardVoucherType.Coupon
                            }));
                        }
                    }
                }
                //没有被删除的老规则
                var oldSportRewardRuleList = oldActivity.SportRewardRuleList.Except(exceptList, new InviteRewardRuleComparer()).ToList();
                if (oldSportRewardRuleList.Count > 0)
                {
                    foreach (var oldRuleItem in oldSportRewardRuleList)
                    {
                        var ruleItem = newActivity.SportRewardRuleList.Find(x => x.SportRewardRuleNo ==
                oldRuleItem.SportRewardRuleNo);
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
                                PutInChannelID = 42,
                                ThirdPartyID = oldRuleItem.SportRewardRuleNo,
                                ThirdPartyItemID = $"{oldRuleItem.SportRewardRuleNo}_{item.RuleID}",
                                ThirdPartyName = $"{newActivity.Name}",
                                Type = CouponCenter.Enum.CardVoucherType.Coupon
                            }));
                        }
                    }
                }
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
        #endregion

        #region 跑步奖励领取记录

        /// <summary>
        /// 跑步奖励领取记录
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.TGLSportsRewardList)]
        public ActionResult RewardList(long mallid = 10008)
        {
            ViewBag.MallID = mallid;
            return View();
        }

        /// <summary>
        /// 跑步奖励领取记录view
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="iuid">UID</param>
        /// <param name="imobile">手机号</param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ActionResult> RewardListView(long mallId, long? iuid, string imobile, DateTime? startDate, DateTime? endDate, RewardStatus? status,
            string jsFunc, int pageIndex = 1, int pageSize = 10)
        {

            var listRet = await baseBusiness.GetSportRewardList(mallId, status, iuid, imobile, startDate, endDate, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item2);
        }


        #region 领取奖励记录导出方法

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
        [CheckPermission(PermissionList.TGLSportsRewardList)]
        public async Task<ActionResult> ExportRewardList(long mallId, RewardStatus? status, long? iuid, string imobile, DateTime? startDate, DateTime? endDate)
        {

            #region 直接下载
            try
            {
                var recordList = await baseBusiness.GetSportRewardList(mallId, status, iuid, imobile, startDate, endDate, 0, 0);
                using (var stream = new ExportUtil().Export(GetRewardListTable(recordList.Item2)))
                {
                    var fileName = string.Format("累计里程领取奖励记录{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }

        public DataTable GetRewardListTable(List<TGLSportsRewardLog> records)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("累计里程", typeof(string));
            dt.Columns.Add("领取时间", typeof(string));
            dt.Columns.Add("领取人ID", typeof(string));
            dt.Columns.Add("领取人手机号", typeof(string));
            dt.Columns.Add("已获奖励", typeof(string));
            dt.Columns.Add("奖励发放状态", typeof(string));

            if (records != null)
            {
                foreach (var record in records)
                {
                    DataRow dr = dt.NewRow();
                    dr["累计里程"] = record.SportDistance + " 公里";
                    dr["领取时间"] = record.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    dr["领取人ID"] = record.UID;
                    dr["领取人手机号"] = record.Mobile;
                    string reward = string.Empty;
                    if (record.RewardLogList != null && record.RewardLogList.Count > 0)
                    {
                        foreach (var log in record.RewardLogList)
                        {
                            if (log.RewardType == Mc.Custom.Entity.TGL.SportData.RewardType.Bonus)
                            {
                                reward += "积分+";
                            }
                            else if (log.RewardType == Mc.Custom.Entity.TGL.SportData.RewardType.Coupon)
                            {
                                reward += "券+";
                            }
                            else if (log.RewardType == Mc.Custom.Entity.TGL.SportData.RewardType.Game)
                            {
                                reward += "抽奖机会+";
                            }
                        }
                    }
                    dr["已获奖励"] = reward.TrimEnd('+');
                    dr["奖励发放状态"] = record.RewardStatus.GetDesc();
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        #endregion

        #endregion 跑步奖励领取记录

        #region 运动数据查询

        [CheckPermission(PermissionList.TGLSportsRecordData)]
        public async Task<ActionResult> GetTGLSportsRecordDataListIndex(long mallid = 10008)
        {
            ViewBag.MallID = mallid;
            return View();
        }

        [CheckPermission(PermissionList.TGLSportsRecordData)]
        public async Task<ActionResult> GetTGLSportsRecordDataListView(long mallId, string Mobile, int? Distancebegin, int? Distanceend, int? TotalDistancebegin, int? TotalDistanceend, double? Energybegin, double? Energyend, double? TotalEnergybegin, double? TotalEnergyend, DateTime? SportsDatebegin, DateTime? SportsDateend, string jsFunc, int pageIndex = 0, int pageSize = 10)
        {
            var listRet = await baseBusiness.GetTGLSportsRecordDataList(mallId, Mobile, Distancebegin, Distanceend, TotalDistancebegin, TotalDistanceend, Energybegin, Energyend, TotalEnergybegin, TotalEnergyend, SportsDatebegin, SportsDateend, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item1);
        }

        [CheckPermission(PermissionList.TGLSportsRecordData)]
        public async Task<ActionResult> GetTGLSportsRecordDataListDownload(long mallId, string Mobile, int? Distancebegin, int? Distanceend, int? TotalDistancebegin, int? TotalDistanceend, double? Energybegin, double? Energyend, double? TotalEnergybegin, double? TotalEnergyend, DateTime? SportsDatebegin, DateTime? SportsDateend)
        {
            var data = await baseBusiness.GetTGLSportsRecordDataList(mallId, Mobile, Distancebegin, Distanceend, TotalDistancebegin, TotalDistanceend, Energybegin, Energyend, TotalEnergybegin, TotalEnergyend, SportsDatebegin, SportsDateend);
            #region 直接下载
            try
            {
                var upresult = await ExportUtil.DownloadCenter(Server, 20008, data.Item1, mallId, Identity.CMSUser.ID, mallId + Mobile + Distancebegin + Distanceend + TotalDistancebegin + TotalDistanceend + Energybegin + Energyend + TotalEnergybegin + TotalEnergyend + SportsDatebegin + SportsDateend, string.Format("跑道运动数据{0}.csv", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss")));
                return Json(new { success = upresult, message = upresult ? "已成功加入下载列表" : "未知异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (BaseCustomException ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }
        #endregion

        #region 奖励详情页面

        /// <summary>
        /// 奖励详情
        /// </summary>
        /// <param name="rid"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.TGLSportsRewardDetail)]
        public async Task<ActionResult> Reward(long rid)
        {
            var record = await baseBusiness.GetSportRewardRecordByID(rid);
            ViewBag.Activity = await baseBusiness.GetSportConfigByMallID(record.MallID);
            return View(record);
        }

        #endregion





        #endregion 智能跑道

        #region 积分规则
        public async Task<ActionResult> BonusConfig(long mallid = 10232)
        {
            ViewBag.MallID = mallid;
            var config = await baseBusiness.GetBonusConfig(mallid);
            if (config != null)
            {
                return View(config);
            }
            var cModel = new TGLBonusConfig();
            return View(cModel);

        }
        /// <summary>
        /// 保存内容
        /// </summary>
        /// <param name="postData">提交数据</param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.CustomArticleEdit)]
        [ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> SaveBonusConfig(string postData)
        {
            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交的数据为空" });
            try
            {
                var submited = JsonConvert.DeserializeObject<Mc.Custom.Entity.TGL.TGLBonusConfig>(postData);
                if (submited.ID > 0)
                {
                    var config = await baseBusiness.GetBonusConfig(submited.MallID);
                    config.ScanBonus = Server.UrlDecode(submited.ScanBonus);
                    config.PhotoBonus = Server.UrlDecode(submited.PhotoBonus);
                    config.UpdateTime = DateTime.Now;
                    config.Updator = Identity.CMSUser.Name;
                    config.UpdatorID = Identity.CMSUser.ID;

                    await baseBusiness.UpdateBonusConfig(config);
                }
                else
                {
                    submited.ScanBonus = Server.UrlDecode(submited.ScanBonus);
                    submited.PhotoBonus = Server.UrlDecode(submited.PhotoBonus);
                    submited.Creator = Identity.CMSUser.Name;
                    submited.CreatorID = Identity.CMSUser.ID;
                    submited.CreateTime = DateTime.Now;

                    await baseBusiness.InsertBonusConfig(submited);
                }

                return Json(new { success = true, aid = submited.ID });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }



        #endregion

        #region 标签维护
        /// <summary> 
        /// 标签维护
        /// </summary>
        /// <returns></returns>
        //[CheckPermission(PermissionList.CustomDYCCourseList)]
        public ActionResult TagList(long mallID = 10232)
        {
            ViewBag.MallID = mallID;
            return View();
        }
        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cID"></param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.CustomDYCCourseEdit)]
        public async Task<ActionResult> TagEdit(long mallID = 10232, long cID = 0)
        {
            ViewBag.MallID = mallID;
            var ModuleContent = new TGLTagContent();
            if (cID > 0)
            {
                ModuleContent = await baseBusiness.GetTagContentByID(cID);
            }

            return View(ModuleContent);
        }
        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.CustomDYCCourseList)]
        public async Task<ActionResult> TagListView(long mallID, string jsFunc, string Title, int pageIndex = 1, int pageSize = 10)
        {
            var res = await baseBusiness.GetTagContentList(mallID, pageIndex, pageSize, Title);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(res.Item1);
        }
        /// <summary>
        ///保存
        /// </summary>
        /// <param name="fromdata"></param>
        /// <returns></returns>
        [HttpPost]
        //[CheckPermission(PermissionList.CustomDYCCourseEdit)]
        public async Task<JsonResult> SaveCustomCourse(string fromdata)
        {
            if (string.IsNullOrWhiteSpace(fromdata))
                return Json(new { success = false, err = "提交的数据为空" });
            try
            {
                var submitModel = JsonConvert.DeserializeObject<TGLTagContent>(fromdata);

                if (submitModel.ID > 0)
                {
                    var model = await baseBusiness.GetTagContentByID(submitModel.ID);
                    if (model == null)
                    {
                        return Json(new { success = false, err = "编辑失败" });
                    }
                    model.Title = submitModel.Title;
                    model.TagList = submitModel.TagList;
                    model.Picture = submitModel.Picture;
                    model.Rank = submitModel.Rank;
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;
                    await baseBusiness.UpdateContent(model);
                    return Json(new { success = true });
                }
                submitModel.Creator = Identity.CMSUser.Name;
                submitModel.CreatorID = Identity.CMSUser.ID;
                submitModel.CreateTime = DateTime.Now;
                submitModel.UpdateTime = DateTime.Now;
                //submitModel.UpdatorID = Identity.CMSUser.ID;
                //submitModel.Updator = Identity.CMSUser.Name;
                await baseBusiness.InsertContent(submitModel);

                return Json(new { success = true });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        [HttpPost]
        //[CheckPermission(PermissionList.CustomDYCCourseEdit)]
        public async Task<JsonResult> UpdateTagContentStatus(long cID)
        {
            try
            {
                var course = await baseBusiness.GetTagContentByID(cID);
                if (course == null)
                {
                    return Json(new { success = false, err = "操作失败" });
                }
                course.IsDel = true;
                course.UpdateTime = DateTime.Now;
                course.UpdatorID = Identity.CMSUser.ID;
                course.Updator = Identity.CMSUser.Name;
                await baseBusiness.UpdateStatus(course);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {

                return Json(new { success = false, err = ex.Message });
            }

        }
        #endregion


        #region 获取标签

        public ActionResult SelectMemberTagView(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> GetMallTags(long mallID, bool isShowGroup = false)
        {
            var response = new MallMemberTagModel();

            var err = "";


            #region BI2.0
            var biConfig = await BIBusiness.GetBIRequestConfig(mallID, "TGL_MemberEliteMallTagV2");
            //查询 用户 标签
            var userListRes = await Mc.Custom.BIAPIClient.APIClient.GetInstance.SPLBIProjectGetMallTagsV2(new BIAPIClient.ContractModel.SPLBIProjectGetUserTagsByMemberIDRequestV2()
            {
                Url = biConfig.APIUrl,
                projectId = biConfig.ProjectId,
                OtherData = biConfig.OtherData,
                biAction = biConfig.Action
            });

            if (userListRes != null && userListRes.Data != null)
            {
                try
                {
                    if (userListRes.Data.defaults != null && userListRes.Data.defaults.Count > 0)
                    {
                        foreach (var groupModel in userListRes.Data.defaults)
                        {
                            foreach (var categoryModel in groupModel.categories)
                            {
                                List<CTag> tagList = categoryModel.tags.Select(e =>
                                {
                                    return new CTag
                                    {
                                        ID = "",
                                        Name = e.value,
                                        TypeID = 2
                                    };
                                }).ToList();
                                response.data.AddRange(tagList);
                            }
                        }
                        response.data2.Add(new TypeModel()
                        {
                            ID = 2,
                            Name = "预设标签",
                        });
                    }

                    if (userListRes.Data.customs != null && userListRes.Data.customs.Count > 0)
                    {
                        foreach (var groupModel in userListRes.Data.customs)
                        {
                            foreach (var categoryModel in groupModel.categories)
                            {
                                List<CTag> tagList = categoryModel.tags.Select(e =>
                                {
                                    return new CTag
                                    {
                                        ID = "",
                                        Name = e.value,
                                        TypeID = 3
                                    };
                                }).ToList();
                                response.data.AddRange(tagList);
                            }
                        }
                        response.data2.Add(new TypeModel()
                        {
                            ID = 3,
                            Name = "自定义标签",
                        });
                    }

                    if (userListRes.Data.thirdParties != null && userListRes.Data.thirdParties.Count > 0)
                    {

                        foreach (var groupModel in userListRes.Data.thirdParties)
                        {
                            foreach (var categoryModel in groupModel.categories)
                            {
                                List<CTag> tagList = categoryModel.tags.Select(e =>
                                {
                                    return new CTag
                                    {
                                        ID = "",
                                        Name = e.value,
                                        TypeID = 4
                                    };
                                }).ToList();
                                response.data.AddRange(tagList);
                            }
                        }
                        response.data2.Add(new TypeModel()
                        {
                            ID = 4,
                            Name = "第三方标签",
                        });
                    }

                    if (response.data.Count > 0)
                    {
                        response.data = response.data.Select(e =>
                        {
                            var se = e.Name.Split(new char[4] { 'C', 'R', 'M', ':' }); // "CRM:");
                            if (se.Length == 2)
                            {
                                e.Name = se[1];
                            }
                            else if (se.Length > 2)
                            {

                                e.Name = e.Name.Substring(4);
                            }
                            return e;
                        }).ToList();

                    }

                }
                catch (Exception ex)
                {
                    return Json(new { success = false, data = response });

                }

            }
            #endregion BI2.0

            #region BI1.0 

            //var tags = BILocalProjectService.Instance(169).GetTags(out err);
            //if (tags != null)
            //{
            //    try
            //    {
            //        if (tags.defaultTags != null && tags.defaultTags.Count > 0)
            //        {
            //            List<CTag> tagList = tags.defaultTags.Select(e =>
            //            {
            //                //var showNames = e.showName.Split(':');
            //                //string showName = "";
            //                //if (showNames.Length == 2)
            //                //{
            //                //    showName = showNames[1];
            //                //}
            //                //else
            //                //{
            //                //    showName = e.showName;
            //                //}
            //                return new CTag
            //                {
            //                    ID = "",
            //                    Name = e.showName,
            //                    TypeID = 2
            //                };
            //            }).ToList();
            //            response.data.AddRange(tagList);
            //            response.data2.Add(new TypeModel()
            //            {
            //                ID = 2,
            //                Name = "预设标签",
            //            });
            //        }

            //        if (tags.customeTags != null && tags.customeTags.Count > 0)
            //        {

            //            List<CTag> tagList = tags.customeTags.Select(e =>
            //            {
            //                return new CTag
            //                {
            //                    ID = "",
            //                    Name = e.Name,
            //                    TypeID = 3
            //                };
            //            }).ToList();
            //            response.data.AddRange(tagList);

            //            response.data2.Add(new TypeModel()
            //            {
            //                ID = 3,
            //                Name = "自定义标签",
            //            });
            //        }
            //        if (tags.handTag != null && tags.handTag.Count > 0)
            //        {
            //            List<CTag> tagList = tags.handTag.Select(e =>
            //            {
            //                return new CTag
            //                {
            //                    ID = "",
            //                    Name = e.tagName,
            //                    TypeID = 4
            //                };
            //            }).ToList();
            //            response.data.AddRange(tagList);

            //            response.data2.Add(new TypeModel()
            //            {
            //                ID = 4,
            //                Name = "第三方标签",
            //            });
            //        }

            //        if (response.data.Count > 0)
            //        {
            //            response.data = response.data.Select(e =>
            //            {
            //                var se = e.Name.Split(new char[4] { 'C', 'R', 'M', ':' }); // "CRM:");
            //                if (se.Length == 2)
            //                {
            //                    e.Name = se[1];
            //                }
            //                else if (se.Length > 2)
            //                {

            //                    e.Name = e.Name.Substring(4);
            //                }
            //                return e;
            //            }).ToList();

            //        }

            //    }
            //    catch (Exception ex)
            //    {
            //        return Json(new { success = false, data = response });

            //    }
            //}

            #endregion BI1.0

            return Json(new { success = true, data = response });



        }

        #endregion

        #region 跑道协议
        /// <summary>
        /// 跑道协议
        /// </summary>
        /// <returns></returns>
        public ActionResult RunwayAgreementList(long mallId)
        {

            return View();
        }
        /// <summary>
        /// 跑道协议视图
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> RunwayAgreementListView(long mallID, string jsFunc, string Title, int pageIndex = 1, int pageSize = 10) {
            var listRet = await baseBusiness.GetRunwayAgreementList(mallID, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item1);
        }
        /// <summary>
        /// 编辑跑道协议
        /// </summary>
        /// <returns></returns>

        public async Task<ActionResult> RunwayAgreementEdit(long mallId, long Id=0)
        {
            var agreement = new RunwayAgreementConfig()
            {
                MallID = mallId
            };
            if (Id>0) 
            {
                var agreementResult = await baseBusiness.GetRunwayAgreement(mallId, Id);
                if (agreementResult.Item1) {
                    agreement = agreementResult.Item2;
                }
            }
            return View(agreement);

        }
        [ValidateInput(false)]
        public async Task<ActionResult> UpdateRunwayAgreement(RunwayAgreementConfig areement) {
            var result = await baseBusiness.UpdateRunwayAgreement(areement);
            return Json(new { success = result.Item1, err = result.Item2
            });
        }
        /// <summary>
        /// 更新协议状态
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> UpdateAgreementStatus(long mallid,long id, BasicStatus status) 
        {
            var result = await baseBusiness.UpdateAgreementStatus(mallid,id, status);
            return Json(new
            {
                success = result.Item1,
                err = result.Item2
            });
        }
        #endregion

        #region 冰激凌博物馆
        /// <summary>
        /// 获取冰激凌博物馆配置
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public async Task<ActionResult> IceCreamMuseumConfig(long mallid) {

            var categoryList = new List<Promotion.Service.ContractModel.PromotionCategoryModel>();
            try
            {
                var categoryRes = await Mc.Promotion.Service.Client.APIClient.GetInstance.GetCategoryListAsync(new Promotion.Service.ContractModel.PromotionCategoryListRequest()
                {
                    UsedForType = Mall.Enum.PromotionUsedForType.Activity,
                    MallID = mallid,
                    ParentID=117
                });
                if (categoryRes.Code == 1)
                {
                    categoryList = categoryRes.Data;
                }
            }
            catch (Exception)
            {
            }
            ViewBag.ActivityCategory = categoryList;
            var config= await baseBusiness.GetTGLIceCreamMuseumConfig(mallid);
            return View(config);
        }
        /// <summary>
        ///修改配置
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        [ValidateInput(false)]
        public async Task<ActionResult> UpdateIceCreamMuseumConfig(TGLIceCreamMuseumConfig config) {
            var result = await baseBusiness.UpdateIceCreamMuseumConfig(config);
            return Json(new
            {
                success = result.Item1,
                err = result.Item2
            });
        }
        #endregion
    }
}