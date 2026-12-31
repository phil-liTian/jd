using Mc.Custom.Entity.HGY;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.Business.HGY;
using Mc.Custom.MP.Repository;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    /// <summary>
    /// 花果园定制开卡
    /// </summary>
    public class HGYController : BaseController
    {
        private static RegisterRewardRepository registerRewardRepository => MongoDB.Repository.RepositoryContainer.Resolve<RegisterRewardRepository>();
        private static RegisterTypeRepository registerTypeRepository => MongoDB.Repository.RepositoryContainer.Resolve<RegisterTypeRepository>();
        private static AutoIncrementedRepository autoIncrementedRepository => MongoDB.Repository.RepositoryContainer.Resolve<AutoIncrementedRepository>();
        private CWGQYBusiness cWGQYBusiness = new CWGQYBusiness();


        #region 定制开卡
        #region 渠道配置
        [CheckPermission(PermissionList.ChannelTypeList)]
        public ActionResult TypeList(long mallid = 10069)
        {
            ViewBag.MallID = mallid;
            return View();
        }

        public async Task<ActionResult> TypeListView(long mallId, Status? status, string name, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await HGYBusiness.GetRegisterTypeList(mallId, status, name, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item2);
        }

        public async Task<ActionResult> RegisterTypeEdit(long mallID, long? id)
        {
            var category = new RegisterType
            {
                MallID = mallID
            };
            if (id.HasValue && id.Value > 0)
            {
                category = await registerTypeRepository.GetAsync(id.Value);
            }
            return View(category);
        }

        public async Task<JsonResult> DoTypeEdit(string formData)
        {
            var flag = false;

            try
            {

                if (!string.IsNullOrEmpty(formData))
                {
                    var model = Newtonsoft.Json.JsonConvert.DeserializeObject<Entity.HGY.RegisterType>(formData);
                    // 判断名称是否已存在
                    if (await registerTypeRepository.ExistsAsync(e => e.Status != Status.Deleted && e.Name == model.Name && e.ID != model.ID))
                    {
                        return Json(new { success = flag, err = $"渠道'{model.Name}'已存在" });
                    }
                    if (model.ID > 0)//编辑
                    {
                        var category = await registerTypeRepository.GetAsync(model.ID);
                        if (category == null)
                        {
                            return Json(new { success = flag, err = "渠道不存在" });
                        }

                        category.Name = model.Name;
                        category.Order = model.Order;
                        category.Url = model.Url;
                        category.UpdateTime = DateTime.Now;
                        category.UpdatorID = Identity.CMSUser.ID;
                        category.Updator = Identity.CMSUser.Name;

                        await registerTypeRepository.UpdateRegisterTypeAsync(category.ID, category);
                        flag = true;
                    }
                    else//新增
                    {
                        model.Status = Status.Normal;
                        model.UpdateTime = model.CreateTime = DateTime.Now;
                        model.UpdatorID = model.CreatorID = Identity.CMSUser.ID;
                        model.Updator = model.Creator = Identity.CMSUser.Name;
                        await registerTypeRepository.InsertAsync(model);
                        flag = true;
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }


        public async Task<JsonResult> UpdateTypeStatus(long id, int status)
        {
            var category = await registerTypeRepository.GetAsync(id);
            if (category == null)
            {
                return JsonResult(new { success = false, message = "修改的信息已不存在!" });
            }
            category.UpdatorID = Identity.CMSUser.ID;
            category.Updator = Identity.CMSUser.Name;
            category.UpdateTime = DateTime.Now;
            if (status == 1)
            {
                category.Status = Mall.Enum.Status.Normal;
            }
            else if (status == 0)
            {
                category.Status = Mall.Enum.Status.Freezed;
            }
            else if (status == -1)
            {
                category.Status = Mall.Enum.Status.Deleted;
            }

            await registerTypeRepository.UpdateRegisterTypeAsync(category.ID, category);
            return JsonResult(new { success = true });
        }
        #endregion

        #region 开卡配置
        [CheckPermission(PermissionList.RewardConfigList)]
        public async Task<ActionResult> RewardConfigList(long mallid = 10069)
        {
            ViewBag.MallID = mallid;
            ViewBag.TypeList = await registerTypeRepository.GetListAsync(e => e.Status == Status.Normal && e.MallID == mallid);
            return View();
        }

        public async Task<ActionResult> RewardConfigListView(long mallId, Status? status, string name, long? typeId,
            string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await HGYBusiness.RewardConfigList(mallId, status, name, typeId, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item2);
        }

        public async Task<ActionResult> RegisterRewardEdit(long mallID, long? id)
        {
            var reward = new RegisterReward
            {
                MallID = mallID
            };
            if (id.HasValue && id.Value > 0)
            {
                reward = await registerRewardRepository.GetAsync(id.Value);
            }
            ViewBag.TypeList = await registerTypeRepository.GetListAsync(e => e.Status == Status.Normal && e.MallID == mallID);
            // 会员等级
            // 卡级别
            var cardConfigListRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest
            {
                MallID = Identity.MallID
            });
            ViewBag.CardTypeList = cardConfigListRes.Data;
            return View(reward);
        }

        public async Task<JsonResult> DoRegisterRewardEdit(string formData)
        {
            var flag = false;

            try
            {

                if (!string.IsNullOrEmpty(formData))
                {
                    var model = Newtonsoft.Json.JsonConvert.DeserializeObject<Entity.HGY.RegisterReward>(formData);
                    var rewardType = await registerTypeRepository.GetAsync(model.TypeID);
                    // 判断名称是否已存在
                    if (await registerRewardRepository.ExistsAsync(e => e.TypeID == model.TypeID && e.Status == Status.Normal && e.StartTime < model.EndTime && e.EndTime > model.StartTime && e.ID != model.ID))
                    {
                        return Json(new { success = flag, err = $"渠道'{rewardType.Name}'开卡配置已存在" });
                    }
                    var env = CommonBLL.IsPublished.ToLower() == "true" ? "" : "-t";
                    if (model.ID > 0)//编辑
                    {
                        var config = await registerRewardRepository.GetAsync(model.ID);
                        if (config == null)
                        {
                            return Json(new { success = flag, err = "开卡配置已存在" });
                        }
                        config.TypeID = rewardType.ID;
                        config.TypeName = rewardType.Name;
                        config.StartTime = model.StartTime;
                        config.EndTime = model.EndTime;
                        config.Url = $"https://m{env}.mallcoo.cn/a/custom/{model.MallID}/hgy/register?lid=" + rewardType.ID;
                        config.Name = model.Name;
                        config.Order = model.Order;
                        config.Description = model.Description;
                        config.IsInitCardType = model.IsInitCardType;
                        config.MallcardType = model.MallcardType;
                        config.IsHasTags = model.IsHasTags;
                        config.Tags = model.Tags;
                        config.IsSendBonus = model.IsSendBonus;
                        config.SendBonus = model.SendBonus;
                        if (!config.IsSendBonus)
                            config.SendBonus = 0;
                        config.IsSendGames = model.IsSendGames;
                        config.SendGames = model.SendGames;
                        if (!config.IsSendGames)
                            config.SendGames = null;
                        model.No = config.No;
                        if (string.IsNullOrEmpty(config.No))
                        {
                            config.No = await autoIncrementedRepository.GetSerialNumberWidthMallID("RegisterReward", "No", model.MallID); ;
                        }
                        if (model.IsSendCoupon && model.SendCoupon != null)
                        {
                            config.IsSendCoupon = model.IsSendCoupon;
                            config.SendCoupon = model.SendCoupon;
                            var couponRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
                            {
                                AddPutInCoupon = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity> {
                                    new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity {
                                        CardVoucherRuleID = model.SendCoupon.ID,
                                        EDMaxGet = model.SendCoupon.Count,
                                        EPEDMaxGet = model.SendCoupon.Count,
                                        EPMaxGet = model.SendCoupon.Count,
                                        IsEDMaxGetInfinite = true,
                                        IsEPEDMaxGetInfinite = true,
                                        IsEPMaxGetInfinite = true,
                                        PutInChannelID =  21,
                                        StoreCount =  model.SendCoupon.Count,
                                        ThirdPartyID = config.No,
                                        Type = (CouponCenter.Enum.CardVoucherType)model.SendCoupon.VoucherType
                                    }
                                },
                                MallID = model.MallID,
                                UserID = Identity.CMSUser.ID,
                                UserName = Identity.CMSUser.Name,
                            });
                            if (couponRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                            {
                                if (couponRes.Data.ItemResult.ContainsKey(config.No))
                                {
                                    model.SendCoupon.VoucherRealID = couponRes.Data.ItemResult[config.No].PutInID.ToString();
                                }
                                else
                                {
                                    return Json(new { success = flag, err = $"券投放失败{couponRes.Message}" });
                                }
                            }
                            else
                            {
                                return Json(new { success = flag, err = $"券投放失败{couponRes.Message}" });
                            }
                        }
                        if (!model.IsSendCoupon && config.IsSendCoupon && !string.IsNullOrEmpty(config.SendCoupon.VoucherRealID))
                        {
                            // 退还券
                            var couponRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
                            {
                                DeletePutInCoupon = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity> {
                                    new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity {
                                        ID = long.Parse(config.SendCoupon.VoucherRealID),
                                        CardVoucherRuleID = config.SendCoupon.ID,
                                        EDMaxGet = config.SendCoupon.Count,
                                        EPEDMaxGet = config.SendCoupon.Count,
                                        EPMaxGet = config.SendCoupon.Count,
                                        IsEDMaxGetInfinite = true,
                                        IsEPEDMaxGetInfinite = true,
                                        IsEPMaxGetInfinite = true,
                                        PutInChannelID =  21,
                                        StoreCount =  config.SendCoupon.Count,
                                        ThirdPartyID = config.No,
                                        Type = (CouponCenter.Enum.CardVoucherType)config.SendCoupon.VoucherType
                                    }
                                },
                                MallID = model.MallID,
                                UserID = Identity.CMSUser.ID,
                                UserName = Identity.CMSUser.Name,
                            });
                            // 不处理结果
                            config.IsSendCoupon = model.IsSendCoupon;
                            config.SendCoupon = null;
                        }
                        if (!model.IsSendCoupon)
                        {
                            config.SendCoupon = null;
                        }

                        config.UpdateTime = DateTime.Now;
                        config.UpdatorID = Identity.CMSUser.ID;
                        config.Updator = Identity.CMSUser.Name;

                        await registerRewardRepository.UpdateRegisterRewardAsync(config.ID, config);
                        flag = true;
                    }
                    else//新增
                    {
                        model.TypeID = rewardType.ID;
                        model.TypeName = rewardType.Name;
                        model.Url = $"https://m{env}.mallcoo.cn/a/custom/{model.MallID}/hgy/register?lid=" + rewardType.ID;
                        model.No = await autoIncrementedRepository.GetSerialNumberWidthMallID("RegisterReward", "No", model.MallID);
                        model.Status = Status.Normal;
                        model.UpdateTime = model.CreateTime = DateTime.Now;
                        model.UpdatorID = model.CreatorID = Identity.CMSUser.ID;
                        model.Updator = model.Creator = Identity.CMSUser.Name;
                        // 券投放
                        if (model.IsSendCoupon)
                        {
                            var couponRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
                            {
                                AddPutInCoupon = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity> {
                                    new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity {
                                        CardVoucherRuleID = model.SendCoupon.ID,
                                        EDMaxGet = model.SendCoupon.Count,
                                        EPEDMaxGet = model.SendCoupon.Count,
                                        EPMaxGet = model.SendCoupon.Count,
                                        IsEDMaxGetInfinite = true,
                                        IsEPEDMaxGetInfinite = true,
                                        IsEPMaxGetInfinite = true,
                                        PutInChannelID =  21,
                                        StoreCount =  model.SendCoupon.Count,
                                        ThirdPartyID = model.No,
                                        Type = (CouponCenter.Enum.CardVoucherType)model.SendCoupon.VoucherType
                                    }
                                },
                                MallID = model.MallID,
                                UserID = Identity.CMSUser.ID,
                                UserName = Identity.CMSUser.Name,
                            });
                            if (couponRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                            {
                                if (couponRes.Data.ItemResult.ContainsKey(model.No))
                                {
                                    model.SendCoupon.VoucherRealID = couponRes.Data.ItemResult[model.No].PutInID.ToString();
                                }
                                else
                                {
                                    return Json(new { success = flag, err = $"券投放失败{couponRes.Message}" });
                                }
                            }
                            else
                            {
                                return Json(new { success = flag, err = $"券投放失败{couponRes.Message}" });
                            }
                        }
                        await registerRewardRepository.InsertAsync(model);
                        flag = true;
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }


        public async Task<JsonResult> UpdateRegisterRewardEditStatus(long id, int status)
        {
            var category = await registerTypeRepository.GetAsync(id);
            if (category == null)
            {
                return JsonResult(new { success = false, message = "修改的信息已不存在!" });
            }
            category.UpdatorID = Identity.CMSUser.ID;
            category.Updator = Identity.CMSUser.Name;
            category.UpdateTime = DateTime.Now;
            if (status == 1)
            {
                category.Status = Mall.Enum.Status.Normal;
            }
            else if (status == 0)
            {
                category.Status = Mall.Enum.Status.Freezed;
            }
            else if (status == -1)
            {
                category.Status = Mall.Enum.Status.Deleted;
            }
            await registerTypeRepository.UpdateRegisterTypeAsync(category.ID, category);
            return JsonResult(new { success = true });
        }
        #endregion
        #endregion

        #region 客服台满赠
        /// <summary>
        /// 满赠列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.IncentiveList)]
        public ActionResult IncentiveList(long mallid = 10069)
        {
            return View();
        }

        /// <summary>
        ///  满赠列表 View
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="activityName"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ActionResult> IncentiveListView(long mallId, string activityName, DateTime? startTime,
                DateTime? endTime)
        {
            var incentiveListRes = await Mc.Incentive.Service.Client.APIClient.GetInstance.GetIncentiveInfoListAsync(new Incentive.Service.ContractModel.DTO.V1.Rule.GetIncentiveBaseListParam
            {
                IncentiveType = 2,
                MallID = mallId,
                PageIndex = 1,
                PageSize = 100,
            });
            var incentiveList = incentiveListRes.Data ?? new List<Incentive.Service.ContractModel.DTO.V1.Rule.GetIncentiveBaseListModel>();
            if (!string.IsNullOrEmpty(activityName))
            {
                incentiveList = incentiveList.Where(e => e.Name.Contains(activityName.Trim())).ToList();
            }
            if (startTime.HasValue && endTime.HasValue)
            {
                incentiveList = incentiveList.Where(e => startTime <= e.EnableEndTime && endTime >= e.EnableBeginTime).ToList();
            }
            return View(incentiveList);
        }

        /// <summary>
        /// 满赠参与页面
        /// </summary>
        /// <param name="id">满赠活动ID</param>
        /// <returns></returns>
        public async Task<ActionResult> JoinIncentive(long mallId, long id)
        {
            var incentiveInfo = await Mc.Incentive.Service.Client.APIClient.GetInstance.GetIncentiveBaseInfoByIDAsync(new Incentive.Service.ContractModel.DTO.V1.Rule.GetIncentiveBaseInfoByIDParam
            {
                IBRID = id,
                MallID = mallId
            });
            var ruleList = await Mc.Incentive.Service.Client.APIClient.GetInstance.GetIARListByIBRIDAsync(new Incentive.Service.ContractModel.DTO.V1.Rule.GetIARListByIBRIDParam
            {
                MallID = mallId,
                IBRID = id,
                PageIndex = 1,
                PageSize = 20
            });
            incentiveInfo.Data = incentiveInfo.Data ?? new Incentive.Service.ContractModel.DTO.V1.Rule.GetIncentiveBaseInfoByIDModel();
            ViewBag.RuleList = ruleList.Data ?? new List<Incentive.Service.ContractModel.DTO.V1.Rule.GetIARListByIBRIDModel>();
            return View(incentiveInfo.Data);
        }


        /// <summary>
        /// 用户消费列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="rid"></param>
        /// <param name="iarid"></param>
        /// <param name="mobile"></param>
        /// <param name="cardNo"></param>
        /// <returns></returns>
        public async Task<ActionResult> UserConsumeListView(long mallId, long rid, long iarid, string mobile, string cardNo)
        {
            if (string.IsNullOrEmpty(mobile) && string.IsNullOrEmpty(cardNo))
            {
                return View(new List<Incentive.Service.ContractModel.DTO.V1.Rule.GetCBHByPageModel>());
            }
            var card_res = await Mc.ClientUser.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = mallId,
                CardNO = cardNo,
                Mobile = mobile
            });
            if (card_res.Code != 1)
            {
                return View(new List<Incentive.Service.ContractModel.DTO.V1.Rule.GetCBHByPageModel>());
            }

            var consumeList = await Mc.Incentive.Service.Client.APIClient.GetInstance.GetCBHByPageAsync(new Incentive.Service.ContractModel.DTO.V1.Rule.GetCBHByPageParam
            {
                MallID = mallId,
                IBRID = rid,
                IARID = iarid,
                PageIndex = 1,
                PageSize = 100,
                UserID = card_res.Data.UID
            });
            ViewBag.SelectUID = card_res.Data.UID;
            return View(consumeList.Data ?? new List<Incentive.Service.ContractModel.DTO.V1.Rule.GetCBHByPageModel>());
        }

        public async Task<JsonResult> DoJoinIncentive(long mallId, long iarid, long ibrid, int count, long uid, List<long> ticketIDS)
        {
            var res = await Mc.Incentive.Service.Client.APIClient.GetInstance.SubmitOrderAsync(new Incentive.Service.ContractModel.DTO.V1.Order.SubmitOrderParam
            {
                IARID = iarid,
                MallID = mallId,
                DataSource = DataSource.Web,
                IBRID = ibrid,
                SendIARCount = count,
                UserID = uid,
                SmallTicketIDList = ticketIDS
            });
            if (res.Code == Incentive.Service.Code.ServiceCode.Success)
            {
                return Json(new { success = true });
            }
            return Json(new { success = false, err = res.Message });
        }
        #endregion
        public async Task<ActionResult> CWGDetail(long mallid)
        {
            if (mallid <= 0)
            {
                mallid = Identity.MallID;
            }
            // 会员等级
            // 卡级别
            var cardConfigListRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest
            {
                MallID = Identity.MallID
            });
            ViewBag.CardTypeList = cardConfigListRes.Data;
            ViewBag.Detail =await cWGQYBusiness.GetDetail(mallid);
            return View();
        }
        public async Task<JsonResult> SaveCWG(CWGQY entity)
        {
            var result = await cWGQYBusiness.SaveCWGQY(entity);
            return Json(new { success = result.Item1, msg = result.Item2 });
        }
    }
}