using Mc.Coupon.API.ClientCode;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.BIAPIClient.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository.Coupon;
using Mc.Custom.ClientApp.Repository.Survey;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.CDGHTD;
using Mc.Custom.ClientApp.Service.ContractModel.Coupons;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.ClientApp.Service.ContractModel.TGL;
using Mc.Custom.Entity.CDGHTD;
using Mc.Custom.Entity.Survey;
using Mc.Custom.Entity.TGL;
using Mc.Custom.Entity.TGL.SportData;
using Mc.Custom.Enum;
using Mc.Custom.Enum.Coupon;
using Mc.Custom.Util;
using Mc.MallCardHelper;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class TGLService : BaseBusiness
    {
        private static SurveyActivityRepo surveyActivityRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<SurveyActivityRepo>(); }
        }
        private static SurveyRecordRepo surveyRecordRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<SurveyRecordRepo>(); }
        }
        private static RedisCacheService redisCacheService = new RedisCacheService();

        private static MLong_CustomRepostory<TGLHomeConfig> homgConfigRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<TGLHomeConfig>>();

        private static MLong_CustomRepostory<DollMachineConfig> DollMachineConfigRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<DollMachineConfig>>();
        private static MLong_CustomRepostory<DollMachineRecord> DollMachineRecordRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<DollMachineRecord>>();

        private static MLong_CustomRepostory<TGLComponentsConfig> componentsConfigRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<TGLComponentsConfig>>();
        private static MLong_CustomRepostory<TGLTagContent> tagConfigRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<TGLTagContent>>();
        private static MLong_CustomRepostory<TGLBonusConfig> bonusConfigRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<TGLBonusConfig>>();

        private static Lazy<CouponCancelUseRecordRepo> couponCancelUseRecordRepo => new Lazy<CouponCancelUseRecordRepo>(() =>
        {
            return RepositoryContainer.Resolve<CouponCancelUseRecordRepo>();
        });

        // 贝塔用户绑定
        private static MLong_CustomRepostory<BetaUserBinging> betaUserBingingRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<BetaUserBinging>>();

        // 里程奖励配置
        private static MLong_CustomRepostory<TGLSportConfig> sportConfigRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<TGLSportConfig>>();

        // 里程奖励 领取记录
        private static MLong_CustomRepostory<TGLSportsRewardLog> sportRewardLogRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<TGLSportsRewardLog>>();

        // 运动记录
        private static MString_CustomRepostory<TGLSportsRecordData> sportRecordDataRepostory => RepositoryContainer.Resolve<MString_CustomRepostory<TGLSportsRecordData>>();

        private static Lazy<CouponSyncService<TrdCMSOutClearOrCancelParamModel>> couponSyncService => new Lazy<CouponSyncService<TrdCMSOutClearOrCancelParamModel>>();
        /// <summary>
        /// 跑道协议配置
        /// </summary>
        private static MLong_CustomRepostory<RunwayAgreementConfig> runwayAgreementConfigRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<RunwayAgreementConfig>>();
        /// <summary>
        /// 跑道协议确认记录
        /// </summary>
        private static MLong_CustomRepostory<RunwayAgreementConfirm> runwayAgreementConfirmRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<RunwayAgreementConfirm>>();

        /// <summary>
        ///组合问卷
        /// </summary>
        private static MLong_CustomRepostory<SurveyGroupActivity> surveyGroupActivityRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<SurveyGroupActivity>>();
        public async Task<ResponseModel<string>> GetGroupSurvey(GroupSurveyRequest request,long UID) {
            // 查询答题者信息
            var UCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = request.Mallid,
                UserID = UID
            });
            if (UCardRes.Code != 1)
            {
                return new ResponseModel<string>()
                {
                    Code = UCardRes.Code,
                    Message = UCardRes.Message
                };
            }
            var activitys = new List<SurveyActivity>();
            if (request.GroupId.HasValue && request.GroupId > 0)
            {
                var groupActivity = await surveyGroupActivityRepostory.GetAsync(x => x.MallID == request.Mallid && x.ID == request.GroupId);
                if (groupActivity==null) {
                    return new ResponseModel<string>()
                    {
                        Code = 0,
                        Message = "组合问卷异常"
                    };
                }
                activitys = await surveyActivityRepo.GetSurveyActivityByActivityIds(request.Mallid, groupActivity.ActivityIds);
                if (activitys == null || activitys.Count <= 0)
                {
                    return new ResponseModel<string>()
                    {
                        Code = 0,
                        Message = "没有配置问卷活动"
                    };
                }
            }
            else 
            {
                //获取商场活动
                activitys = await surveyActivityRepo.GetSurveyActivityByMallID(request.Mallid);
                if (activitys == null || activitys.Count <= 0)
                {
                    return new ResponseModel<string>()
                    {
                        Code = 0,
                        Message = "该商场没有配置问卷活动"
                    };
                }
            }
            //参加过的活动
            var joinActivitys = surveyRecordRepo.GetJoinActivtiyIdByUserId(request.Mallid, UID, activitys.Select(x => x.ID).ToList());
            if (joinActivitys != null && joinActivitys.Count > 0 && joinActivitys.Exists(x => x.Count > 0))
            {
                return new ResponseModel<string>()
                {
                    Code = 0,
                    Message = "您已参与过调研活动"
                };
            }
            //活动消耗量
            var consumeActivitys = surveyRecordRepo.GetRecordCountByActivityId(activitys.Select(x => x.ID).ToList());
            if (consumeActivitys!=null&& consumeActivitys.Count>0) {
                foreach (var item in consumeActivitys)
                {
                    var activityItem = activitys.FirstOrDefault(x => x.ID == item.ActivityID);
                    if (activityItem != null&& activityItem.Count!=null&& activityItem.Count>0) {
                        if (activityItem.Count-item.Count<=0) {
                            activitys.Remove(activityItem);
                            continue;
                        }
                    }
                    if (joinActivitys != null && joinActivitys.Count > 0 && activityItem.RewardUpperLimit != 0)
                    {
                        var joinActtivity = joinActivitys.FirstOrDefault(x => x.ActivityID == item.ActivityID);
                        if (joinActtivity != null && joinActtivity.Count >= activityItem.RewardUpperLimit)
                        {
                            activitys.Remove(activityItem);
                        }
                    }
                }
            }
            SurveyActivity activity = null;
            if (activitys==null || activitys.Count <= 0) 
            {
                return new ResponseModel<string>()
                {
                    Code = 0,
                    Message = "没有可参加的问卷活动"
                };
            }
            if (activitys.Count == 1) {
                activity = activitys[0];
            }
            else {
                var index = GetNonce(activitys.Count);
                activity = activitys[index];
            }
            var configRes = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest { MallID = request.Mallid, ConfigKey = "TGLSiteDomain_YD" });
            if (configRes.Code != 1)
            {
                return new ResponseModel<string>()
                {
                    Code = 0,
                    Message = "第三方链接不存在"
                };
            }
            return new ResponseModel<string>()
            {
                Code = 1,
                Data = $"{configRes.Data.ConfigValue}?surveyId={activity.SurveyId}&sourceId={(string.IsNullOrEmpty(activity.SourceId) ? "def" : activity.SourceId)}&openId={UID}-{activity.ID}",
            };

        }
        /// <summary>
        /// 获取6位随机数
        /// </summary>
        /// <returns></returns>
        private int GetNonce(int length)
        {
            Random rd = new Random();
            return rd.Next(0, length);
        }
        /// <summary>
        /// 验证问卷活动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<string>> CheckSurvey(CheckSurveyRequest request)
        {
            // 查询答题者信息
            var UCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (UCardRes.Code != 1)
            {
                return new ResponseModel<string>()
                {
                    Code = UCardRes.Code,
                    Message = UCardRes.Message
                };
            }
            var info = await surveyActivityRepo.GetSurveyActivityByID(request.MallID, request.SAID);
            if (info == null)
            {
                return new ResponseModel<string>()
                {
                    Code = 0,
                    Message = "该问卷活动不存在"
                };
            }
            if (info.Status != Enum.Survey.SurveyStatus.OnLine)
            {
                return new ResponseModel<string>()
                {
                    Code = 0,
                    Message = "该问卷活动已失效"
                };
            }
            var now = DateTime.Now;
            if (now <= info.StartTime)
            {

                return new ResponseModel<string>()
                {
                    Code = 0,
                    Message = "该问卷活动未开始"
                };
            }
            if (now >= info.EndTime)
            {
                return new ResponseModel<string>()
                {
                    Code = 0,
                    Message = "该问卷活动已结束"
                };
            }
            var configRes = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest { MallID = request.MallID, ConfigKey = "TGLSiteDomain_YD" });
            if (configRes.Code != 1)
            {
                return new ResponseModel<string>()
                {
                    Code = 0,
                    Message = "第三方链接不存在"
                };
            }
            return new ResponseModel<string>()
            {
                Code = 1,
                Data = $"{configRes.Data.ConfigValue}?surveyId={info.SurveyId}&sourceId={(string.IsNullOrEmpty(info.SourceId) ? "def" : info.SourceId)}&openId={request.UID}-{request.SAID}",
            };
        }
        /// <summary>
        /// 发送答题奖励
        /// </summary>
        /// <returns></returns>
        public async Task<SendRewardResponse> SendReward(SendRewardRequest request)
        {
            // 处理并发
            var notify_key = string.Format("SendRewardForDZSurvey:{0}", request.Signature);
            var isNotifyed = await redisCacheService.GetAsync<bool>(notify_key);
            if (isNotifyed)
            {
                return new SendRewardResponse
                {
                    Code = 0,
                    Message = "请求处理中!"
                };
            }
            await redisCacheService.SetAsync<bool>(notify_key, true, TimeSpan.FromMinutes(1));
            var openids = request.OpenID.Split('-');
            if (openids.Count() != 2)
            {
                redisCacheService.Remove(notify_key);
                return new SendRewardResponse()
                {
                    Code = 101,
                    Message = "答题失败"
                };
            }
            var UID = 0L;
            var SurveyID = 0L;
            long.TryParse(openids[1], out SurveyID);
            long.TryParse(openids[0], out UID);
            var info = await surveyActivityRepo.GetSurveyActivityByID(request.MallID, SurveyID);
            if (info == null)
            {
                redisCacheService.Remove(notify_key);
                return new SendRewardResponse()
                {
                    Code = 101,
                    Message = "该问卷活动不存在"
                };
            }
            #region  验证签名
            Dictionary<string, string> dics = new Dictionary<string, string>();
            dics.Add("surveyId", request.SurveyID);
            dics.Add("resultcode", request.ResultCode);
            dics.Add("timestamp", request.Timestamp);
            dics.Add("openId", request.OpenID.ToString());
            var signStr = $"{getParamSrc(dics)}{(string.IsNullOrEmpty(info.SignKey) ? "" : "&key=" + info.SignKey)}";
            if (request.ResultCode != "1")//签名不相等
            {
                redisCacheService.Remove(notify_key);
                return new SendRewardResponse()
                {
                    Code = 101,
                    Message = $"答题失败【{request.ResultCode}】"
                };
            }
            if (DesUtil.MD5EncryptTo32(signStr).ToLower() != request.Signature)//签名不相等
            {
                redisCacheService.Remove(notify_key);
                return new SendRewardResponse()
                {
                    Code = 101,
                    Message = "答题失败【签名失败】"
                };
            }
            #endregion
            #region 验证是否奖励过
            var record = await surveyRecordRepo.GetSurveyRecordBySurveyNo(request.MallID, request.Signature);
            if (record != null)
            {
                redisCacheService.Remove(notify_key);
                if (!record.IsSendReward)
                {
                    return new SendRewardResponse()
                    {
                        Code = 1,
                        Message = "您已参加过抽奖，谢谢配合"
                    };
                }
                return new SendRewardResponse()
                {
                    Code = 1,
                    Message = "已领取过奖励，不能重复领取",
                    Data = GetSendRewardResponse(record)
                };
            }
            #endregion
            #region 查看答题者信息
            // 查询答题者信息
            var UCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = UID
            });
            if (UCardRes.Code != 1)
            {
                redisCacheService.Remove(notify_key);
                return new SendRewardResponse()
                {
                    Code = UCardRes.Code,
                    Message = UCardRes.Message
                };
            }
            //查询答题者信息
            var URes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest
            {
                MallID = request.MallID,
                UID = UID
            });
            if (URes.Code != 1)
            {
                redisCacheService.Remove(notify_key);
                return new SendRewardResponse()
                {
                    Code = URes.Code,
                    Message = URes.Message
                };
            }
            #endregion
            #region 查看是否奖励
            var isSendReward = true;
            if (info.RewardUpperLimit > 0)
            {
                var count = await surveyRecordRepo.CountAsync(x => x.ActivityID == info.ID && x.SurveyUID == UCardRes.Data.UID && x.IsSendReward == true);
                if (count >= info.RewardUpperLimit)
                {
                    isSendReward = false;
                }
            }
            #endregion
            #region 创建数据
            record = new SurveyRecord()
            {
                MallID = request.MallID,
                SurveyNo = request.Signature,
                ActivityID = info.ID,
                ActivityNo = info.ActivityNo,
                SurveyId = info.SurveyId,
                SurveyName = info.SurveyName,
                SurveyTime = request.Timestamp.TimeStampToDateTime(),
                SurveyUID = UCardRes.Data.UID,
                SurveyMobile = UCardRes.Data.Mobile,
                SurveyUName = URes.Data.UserName,
                SurveyCardNo = UCardRes.Data.CardNo,
                CreateTime = DateTime.Now,
                IsSendReward = isSendReward,
                IsRewardBonus = info.IsRewardBonus,
                RewardBonus = info.RewardBonus,
                IsRewardCoupon = info.IsRewardCoupon,
                RewardCouponList = info.CouponRuleList?.Select(item => new Entity.Survey.RewardCoupon()
                {
                    RuleID = item.RuleID,
                    PutID = item.PutID,
                    Name = item.Name,
                    Count = item.RewardCount,
                    IsSuccess = false,
                })?.ToList() ?? new List<RewardCoupon>(),
                IsRewardGame = info.IsRewardGame,
                RewardGameList = info.RewardGameList?.Select(item => new RewardGameItem()
                {
                    ID = item.ID,
                    Name = item.Name,
                    Count = item.RewardCount,
                    EnableTime = item.EStartTime,
                    ExpiredTime = item.EEndTime,
                    IsSuccess = false,
                })?.ToList() ?? new List<RewardGameItem>()
            };
            await surveyRecordRepo.InsertAsync(record);
            #endregion
            if (!record.IsSendReward)
            {
                redisCacheService.Remove(notify_key);
                return new SendRewardResponse()
                {
                    Code = 1,
                    Message = "您已参加过抽奖，谢谢配合"
                };
            }
            if (info.IsRewardBonus)
            {
                await RewardBonus(record, info);
            }
            if (info.IsRewardCoupon)
            {
                await RewardCoupon(record, info);
            }
            if (info.IsRewardGame)
            {
                await RewardGames(record, info);
            }
            if (info.IsRewardGameV2)
            {
                await RewardGamesV2(record, info);
            }
            await surveyRecordRepo.FindOneAndUpdateAsync(x => x.ID == record.ID, record);
            redisCacheService.Remove(notify_key);
            return new SendRewardResponse() { Code = 1, Data = GetSendRewardResponse(record) };
        }

        /// <summary>
        /// 送积分
        /// </summary>
        /// <param name="record"></param>
        /// <param name="activity"></param>
        /// <returns></returns>
        public static async Task RewardBonus(SurveyRecord record, SurveyActivity activity)
        {
            record.IsRewardBonus = activity.IsRewardBonus;
            record.RewardBonus = activity.RewardBonus;
            var modifyRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest
            {
                Bonus = activity.RewardBonus,
                BonusAction = ClientUser.Enum.BonusAction.Others,
                Reason = $"定制问卷答题送积分_{activity.SurveyName}【{activity.ID}】",
                BonusTime = DateTime.Now,
                CreatorID = record.SurveyUID,// record.BeInviteUID,
                MallID = record.MallID,
                UserID = record.SurveyUID,// record.InviteUID,
                RefID = $"DZSurvey_{record.SurveyNo}"
            });
            var rewardLog = new RewardLog
            {
                Count = activity.RewardBonus,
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
            record.RewardBonusLog = new List<RewardLog>() { rewardLog };
        }
        /// <summary>
        /// 送券
        /// </summary>
        /// <param name="record"></param>
        /// <param name="activity"></param>
        /// <returns></returns>
        public static async Task RewardCoupon(SurveyRecord record, SurveyActivity activity)
        {
            record.IsRewardCoupon = activity.IsRewardCoupon;
            var rewardedCouponList = new List<RewardCoupon>();
            foreach (var couponRule in activity.CouponRuleList)
            {
                var ruleIndex = activity.CouponRuleList.IndexOf(couponRule);
                var rewardedCoupon = new RewardCoupon
                {
                    Count = couponRule.RewardCount,
                    Name = couponRule.Name,
                    PutID = couponRule.PutID,
                    RuleID = couponRule.RuleID,
                };

                var userCouponList = new List<Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
                for (int i = 0; i < couponRule.RewardCount; i++)
                {
                    userCouponList.Add(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo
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
                var sendRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam
                {
                    MallID = record.MallID,
                    ReceiveState = CouponCenter.Enum.ReceiveState.Receive,
                    ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Questionnaire,
                    IsAllSuccess = true,
                    ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.WiXin,
                    UserList = userCouponList
                });
                var rewardLog = new RewardLog
                {
                    Count = couponRule.RewardCount,
                    Name = couponRule.Name,
                    RewardType = Enum.RewardType.Coupon,
                    OperaterID = record.SurveyUID,
                    OperaterName = record.SurveyUName,
                    CreateTime = DateTime.Now,
                    ErrorMsg = sendRes.Message
                };
                if (sendRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    rewardLog.IsSuccess = true;
                    rewardedCoupon.CouponList = sendRes.Data.Select(e => new CouponItem
                    {
                        ID = e.CVIID,
                        VCode = e.VCode,
                        EnableTime = e.EnableTime,
                        ExpiredTime = e.OverdueTime
                    }).ToList();
                    rewardedCoupon.IsSuccess = true;
                    // 减库存
                    await surveyActivityRepo.FindOneAndUpdateAsync(e => e.ID == activity.ID, Builders<SurveyActivity>.Update.Inc(e => e.CouponRuleList[ruleIndex].RemainCount, -couponRule.RewardCount));
                }
                else
                {
                    rewardLog.IsSuccess = false;
                    rewardedCoupon.IsSuccess = false;
                }
                rewardedCoupon.RewardCouponLog = new List<RewardLog>() { rewardLog };
                rewardedCouponList.Add(rewardedCoupon);
            }
            record.RewardCouponList = rewardedCouponList;
            if (rewardedCouponList.Count(x => x.IsSuccess == false) == rewardedCouponList.Count())
            {
                record.RewardCouponStatus = Enum.RewardStatus.Fail;
            }
            else if (rewardedCouponList.Count(x => x.IsSuccess == true) == rewardedCouponList.Count())
            {
                record.RewardCouponStatus = Enum.RewardStatus.Success;
            }
            else
            {
                record.RewardCouponStatus = Enum.RewardStatus.PartialSuccess;
            }
        }
        /// <summary>
        /// 送游戏
        /// </summary>
        /// <param name="record"></param>
        /// <param name="activity"></param>
        /// <returns></returns>
        public static async Task RewardGames(SurveyRecord record, SurveyActivity activity)
        {
            record.IsRewardGame = activity.IsRewardGame;
            var rewardedGameList = new List<RewardGameItem>();
            var index = 0;
            foreach (var game in activity.RewardGameList)
            {
                var rewardedGame = new RewardGameItem
                {
                    ID = game.ID,
                    Name = game.Name,
                    Count = game.RewardCount,
                    EnableTime = game.EStartTime,
                    ExpiredTime = game.EEndTime
                };

                //抽奖服务(lottery.service.mallcoo.cn)已下线，赠送游戏机会记录为失败，但不阻断原有流程
                //var lotteryRes = await Mc.Lottery.Service.Client.APIClient.GetInstance.AddUserChance(new Lottery.ContractModel.DTO.AddUserChanceParam
                //{
                //    BiID = game.ID,
                //    ChanceType = Lottery.Enum.ChanceType.Largess,
                //    Count = game.RewardCount,
                //    MallID = record.MallID,
                //    UserID = record.SurveyUID
                //});
                var rewardLog = new RewardLog
                {
                    Count = game.RewardCount,
                    Name = game.Name,
                    RewardType = Enum.RewardType.Game,
                    OperaterID = record.SurveyUID,
                    OperaterName = record.SurveyUName,
                    CreateTime = DateTime.Now,
                    ErrorMsg = "抽奖服务已下线",
                    IsSuccess = false
                };
                rewardedGame.IsSuccess = false;
                rewardedGame.RewardGameLog = new List<RewardLog>() { rewardLog };
                rewardedGameList.Add(rewardedGame);
                index++;
            }
            record.RewardGameList = rewardedGameList;
            if (rewardedGameList.Count(x => x.IsSuccess == false) == rewardedGameList.Count())
            {
                record.RewardGameStatus = Enum.RewardStatus.Fail;
            }
            else if (rewardedGameList.Count(x => x.IsSuccess == true) == rewardedGameList.Count())
            {
                record.RewardGameStatus = Enum.RewardStatus.Success;
            }
            else
            {
                record.RewardGameStatus = Enum.RewardStatus.PartialSuccess;
            }
        }

        /// <summary>
        /// 送游戏V2
        /// </summary>
        /// <param name="record"></param>
        /// <param name="activity"></param>
        /// <returns></returns>
        public static async Task RewardGamesV2(SurveyRecord record, SurveyActivity activity) {
            record.IsRewardGameV2 = activity.IsRewardGameV2;
            var rewardedGameList = new List<RewardGameItem>();
            var index = 0;
            foreach (var game in activity.RewardGameV2List)
            {
                var rewardedGame = new RewardGameItem
                {
                    ID = game.ID,
                    Name = game.Name,
                    Count = game.RewardCount,
                    EnableTime = game.EStartTime,
                    ExpiredTime = game.EEndTime,
                    TypeId=game.TypeId,
                    Url=game.Url
                };
                //抽奖服务(lottery.service.mallcoo.cn)已下线，加机会统一改用 Fun(Mallcoo.Fun)服务的 SendUserChance
                {
                    var lotteryRes = await Mallcoo.Fun.Service.Client.APIClient.GetInstance.SendUserChance(new Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param.UserAddChanceParam()
                    {
                        SendUserChances = new List<Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param.SendUserChance>()
                     {
                         new Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param.SendUserChance()
                         {
                              SendUserChanceItems=new List<Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param.SendUserChanceItem>(){
                                  new Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param.SendUserChanceItem(){
                                       Count=game.RewardCount,
                                        LotteryID=game.ID,
                                         LotteryType=game.TypeId
                                      }
                                  },
                               UserID=record.SurveyUID

                         }
                     },
                        ChannelBusinessID = activity.ActivityNo + "_" + record.SurveyUID + "_" + index + "_"+ record.ID.ToString(),
                        ChannelBusinessName = activity.SurveyName,
                        ChannelNo = 14,
                        MallID = record.MallID,
                        TracID = activity.ActivityNo + "_" + record.SurveyUID + "_" + index + "_" + record.ID.ToString(),
                        CustomFields= "太古集团-定制"
                    });
                    var rewardLog = new RewardLog
                    {
                        Count = game.RewardCount,
                        Name = game.Name,
                        RewardType = Enum.RewardType.Game,
                        IsSuccess = false,
                        ErrorMsg = lotteryRes.Message
                    };
                    if (lotteryRes.Code == 1)
                    {
                        rewardedGame.IsSuccess = true;
                        rewardLog.IsSuccess = true;
                    }
                    rewardedGame.RewardGameLog = new List<RewardLog>() { rewardLog };
                    rewardedGameList.Add(rewardedGame);
                }
                index++;
            }
            record.RewardGameV2List = rewardedGameList;
            if (rewardedGameList.Count(x => x.IsSuccess == false) == rewardedGameList.Count())
            {
                record.RewardGameV2Status = Enum.RewardStatus.Fail;
            }
            else if (rewardedGameList.Count(x => x.IsSuccess == true) == rewardedGameList.Count())
            {
                record.RewardGameV2Status = Enum.RewardStatus.Success;
            }
            else
            {
                record.RewardGameV2Status = Enum.RewardStatus.PartialSuccess;
            }
        }

        /// <summary>
        /// 处理返回值
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        public static SendRewardModel GetSendRewardResponse(SurveyRecord record)
        {
            if (!record.IsSendReward)
            {
                return null;
            }
            var res = new SendRewardModel();
            res.IsRewardBonus = record.IsRewardBonus;
            res.IsRewardBonusSuccess = record.IsRewardBonusSuccess;
            res.RewardBonus = record.RewardBonus;
            res.IsRewardCoupon = record.IsRewardCoupon;
            res.RewardCouponStatus = record.RewardCouponStatus;
            res.RewardCouponList = record.RewardCouponList?.Select(item => new RewardCouponDtoItem()
            {
                RuleID = item.RuleID,
                PutID = item.PutID,
                Name = item.Name,
                Count = item.Count,
                CouponList = item.CouponList?.Select(x => x.ID).ToList() ?? null,
                IsSuccess = item.IsSuccess,
            })?.ToList() ?? null;
            res.IsRewardGame = record.IsRewardGame;
            res.RewardGameStatus = record.RewardGameStatus;
            res.RewardGameList = record.RewardGameList?.Select(item => new RewardGameDtoItem()
            {
                ID = item.ID,
                Name = item.Name,
                Count = item.Count,
                IsSuccess = item.IsSuccess,
            })?.ToList() ?? null;
            #region 游戏新
            res.IsRewardGameV2 = record.IsRewardGameV2;
            res.RewardGameV2Status = record.RewardGameV2Status;
            res.RewardGameV2List = record.RewardGameV2List?.Select(item => new RewardGameDtoItem()
            {
                ID = item.ID,
                Name = item.Name,
                Count = item.Count,
                IsSuccess = item.IsSuccess,
                TypeId=item.TypeId,
                Url=item.Url
            })?.ToList() ?? null;
            #endregion
            var RewardBonusStatus = !res.IsRewardBonus || (res.IsRewardBonus && res.IsRewardBonusSuccess) ? 1 : 3;
            var RewardCouponStatus = !res.IsRewardCoupon || (res.IsRewardCoupon && res.RewardCouponStatus == Enum.RewardStatus.Success) ? 1 : res.RewardCouponStatus == Enum.RewardStatus.PartialSuccess ? 2 : 3;
            var RewardGameStatus = !res.IsRewardGame || (res.IsRewardGame && res.RewardGameStatus == Enum.RewardStatus.Success) ? 1 : res.RewardGameStatus == Enum.RewardStatus.PartialSuccess ? 2 : 3;
            var RewardGameV2Status = !res.IsRewardGameV2 || (res.IsRewardGameV2 && res.RewardGameV2Status == Enum.RewardStatus.Success) ? 1 : res.RewardGameV2Status == Enum.RewardStatus.PartialSuccess ? 2 : 3;
            if (RewardBonusStatus == 3 && RewardCouponStatus == 3 && RewardGameStatus == 3&& RewardGameV2Status==3)
            {
                res.RewardStatus = 3;
            }
            else if (RewardBonusStatus != 1 || RewardCouponStatus != 1 || RewardGameStatus != 1|| RewardGameV2Status!=1)
            {
                res.RewardStatus = 2;
            }
            else
            {
                res.RewardStatus = 1;
            }
            return res;
        }
        public static String getParamSrc(Dictionary<string, string> paramsMap)
        {
            var vDic = (from objDic in paramsMap orderby objDic.Key ascending select objDic);
            StringBuilder str = new StringBuilder();
            foreach (KeyValuePair<string, string> kv in vDic)
            {
                string pkey = kv.Key;
                string pvalue = kv.Value;
                str.Append(pkey + "=" + pvalue + "&");
            }

            String result = str.ToString().Substring(0, str.ToString().Length - 1);
            return result;
        }

        #region 消息订阅 - 券

        /// <summary>
        /// 券核销处理
        /// </summary>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCouponUseNotify(ContractModel.Coupons.MQCouponUseNotifyModel notify)
        {
            //var res = await CouponSyncService<MQCouponUseNotifyModel>.CouponNotifySync(notify, Enum.Coupon.CouponNotifyType.Use, 3, async (_notify, num) =>
            //{
            //    return await TrdCMSOutClearOrCancel(_notify.MallID, _notify.TraceID, 1, couponId: _notify.CouponID, vcode: _notify.VCode);
            //});
            var res = await TrdCMSOutClearOrCancel(notify.MallID, notify.TraceID, 1, couponId: notify.CouponID, vcode: notify.VCode);
            return new ContractModel.MQ.MQNoResultResponse()
            {
                Code = res.Code,
                Message = res.Message
            };
        }

        /// <summary>
        /// 券过期处理
        /// </summary>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCouponExpireNotify(ContractModel.MQ.MQCouponExpireNotifyModel notify)
        {
            //var res = await CouponSyncService<ContractModel.MQ.MQCouponExpireNotifyModel>.CouponNotifySync(notify, Enum.Coupon.CouponNotifyType.Expire, 3, async (_notify, num) =>
            //{
            //    return await TrdCMSOutClearOrCancel(_notify.MallID, _notify.TraceID, 2, couponId: _notify.CouponID, vcode: _notify.VCode);
            //});
            var res = await TrdCMSOutClearOrCancel(notify.MallID, notify.TraceID, 2, couponId: notify.CouponID, vcode: notify.VCode);
            return new ContractModel.MQ.MQNoResultResponse()
            {
                Code = res.Code,
                Message = res.Message
            };
        }

        /// <summary>
        /// 券作废处理
        /// </summary>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCouponInvalidNotify(ContractModel.MQ.MQCouponInvalidNotifyModel notify)
        {
            //var res = await CouponSyncService<ContractModel.MQ.MQCouponInvalidNotifyModel>.CouponNotifySync(notify, Enum.Coupon.CouponNotifyType.Invalid, 3, async (_notify, num) =>
            //{
            //    return await TrdCMSOutClearOrCancel(_notify.MallID, _notify.TraceID, 3, vcode: _notify.VCode);
            //});
            var res = await TrdCMSOutClearOrCancel(notify.MallID, notify.TraceID, 3, vcode: notify.VCode);
            return new ContractModel.MQ.MQNoResultResponse()
            {
                Code = res.Code,
                Message = res.Message
            };
        }

        /// <summary>
        /// 券撤销核销处理
        /// </summary>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCouponCancelUseNotify(ContractModel.Coupons.MQCouponCancelUseNotifyModel notify)
        {
            //如果配置有报表，则添加对应的处理
            var exConfig = await MallExtentionConfigService.GetMallExtentionConfigValue<string>(new MallExtentionConfigRequest()
            {
                MallID = notify.MallID,
                ConfigKey = "CustomService_ReceiveFullGiftService_CancelUse",
            });
            if (exConfig.Item1)
            {
                //保存撤销核销记录
                await couponCancelUseRecordRepo.Value.SaveOne(new Entity.Coupons.CouponCancelUseRecord()
                {
                    Type = CouponCancelUseRecordBusinessType.TaikooLiFullGiftReport,
                    MallID = notify.MallID,
                    CouponID = notify.CouponID,
                    CVRID = notify.CVRID,
                    ThirdPartyID = notify.ThirdPartyID,
                    ThirdPartyItemID = notify.ThirdPartyItemID,
                    BussinessID = notify.BussinessID,
                    TraceID = notify.TraceID,
                    UseCancelTime = notify.UseCancelTime,
                });
            }

            //四级Id为空时自动生成
            if (string.IsNullOrWhiteSpace(notify.TraceID))
            {
                notify.TraceID = $"{notify.VCode}_{notify.UseCancelTime.ToString("yyyyMMddHHmmss")}";
            }
            //券同步
            var res = await TrdCMSOutClearOrCancel(notify.MallID, notify.TraceID, 4, vcode: notify.VCode);
            return new ContractModel.MQ.MQNoResultResponse()
            {
                Code = res.Code,
                Message = res.Message
            };
        }

        #endregion

        private static async Task<ResponseModel> TrdCMSOutClearOrCancel(long mallId, string traceId, int flag, long couponId = 0, string vcode = null, string couponRuleNo = null, int storeCount = 1)
        {

            if (string.IsNullOrEmpty(couponRuleNo))
            {
                var couponRuleRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeParam()
                {
                    MallID = mallId,
                    CouponID = couponId,
                    VCode = vcode,
                });
                if (couponRuleRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    return new ContractModel.MQ.MQNoResultResponse() { Code = (int)couponRuleRes.Code, Message = couponRuleRes.Message };
                }
                couponRuleNo = couponRuleRes.Data.CouponRuleNo;
            }
            var param = new TrdCMSOutClearOrCancelParamModel()
            {
                MallId = mallId,
                TraceId = traceId,
                Flag = flag,
                CouponId = couponId,
                CouponRuleNo = couponRuleNo,
                StoreCount = storeCount,
                Vcode = vcode,
            };
            var trdRequestModel = new { MallID = mallId, CouponRuleNo = couponRuleNo, ClearNo = traceId, 
                CouponNo = vcode, Flag = flag, StoreCount = storeCount };
            var trdRequestStr = Newtonsoft.Json.JsonConvert.SerializeObject(trdRequestModel);
            var trdRequestBase64Str = Convert.ToBase64String(Encoding.UTF8.GetBytes(trdRequestStr));
            var trdRes = await MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam()
            {
                MallID = mallId,
                Method = "OutClearOrCancel",
                Args = new List<string>()
                {
                    trdRequestBase64Str
                }
            });
            if (trdRes.Code != 1 || trdRes.Data.IsSuccess == false)
            {
                await couponSyncService.Value.AddNewCouponSyncTask(new Entity.Coupons.CouponSyncTask<TrdCMSOutClearOrCancelParamModel>()
                {
                    MallType = "TGL",
                    MallID = mallId,
                    CouponRuleId = couponId,
                    CouponRuleNo = couponRuleNo,
                    VCode = vcode,
                    TryNum = 0,
                    TraceId = traceId,
                    FuncParam = param,
                });
                return new ResponseModel() { Code = 0, Message = trdRes.Message };
            }
            return new ResponseModel() { Code = 1 };
        }

        public static async Task<ResponseModel> TrdCMSOutClearOrCancel(TrdCMSOutClearOrCancelParamModel param)
        {
            if (string.IsNullOrEmpty(param.CouponRuleNo))
            {
                var couponRuleRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeParam()
                {
                    MallID = param.MallId,
                    CouponID = param.CouponId,
                    VCode = param.Vcode,
                });
                if (couponRuleRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    return new ContractModel.MQ.MQNoResultResponse() { Code = (int)couponRuleRes.Code, Message = couponRuleRes.Message };
                }
                param.CouponRuleNo = couponRuleRes.Data.CouponRuleNo;
            }
            var trdRequestModel = new { MallID = param.MallId, CouponRuleNo = param.CouponRuleNo, ClearNo = param.TraceId, CouponNo = param.Vcode, Flag = param.Flag, StoreCount = param.StoreCount };
            var trdRequestStr = Newtonsoft.Json.JsonConvert.SerializeObject(trdRequestModel);
            var trdRequestBase64Str = Convert.ToBase64String(Encoding.UTF8.GetBytes(trdRequestStr));
            var trdRes = await MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam()
            {
                MallID = param.MallId,
                Method = "OutClearOrCancel",
                Args = new List<string>()
                {
                    trdRequestBase64Str
                }
            });
            if (trdRes.Code != 1 || trdRes.Data.IsSuccess == false)
            {
                return new ResponseModel() { Code = 0, Message = trdRes.Message };
            }
            return new ResponseModel() { Code = 1 };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<SalesListModel>> GetSalesList(SltSalesRequest request)
        {
            ResponseModel<SalesListModel> response = new ResponseModel<SalesListModel>()
            {
                Data = new SalesListModel()
            };
            try
            {
                var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
                {
                    MallID = request.MallID,
                    UserID = request.UserID
                });
                if (cardRes.Code != 1 || cardRes.Data == null)
                {
                    response.Code = 0;
                    response.Message = cardRes.Message;
                    return response;
                }
                request.Mobile = cardRes.Data.CardNo;
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "SltGetSalesList",
                    Args = new List<string> { request.Mobile, request.PageIndex, request.PageSize }
                })).ConfigureAwait(false);
                if (result.Code != 1)
                {
                    response.Code = result.Code;
                    response.Message = result.Message;
                    return response;
                }
                var sales = result.Data.ToJsonObject<SalesListModel>();
                response.Code = 1;
                response.Data = sales;
                return response;
            }
            catch (Exception ex)
            {
                response.Code = 500;
                response.Message = ex.Message;
                return response;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<SaleDetailsModel>> GetSaleDetails(SltSalesRequest request)
        {
            ResponseModel<SaleDetailsModel> response = new ResponseModel<SaleDetailsModel>()
            {
                Data = new SaleDetailsModel()
            };
            try
            {
                //var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
                //{
                //    MallID = request.MallID,
                //    UserID = request.UserID
                //});
                //if (cardRes.Code != 1 || cardRes.Data == null)
                //{
                //    response.Code = 0;
                //    response.Message = cardRes.Message;
                //    return response;
                //}
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "SltGetSaleDetails",
                    Args = new List<string> { request.Docno, request.StoreCode }
                })).ConfigureAwait(false);
                if (result.Code != 1)
                {
                    response.Code = result.Code;
                    response.Message = result.Message;
                    return response;
                }
                var sales = result.Data.ToJsonObject<SaleDetailsModel>();
                response.Code = 1;
                response.Data = sales;
                return response;
            }
            catch (Exception ex)
            {
                response.Code = 500;
                response.Message = ex.Message;
                return response;
            }
        }
        /// <summary>
        /// 查询券同步异常记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<TGLCouponNotifySyncErrorRecordResponse> GetCouponNotifySyncErrorRecord(CouponNotifySyncErrorRecordRequest request)
        {
            var tuple = await BasicCouponNotifySyncService.GetAllList(request.MallID, request.PageIndex, request.PageSize);
            if (tuple.Item2 > 0 && tuple.Item1.Count > 0)
            {
                return new TGLCouponNotifySyncErrorRecordResponse()
                {
                    Data = tuple.Item1.Select(o => new TGLCouponNotifySyncErrorRecordResponseModel()
                    {
                        VCode = o.VCode,
                        CouponStatus = ConvertNotifyTypeToWMSCouponStatus(o.NotifyType),
                    }).ToList(),
                    Count = tuple.Item2,
                };
            }

            return new TGLCouponNotifySyncErrorRecordResponse() { Code = 0 };
        }

        public static async Task<ResponseModel> CouponNotifySyncCompleteMany(TGLCouponNotifySyncCompleteManyRequest request)
        {
            var vCodes = new List<string>();
            var notifyTypes = new List<CouponNotifyType>();
            foreach (var item in request.Items)
            {
                vCodes.Add(item.VCode);
                notifyTypes.Add(ConvertWMSCouponStatusToNotifyType(item.Status));
            }
            await BasicCouponNotifySyncService.SyncComplateManyByVCode(request.MallID, vCodes, notifyTypes);
            return new ResponseModel() { Code = 1 };
        }

        private static int ConvertNotifyTypeToWMSCouponStatus(string notifyType)
        {
            switch (notifyType)
            {
                case "核销": return 1;
                case "过期": return 2;
                case "作废": return 3;
                case "撤销核销": return 4;
                default: return 0;
            }
        }
        private static CouponNotifyType ConvertWMSCouponStatusToNotifyType(int status)
        {
            switch (status)
            {
                case 1: return CouponNotifyType.Use;
                case 2: return CouponNotifyType.Expire;
                case 3: return CouponNotifyType.Invalid;
                case 4: return CouponNotifyType.CancelUse;
            }
            throw new Exception($"状态值【{status}】不支持");
        }



        /// <summary>
        /// 小程序定制首页配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<TGLHomeConfigModel>> GetHomeConfig(TGLHomeConfigRequest request)
        {
            ResponseModel<TGLHomeConfigModel> response = new ResponseModel<TGLHomeConfigModel>()
            {
                Data = new TGLHomeConfigModel()
            };
            try
            {
                var homeConfig = await homgConfigRepostory.GetAsync(x => x.MallID == request.MallID);
                if (homeConfig != null)
                {
                    //配置标签信息
                    var configData = Mc.Util.ModelConverter.ConvertObject<TGLHomeConfig, TGLHomeConfigModel>(homeConfig);
                    if (configData != null)
                    {
                        Random r = new Random();
                        int num = r.Next(1, 100);
                        configData.IsTemplateOne = Convert.ToBoolean(num % 2);
                        response.Code = 1;
                        response.Data = configData;
                        return response;
                    }
                }
                response.Code = 0;
                response.Message = "未找到相关配置";
                return response;

            }
            catch (Exception ex)
            {
                response.Code = 500;
                response.Message = ex.Message;
                return response;
            }
        }

        /// <summary>
        /// 积分认购头图
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<TGLGoodsTopImage>> GetGoodsTopImage(TGLHomeConfigRequest request)
        {
            ResponseModel<TGLGoodsTopImage> response = new ResponseModel<TGLGoodsTopImage>()
            {
                Data = new TGLGoodsTopImage()
            };
            try
            {
                var homeConfig = await homgConfigRepostory.GetAsync(x => x.MallID == request.MallID);
                if (homeConfig != null)
                {
                    //配置标签信息
                    var configData = Mc.Util.ModelConverter.ConvertObject<TGLHomeConfig, TGLGoodsTopImage>(homeConfig);
                    if (configData != null)
                    {
                        response.Code = 1;
                        response.Data = configData;
                        return response;
                    }
                }
                response.Code = 0;
                response.Message = "未找到相关配置";
                return response;
            }
            catch (Exception ex)
            {
                response.Code = 500;
                response.Message = ex.Message;
                return response;
            }
        }

        /// <summary>
        /// 小程序个人中心配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<TGLCenterConfig>> GetCenterConfig(TGLHomeConfigRequest request)
        {
            ResponseModel<TGLCenterConfig> response = new ResponseModel<TGLCenterConfig>()
            {
                Data = new TGLCenterConfig()
            };
            try
            {
                var homeConfig = await homgConfigRepostory.GetAsync(x => x.MallID == request.MallID);
                if (homeConfig != null)
                {
                    //配置标签信息
                    var configData = Mc.Util.ModelConverter.ConvertObject<TGLHomeConfig, TGLCenterConfig>(homeConfig);
                    if (configData != null)
                    {
                        response.Code = 1;
                        response.Data = configData;
                        return response;
                    }
                }
                response.Code = 0;
                response.Message = "未找到相关配置";
                return response;
            }
            catch (Exception ex)
            {
                response.Code = 500;
                response.Message = ex.Message;
                return response;
            }
        }



        public static async Task<DeductionPointsResponse> DeductionPoints(DeductionPointsRequest request)
        {
            var config = await DollMachineConfigRepostory.GetAsync(x => x.MallID == request.Mallid);
            if (config == null)
            {
                throw new BaseCustomException("未找到配置信息", 0);
            }

            var carddata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                Mobile = request.Mobile,
                MallID = request.Mallid
            });
            if (carddata.Code != 1)
            {
                throw new MenberAuthException_Ext(carddata.Code, carddata.Message);
            }
            var userdata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.Mallid,
                Mobile = request.Mobile
            });
            if (userdata.Code != 1)
            {
                throw new UserAuthException_Ext(userdata.Code, userdata.Message);
            }
            var RecordCount = await DollMachineRecordRepostory.CountAsync(x => x.OperationTime >= DateTime.Now.Date && x.OperationTime <= DateTime.Now.AddDays(1).Date && x.UserId == userdata.Data.ID);
            var Rule = config.Rules.FirstOrDefault(x => x.CardTypeId == carddata.Data.CardTypeID && x.Status == 1);
            if (Rule != null && Rule.LimitOfDay > RecordCount)
            {
                var timeNow = DateTime.Now;
                var kouchu = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest()
                {
                    Bonus = -Rule.Points,
                    BonusAction = ClientUser.Enum.BonusAction.Others,
                    Reason = "娃娃机扣除积分",
                    BonusTime = timeNow,
                    CreatorID = userdata.Data.ID,
                    MallID = request.Mallid,
                    UserID = userdata.Data.ID,
                    RefID = $"{userdata.Data.ID}_娃娃机扣除积分_{timeNow.ToString("yyyyMMddHHmmssffff")}"
                });
                if (kouchu.Code == 1)
                {
                    await DollMachineRecordRepostory.InsertAsync(new DollMachineRecord()
                    {
                        CardId = carddata.Data.CardTypeID.Value,
                        CardName = carddata.Data.CardTitle,
                        CardNo = carddata.Data.CardNo,
                        CardLevel = (int)carddata.Data.CardLevel,
                        MallID = request.Mallid,
                        Mobile = userdata.Data.Mobile,
                        OperationTime = timeNow,
                        Points = Rule.Points,
                        UserId = userdata.Data.ID,
                        UserName = userdata.Data.UserName
                    });
                    return new DeductionPointsResponse()
                    {
                        CardId = carddata.Data.CardTypeID.Value,
                        CardName = carddata.Data.CardTitle,
                        CardNo = carddata.Data.CardNo,
                        CardLevel = (int)carddata.Data.CardLevel,
                        Mobile = userdata.Data.Mobile,
                        OperationTime = timeNow,
                        Points = Rule.Points,
                        UserId = userdata.Data.ID,
                        UserName = userdata.Data.UserName
                    };
                }
                else
                {
                    throw new BaseCustomException(kouchu.Message, kouchu.Code);
                }
            }
            else
            {
                throw new BaseCustomException("已超过次数限制", 0);
            }
        }




        #region 前滩 太古里 获取组件内容

        /// <summary>
        /// 前滩 太古里 获取组件内容
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<TGLComponentsConfigModel>> GetComponentsConfig(TGLComponentsConfigRequest request)
        {
            var response = new ResponseModel<TGLComponentsConfigModel>();

            var homeConfig = await componentsConfigRepostory.GetAsync(x => x.MallID == request.MallID);
            if (homeConfig == null)
            {
                response.Code = 0;
                response.Message = "未找到相关配置";
                return response;
            }

            var data = Mc.Util.ModelConverter.ConvertObject<TGLComponentsConfig, TGLComponentsConfigModel>(homeConfig);

            if (request.Type == 1)
            {
                data.ExploreList = null;
                data.TaskList = null;
            }
            else if (request.Type == 2)
            {
                data.TabList = null;
                data.TaskList = null;
            }
            else if (request.Type == 3)
            {
                data.TabList = null;
                data.ExploreList = null;
            }
            response.Data = data;
            response.Code = 1;
            return response;
        }
        #endregion


        #region 前滩 太古里 新品推荐
        /// <summary>
        /// 新品推荐列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<List<Mc.OA.ClientApp.Service.ContractModel.NewProduct.NewProductApplyCListModel>>> GetNewProductList(NewProductPageRequest request)
        {
            var oaRes = await Mc.OA.Client.APIClient.GetInstance.GetNewProductCList(new OA.ClientApp.Service.ContractModel.BasePageMallIDRequest()
            {
                MallID = request.Mallid,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize
            });
            if (oaRes.Code != 1)
            {
                return new ResponseModel<List<OA.ClientApp.Service.ContractModel.NewProduct.NewProductApplyCListModel>>()
                {

                    Code = oaRes.Code,
                    Message = oaRes.Message,
                };
            }
            return new ResponseModel<List<OA.ClientApp.Service.ContractModel.NewProduct.NewProductApplyCListModel>>()
            {
                Data = oaRes.Data
            };
        }
        /// <summary>
        /// 新品推荐详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<Mc.OA.ClientApp.Service.ContractModel.NewProduct.NewProductApplyCDetailModel>> GetNewProductDetail(NewProductApplyDetailRequest request)
        {
            var oaRes = await Mc.OA.Client.APIClient.GetInstance.GetNewProductCDetail(new OA.ClientApp.Service.ContractModel.NewProduct.NewProductApplyDetailRequest()
            {
                MallID = request.Mallid,
                ID = request.ID
            });
            if (oaRes.Code != 1)
            {
                return new ResponseModel<OA.ClientApp.Service.ContractModel.NewProduct.NewProductApplyCDetailModel>()
                {

                    Code = oaRes.Code,
                    Message = oaRes.Message,
                };
            }
            return new ResponseModel<OA.ClientApp.Service.ContractModel.NewProduct.NewProductApplyCDetailModel>()
            {
                Data = oaRes.Data
            };
        }
        #endregion

        #region 智能跑道
        /// <summary>
        /// 智能跑道
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<bool> BetaUserBind(BetaUserBindRequest request)
        {

            var betaUserBinging = await betaUserBingingRepostory.GetAsync(e => e.MallID == request.Mallid && e.FaceID == request.FaceID);
            if (betaUserBinging == null)
            {
                if (string.IsNullOrEmpty(request.OpenID))
                {
                    return false;
                }
                else
                {
                    betaUserBinging = new BetaUserBinging
                    {
                        MallID = request.Mallid,
                        OpenID = request.OpenID,
                        FaceID = request.FaceID,
                        CreateTime = DateTime.Now,
                    };
                }
            }

            // 查询用户
            var userBatchRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(new ClientUser.Service.ContractModel.GetUserBatchRequest()
            {
                GetList = new List<ClientUser.Service.ContractModel.GetUserBatchModel>() {
                        new ClientUser.Service.ContractModel.GetUserBatchModel(){
                            ParaType=7,
                            ParaValue=request.OpenID,
                            MallID=request.Mallid,
                            RefID=request.OpenID
                        }
                    }
            });

            if (userBatchRes.Code == 1 && userBatchRes.Data != null && userBatchRes.Data.UserBatchDic != null && userBatchRes.Data.UserBatchDic.ContainsKey(request.OpenID))
            {
                var userinfo = userBatchRes.Data.UserBatchDic[request.OpenID];
                if (userinfo != null)
                {
                    betaUserBinging.Mobile = userinfo.Mobile;
                    betaUserBinging.UserId = userinfo.UserID;
                    betaUserBinging.UserName = userinfo.NickName;
                    betaUserBinging.CardNo = userinfo.CardNo;
                    betaUserBinging.IsBind = true;
                    betaUserBinging.BindTime = DateTime.Now;

                    string vip_pict = userinfo.Avatar;
                    if (string.IsNullOrEmpty(userinfo.Avatar))
                    {
                        vip_pict = "";
                    }
                    if (!string.IsNullOrEmpty(userinfo.Avatar) && !userinfo.Avatar.StartsWith("http"))
                    {
                        vip_pict = $"https://i1.mallcoo.cn/{userinfo.Avatar.Replace("/", "").Replace("sp_mall", "sp_mall/")}";
                    }

                    // 绑定用户
                    await Task.Factory.StartNew(() => Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                    {
                        MallID = userinfo.MallID,
                        Method = "UserRegister",
                        Args = new List<string> {
                            betaUserBinging.UserName,betaUserBinging.Mobile,betaUserBinging.FaceID, vip_pict
                        }
                    })).ConfigureAwait(false);
                }
            }
            await betaUserBingingRepostory.FindOneAndUpdateAsync(e => e.MallID == request.Mallid && e.OpenID == request.OpenID,
                    betaUserBinging, isUpsert: true);
            return true;
        }

        /// <summary>
        /// 是否绑大屏用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<bool> IsBetaUserBind(IsBetaUserBindRequest request)
        {
            if (request.UserID > 0)
            {
                var betaUserBinging = await betaUserBingingRepostory.GetAsync(e => e.MallID == request.Mallid && e.UserId == request.UserID && e.IsBind == true);
                if (betaUserBinging != null)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 显示、隐藏用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<bool> HideBetaUserInfo(ShowAndHideBetaUserInfoRequest request)
        {
            if (request.UserID > 0)
            {
                var betaUserBinging = await betaUserBingingRepostory.GetAsync(e => e.MallID == request.Mallid && e.UserId == request.UserID && e.IsBind == true);
                if (betaUserBinging != null)
                {
                    betaUserBinging.IsHide = request.IsHide;
                    //存在，更新
                    await betaUserBingingRepostory.FindOneAndUpdateAsync(e => e.ID == betaUserBinging.ID, Builders<BetaUserBinging>.Update.Set(e => e.IsHide, request.IsHide));
                    return true;
                }
            }
            return false;
        }


        /// <summary>
        /// 更新用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<bool> UpdateBetaUserInfo(UpdateBetaUserInfoRequest request)
        {
            if (request.Height > 260 || request.Height < 50)
            {
                throw new BaseCustomException("填写身高信息有误", 2);
            }
            if (request.Weight > 220 || request.Weight < 5)
            {
                throw new BaseCustomException("填写体重信息有误", 2);
            }
            if (request.Age > 99 || request.Age < 1)
            {
                throw new BaseCustomException("填写年龄信息有误", 2);
            }
            if (request.Gender != 1 && request.Gender != 2)
            {
                throw new BaseCustomException("填写性别信息有误", 2);
            }
            if (request.UserID > 0)
            {
                var betaUserBinging = await betaUserBingingRepostory.GetAsync(e => e.MallID == request.Mallid && e.UserId == request.UserID && e.IsBind == true);
                if (betaUserBinging != null)
                {
                    //存在，更新
                    await betaUserBingingRepostory.FindOneAndUpdateAsync(e => e.ID == betaUserBinging.ID, Builders<BetaUserBinging>.Update.Set(e => e.Height, request.Height)
                                                                         .Set(e => e.Weight, request.Weight).Set(e => e.Age, request.Age).Set(e => e.Gender, request.Gender)
                                                                         .Set(e => e.IsPerfect, true).Set(e => e.UpdateTime, DateTime.Now));

                    request.Gender = request.Gender == 2 ? 1 : 0;

                    Dictionary<string, string> dic = new Dictionary<string, string>();
                    dic.Add("username", betaUserBinging.UserName);
                    dic.Add("sex", request.Gender.ToString());
                    dic.Add("height", request.Height.ToString());
                    dic.Add("weight", request.Weight.ToString());
                    dic.Add("age", request.Age.ToString());
                    dic.Add("mobile", betaUserBinging.Mobile);
                    dic.Add("imageId", betaUserBinging.FaceID);

                    // 更新用户信息
                    await Task.Factory.StartNew(() => Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                    {
                        MallID = request.Mallid,
                        Method = "UpdateUser",
                        Args = new List<string> {
                            dic.ToJson()
                        }
                    })).ConfigureAwait(false);

                    return true;
                }
            }
            throw new BaseCustomException("用户信息为空", 320);
        }

        /// <summary>
        /// 获取贝塔用户运动数据信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<BetaUserSportDataResponse> GetBetaUserSportData(IsBetaUserBindRequest request)
        {
            var result = new BetaUserSportDataResponse();
            var userData = new UserInfo();

            var betaUserBinging = await betaUserBingingRepostory.GetAsync(e => e.MallID == request.Mallid && e.UserId == request.UserID && e.IsBind == true);
            if (betaUserBinging == null)
            {
                throw new BaseCustomException("未查到绑定用户信息", 0);
            }
            #region 查询用户信息
            //查询用户信息
            var userInfo = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.Mallid,
                UID = request.UserID
            });
            if (userInfo.Code != 1)
            {
                throw new BaseCustomException("查询用户信息失败", 0);
            }
            userData.Avatar = userInfo.Data.Avatar;
            userData.UserName = userInfo.Data.NickName;
            userData.Mobile = betaUserBinging.Mobile;
            userData.UserId = betaUserBinging.UserId;
            userData.Gender = betaUserBinging.Gender;
            userData.Height = betaUserBinging.Height;
            userData.Weight = betaUserBinging.Weight;
            userData.Age = betaUserBinging.Age;
            userData.IsHide = betaUserBinging.IsHide;
            userData.IsPerfect = betaUserBinging.IsPerfect;
            result.UserInfo = userData;
            #endregion 查询用户信息

            #region 查询排行信息
            //查询排行信息
            var rankInfo = await Task.Factory.StartNew(() => Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.Mallid,
                Method = "QuerySportData",
                Args = new List<string> {
                       betaUserBinging.FaceID
                 }
            })).ConfigureAwait(false);
            if (rankInfo.Code == 1 && rankInfo.Data != null)
            {
                var rankData = Newtonsoft.Json.JsonConvert.DeserializeObject<RankResponse>(rankInfo.Data);
                if (rankData != null && rankData.code == 0 && rankData.data != null && rankData.data.today != null)
                {
                    var rank = new RankInfo
                    {
                        Ranking = rankData.data.today.ranking,
                        SumPeople = rankData.data.today.sumPeople
                    };
                    result.RankInfo = rank;
                }
            }

            #endregion 查询排行信息

            #region 查询奖励信息
            //查询奖励配置
            var rewardConfig = await sportConfigRepostory.GetAsync(e => e.MallID == request.Mallid && e.IsDel != true);
            if (rewardConfig != null)
            {
                var config = Mc.Util.ModelConverter.ConvertObject<TGLSportConfig, RewardInfo>(rewardConfig);
                var daySport = await sportRecordDataRepostory.GetAsync(e => e.MallID == request.Mallid && e.Mobile == betaUserBinging.Mobile, null, e => e.SportsDate, MongoDB.Repository.SortType.Descending);
                if (daySport != null)
                {
                    config.TotalDistance = daySport.TotalDistance;
                    config.TotalEnergy = daySport.TotalEnergy;
                }
                result.RewardInfo = config;
            }
            if (result.RewardInfo != null && result.RewardInfo.SportRewardRuleList != null && result.RewardInfo.SportRewardRuleList.Count > 0)
            {
                //查询奖励信息
                var rewardLog = await sportRewardLogRepostory.GetListAsync(e => e.MallID == request.Mallid && e.UID == request.UserID && e.IsReward == true);
                if (rewardLog != null && rewardLog.Count > 0)
                {
                    foreach (TGLSportsRewardLog logModel in rewardLog)
                    {
                        foreach (ContractModel.TGL.SportRewardRuleModel ruleModel in result.RewardInfo.SportRewardRuleList)
                        {
                            if (logModel.SportsRewardRuleNo == ruleModel.SportRewardRuleNo && logModel.IsReward == true)
                            {
                                ruleModel.IsReward = true; //当前奖励配置，已领取
                            }
                        }
                    }
                }
            }
            #endregion 查询奖励信息

            #region 查询运动数据
            //查询历史数据 查询五天的数据
            var nTime = DateTime.Now.Date;
            var sTime = nTime.AddDays(-4);
            var eTime = nTime.AddDays(1).AddSeconds(-1);

            List<SportHistory> historyList = new List<SportHistory>();
            for (int i = 0; i <= 4; i++)
            {
                DateTime n = nTime.AddDays(-i);
                string sportDateString = n.ToString("MM.dd");
                switch (i)
                {
                    case 0:
                        sportDateString = "今天";
                        break;
                    case 1:
                        sportDateString = "昨天";
                        break;
                    case 2:
                        sportDateString = "前天";
                        break;
                }
                SportHistory wd = new SportHistory()
                {
                    SportsDate = n,
                    SportDateStr = sportDateString
                };
                historyList.Add(wd);
            }

            var dayList = await sportRecordDataRepostory.GetListAsync(e => e.MallID == request.Mallid && e.Mobile == betaUserBinging.Mobile && e.SportsDate >= sTime && e.SportsDate <= eTime, null, e => e.SportsDate, MongoDB.Repository.SortType.Descending);
            if (dayList != null && dayList.Count > 0)
            {
                TGLSportsRecordData dayData = dayList[0];
                if (dayData.SportsDate.Date == nTime)
                {
                    result.SportDayData = new SportDayData
                    {
                        Distance = dayData.Distance,
                        SportTime = dayData.SportTime,
                        AveragePace = dayData.AveragePace,
                        Energy = dayData.Energy,
                    };
                }

                foreach (var hl in historyList)
                {
                    foreach (var rd in dayList)
                    {
                        if (rd.SportsDate.Date == hl.SportsDate.Date)
                        {
                            hl.Distance = rd.Distance;
                            hl.Energy = rd.Energy;
                        }
                    }
                }
            }
            result.SportHistory = historyList;

            #endregion 查询运动数据

            #region  查询周数据
            //查询周数据
            int nWeekDay = ExtensionMethod.GetFullWeekOfYear(nTime); //当前周
            DateTime nYearDay = new DateTime(nTime.Year, 1, 1);  //今年岁首
            int searchWeek = nWeekDay - 4;//搜索时，不包含 searchWeek 周
            List<TGLSportsRecordData> recordWeekList = new List<TGLSportsRecordData>();
            if (searchWeek < 0)
            {
                //跨年  去年
                DateTime lastYear = nTime.AddYears(-1);
                DateTime lastYearDay = new DateTime(lastYear.Year, 1, 1);  //去年岁首
                DateTime endYear = new DateTime(lastYear.Year, 12, 31);  //去年岁末
                int endWeek = ExtensionMethod.GetFullWeekOfYear(endYear); //去年最后一周周号
                int searchLastWeek = endWeek + searchWeek; // 搜索时，不包含 searchWeek 周
                recordWeekList = await sportRecordDataRepostory.GetListAsync(e => e.MallID == request.Mallid && e.Mobile == betaUserBinging.Mobile && ((e.SportsDate >= nYearDay && e.WeekOfYear > searchWeek) || (e.SportsDate >= lastYearDay && e.WeekOfYear > searchLastWeek)), null, e => e.SportsDate, MongoDB.Repository.SortType.Descending);
            }
            else
            {
                recordWeekList = await sportRecordDataRepostory.GetListAsync(e => e.MallID == request.Mallid && e.Mobile == betaUserBinging.Mobile && e.SportsDate >= nYearDay && e.WeekOfYear > searchWeek, null, e => e.SportsDate, MongoDB.Repository.SortType.Descending);
            }
            List<SportWeekData> weekList = new List<SportWeekData>();

            for (int i = 0; i < 4; i++)
            {
                DateTime Monday = nTime.AddDays(Convert.ToInt32(1 - Convert.ToInt32(DateTime.Now.DayOfWeek)) - i * 7);
                DateTime Sunday = Monday.AddDays(6);
                int week = ExtensionMethod.GetFullWeekOfYear(Monday);
                string dateDes = Monday.ToString("MM.dd") + " " + Sunday.ToString("MM.dd");
                dateDes = i == 0 ? "本周" : (i == 1 ? "上周" : dateDes);
                SportWeekData wd = new SportWeekData()
                {
                    WeekOfYear = week,
                    SportDate = dateDes
                };
                weekList.Add(wd);
            }
            foreach (SportWeekData wd in weekList)
            {
                wd.DayList = new List<int>();
                foreach (TGLSportsRecordData rd in recordWeekList)
                {
                    if (rd.WeekOfYear == wd.WeekOfYear)
                    {
                        if (string.IsNullOrWhiteSpace(wd.MotionLabel))
                        {
                            wd.MotionLabel = rd.MotionLabel;
                        }
                        wd.DayList.Insert(0, rd.WeekDay);
                    }
                }
            }

            result.SportWeekData = weekList;

            #endregion  查询周数据

            return result;

        }

        /// <summary>
        /// 领取奖励
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<bool> ReceiveRewardsByRuleNo(ReceiveRewardsByRuleNoRequest request)
        {
            var betaUserBinging = await betaUserBingingRepostory.GetAsync(e => e.MallID == request.Mallid && e.UserId == request.UserID && e.IsBind == true);
            if (betaUserBinging == null)
            {
                throw new BaseCustomException("未查到绑定用户信息", 0);
            }
            if (string.IsNullOrEmpty(request.RuleNo))
            {
                throw new BaseCustomException("参数错误", 2);
            }
            var rewardLog = await sportRewardLogRepostory.GetAsync(e => e.MallID == request.Mallid && e.UID == request.UserID && e.IsReward == true && e.SportsRewardRuleNo == request.RuleNo);
            if (rewardLog != null)
            {
                //当前规则已领取
                throw new BaseCustomException("当前奖励已领取", 0);
            }

            //查询用户最新的一条运动数据
            var sportData = await sportRecordDataRepostory.GetAsync(e => e.MallID == request.Mallid && e.Mobile == betaUserBinging.Mobile, null, e => e.SportsDate, MongoDB.Repository.SortType.Descending);

            //查询奖励配置
            var rewardConfig = await sportConfigRepostory.GetAsync(e => e.MallID == request.Mallid && e.IsDel != true);
            if (rewardConfig != null && sportData != null)
            {
                //var config = Mc.Util.ModelConverter.ConvertObject<TGLSportConfig, RewardInfo>(rewardConfig);
                foreach (Entity.TGL.SportData.SportRewardRuleModel ruleModel in rewardConfig.SportRewardRuleList)
                {
                    if (ruleModel.SportRewardRuleNo == request.RuleNo && sportData.TotalDistance >= ruleModel.SportDistance * 1000)
                    {
                        // 当前未奖励记录
                        // 新增领取记录
                        var sportRewardRecord = new TGLSportsRewardLog
                        {
                            MallID = request.Mallid,
                            SportsRewardRuleNo = ruleModel.SportRewardRuleNo,
                            SportDistance = ruleModel.SportDistance,
                            UID = betaUserBinging.UserId,
                            Mobile = betaUserBinging.Mobile,
                            UserName = betaUserBinging.UserName,
                            IsReward = false,
                            CreateTime = DateTime.Now,
                        };
                        await sportRewardLogRepostory.InsertAsync(sportRewardRecord);
                        //发奖励
                        await SendSportReward(ruleModel, rewardConfig, sportRewardRecord);

                        return true;
                    }
                }

            }
            throw new BaseCustomException("领取失败", 0);
        }

        #region 奖励发放
        /// <summary>
        /// 发放运动奖励
        /// </summary>
        /// <param name="ruleModel"></param>
        /// <param name="activity"></param>
        /// <param name="irewardLog"></param>
        /// <returns></returns>
        public static async Task SendSportReward(Entity.TGL.SportData.SportRewardRuleModel ruleModel, TGLSportConfig activity, TGLSportsRewardLog irewardLog)
        {
            var rewardLogList = new List<SportRewardLog>();
            if (ruleModel.IsRewardBonus)
            {
                rewardLogList.Add(await SportRewardBonus(ruleModel, activity, irewardLog));
            }
            if (ruleModel.IsRewardCoupon)
            {
                rewardLogList.AddRange(await SportRewardCoupon(ruleModel, activity, irewardLog));
            }
            //if (ruleModel.IsRewardGame)
            //{
            //    rewardLogList.AddRange(await SportRewardGames(record, activity));
            //}
            if (rewardLogList.All(e => e.IsSuccess))
            {
                irewardLog.RewardStatus = Enum.RewardStatus.Success;
            }
            else if (rewardLogList.All(e => !e.IsSuccess))
            {
                irewardLog.RewardStatus = Enum.RewardStatus.Fail;
            }
            else
            {
                irewardLog.RewardStatus = Enum.RewardStatus.PartialSuccess;
            }
            irewardLog.IsReward = true;
            irewardLog.RewardLogList = rewardLogList;
            irewardLog.UpdateTime = DateTime.Now;
            await sportRewardLogRepostory.UpdateOneAsync(e => e.ID == irewardLog.ID, irewardLog);
            //await invitingRecordRepo.UpdateOneAsync(e => e.ID == record.ID, record);
        }


        /// <summary>
        /// 送积分
        /// </summary>
        /// <param name="ruleModel"></param>
        /// <param name="activity"></param>
        /// <param name="irewardLog"></param>
        /// <returns></returns>
        public static async Task<SportRewardLog> SportRewardBonus(Entity.TGL.SportData.SportRewardRuleModel ruleModel, TGLSportConfig activity, TGLSportsRewardLog irewardLog)
        {
            var modifyRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest
            {
                Bonus = ruleModel.RewardBonus,
                BonusAction = ClientUser.Enum.BonusAction.Others,
                Reason = $"智能跑道奖励送积分_{ruleModel.SportDistance}公里",
                BonusTime = DateTime.Now,
                CreatorID = irewardLog.UID,
                MallID = activity.MallID,
                UserID = irewardLog.UID,
                RefID = $"{irewardLog.ID}"
            });
            var rewardLog = new SportRewardLog
            {
                Count = ruleModel.RewardBonus,
                Name = "积分",
                RewardType = Mc.Custom.Entity.TGL.SportData.RewardType.Bonus,
                IsSuccess = false
            };
            rewardLog.ErrorMsg = modifyRes.Message;
            if (modifyRes.Code == 1)
            {
                rewardLog.IsSuccess = true;
            }
            return rewardLog;
        }
        /// <summary>
        /// 送券
        /// </summary>
        /// <param name="ruleModel"></param>
        /// <param name="activity"></param>
        /// <param name="irewardLog"></param>
        /// <returns></returns>
        public static async Task<List<SportRewardLog>> SportRewardCoupon(Entity.TGL.SportData.SportRewardRuleModel ruleModel, TGLSportConfig activity, TGLSportsRewardLog irewardLog)
        {
            var rewardLogList = new List<SportRewardLog>();
            var rewardedCouponList = new List<Entity.RewardedCoupon>();
            foreach (var couponRule in ruleModel.CouponRuleList)
            {
                var ruleIndex = ruleModel.CouponRuleList.IndexOf(couponRule);
                var rewardedCoupon = new Entity.RewardedCoupon
                {
                    Count = couponRule.RewardCount,
                    Name = couponRule.Name,
                    PutID = couponRule.PutID,
                    RuleID = couponRule.RuleID,
                };

                var userCouponList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
                for (int i = 0; i < couponRule.RewardCount; i++)
                {
                    userCouponList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo
                    {
                        Mobile = irewardLog.Mobile,
                        PICMID = couponRule.PutID,
                        UserID = irewardLog.UID,
                        UserName = irewardLog.UserName,
                        TraceID = irewardLog.ID.ToString() + "-n" + "-" + ruleIndex + "-" + i,
                        BussinessID = irewardLog.SportsRewardRuleNo
                    });
                }
                var sendRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam
                {
                    MallID = irewardLog.MallID,
                    ReceiveState = CouponCenter.Enum.ReceiveState.Receive,
                    ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.SportReward,
                    IsAllSuccess = true,
                    ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.WiXin,
                    UserList = userCouponList
                });
                var rewardLog = new SportRewardLog
                {
                    Count = couponRule.RewardCount,
                    Name = couponRule.Name,
                    RewardType = Mc.Custom.Entity.TGL.SportData.RewardType.Coupon,
                    IsSuccess = false,
                    ErrorMsg = sendRes.Message
                };
                if (sendRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    rewardLog.IsSuccess = true;
                    rewardedCoupon.CouponList = sendRes.Data.Select(e => new Entity.Coupon
                    {
                        ID = e.CVIID,
                        VCode = e.VCode,
                        EnableTime = e.EnableTime,
                        ExpiredTime = e.OverdueTime
                    }).ToList();

                    // 减库存
                    foreach (Entity.TGL.SportData.SportRewardRuleModel rModel in activity.SportRewardRuleList)
                    {
                        if (ruleModel.SportRewardRuleNo == rModel.SportRewardRuleNo)
                        {
                            var inviteRuleIndex = activity.SportRewardRuleList.IndexOf(ruleModel);
                            await sportConfigRepostory.FindOneAndUpdateAsync(e => e.ID == activity.ID, Builders<TGLSportConfig>.Update.Inc(e => e.SportRewardRuleList[inviteRuleIndex].CouponRuleList[ruleIndex].RemainCount, -couponRule.RewardCount));
                        }
                    }
                }
                rewardLogList.Add(rewardLog);
                rewardedCouponList.Add(rewardedCoupon);
            }
            return rewardLogList;
        }
        #endregion  奖励发放


        #endregion  智能跑道

        #region 进销存券同步
        public class TrdCMSOutClearOrCancelParamModel
        {
            public long MallId { get; set; }
            public string TraceId { get; set; }
            public int Flag { get; set; }
            public long CouponId { get; set; }
            public string Vcode { get; set; }
            public string CouponRuleNo { get; set; }
            public int StoreCount { get; set; }
        }
        #endregion



        #region 积分规则

        /// <summary>
        /// 前滩 太古里 积分规则
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<TGLBonusConfigModel>> GetBonusConfig(TGLBonusConfigRequest request)
        {
            var response = new ResponseModel<TGLBonusConfigModel>();

            var homeConfig = await bonusConfigRepostory.GetAsync(x => x.MallID == request.MallID);
            if (homeConfig == null)
            {
                response.Code = 0;
                response.Message = "未找到相关配置";
                return response;
            }

            var data = Mc.Util.ModelConverter.ConvertObject<TGLBonusConfig, TGLBonusConfigModel>(homeConfig);
            response.Data = data;
            response.Code = 1;
            return response;
        }
        #endregion 积分规则

        #region 展示标签样式

        /// <summary>
        /// 前滩 太古里 展示标签样式
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<TGLTagContentModel>>> GetUserTagList(TGLTagContentRequest request)
        {
            var response = new ResponseModel<List<TGLTagContentModel>>();

            try
            {

                var homeConfig = await tagConfigRepostory.GetListAsync(x => x.MallID == request.MallID && x.IsDel != true);
                if (homeConfig == null || homeConfig.Count <= 0)
                {
                    response.Code = 0;
                    response.Message = "未找到相关配置";
                    return response;
                }

                var carddata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    UserID = request.UID,
                    MallID = request.MallID
                });
                if (carddata.Code != 1)
                {
                    response.Code = carddata.Code;
                    response.Message = carddata.Message;// "未找到相关配置";
                    return response;
                }

                var data = Mc.Util.ModelConverter.ConvertObject<List<TGLTagContent>, List<TGLTagContentModel>>(homeConfig);

                #region 云 BI
                var usertag = await Mc.Custom.BIAPIClient.APIClient.GetInstance.BITagsList(new BITagsRequest()
                {
                    MallID = request.MallID,
                    Uid = request.UID
                });
                   
                if (usertag != null && usertag.status == 1 && usertag.tags != null && usertag.tags.Count > 0)
                {
                    // 处理第三方标签：当tag_category为"第三方标签"且tag_name包含下划线且前后内容一致时，取后面的值
                    foreach (var tag in usertag.tags)
                    {
                        if (tag.tag_category == "第三方标签" && !string.IsNullOrEmpty(tag.tag_name) && tag.tag_name.Contains("_"))
                        {
                            var parts = tag.tag_name.Split('_');
                            if (parts.Length == 2 && parts[0] == parts[1])
                            {
                                tag.tag_name = parts[1];
                            }
                        }
                    }

                    response.Data = new List<TGLTagContentModel>();
                    foreach (TGLTagContentModel model in data)
                    {
                        if (usertag.tags.Count(x => model.TagList.Select(k => k.Name).Contains(x.tag_name)) > 0)
                        {
                            response.Data.Add(model);
                        }
                    }
                    response.Code = 1;
                    return response;

                }
                #endregion

                #region BI2.0
                //var biConfig = await BIService.GetBIRequestConfigAsync(request.MallID, "TGL_MemberEliteTagUserV2");
                ////查询 用户 标签
                //var userListRes = await Mc.Custom.BIAPIClient.APIClient.GetInstance.SPLBIProjectGetUserTagsByMemberIDV2(new BIAPIClient.ContractModel.SPLBIProjectGetUserTagsByMemberIDRequestV2()
                //{
                //    Url = biConfig.APIUrl,
                //    projectId = biConfig.ProjectId,
                //    OtherData = biConfig.OtherData,
                //    biAction = biConfig.Action,
                //    memberId = carddata.Data.CardNo 
                //});

                //if (userListRes != null && userListRes.data != null && userListRes.data.Count > 0)
                //{
                //    response.Data = new List<TGLTagContentModel>();
                //    foreach (TGLTagContentModel model in data)
                //    {
                //        if (userListRes.data.Count(x => model.TagList.Select(k => k.Name).Contains(x.tag_name)) > 0)
                //        {
                //            response.Data.Add(model);
                //        }
                //    }
                //    response.Code = 1;
                //    return response;

                //}
                #endregion BI2.0

                #region BI1.0 废弃
                //var biConfig = await BIService.GetBIRequestConfigAsync(request.MallID, "TGL_MemberEliteTagUser");
                //var otherDic = JsonConvert.DeserializeObject<Dictionary<string, object>>(biConfig.OtherData);
                ////查询 用户 标签
                //var userListRes = await Mc.Custom.BIAPIClient.APIClient.GetInstance.SPLBIProjectGetUserTagsByMemberID(new BIAPIClient.ContractModel.SPLBIProjectGetUserTagsByMemberIDRequest()
                //{
                //    Url = biConfig.APIUrl,
                //    projectId = biConfig.ProjectId,
                //    Secret = otherDic["Secret"].ToString(),
                //    biAction = biConfig.Action,
                //    memberId = carddata.Data.CardNo,
                //});

                //if (userListRes != null && userListRes.e == "成功" && userListRes.d != null)
                //{
                //    var tagModel = userListRes.d;
                //    if (tagModel.Code == 1 && tagModel.Data != null && tagModel.Data.Count > 0)
                //    {
                //        response.Data = new List<TGLTagContentModel>();
                //        foreach (TGLTagContentModel model in data)
                //        {
                //            if (tagModel.Data.Count(x => model.TagList.Select(k => k.Name).Contains(x.Name)) > 0)
                //            {
                //                response.Data.Add(model);
                //            }
                //        }
                //        response.Code = 1;
                //        return response;
                //    }

                //}

                //////查标签 1.0版本之前废弃
                ////var memberTag = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.Any(new Mc.MVip.Contract.Param.AnyParam
                ////{
                ////    MallID = 1,
                ////    Method = "GetUserTags",
                ////    Args = new List<string> { request.MallID.ToString(), request.UID.ToString(), "false" }

                ////})).ConfigureAwait(false);

                ////if (memberTag.Code == 1 && memberTag.Data != null && memberTag.Data.IsSuccess == true)
                ////{
                ////    var tagResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<ContractModel.XTD.XTDUserTag>(memberTag.Data.Response);
                ////    if (tagResObj != null && tagResObj.status == 1 && tagResObj.tags != null && tagResObj.tags.Count > 0)
                ////    {
                ////        response.Data = new List<TGLTagContentModel>();
                ////        foreach (TGLTagContentModel model in data)
                ////        {
                ////            if (tagResObj.tags.Count(x => model.TagList.Select(k => k.Name).Contains(x.tag_name)) > 0)
                ////            {
                ////                response.Data.Add(model);
                ////            }
                ////         }
                ////        response.Code = 1;
                ////        return response;
                ////    }
                ////}
                #endregion BI1.0 废弃


                response.Code = 0;
                response.Message = "未查到当前用户标签";
                return response;

            }
            catch (Exception ex)
            {
                response.Code = 0;
                response.Message = ex.Message;
                return response;
            }


        }


        public async Task<ResponseModel<List<SPLBIProjectGetUserTagsByMemberIDModelV2>>> GetUserAllTag(TGLTagContentRequest request)
        {
            var response = new ResponseModel<List<SPLBIProjectGetUserTagsByMemberIDModelV2>> { Code = 1};

            try
            {

                var carddata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    UserID = request.UID,
                    MallID = request.MallID
                });
                if (carddata.Code != 1)
                {
                    response.Code = carddata.Code;
                    response.Message = carddata.Message;// "未找到相关配置";
                    return response;
                }

                #region 云 BI
                var usertag = await Mc.Custom.BIAPIClient.APIClient.GetInstance.BITagsList(new BITagsRequest()
                {
                    MallID = request.MallID,
                    Uid = request.UID
                });

                if (usertag != null && usertag.status == 1 && usertag.tags != null && usertag.tags.Count > 0)
                {
                    // 处理第三方标签：当tag_category为"第三方标签"且tag_name包含下划线且前后内容一致时，取后面的值
                    foreach (var tag in usertag.tags)
                    {
                        if (tag.tag_category == "第三方标签" && !string.IsNullOrEmpty(tag.tag_name) && tag.tag_name.Contains("_"))
                        {
                            var parts = tag.tag_name.Split('_');
                            if (parts.Length == 2 && parts[0] == parts[1])
                            {
                                tag.tag_name = parts[1];
                            }
                        }
                    }

                    response.Data = Mc.Util.ModelConverter.ConvertObject<List<BITagsModel>, List<SPLBIProjectGetUserTagsByMemberIDModelV2>>(usertag.tags);
                    response.Code = 1;
                }else
                {
                    response.Data = new List<SPLBIProjectGetUserTagsByMemberIDModelV2>();
                }
                #endregion

                #region BI2.0
                // var biConfig = await BIService.GetBIRequestConfigAsync(request.MallID, "TGL_MemberEliteTagUserV2");
                // //查询 用户 标签
                // var biRet = await Mc.Custom.BIAPIClient.APIClient.GetInstance.SPLBIProjectGetUserTagsByMemberIDV2(new BIAPIClient.ContractModel.SPLBIProjectGetUserTagsByMemberIDRequestV2()
                // {
                //     Url = biConfig.APIUrl,
                //     projectId = biConfig.ProjectId,
                //     OtherData = biConfig.OtherData,
                //     biAction = biConfig.Action,
                //     memberId = carddata.Data.CardNo
                // });
                // if (biRet.data == null || biRet.data.Count == 0)
                //     response.Data = new List<SPLBIProjectGetUserTagsByMemberIDModelV2>();
                // else
                //     response.Data = biRet.data;
                #endregion BI2.0
                return response;
            }
            catch (Exception ex)
            {
                response.Code = 0;
                response.Message = ex.Message;
                return response;
            }


        }
        #endregion 展示标签样式


        #region 跑道协议
        /// <summary>
        /// 获取跑道协议
        /// </summary>
        /// <param name="request"></param>
        /// <param name="UID"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<RunwayAgreementConfigModel>> GetRunwayAgreement(BaseMallIdRequest request,long UID)
        {
            var config =await runwayAgreementConfigRepostory.GetAsync(x => x.MallID == request.Mallid && !x.IsDel && x.Status == BasicStatus.Active);
            if (config==null) {
                return new ResponseModel<RunwayAgreementConfigModel>()
                {
                    Code=0,
                    Message="没有配置跑道协议"

                };
            }
            var result = new RunwayAgreementConfigModel()
            {
                IsRealTimeAuth = config.IsRealTimeAuth,
                RunwayDesc = config.RunwayDesc,

                Agreements = config.Agreements.Select(item => new AgreementConfigModel() {

                    Name=item.Name,
                    Content=item.Content
                }).ToList(),
                IsConfirm=false,
                ID= config.ID,
                RunwayPicture=config.RunwayPicture,
                RunwayDescV2=config.RunwayDescV2
            };
            #region 判断是否确认过
            result.IsConfirm = await runwayAgreementConfirmRepostory.ExistsAsync(x => x.MallID == request.Mallid && x.AgreementID == config.ID&&x.UID== UID&&x.AgreementNo==config.AgreementNo);
            #endregion
            return new ResponseModel<RunwayAgreementConfigModel>() { 
              Data=result
            };
        }


        /// <summary>
        /// 确认跑道协议
        /// </summary>
        /// <param name="request"></param>
        /// <param name="UID"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> ConfirmRunwayAgreement(ConfirmRunwayAgreementRequest request, long UID) 
        {

            var config = await runwayAgreementConfigRepostory.GetAsync(x => x.ID ==request.AgreementID);
            if (config==null) {
                return new ResponseModel()
                {
                    Code=0,
                    Message="协议不存在"

                };
            }
            await runwayAgreementConfirmRepostory.InsertAsync(new RunwayAgreementConfirm()
            {
                MallID = request.Mallid,
                UID= UID,
                AgreementID = config.ID,
                AgreementNo=config.AgreementNo,
                AgreementVersionName = config.AgreementVersionName,
                UpdateTime = DateTime.Now,
                CreateTime= DateTime.Now,
            }) ;
            return new ResponseModel();

        }
        #endregion

        #region 冰激凌博物馆
        /// <summary>
        /// 冰激凌博物馆配置
        /// </summary>
        private static MLong_CustomRepostory<TGLIceCreamMuseumConfig> tglIceCreamMuseumConfigRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<TGLIceCreamMuseumConfig>>();
        /// <summary>
        /// 获取冰激凌博物馆配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<IceCreamMuseumConfigModel>> GetIceCreamMuseumConfig(BaseMallIdRequest request) 
        {
            var config = await tglIceCreamMuseumConfigRepository.GetAsync(x => x.MallID == request.Mallid);
            if (config==null) {
                return new ResponseModel<IceCreamMuseumConfigModel>()
                {
                    Code = 0,
                    Message="配置不存在"
                };
            }
            var result = new IceCreamMuseumConfigModel()
            {
                Picture=config.HomePagePicture,
                Button=config.HomePageButton,
                ActivityCategoryID=config.ActivityCategoryID,
                ActivityCategoryName=config.ActivityCategoryName,
                BriefIntroduction=config.BriefIntroduction,
                BannerLink=config.BannerLink,
                BannerPicture=config.BannerPicture,
                Introduce = config.Introduce
            };
            return new ResponseModel<IceCreamMuseumConfigModel>()
            {
                Data= result,
            };
        }

        /// <summary>
        /// 获取冰激凌博物馆购票
        /// </summary>
        /// <param name="request"></param>
        /// <param name="UID"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<List<Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListModel>>> GetMyCouponForIceCreamMuseum(MyCouponForIceCreamMuseumRequest request,long UID)
        {
            var config = await tglIceCreamMuseumConfigRepository.GetAsync(x => x.MallID == request.Mallid);
            if (config == null|| string.IsNullOrEmpty(config.ActivityCategoryID))
            {
                return new ResponseModel<List<Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListModel>>();
            }
            #region  根据分类ID获取100条活动数据
            var actRes = await Mc.Promotion.Service.Client.APIClient.GetInstance.GetListAsync(new Promotion.Service.ContractModel.PromotionListRequest()
            {
                MallID=request.Mallid,
                UsedForType= Mall.Enum.PromotionUsedForType.Activity,
                CategoryID=long.Parse(config.ActivityCategoryID),
                PageIndex=1,
                PageSize=100,
            });
            if (actRes.Code == 1)
            {
                var actIdList = actRes.Data?.Select(item => item.ID.ToString())?.ToList()??new List<string>();
                var couponRes =await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListParam()
                {
                    MinID=request.MinID,
                    PageSize=request.PageSize,
                    ThirdPartyIDList= actIdList,
                    MallID=request.Mallid,
                    UserID= UID,
                    SearchType=request.SearchType,
                });
                if (couponRes.Code == APIClientCode.Success)
                {
                    return new ResponseModel<List<Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListModel>>()
                    {
                        Data = couponRes.Data ?? new List<Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListModel>()
                    };
                }
                else {
                    return new ResponseModel<List<Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListModel>>();
                }
            }
            else 
            {
                return new ResponseModel<List<Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListModel>>();
            }
            #endregion

        

        }
        #endregion

    }
}
