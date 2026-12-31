using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Custom.Entity.Survey;
using Mc.Custom.Enum;
using Mc.Custom.Enum.Survey;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Code;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class SurveyController : BaseController
    {
        // GET: Survey
        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.SurveyActivityList)]
        public ActionResult SurveyList(long mallid = 10008)
        {
            return View();
        }
        /// <summary>
        /// 列表视图
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="status"></param>
        /// <param name="keyword"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.SurveyActivityList)]
        public async Task<ActionResult> SurveyListView(long mallId, string name,string SurveyID, SurveyStatus? status, DateTime? startTime, DateTime? endTime,
            string jsFunc, int pageIndex = 1, int pageSize = 10)
        {

            var listRet = await SurveyBusiness.GetSurveyActivityList(mallId, name, SurveyID, status, startTime, endTime, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item2);
        }
        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.SurveyActivityEdit)]
        public async Task<ActionResult> SurveyEdit(long mallid, long? id)
        {
            var survey = new SurveyActivity
            {
                MallID = mallid,
                ID = 0,
                RewardUpperLimit=1
            };
            if (id.HasValue && id.Value > 0)
            {
                survey = await SurveyBusiness.GetSurveyActivityById(id.Value);
                // 查询券的实时剩余库存
                if (survey.IsRewardCoupon)
                {
                    if (survey.CouponRuleList != null && survey.CouponRuleList.Count > 0)
                    {
                        var rulesRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleListAsync(new GetCouponRuleListParam
                        {
                            GetCouponRuleInList = survey.CouponRuleList.Select(e =>
                            {
                                return new GetCouponRuleList_In
                                {
                                    CVRID = e.RuleID,
                                    PutInID = e.PutID
                                };
                            }).ToList()
                        });
                        if (rulesRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            foreach (var ruleCoupon in rulesRes.Data.GetCouponRuleOutList)
                            {
                                var surveyItemCoupon = survey.CouponRuleList.FirstOrDefault(e => e.RuleID == ruleCoupon.ID);
                                if (surveyItemCoupon != null)
                                {
                                    surveyItemCoupon.StoreCount = ruleCoupon.StoreCount;
                                    surveyItemCoupon.StoreOverCount = ruleCoupon.StoreOverGount;
                                    surveyItemCoupon.PutInCount = ruleCoupon.PutInStoreCount;
                                    surveyItemCoupon.RemainCount = ruleCoupon.PutInStoreOverGount;
                                    surveyItemCoupon.Type = ruleCoupon.Type;
                                }
                            }
                        }
                    }

                }
            }
            return View(survey);
        }
        /// <summary>
        /// 保存编辑
        /// </summary>
        /// <param name="surveyActivity"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [CheckPermission(PermissionList.SurveyActivityEdit)]
        public async Task<JsonResult> DoSurveyEdit(SurveyActivity surveyActivity)
        {
            var flag = false;
            try
            {
                if (surveyActivity.ID > 0)
                {
                    var survey = await SurveyBusiness.GetSurveyActivityById(surveyActivity.ID);
                    if (survey == null)
                    {

                        return Json(new { success = flag, err = "编辑的问卷活动不存在" });
                    }
                    #region 不变的参数
                    surveyActivity.ActivityNo = survey.ActivityNo;
                    surveyActivity.Creator = survey.Creator;
                    surveyActivity.CreatorID = survey.CreatorID;
                    surveyActivity.CreateTime = survey.CreateTime;
                    #endregion
                    #region 更新修改人
                    surveyActivity.UpdateTime = DateTime.Now;
                    surveyActivity.UpdatorID = Identity.CMSUser.ID;
                    surveyActivity.Updator = Identity.CMSUser.Name;
                    #endregion
                    // 券相关操作
                    if (!surveyActivity.IsRewardCoupon)
                    {
                        surveyActivity.CouponRuleList = new List<PutInCoupon>();
                    }
                    var cindex = 1;
                    if (surveyActivity.CouponRuleList.Count > 0)
                    {
                        // 调整库存
                        var updateCoupons = surveyActivity.CouponRuleList.Where(e => e.UpdatePutInCount.HasValue && e.UpdatePutInCount.Value != 0).ToList();
                        if (updateCoupons != null && updateCoupons.Count > 0)
                        {
                            var updatePutInCoupons = updateCoupons.Select(e =>
                            {
                                return new PutInCouponEntity
                                {
                                    ID = e.PutID,
                                    CardVoucherRuleID = e.RuleID,
                                    //EDMaxGet = e.RemainCount + e.UpdatePutInCount.Value,
                                    //EPMaxGet = e.RemainCount + e.UpdatePutInCount.Value,
                                    IsEPMaxGetInfinite = true,
                                    IsEDMaxGetInfinite = true,
                                    PutInChannelID = 11,
                                    StoreCount = e.UpdatePutInCount.Value,
                                    ThirdPartyID = surveyActivity.ActivityNo,
                                    ThirdPartyItemID = (cindex++),
                                    ThirdPartyName = surveyActivity.SurveyName,
                                    Type = e.Type
                                };
                            }).ToList();
                            // 券投放操作
                            var updatePutInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
                            {
                                UpdatePutInCoupon = updatePutInCoupons,
                                MallID = surveyActivity.MallID,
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
                                   // putInCoupon.RemainCount += putInCoupon.UpdatePutInCount.Value;
                                    putInCoupon.PutInCount += putInCoupon.UpdatePutInCount.Value;
                                }
                            }
                            else
                            {
                                return Json(new { success = flag, err = $"券投放库存修改失败{updatePutInRes.Message}" });
                            }
                        }
                        // 新增投放券
                        var addCoupons = surveyActivity.CouponRuleList.Where(e => e.PutID <= 0).ToList();
                        if (addCoupons != null && addCoupons.Count > 0)
                        {
                            var putInCoupons = addCoupons.Select(e =>
                            {
                                return new PutInCouponEntity
                                {
                                    CardVoucherRuleID = e.RuleID,
                                    //EDMaxGet = e.PutInCount,
                                    //EPMaxGet = e.PutInCount,
                                    IsEPMaxGetInfinite = true,
                                    IsEDMaxGetInfinite = true,
                                    PutInChannelID = 11,
                                    StoreCount = e.PutInCount,
                                    ThirdPartyID = surveyActivity.ActivityNo,
                                    ThirdPartyItemID = (cindex++),
                                    ThirdPartyName = surveyActivity.SurveyName,
                                    Type = e.Type
                                };
                            }).ToList();
                            // 券投放操作
                            var putInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
                            {
                                AddPutInCoupon = putInCoupons,
                                MallID = surveyActivity.MallID,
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
                    await SurveyBusiness.Update(surveyActivity);
                    flag = true;
                }
                else
                {
                    var cindex = 1;
                    surveyActivity.ActivityNo = await SurveyBusiness.GenerateActivityNo(surveyActivity.MallID);
                    if (surveyActivity.IsRewardCoupon)
                    {
                        var putInCoupons = surveyActivity.CouponRuleList.Select(e =>
                        {
                            return new PutInCouponEntity
                            {
                                CardVoucherRuleID = e.RuleID,
                                //EDMaxGet = e.PutInCount,
                                //EPMaxGet = e.PutInCount,
                                IsEPMaxGetInfinite = true,
                                IsEDMaxGetInfinite = true,
                                PutInChannelID = 11,
                                StoreCount = e.PutInCount,
                                ThirdPartyID = surveyActivity.ActivityNo,
                                ThirdPartyItemID = (cindex++),
                                ThirdPartyName = surveyActivity.SurveyName,
                                Type = e.Type
                            };
                        }).ToList();
                        // 券投放操作
                        var putInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
                        {
                            AddPutInCoupon = putInCoupons,
                            MallID = surveyActivity.MallID,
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
                                var putInCoupon = surveyActivity.CouponRuleList.FirstOrDefault(e => e.RuleID == putInData.CardVoucherRuleID);
                                putInCoupon.PutID = putInData.PutInID;
                            }
                        }
                        else
                        {
                            return Json(new { success = flag, err = $"券投放失败{putInRes.Message}" });
                        }
                    }
                    surveyActivity.UpdateTime = surveyActivity.CreateTime = DateTime.Now;
                    surveyActivity.UpdatorID = surveyActivity.CreatorID = Identity.CMSUser.ID;
                    surveyActivity.Updator = surveyActivity.Creator = Identity.CMSUser.Name;
                    await SurveyBusiness.Insert(surveyActivity);
                    flag = true;
                }
            }
            catch (Exception ex)
            {

                return Json(new { success = flag, err = ex.Message });
            }
            return Json(new { success = flag });
        }

        // GET: Survey
        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.SurveyRecord)]
        public ActionResult RecordList(long? sid,long mallid = 10008)
        {
            ViewBag.sid = sid;
            return View();
        }

        /// <summary>
        /// 列表视图
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="status"></param>
        /// <param name="keyword"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.SurveyRecord)]
        public async Task<ActionResult> RecordListView(long mallId, string surveyMobile, string surveyCardNo, long? sId,int? rewardType,int? rewardValue,
            string jsFunc, int pageIndex = 1, int pageSize = 10)
        {

            var listRet = await SurveyBusiness.GetSurveyRecordList(mallId, surveyMobile, surveyCardNo, sId, rewardType, rewardValue, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item2);
        }
        /// <summary>
        /// 奖励详情
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="rId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.SurveyRecord)]
        public async Task<ActionResult> RewardRecordListView(long mallId,long rId)
        {
            var Record = await SurveyBusiness.GetSurveyRecordByID(mallId, rId);
            return View(Record);
        }
        /// <summary>
        /// 重发奖励
        /// </summary>
        /// <param name="rewardType">奖励类型</param>
        /// <param name="rId">记录id</param>
        /// <param name="rewardId">奖励id：积分的id=0</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.SurveyRepeatSendReward)]
        public async Task<ActionResult> RepeatSendReward(long mallId, Enum.RewardType rewardType,long rId,long rewardId)
        {
            var Record = await SurveyBusiness.GetSurveyRecordByID(mallId, rId);
            var message = "";
            switch (rewardType)
            {
                case Enum.RewardType.Bonus:
                    if (!Record.IsRewardBonus) {
                        return Json(new { success = false, err = "该问卷活动没有该项奖励" });
                    }
                    await RewardBonus(Record);
                    break;
                case Enum.RewardType.Game:
                    if (!Record.IsRewardGame)
                    {
                        return Json(new { success = false, err = "该问卷活动没有该项奖励" });
                    }
                    message = await RewardGames(Record, rewardId);
                    if (!string.IsNullOrEmpty(message))
                    {
                        return Json(new { success = false, err = message });
                    };
                    break;
                case Enum.RewardType.Coupon:
                    if (!Record.IsRewardCoupon)
                    {
                        return Json(new { success = false, err = "该问卷活动没有该项奖励" });
                    }
                    message = await RewardCoupon(Record, rewardId);
                    if (!string.IsNullOrEmpty(message)){
                        return Json(new { success = false, err = message });
                    };
                    break;
                default:
                    return Json(new { success = false, err = "该问卷活动没有该项奖励" });
            }
            return Json(new { success = true });
        }
        /// <summary>
        /// 送积分
        /// </summary>
        /// <param name="record"></param>
        /// <param name="activity"></param>
        /// <returns></returns>
        public static async Task<string> RewardBonus(SurveyRecord record)
        {
            if (record.IsRewardBonusSuccess)
            {
                return "该奖励已发送，请误重复发送";
            }
            var modifyRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest
            {
                Bonus = record.RewardBonus,
                BonusAction = ClientUser.Enum.BonusAction.Others,
                Reason = $"定制问卷答题送积分_{record.SurveyName}【{record.ActivityID}】",
                BonusTime = DateTime.Now,
                CreatorID = record.SurveyUID,// record.BeInviteUID,
                MallID = record.MallID,
                UserID = record.SurveyUID,// record.InviteUID,
                RefID = $"DZSurvey_{record.SurveyNo}"
            });
            var rewardLog = new RewardLog
            {
                Count = record.RewardBonus,
                Name = "积分",
                RewardType = Enum.RewardType.Bonus,
                OperaterID = record.SurveyUID,
                OperaterName = record.SurveyUName,
                CreateTime = DateTime.Now,
                ErrorMsg = modifyRes.Message,
            };
            if (modifyRes.Code == 1)
            {
                rewardLog.IsSuccess = true;
                record.IsRewardBonusSuccess = true;
            }
            else
            {
                rewardLog.IsSuccess = false;
                record.IsRewardBonusSuccess = false;
            }
            await SurveyBusiness.findOneAndUpdateRecord(e => e.ID == record.ID, Builders<SurveyRecord>.Update.Set(x => x.IsRewardBonusSuccess, record.IsRewardBonusSuccess).Push(x => x.RewardBonusLog, rewardLog));
            return "";
        }
        /// <summary>
        /// 送券
        /// </summary>
        /// <param name="record"></param>
        /// <param name="activity"></param>
        /// <returns></returns>
        public static async Task<string> RewardCoupon(SurveyRecord record, long rewardId)
        {
            var couponRule = record.RewardCouponList.Where(x => x.PutID == rewardId).FirstOrDefault();
            if (couponRule == null)
            {
                return "该问卷活动没有该项奖励";
            }
            if (couponRule.IsSuccess)
            {
                return "该奖励已发送，请误重复发送";
            }
            var ruleIndex = record.RewardCouponList.IndexOf(couponRule);
            var userCouponList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
            for (int i = 0; i < couponRule.Count; i++)
            {
                userCouponList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo
                {
                    CardNo = record.SurveyCardNo,
                    Mobile = record.SurveyMobile,
                    PICMID = couponRule.PutID,
                    UserID = record.SurveyUID,
                    UserName = record.SurveyUName,
                    TraceID = record.ID.ToString() + "-DZ-S" + "-" + ruleIndex + "-" + i,
                    BussinessID = record.SurveyNo
                });
            }
            var sendRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam
            {
                MallID = record.MallID,
                ReceiveState = CouponCenter.Enum.ReceiveState.Receive,
                ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Questionnaire,
                IsAllSuccess = true,
                ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web,
                UserList = userCouponList
            });
            var rewardLog = new RewardLog
            {
                Count = couponRule.Count,
                Name = couponRule.Name,
                RewardType = Enum.RewardType.Coupon,
                OperaterID = record.SurveyUID,
                OperaterName = record.SurveyUName,
                CreateTime = DateTime.Now,
                ErrorMsg = sendRes.Message
            };
            if (sendRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
            {
                rewardLog.IsSuccess = true;
                couponRule.CouponList = sendRes.Data.Select(e => new CouponItem
                {
                    ID = e.CVIID,
                    VCode = e.VCode,
                    EnableTime = e.EnableTime,
                    ExpiredTime = e.OverdueTime
                }).ToList();
                couponRule.IsSuccess = true;
                // 减库存
                await SurveyBusiness.findOneAndUpdateActivity(e => e.ID == record.ActivityID, Builders<SurveyActivity>.Update.Inc(e => e.CouponRuleList[ruleIndex].RemainCount, -couponRule.Count));
            }
            else
            {
                rewardLog.IsSuccess = false;
                couponRule.IsSuccess = false;
            }
            if (record.RewardCouponList.Count(x => x.IsSuccess == false) == record.RewardCouponList.Count())
            {
                record.RewardCouponStatus = RewardStatus.Fail;
            }
            else if (record.RewardCouponList.Count(x => x.IsSuccess == true) == record.RewardCouponList.Count())
            {
                record.RewardCouponStatus = RewardStatus.Success;
            }
            else
            {
                record.RewardCouponStatus = RewardStatus.PartialSuccess;
            }
            couponRule.RewardCouponLog.Add(rewardLog);
            await SurveyBusiness.findOneAndUpdateRecord(e => e.ID == record.ID, Builders<SurveyRecord>.Update.Set(x => x.RewardCouponList, record.RewardCouponList).Set(x => x.RewardCouponStatus, record.RewardCouponStatus));
            return "";
        }
        /// <summary>
        /// 送游戏
        /// </summary>
        /// <param name="record"></param>
        /// <param name="activity"></param>
        /// <returns></returns>
        public static async Task<string> RewardGames(SurveyRecord record, long rewardId)
        {
            var game = record.RewardGameList.Where(x => x.ID == rewardId).FirstOrDefault();
            if (game == null)
            {
                return "该问卷活动没有该项奖励";
            }
            if (game.IsSuccess)
            {
                return "该奖励已发送，请误重复发送";
            }
            var ruleIndex = record.RewardGameList.IndexOf(game);
            var lotteryRes = await Mc.Lottery.Service.Client.APIClient.GetInstance.AddUserChance(new Lottery.ContractModel.DTO.AddUserChanceParam
            {
                BiID = game.ID,
                ChanceType = Lottery.Enum.ChanceType.Largess,
                Count = game.Count,
                MallID = record.MallID,
                UserID = record.SurveyUID
            });
            var rewardLog = new RewardLog
            {
                Count = game.Count,
                Name = game.Name,
                RewardType = Enum.RewardType.Game,
                OperaterID = record.SurveyUID,
                OperaterName = record.SurveyUName,
                CreateTime = DateTime.Now,
                ErrorMsg = lotteryRes.Message
            };
            if (lotteryRes.Code == Lottery.Enum.Code.Success)
            {
                rewardLog.IsSuccess = true;
                game.IsSuccess = true;
            }
            else
            {
                rewardLog.IsSuccess = false;
                game.IsSuccess = false;
            }
            if (record.RewardGameList.Count(x => x.IsSuccess == false) == record.RewardGameList.Count())
            {
                record.RewardGameStatus = RewardStatus.Fail;
            }
            else if (record.RewardGameList.Count(x => x.IsSuccess == true) == record.RewardGameList.Count())
            {
                record.RewardGameStatus = RewardStatus.Success;
            }
            else
            {
                record.RewardGameStatus = RewardStatus.PartialSuccess;
            }
            game.RewardGameLog.Add(rewardLog);
            await SurveyBusiness.findOneAndUpdateRecord(e => e.ID == record.ID, Builders<SurveyRecord>.Update.Set(x => x.RewardGameStatus, record.RewardGameStatus).Set(x => x.RewardGameList, record.RewardGameList));
            return "";
        }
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
        [CheckPermission(PermissionList.SurveyRecord)]
        public async Task<ActionResult> ExportRecordList(long mallId, string surveyMobile, string surveyCardNo, long? sId, int? rewardType, int? rewardValue)
        {

            #region 直接下载
            try
            {
                var listRet = await SurveyBusiness.GetSurveyRecordList(mallId, surveyMobile, surveyCardNo, sId, rewardType, rewardValue);

                using (var stream = new ExportUtil().Export(GetRecordListTable(listRet.Item2)))
                {
                    var fileName = string.Format("问卷活动奖励{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }
        public DataTable GetRecordListTable(List<SurveyRecord> records)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("用户名", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("会员卡号", typeof(string));
            dt.Columns.Add("领取时间", typeof(string));
            dt.Columns.Add("积分领取状态", typeof(string));
            dt.Columns.Add("券领取状态", typeof(string));
            dt.Columns.Add("抽奖机会领取状态", typeof(string));
            if (records != null)
            {
                foreach (var record in records)
                {
                    DataRow dr = dt.NewRow();
                    dr["用户名"] = record.SurveyUName;
                    dr["手机号"] = record.SurveyMobile;
                    dr["会员卡号"] = record.SurveyCardNo;
                    dr["领取时间"] = record.SurveyTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                    if (record.IsRewardBonus)
                    {
                        if (!record.IsSendReward)
                        {
                            dr["积分领取状态"] = "已达上限";
                        }
                        else if (record.IsRewardBonusSuccess)
                        {

                            dr["积分领取状态"] = "发放成功";
                        }
                        else {

                            dr["积分领取状态"] = "发放失败";
                        }
                    }
                    else {
                        dr["积分领取状态"] = "无";
                    }
                    if (record.IsRewardCoupon)
                    {

                        if (!record.IsSendReward)
                        {
                            dr["券领取状态"] = "已达上限";
                        }
                        else {
                            dr["券领取状态"] = record.RewardCouponStatus==0?"--": record.RewardCouponStatus.GetDesc();
                        }
                    }
                    else {

                        dr["券领取状态"] = "无";
                    }
                    if (record.IsRewardGame)
                    {

                        if (!record.IsSendReward)
                        {
                            dr["抽奖机会领取状态"] = "已达上限";
                        }
                        else
                        {
                            dr["抽奖机会领取状态"] = record.RewardGameStatus==0?"--": record.RewardGameStatus.GetDesc();
                        }
                    }
                    else
                    {

                        dr["抽奖机会领取状态"] = "无";
                    }
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }
        #region  组合问卷
        /// <summary>
        /// 组合问卷
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public ActionResult SurveyGroupList(long mallId) 
        {
            return View();
        }
        /// <summary>
        /// 组合问卷视图
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="name"></param>
        /// <param name="SurveyID"></param>
        /// <param name="status"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ActionResult> SurveyGroupListView(long mallId, string name,string jsFunc, int pageIndex = 1, int pageSize = 10) 
        {
            var listRet = await SurveyBusiness.GetSurveyGroupActivityList(mallId, name, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item2);
        }

        public async Task<ActionResult> SurveyGroupEdit(long mallId,long Id=0) {
            var activity = await SurveyBusiness.GetSurveyGroupActivity(mallId, Id);
            if (activity==null) {
                activity = new SurveyGroupActivity()
                {
                    Activities = await SurveyBusiness.GetSelectableActivityInfo(mallId),
                    ActivityIds = new List<long>(),
                    MallID=mallId
                };
            }
            return View(activity);
        }
        /// <summary>
        /// 组合问卷
        /// </summary>
        /// <param name="activity"></param>
        /// <returns></returns>
        public async Task<ActionResult> DoSurveyGroupEdit(SurveyGroupActivity activity) {
            activity.UpdateTime = activity.CreateTime = DateTime.Now;
            activity.UpdatorID = activity.CreatorID = Identity.CMSUser.ID;
            activity.Updator = activity.Creator = Identity.CMSUser.Name;
            var result = await SurveyBusiness.updateSurveyGroupActivity(activity);
            return Json(new { success = result.Item1, err = result.Item2 });
        }
        #endregion
    }
}