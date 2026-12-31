using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Service;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Repository.XTD;
using Mc.Custom.ClientApp.Service.ContractModel.Invite;
using Mc.Custom.Entity;
using Mc.Custom.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.ClientApp.Service.ContractModel.XYTGH;
using Mc.Custom.Enum.invite;

namespace Mc.Custom.ClientApp.Service
{
    public class InviteService
    {
        private static InvitingActivityRepo invitingActivityRepo => RepositoryContainer.Resolve<InvitingActivityRepo>();
        private static InvitingRecordRepo invitingRecordRepo => RepositoryContainer.Resolve<InvitingRecordRepo>();
        private static InvitingRewardRecordRepo invitingRewardRecordRepo => RepositoryContainer.Resolve<InvitingRewardRecordRepo>();
        private static InvitingRewardLogRepo invitingRewardLogRepo => RepositoryContainer.Resolve<InvitingRewardLogRepo>();
        private static InvitingLogRepo invitingLogRepo => RepositoryContainer.Resolve<InvitingLogRepo>();
        private static AutoIncrementedRepo autoIncrementedRepo => RepositoryContainer.Resolve<AutoIncrementedRepo>();

        /// <summary>
        /// 获取当前生效的邀请活动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<InvitingActivityResponse> GetInvitingActivity(InvitingActivityRequest request)
        {
            var activity = await invitingActivityRepo.GetAsync(e => e.MallID == request.MallID && e.Status == Enum.InviteStatus.OnLine && e.StartTime <= DateTime.Now && e.EndTime > DateTime.Now);
            if (activity == null)
            {
                return new InvitingActivityResponse
                {
                    Code = 0,
                    Message = "当前无有效的邀请活动"
                };
            }
            if (request.InviteID.HasValue && activity.ID != request.InviteID.Value)
            {
                return new InvitingActivityResponse
                {
                    Code = 0,
                    Message = "当前无有效的邀请活动"
                };
            }
            return new InvitingActivityResponse
            {
                Data = Mc.Util.ModelConverter.ConvertObject<InvitingActivity, InvitingActivityModel>(activity)
            };
        }

        public static async Task<InvitingActivity> GetInvitingActivity(long mallId, long activityId)
        {
            return await invitingActivityRepo.GetAsync(e => e.MallID == mallId && e.ID == activityId && e.Status == Enum.InviteStatus.OnLine && e.StartTime <= DateTime.Now && e.EndTime > DateTime.Now);
        }

        public static async Task<InvitedHistoryResponse> GetInvitedHistory(InvitedHistoryRequest request)
        {
            var response = new InvitedHistoryResponse() { Data = new InvitedHistoryModel() };
            var activity = await invitingActivityRepo.GetAsync(e => e.MallID == request.MallID && e.Status == Enum.InviteStatus.OnLine && e.StartTime <= DateTime.Now && e.EndTime > DateTime.Now);
            if (activity == null)
            {
                return response;
            }
            response.Data.RewardCount = await invitingRewardLogRepo.CountAsync(e => e.MallID == request.MallID && e.ActivityID == activity.ID && e.InviteUID == request.UID && e.IsReward);
            response.Data.InviteCount = activity.InvitingCount;
            response.Data.LimitCount = activity.RewardUpperLimit;
            var list = await invitingRecordRepo.ListAsync(request.MallID, request.UID, activity.ID, request.PageIndex, request.PageSize);
            if (list != null)
            {
                response.Data.List = list.Select(o => new InvitedHistoryItemModel()
                {
                    InviteNo = o.InviteNo,
                    Name = o.BeInviteName,
                    Mobile = $"{o.BeInviteMobile.Substring(0, 3)}****{o.BeInviteMobile.Substring(7)}",
                    DateTime = o.InviteTime.ToString("yyyy.MM.dd HH:mm:ss"),
                    RewardStatus = o.RewardStatus
                }).ToList();
            }
            return response;
        }

        public static async Task<InviteRewardResponse> GetInvitedReward(InvitingRecordRequest request)
        {
            var response = new InviteRewardResponse();
            var item = await invitingRecordRepo.GetAsync(request.MallID, request.UID, request.InviteNo);
            if (item != null)
            {
                response.Data = new InviteRewardModel()
                {
                    IsRewardBonus = item.IsRewardBonus,
                    IsRewardCoupon = item.IsRewardCoupon,
                    IsRewardGame = item.IsRewardGame,
                    RewardBonus = item.RewardBonus,
                };
                if (item.RewardCouponList != null)
                {
                    response.Data.RewardCouponList = item.RewardCouponList.Select(o => new ContractModel.Invite.RewardedCoupon()
                    {
                        Name = o.Name,
                        Count = o.Count,
                        CouponList = o.CouponList != null ? o.CouponList.Select(p => new ContractModel.Invite.Coupon()
                        {
                            ID = p.ID,
                            EnableTime = p.EnableTime.ToString("yyyy.MM.dd"),
                            ExpiredTime = p.ExpiredTime.ToString("yyyy.MM.dd")
                        }).ToList() : new List<ContractModel.Invite.Coupon>()
                    }).ToList();
                }
                if (item.RewardGameList != null)
                {
                    response.Data.RewardGameList = item.RewardGameList.Select(o => new ContractModel.Invite.RewardedGame()
                    {
                        ID = o.ID,
                        Name = o.Name,
                        Count = o.Count,
                        EnableTime = o.EnableTime.ToString("yyyy.MM.dd"),
                        ExpiredTime = o.ExpiredTime.ToString("yyyy.MM.dd")
                    }).ToList();
                }
            }
            return response;
        }


        /// <summary>
        /// 通用邀请成功逻辑
        /// </summary>
        /// <param name="request"></param>
        /// <param name="sendReward">默认派发奖励方式</param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<string>> InviteSuccess(InvitSuccessRequest request, bool sendReward = true)
        {
            if (request.InvitedUID == 0)
            {
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "无邀请"
                };
            }
            // 邀请的用户已被邀请
            var inInvited = await invitingRecordRepo.ExistsAsync(e => e.MallID == request.MallID && e.BeInviteUID == request.UID);
            if (inInvited)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    BeInviteUID = request.UID,
                    BeInviteMobile = request.Mobile,
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = request.ApplyTime,
                    MallID = request.MallID,
                    Msg = $"用户{request.UID}手机号{request.Mobile}已存在邀请记录"
                });
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = $"用户{request.UID}手机号{request.Mobile}已存在邀请记录"
                };
            }

            // 当前的邀请活动
            var invitingActivity = await invitingActivityRepo.GetAsync(e => e.MallID == request.MallID && e.Status == Enum.InviteStatus.OnLine && e.StartTime <= DateTime.Now && e.EndTime > DateTime.Now);
            if (invitingActivity == null)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    BeInviteUID = request.UID,
                    BeInviteMobile = request.Mobile,
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = request.ApplyTime,
                    MallID = request.MallID,
                    Msg = "当前无有效的邀请活动",
                });
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "当前无有效的邀请活动"
                };
            }



            // 查询邀请人信息
            var inviteCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.InvitedUID
            });
            // 查询邀请人信息
            var inviteUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest
            {
                MallID = request.MallID,
                UID = request.InvitedUID
            });
            if (inviteCardRes.Code != 1 || inviteUser.Code != 1)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    ActivityID = invitingActivity.ID,
                    ActivityName = invitingActivity.Name,
                    BeInviteUID = request.UID,
                    BeInviteMobile = request.Mobile,
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = request.ApplyTime,
                    MallID = request.MallID,
                    Msg = "邀请会员不存在," + inviteCardRes.Message,
                });
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "邀请会员不存在," + inviteCardRes.Message
                };
            }

            //查询被邀请人信息
            var beInviteUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (beInviteUser.Code != 1)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    ActivityID = invitingActivity.ID,
                    ActivityName = invitingActivity.Name,
                    BeInviteUID = request.UID,
                    BeInviteMobile = request.Mobile,
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = request.ApplyTime,
                    MallID = request.MallID,
                    Msg = "被邀请用户不存在," + beInviteUser.Message,
                });
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "被邀请用户不存在," + beInviteUser.Message
                };
            }

            // 新增或更新邀请记录
            var inviteRecord = new InvitingRecord
            {
                MallID = request.MallID,
                ActivityID = invitingActivity.ID,
                ActivityNo = invitingActivity.ActivityNo,
                ActivityName = invitingActivity.Name,
                BeInviteCardNo = request.CardNo,
                BeInviteMobile = request.Mobile,
                BeInviteName = string.IsNullOrEmpty(request.UserName) ? beInviteUser.Data.NickName : request.UserName,//request.UserName,
                BeInviteUID = request.UID,
                InviteCardNo = inviteCardRes.Data.CardNo,
                InviteMobile = inviteCardRes.Data.Mobile,
                InviteName = inviteUser.Data.UserName,
                InviteTime = request.CreateTime,
                InviteUID = request.InvitedUID,
                RewardStatus = Enum.RewardStatus.NotReward,
                InviteNo = await autoIncrementedRepo.GetSerialNumberWidthMallID("InvitingRecord", "InviteNo", request.MallID)
            };
            var filter = InvitingRecordRepo.Filter.Where(e => e.MallID == request.MallID && e.BeInviteUID == request.UID && e.InviteUID == request.InvitedUID);
            inviteRecord = await invitingRecordRepo.FindOneAndUpdateAsync(filter, inviteRecord, true);

            // 已奖励次数
            var rewardedCount = await invitingRewardLogRepo.CountAsync(e => e.MallID == request.MallID && e.ActivityID == invitingActivity.ID && e.InviteUID == request.InvitedUID && e.IsReward);
            if (rewardedCount >= invitingActivity.RewardUpperLimit)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    ActivityID = invitingActivity.ID,
                    ActivityName = invitingActivity.Name,
                    BeInviteUID = request.UID,
                    BeInviteMobile = request.Mobile,
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = request.ApplyTime,
                    MallID = request.MallID,
                    Msg = $"已超过当前活动{invitingActivity.Name}奖励次数上线{invitingActivity.RewardUpperLimit}",
                });
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = $"已超过当前活动{invitingActivity.Name}奖励次数上线{invitingActivity.RewardUpperLimit}",
                };
            }


            // 当前未奖励记录
            var logfilter = InvitingRewardLogRepo.Filter.Where(e => e.MallID == request.MallID && e.InviteUID == request.InvitedUID && e.ActivityID == invitingActivity.ID && !e.IsReward && e.InviteCount < invitingActivity.InvitingCount);
            var logUpdator = Builders<InvitingRewardLog>.Update.Set(e => e.MallID, request.MallID).Set(e => e.ActivityID, invitingActivity.ID).Set(e => e.ActivityName, invitingActivity.Name)
                .Set(e => e.InviteUID, request.InvitedUID).Set(e => e.InviteMobile, inviteCardRes.Data.Mobile).Inc(e => e.InviteCount, 1)
                .Set(e => e.UpdateTime, DateTime.Now).Push(e => e.RecordIDList, inviteRecord.ID);
            var rewardLog = await invitingRewardLogRepo.FindOneAndUpdateAsync(logfilter, logUpdator, true);
            inviteRecord.InvitingRewardLogID = rewardLog.ID;
            if (rewardLog.InviteCount == invitingActivity.InvitingCount)
            {
                if (sendReward == true)
                {
                    // 派发奖励
                    await SendReward(inviteRecord, invitingActivity, rewardLog);
                }
                else
                {
                    inviteRecord.RewardStatus = Enum.RewardStatus.WaitReward;
                    await invitingRecordRepo.UpdateOneAsync(e => e.ID == inviteRecord.ID, inviteRecord);
                }
            }
            return new ContractModel.ResponseModel<string> { };
        }

        /// <summary>
        /// 邀请 奖励记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<InviteRewardRecordResponse> GetInviteRewardRecord(InviteRewardRecordRequest request)
        {
            var list = await invitingRewardRecordRepo.ListAsync(request.MallID, request.UID, request.ActivityID, request.Type, request.PageIndex, request.PageSize);
            return new InviteRewardRecordResponse()
            {
                Data = list.Select(o => new InviteRewardRecordModel
                {
                    ItemID = o.ItemID,
                    Name = o.Name,
                    PutID = o.PutID,
                    RuleID = o.RuleID,
                    Type = o.Type,
                    VCode = o.VCode,
                    RewardBonus = o.RewardBonus,
                    RewardTime = o.RewardTime,
                    EnableTime = o.EnableTime,
                    ExpiredTime = o.ExpiredTime,
                }),
            };
        }

        public static async Task<InvitingRecord> GetInviteWaitRewardRecordByUID(long mallId, long UID)
        {
            return await invitingRecordRepo.GetAsync(o => o.MallID == mallId && o.BeInviteUID == UID && o.RewardStatus == RewardStatus.WaitReward);
        }
        /// <summary>
        /// 获取待奖励记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="activityId"></param>
        /// <param name="endTime">结束时间</param>
        /// <returns></returns>
        public static async Task<List<InvitingRecord>> GetInviteWaitRewardRecord(long mallId, long activityId, DateTime endTime)
        {
            return await invitingRecordRepo.GetListAsync(o => o.MallID == mallId && o.ActivityID == activityId && o.InviteTime <= endTime && o.RewardStatus == RewardStatus.WaitReward);
        }

        #region 奖励发放

        //通用邀请成功发放奖励(开卡后符合条件直接发放)（邀请人）
        public static async Task SendReward(InvitingRecord record, InvitingActivity activity, InvitingRewardLog irewardLog)
        {
            var rewardLogList = new List<RewardLog>();
            if (activity.IsRewardBonus)
            {
                rewardLogList.Add(await RewardBonus(record, activity));
            }
            if (activity.IsRewardCoupon)
            {
                rewardLogList.AddRange(await RewardCoupon(record, activity));
            }
            if (activity.IsRewardGame)
            {
                rewardLogList.AddRange(await RewardGames(record, activity));
            }
            if (rewardLogList.All(e => e.IsSuccess))
            {
                record.RewardStatus = Enum.RewardStatus.Success;
            }
            else if (rewardLogList.All(e => !e.IsSuccess))
            {
                record.RewardStatus = Enum.RewardStatus.Fail;
            }
            else
            {
                record.RewardStatus = Enum.RewardStatus.PartialSuccess;
            }
            irewardLog.IsReward = true;
            irewardLog.RewardLogList = rewardLogList;
            await invitingRewardLogRepo.UpdateOneAsync(e => e.ID == irewardLog.ID, irewardLog);
            await invitingRecordRepo.UpdateOneAsync(e => e.ID == record.ID, record);
        }


        /// <summary>
        /// 送积分
        /// </summary>
        /// <param name="record"></param>
        /// <param name="bonus"></param>
        /// <returns></returns>
        public static async Task<RewardLog> RewardBonus(InvitingRecord record, InvitingActivity activity)
        {
            var modifyRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest
            {
                Bonus = activity.RewardBonus,
                BonusAction = ClientUser.Enum.BonusAction.Others,
                Reason = "邀请送积分",
                BonusTime = DateTime.Now,
                CreatorID = record.BeInviteUID,
                MallID = record.MallID,
                UserID = record.InviteUID,
                RefID = $"{record.ID}"
            });
            var rewardLog = new RewardLog
            {
                Count = activity.RewardBonus,
                Name = "积分",
                RewardType = Enum.RewardType.Bonus,
                IsSuccess = false
            };
            rewardLog.ErrorMsg = modifyRes.Message;
            if (modifyRes.Code == 1)
            {
                rewardLog.IsSuccess = true;
                record.IsRewardBonus = true;
                record.RewardBonus = activity.RewardBonus;
            }
            return rewardLog;
        }

        public static async Task<List<RewardLog>> RewardCoupon(InvitingRecord record, InvitingActivity activity)
        {
            var rewardLogList = new List<RewardLog>();
            var rewardedCouponList = new List<Entity.RewardedCoupon>();
            foreach (var couponRule in activity.CouponRuleList)
            {
                var ruleIndex = activity.CouponRuleList.IndexOf(couponRule);
                var rewardedCoupon = new Entity.RewardedCoupon
                {
                    Count = couponRule.RewardCount,
                    Name = couponRule.Name,
                    PutID = couponRule.PutID,
                    RuleID = couponRule.RuleID,
                };

                var userCouponList = new List<SendCoupon_UserInfo>();
                for (int i = 0; i < couponRule.RewardCount; i++)
                {
                    userCouponList.Add(new SendCoupon_UserInfo
                    {
                        CardNo = record.InviteCardNo,
                        Mobile = record.InviteMobile,
                        PICMID = couponRule.PutID,
                        UserID = record.InviteUID,
                        UserName = record.InviteName,
                        TraceID = record.ID.ToString() + "-n" + "-" + ruleIndex + "-" + i,
                        BussinessID = record.InviteNo
                    });
                }
                var sendRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new SendCouponParam
                {
                    MallID = record.MallID,
                    ReceiveState = CouponCenter.Enum.ReceiveState.Receive,
                    ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Invitation,
                    IsAllSuccess = true,
                    ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.WiXin,
                    UserList = userCouponList
                });
                var rewardLog = new RewardLog
                {
                    Count = couponRule.RewardCount,
                    Name = couponRule.Name,
                    RewardType = Enum.RewardType.Coupon,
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
                    await invitingActivityRepo.FindOneAndUpdateAsync(e => e.ID == activity.ID, Builders<InvitingActivity>.Update.Inc(e => e.CouponRuleList[ruleIndex].RemainCount, -couponRule.RewardCount));
                }
                rewardLogList.Add(rewardLog);
                rewardedCouponList.Add(rewardedCoupon);
            }
            record.IsRewardCoupon = true;
            record.RewardCouponList = rewardedCouponList;
            return rewardLogList;
        }

        public static async Task<List<RewardLog>> RewardGames(InvitingRecord record, InvitingActivity activity)
        {
            var rewardLogList = new List<RewardLog>();

            var rewardedGameList = new List<Entity.RewardedGame>();
            foreach (var game in activity.RewardGameList)
            {
                var rewardedGame = new Entity.RewardedGame
                {
                    ID = game.ID,
                    Name = game.Name,
                    Count = game.RewardCount,
                    EnableTime = game.EStartTime,
                    ExpiredTime = game.EEndTime
                };

                var lotteryRes = await Mc.Lottery.Service.Client.APIClient.GetInstance.AddUserChance(new Lottery.ContractModel.DTO.AddUserChanceParam
                {
                    BiID = game.ID,
                    ChanceType = Lottery.Enum.ChanceType.Largess,
                    Count = game.RewardCount,
                    MallID = record.MallID,
                    UserID = record.InviteUID
                });
                var rewardLog = new RewardLog
                {
                    Count = game.RewardCount,
                    Name = game.Name,
                    RewardType = Enum.RewardType.Game,
                    IsSuccess = false,
                    ErrorMsg = lotteryRes.Message
                };
                if (lotteryRes.Code == Lottery.Enum.Code.Success)
                {
                    rewardLog.IsSuccess = true;
                }
                rewardLogList.Add(rewardLog);
                rewardedGameList.Add(rewardedGame);
            }
            record.IsRewardGame = true;
            record.RewardGameList = rewardedGameList;
            return rewardLogList;
        }

        #endregion

        public static async Task<ContractModel.ResponseModel<string>> GetInvitedUserName(InvitedUserNameRequest request)
        {
            var result = new ContractModel.ResponseModel<string>()
            {

            };
            // 查询邀请人信息
            var inviteUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest
            {
                MallID = request.MallID,
                UID = request.InvitedUID
            });
            if (inviteUser.Code == 1)
            {
                result.Data = inviteUser.Data.UserName;
                if (inviteUser.Data.UserName == null || inviteUser.Data.UserName == "")
                {
                    result.Data = inviteUser.Data.NickName;
                }
            }
            else
            {
                result.Code = 0;
            }
            return result;
        }


        #region 邀请人发奖励 奖励发放
        //邀请人奖励发放
        //邀请奖励发放礼品记录 分开 详细入表
        //兴业太古汇 延迟发放奖励
        //上滨生活广场邀请人被邀请人
        //朝大邀新付费会员
        //标准邀请送礼
        public static async Task InviteSendRewardAndSaveToRewardRecord(InvitingRecord record, InvitingActivity activity, InvitingRewardLog irewardLog = null, InviteRewardRuleModel inviteRewardRule = null)
        {
            if (irewardLog == null)
            {
                if (inviteRewardRule == null)
                {
                    irewardLog = await invitingRewardLogRepo.GetAsync(e => e.MallID == record.MallID && e.InviteUID == record.InviteUID && e.ActivityID == activity.ID && !e.IsReward && e.InviteCount >= activity.InvitingCount);
                }
                else
                {
                    irewardLog = await invitingRewardLogRepo.GetAsync(e => e.MallID == record.MallID && e.InviteUID == record.InviteUID && e.ActivityID == activity.ID && !e.IsReward && e.InviteCount >= activity.InvitingCount && e.InviteRewardRuleNo == inviteRewardRule.InviteRewardRuleNo);
                }
            }
            if (irewardLog == null)
            {
                throw new NotImplementedException($"ID为【{record.InvitingRewardLogID}】的InvitingRewardLog未找到");
            }
            var rewardLogList = new List<RewardLog>();

            #region 阶梯奖励发放，单独处理，
            if (inviteRewardRule != null)
            {
                if (inviteRewardRule.IsRewardBonus)
                {
                    rewardLogList.Add(await LadderRewardBonus(record, inviteRewardRule));
                    await invitingRewardRecordRepo.InsertAsync(new Entity.Invite.InvitingRewardRecord()
                    {
                        MallID = record.MallID,
                        InviteNo = record.InviteNo,
                        UID = record.InviteUID,
                        ActivityID = record.ActivityID,
                        Type = RewardType.Bonus,
                        RewardBonus = record.RewardBonus,
                        Count = 1,
                        RewardTime = DateTime.Now,
                    });
                }
                if (inviteRewardRule.IsRewardCoupon)
                {
                    rewardLogList.AddRange(await LadderRewardCoupon(record, activity, inviteRewardRule));
                    foreach (var item in record.RewardCouponList)
                    {
                        if (item.CouponList != null)
                        {
                            foreach (var coupon in item.CouponList)
                            {
                                await invitingRewardRecordRepo.InsertAsync(new Entity.Invite.InvitingRewardRecord()
                                {
                                    MallID = record.MallID,
                                    InviteNo = record.InviteNo,
                                    UID = record.InviteUID,
                                    ActivityID = record.ActivityID,
                                    Type = RewardType.Coupon,
                                    Name = item.Name,
                                    PutID = item.PutID,
                                    RuleID = item.RuleID,
                                    VCode = coupon.VCode,
                                    EnableTime = coupon.EnableTime,
                                    ExpiredTime = coupon.ExpiredTime,
                                    Count = 1,
                                    RewardTime = DateTime.Now,
                                });
                            }
                        }

                    }
                }
                if (inviteRewardRule.IsRewardGame)
                {
                    rewardLogList.AddRange(await LadderRewardGames(record, inviteRewardRule));
                    foreach (var item in record.RewardGameList)
                    {
                        await invitingRewardRecordRepo.InsertAsync(new Entity.Invite.InvitingRewardRecord()
                        {
                            MallID = record.MallID,
                            InviteNo = record.InviteNo,
                            UID = record.InviteUID,
                            ActivityID = record.ActivityID,
                            Type = RewardType.Game,
                            ItemID = item.ID,
                            Name = item.Name,
                            EnableTime = item.EnableTime,
                            ExpiredTime = item.ExpiredTime,
                            Count = item.Count,
                            RewardTime = DateTime.Now,
                        });
                    }
                }

            }
            #endregion
            #region 普通奖励发放
            else
            {
                if (activity.IsRewardBonus)
                {
                    rewardLogList.Add(await RewardBonus(record, activity));
                    await invitingRewardRecordRepo.InsertAsync(new Entity.Invite.InvitingRewardRecord()
                    {
                        MallID = record.MallID,
                        InviteNo = record.InviteNo,
                        UID = record.InviteUID,
                        ActivityID = record.ActivityID,
                        Type = RewardType.Bonus,
                        RewardBonus = record.RewardBonus,
                        Count = 1,
                        RewardTime = DateTime.Now,
                    });
                }
                if (activity.IsRewardCoupon)
                {
                    rewardLogList.AddRange(await RewardCoupon(record, activity));
                    foreach (var item in record.RewardCouponList)
                    {
                        if (item.CouponList != null)
                        {
                            foreach (var coupon in item.CouponList)
                            {
                                await invitingRewardRecordRepo.InsertAsync(new Entity.Invite.InvitingRewardRecord()
                                {
                                    MallID = record.MallID,
                                    InviteNo = record.InviteNo,
                                    UID = record.InviteUID,
                                    ActivityID = record.ActivityID,
                                    Type = RewardType.Coupon,
                                    Name = item.Name,
                                    PutID = item.PutID,
                                    RuleID = item.RuleID,
                                    VCode = coupon.VCode,
                                    EnableTime = coupon.EnableTime,
                                    ExpiredTime = coupon.ExpiredTime,
                                    Count = 1,
                                    RewardTime = DateTime.Now,
                                });
                            }

                        }
                    }
                }
                if (activity.IsRewardGame)
                {
                    rewardLogList.AddRange(await RewardGames(record, activity));
                    foreach (var item in record.RewardGameList)
                    {
                        await invitingRewardRecordRepo.InsertAsync(new Entity.Invite.InvitingRewardRecord()
                        {
                            MallID = record.MallID,
                            InviteNo = record.InviteNo,
                            UID = record.InviteUID,
                            ActivityID = record.ActivityID,
                            Type = RewardType.Game,
                            ItemID = item.ID,
                            Name = item.Name,
                            EnableTime = item.EnableTime,
                            ExpiredTime = item.ExpiredTime,
                            Count = item.Count,
                            RewardTime = DateTime.Now,
                        });
                    }
                }
            }
            #endregion

            RewardStatus rewardStatus = RewardStatus.NotReward;

            if (rewardLogList.All(e => e.IsSuccess))
            {
                rewardStatus = Enum.RewardStatus.Success;
            }
            else if (rewardLogList.All(e => !e.IsSuccess))
            {
                rewardStatus = Enum.RewardStatus.Fail;
            }
            else
            {
                rewardStatus = Enum.RewardStatus.PartialSuccess;
            }

            if (record.RewardStatus == RewardStatus.Success)
            {
                if (rewardStatus != Enum.RewardStatus.Success)
                {
                    record.RewardStatus = Enum.RewardStatus.PartialSuccess;
                }
            }
            else if (record.RewardStatus == RewardStatus.Fail)
            {
                if (rewardStatus == Enum.RewardStatus.Success)
                {
                    record.RewardStatus = Enum.RewardStatus.PartialSuccess;
                }
                else if (rewardStatus == Enum.RewardStatus.Fail)
                {
                    record.RewardStatus = RewardStatus.Fail;
                }
            }
            else if (record.RewardStatus == RewardStatus.PartialSuccess)
            {
                record.RewardStatus = Enum.RewardStatus.PartialSuccess;
            }
            else
            {
                record.RewardStatus = rewardStatus;
            }


            irewardLog.IsReward = true;
            irewardLog.RewardLogList = rewardLogList;
            await invitingRewardLogRepo.UpdateOneAsync(e => e.ID == irewardLog.ID, irewardLog);
            await invitingRecordRepo.UpdateOneAsync(e => e.ID == record.ID, record);

            //发消息
            await InviteActivitySendMessage(irewardLog);
        }

        #endregion

        #region 被邀请人 奖励发放
        //被邀请人发放奖励
        public static async Task BeInviteSendRewardAndSaveToRewardRecord(InvitingRecord record, InvitingActivity activity)
        {
            //var irewardLog = await invitingRewardLogRepo.GetAsync(o => o.ID == record.InvitingRewardLogID);
            //if (irewardLog == null)
            //{
            //    throw new NotImplementedException($"ID为【{record.InvitingRewardLogID}】的InvitingRewardLog未找到");
            //}
            var rewardLogList = new List<RewardLog>();
            if (activity.IsRewardBonusFriends)
            {
                rewardLogList.Add(await RewardBonusFriends(record, activity));
                await invitingRewardRecordRepo.InsertAsync(new Entity.Invite.InvitingRewardRecord()
                {
                    IsBeInviteRecord = true,
                    MallID = record.MallID,
                    InviteNo = record.InviteNo,
                    UID = record.BeInviteUID,// record.InviteUID,
                    ActivityID = record.ActivityID,
                    Type = RewardType.Bonus,
                    RewardBonus = record.RewardBonusFriends,
                    Count = 1,
                    RewardTime = DateTime.Now,
                });
            }
            if (activity.IsRewardCouponFriends)
            {
                rewardLogList.AddRange(await RewardCouponFriends(record, activity));
                foreach (var item in record.RewardCouponListFriends)
                {
                    foreach (var coupon in item.CouponList)
                    {
                        await invitingRewardRecordRepo.InsertAsync(new Entity.Invite.InvitingRewardRecord()
                        {
                            IsBeInviteRecord = true,
                            MallID = record.MallID,
                            InviteNo = record.InviteNo,
                            UID = record.BeInviteUID,// record.InviteUID,
                            ActivityID = record.ActivityID,
                            Type = RewardType.Coupon,
                            Name = item.Name,
                            PutID = item.PutID,
                            RuleID = item.RuleID,
                            VCode = coupon.VCode,
                            EnableTime = coupon.EnableTime,
                            ExpiredTime = coupon.ExpiredTime,
                            Count = 1,
                            RewardTime = DateTime.Now,
                        });
                    }
                }
            }
            if (activity.IsRewardGameFriends)
            {
                rewardLogList.AddRange(await RewardGamesFriends(record, activity));
                foreach (var item in record.RewardGameListFriends)
                {
                    await invitingRewardRecordRepo.InsertAsync(new Entity.Invite.InvitingRewardRecord()
                    {
                        IsBeInviteRecord = true,
                        MallID = record.MallID,
                        InviteNo = record.InviteNo,
                        UID = record.BeInviteUID,// record.InviteUID,
                        ActivityID = record.ActivityID,
                        Type = RewardType.Game,
                        ItemID = item.ID,
                        Name = item.Name,
                        EnableTime = item.EnableTime,
                        ExpiredTime = item.ExpiredTime,
                        Count = item.Count,
                        RewardTime = DateTime.Now,
                    });
                }
            }
            if (rewardLogList.All(e => e.IsSuccess))
            {
                record.BeRewardStatus = Enum.RewardStatus.Success;
            }
            else if (rewardLogList.All(e => !e.IsSuccess))
            {
                record.BeRewardStatus = Enum.RewardStatus.Fail;
            }
            else
            {
                record.BeRewardStatus = Enum.RewardStatus.PartialSuccess;
            }
            //irewardLog.IsReward = true;
            //irewardLog.RewardLogList = rewardLogList;
            //await invitingRewardLogRepo.UpdateOneAsync(e => e.ID == irewardLog.ID, irewardLog);
            await invitingRecordRepo.UpdateOneAsync(e => e.ID == record.ID, record);

        }

        #endregion

        #region 邀请成功 邀请人和被邀请人 都有奖励

        /// <summary>
        /// 上宾生活广场 邀请成功逻辑 （包含被邀请处理）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<string>> SBSHGCInviteSuccess(InvitSuccessRequest request)
        {
            #region 前置条件验证
            if (request.InvitedUID == 0)
            {
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "无邀请"
                };
            }
            // 邀请的用户已被邀请
            var inInvited = await invitingRecordRepo.ExistsAsync(e => e.MallID == request.MallID && e.BeInviteUID == request.UID && e.InviteType != InviteRecordType.WXInvite);
            if (inInvited)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    BeInviteUID = request.UID,
                    BeInviteMobile = request.Mobile,
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = request.ApplyTime,
                    MallID = request.MallID,
                    Msg = $"用户{request.UID}手机号{request.Mobile}已存在邀请记录"
                });
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = $"用户{request.UID}手机号{request.Mobile}已存在邀请记录"
                };
            }

            // 当前的邀请活动
            var invitingActivity = await invitingActivityRepo.GetAsync(e => e.MallID == request.MallID && e.Status == Enum.InviteStatus.OnLine && e.ActivityType != InviteActivityType.WXInvite && e.StartTime <= DateTime.Now && e.EndTime > DateTime.Now);
            if (invitingActivity == null)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    BeInviteUID = request.UID,
                    BeInviteMobile = request.Mobile,
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = request.ApplyTime,
                    MallID = request.MallID,
                    Msg = "当前无有效的邀请活动",
                });
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "当前无有效的邀请活动"
                };
            }

            // 查询邀请人卡信息
            var inviteCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.InvitedUID
            });
            // 查询邀请人信息
            var inviteUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest
            {
                MallID = request.MallID,
                UID = request.InvitedUID
            });
            if (inviteCardRes.Code != 1 || inviteUser.Code != 1)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    ActivityID = invitingActivity.ID,
                    ActivityName = invitingActivity.Name,
                    BeInviteUID = request.UID,
                    BeInviteMobile = request.Mobile,
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = request.ApplyTime,
                    MallID = request.MallID,
                    Msg = "邀请会员不存在," + inviteCardRes.Message,
                });
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "邀请会员不存在," + inviteCardRes.Message
                };
            }

            //查询被邀请人信息
            var beInviteUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (beInviteUser.Code != 1)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    ActivityID = invitingActivity.ID,
                    ActivityName = invitingActivity.Name,
                    BeInviteUID = request.UID,
                    BeInviteMobile = request.Mobile,
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = request.ApplyTime,
                    MallID = request.MallID,
                    Msg = "被邀请用户不存在," + beInviteUser.Message,
                });
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "被邀请用户不存在," + beInviteUser.Message
                };
            }
            #endregion


            // 新增或更新邀请记录
            var inviteRecord = new InvitingRecord
            {
                MallID = request.MallID,
                ActivityID = invitingActivity.ID,
                ActivityNo = invitingActivity.ActivityNo,
                ActivityName = invitingActivity.Name,
                BeInviteCardNo = request.CardNo,
                BeInviteMobile = request.Mobile,
                BeInviteName = string.IsNullOrEmpty(request.UserName) ? beInviteUser.Data.NickName : request.UserName,
                BeInviteUID = request.UID,
                InviteCardNo = inviteCardRes.Data.CardNo,
                InviteMobile = inviteCardRes.Data.Mobile,
                InviteName = inviteUser.Data.UserName,
                InviteTime = request.CreateTime,
                InviteUID = request.InvitedUID,
                RewardStatus = Enum.RewardStatus.NotReward,
                BeRewardStatus = Enum.RewardStatus.WaitReward,//被邀请人 奖励状态
                InviteNo = await autoIncrementedRepo.GetSerialNumberWidthMallID("InvitingRecord", "InviteNo", request.MallID)
            };
            var filter = InvitingRecordRepo.Filter.Where(e => e.MallID == request.MallID && e.BeInviteUID == request.UID && e.InviteUID == request.InvitedUID);
            inviteRecord = await invitingRecordRepo.FindOneAndUpdateAsync(filter, inviteRecord, true);

            if (invitingActivity.IsRewardBonusFriends || invitingActivity.IsRewardCouponFriends || invitingActivity.IsRewardGameFriends)
            {
                //被邀请人发放奖励
                await BeInviteSendRewardAndSaveToRewardRecord(inviteRecord, invitingActivity);
            }


            #region 阶梯奖励 验证及发放奖励
            //判断是阶梯奖励 邀请活动
            if (invitingActivity.InviteRewardRuleList != null && invitingActivity.InviteRewardRuleList.Count > 0)
            {
                //查询当前总共邀请数量 ,
                var totalInviteCount = await invitingRecordRepo.CountAsync(e => e.MallID == request.MallID && e.ActivityID == invitingActivity.ID && e.InviteUID == request.InvitedUID, readPreference: ReadPreference.Primary);

                InviteRewardRuleModel inviteRewardRule = null;

                //循环阶梯奖励规则，找出最近可发放规则
                foreach (InviteRewardRuleModel rewardRule in invitingActivity.InviteRewardRuleList)
                {
                    //查询当前规则已奖励次数；
                    var rewardLogCount = await invitingRewardLogRepo.CountAsync(e => e.MallID == request.MallID && e.InviteUID == request.InvitedUID && e.ActivityID == invitingActivity.ID && e.IsReward && e.InviteRewardRuleNo == rewardRule.InviteRewardRuleNo);

                    //计算当前邀请次数，可执行奖励规则，有可能多次触发发放奖励
                    var invitingCount = totalInviteCount % rewardRule.InvitingCount;
                    if (invitingCount == 0 && rewardLogCount < rewardRule.RewardUpperLimit)
                    {//当前规则，达到发放奖励标准, 发放奖励

                        inviteRewardRule = rewardRule;

                        // 当前阶梯奖励规则中， 当前未奖励记录
                        var invitingRewardLogFilter = InvitingRewardLogRepo.Filter.Where(e => e.MallID == request.MallID && e.InviteUID == request.InvitedUID && e.ActivityID == invitingActivity.ID && !e.IsReward && e.InviteRewardRuleNo == rewardRule.InviteRewardRuleNo);
                        var invitingRewardLogUpdate = Builders<InvitingRewardLog>.Update.Set(e => e.MallID, request.MallID).Set(e => e.ActivityID, invitingActivity.ID)
                              .Set(e => e.ActivityName, invitingActivity.Name).Set(e => e.InviteRewardRuleNo, rewardRule.InviteRewardRuleNo)
                                .Set(e => e.InviteUID, request.InvitedUID).Set(e => e.InviteMobile, inviteCardRes.Data.Mobile).Set(e => e.InviteCount, rewardRule.InvitingCount)
                                 .Set(e => e.UpdateTime, DateTime.Now).Push(e => e.RecordIDList, inviteRecord.ID);

                        var invitingRewardLog = await invitingRewardLogRepo.FindOneAndUpdateAsync(invitingRewardLogFilter, invitingRewardLogUpdate, true);//查不到就创建
                        inviteRecord.InvitingRewardLogID = invitingRewardLog.ID;
                        inviteRecord.InviteRewardRuleNo = rewardRule.InviteRewardRuleNo;

                        //同一邀请记录多次奖励 不重复重置 奖励状态；
                        if (inviteRecord.RewardStatus == RewardStatus.NotReward)
                        {
                            inviteRecord.RewardStatus = Enum.RewardStatus.WaitReward;
                        }

                        await invitingRecordRepo.UpdateOneAsync(e => e.ID == inviteRecord.ID, inviteRecord);
                        //邀请人 发放奖励
                        await InviteSendRewardAndSaveToRewardRecord(inviteRecord, invitingActivity, invitingRewardLog, inviteRewardRule);

                    }

                }

                if (inviteRewardRule == null)
                {//没有可用奖励规则
                    await invitingLogRepo.InsertAsync(new InvitingLog
                    {
                        ActivityID = invitingActivity.ID,
                        ActivityName = invitingActivity.Name,
                        BeInviteUID = request.UID,
                        BeInviteMobile = request.Mobile,
                        CreateTime = DateTime.Now,
                        InviteUID = request.InvitedUID,
                        InviteTime = request.ApplyTime,
                        MallID = request.MallID,
                        Msg = $"已超过当前活动{invitingActivity.Name}所有阶梯奖励次数",
                    });
                    return new ContractModel.ResponseModel<string>
                    {
                        Code = 0,
                        Message = $"已超过当前活动{invitingActivity.Name}所有阶梯奖励次数",
                    };
                }

                return new ContractModel.ResponseModel<string> { };

            }

            #endregion

            #region 普通邀请 奖励验证及发放
            // 已奖励次数
            var rewardedCount = await invitingRewardLogRepo.CountAsync(e => e.MallID == request.MallID && e.ActivityID == invitingActivity.ID && e.InviteUID == request.InvitedUID && e.IsReward);
            if (rewardedCount >= invitingActivity.RewardUpperLimit)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    ActivityID = invitingActivity.ID,
                    ActivityName = invitingActivity.Name,
                    BeInviteUID = request.UID,
                    BeInviteMobile = request.Mobile,
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = request.ApplyTime,
                    MallID = request.MallID,
                    Msg = $"已超过当前活动{invitingActivity.Name}奖励次数上线{invitingActivity.RewardUpperLimit}",
                });
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = $"已超过当前活动{invitingActivity.Name}奖励次数上线{invitingActivity.RewardUpperLimit}",
                };
            }

            // 当前未奖励记录
            var logfilter = InvitingRewardLogRepo.Filter.Where(e => e.MallID == request.MallID && e.InviteUID == request.InvitedUID && e.ActivityID == invitingActivity.ID && !e.IsReward && e.InviteCount < invitingActivity.InvitingCount);
            var logUpdator = Builders<InvitingRewardLog>.Update.Set(e => e.MallID, request.MallID).Set(e => e.ActivityID, invitingActivity.ID).Set(e => e.ActivityName, invitingActivity.Name)
                .Set(e => e.InviteUID, request.InvitedUID).Set(e => e.InviteMobile, inviteCardRes.Data.Mobile).Inc(e => e.InviteCount, 1)
                .Set(e => e.UpdateTime, DateTime.Now).Push(e => e.RecordIDList, inviteRecord.ID);
            var rewardLog = await invitingRewardLogRepo.FindOneAndUpdateAsync(logfilter, logUpdator, true);
            inviteRecord.InvitingRewardLogID = rewardLog.ID;
            if (rewardLog.InviteCount == invitingActivity.InvitingCount)
            {
                inviteRecord.RewardStatus = Enum.RewardStatus.WaitReward;
                await invitingRecordRepo.UpdateOneAsync(e => e.ID == inviteRecord.ID, inviteRecord);

                //邀请人 发放奖励
                await InviteSendRewardAndSaveToRewardRecord(inviteRecord, invitingActivity, rewardLog);//可以直接使用 SendReward();
            }
            return new ContractModel.ResponseModel<string> { };

            #endregion

        }

        #region 被邀请人 奖励发放 方法
        public static async Task<RewardLog> RewardBonusFriends(InvitingRecord record, InvitingActivity activity)
        {
            var modifyRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest
            {
                Bonus = activity.RewardBonusFriends,
                BonusAction = ClientUser.Enum.BonusAction.Others,
                Reason = "受邀送积分",
                BonusTime = DateTime.Now,
                CreatorID = record.InviteUID,// record.BeInviteUID,
                MallID = record.MallID,
                UserID = record.BeInviteUID,// record.InviteUID,
                RefID = $"BeInvite_{record.ID}"
            });
            var rewardLog = new RewardLog
            {
                Count = activity.RewardBonusFriends,
                Name = "积分",
                RewardType = Enum.RewardType.Bonus,
                IsSuccess = false
            };
            rewardLog.ErrorMsg = modifyRes.Message;
            if (modifyRes.Code == 1)
            {
                rewardLog.IsSuccess = true;
                record.IsRewardBonusFriends = true;
                record.RewardBonusFriends = activity.RewardBonusFriends;
            }
            return rewardLog;
        }

        public static async Task<List<RewardLog>> RewardCouponFriends(InvitingRecord record, InvitingActivity activity)
        {
            var rewardLogList = new List<RewardLog>();
            var rewardedCouponListFriends = new List<Entity.RewardedCoupon>();
            foreach (var couponRule in activity.CouponRuleListFriends)
            {
                var ruleIndex = activity.CouponRuleListFriends.IndexOf(couponRule);
                var rewardedCoupon = new Entity.RewardedCoupon
                {
                    Count = couponRule.RewardCount,
                    Name = couponRule.Name,
                    PutID = couponRule.PutID,
                    RuleID = couponRule.RuleID,
                };

                var userCouponList = new List<SendCoupon_UserInfo>();
                for (int i = 0; i < couponRule.RewardCount; i++)
                {
                    userCouponList.Add(new SendCoupon_UserInfo
                    {
                        CardNo = record.BeInviteCardNo,// record.InviteCardNo,
                        Mobile = record.BeInviteMobile,// record.InviteMobile,
                        PICMID = couponRule.PutID,
                        UserID = record.BeInviteUID,// record.InviteUID,
                        UserName = record.BeInviteName,// record.InviteName,
                        TraceID = record.ID.ToString() + "-n" + "-" + ruleIndex + "-" + i,
                        BussinessID = record.InviteNo
                    });
                }
                var sendRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new SendCouponParam
                {
                    MallID = record.MallID,
                    ReceiveState = CouponCenter.Enum.ReceiveState.Receive,
                    ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Invitation,
                    IsAllSuccess = true,
                    ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.WiXin,
                    UserList = userCouponList
                });
                var rewardLog = new RewardLog
                {
                    Count = couponRule.RewardCount,
                    Name = couponRule.Name,
                    RewardType = Enum.RewardType.Coupon,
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
                    await invitingActivityRepo.FindOneAndUpdateAsync(e => e.ID == activity.ID, Builders<InvitingActivity>.Update.Inc(e => e.CouponRuleListFriends[ruleIndex].RemainCount, -couponRule.RewardCount));
                }
                rewardLogList.Add(rewardLog);
                rewardedCouponListFriends.Add(rewardedCoupon);
            }
            record.IsRewardCouponFriends = true;
            record.RewardCouponListFriends = rewardedCouponListFriends;
            return rewardLogList;
        }

        public static async Task<List<RewardLog>> RewardGamesFriends(InvitingRecord record, InvitingActivity activity)
        {
            var rewardLogList = new List<RewardLog>();

            var rewardedGameListFriends = new List<Entity.RewardedGame>();
            foreach (var game in activity.RewardGameListFriends)
            {
                var rewardedGame = new Entity.RewardedGame
                {
                    ID = game.ID,
                    Name = game.Name,
                    Count = game.RewardCount,
                    EnableTime = game.EStartTime,
                    ExpiredTime = game.EEndTime
                };

                var lotteryRes = await Mc.Lottery.Service.Client.APIClient.GetInstance.AddUserChance(new Lottery.ContractModel.DTO.AddUserChanceParam
                {
                    BiID = game.ID,
                    ChanceType = Lottery.Enum.ChanceType.Largess,
                    Count = game.RewardCount,
                    MallID = record.MallID,
                    UserID = record.BeInviteUID,// record.InviteUID
                });
                var rewardLog = new RewardLog
                {
                    Count = game.RewardCount,
                    Name = game.Name,
                    RewardType = Enum.RewardType.Game,
                    IsSuccess = false,
                    ErrorMsg = lotteryRes.Message
                };
                if (lotteryRes.Code == Lottery.Enum.Code.Success)
                {
                    rewardLog.IsSuccess = true;
                }
                rewardLogList.Add(rewardLog);
                rewardedGameListFriends.Add(rewardedGame);
            }
            record.IsRewardGameFriends = true;
            record.RewardGameListFriends = rewardedGameListFriends;
            return rewardLogList;
        }

        #endregion

        //被邀请 奖励记录
        public static async Task<InviteRewardRecordResponse> GetBeInviteRewardRecord(InviteRewardRecordRequest request)
        {
            //查询被邀请记录
            var list = await invitingRewardRecordRepo.ListAsync(request.MallID, request.UID, request.ActivityID, request.Type, request.PageIndex, request.PageSize, true);
            return new InviteRewardRecordResponse()
            {
                Data = list.Select(o => new InviteRewardRecordModel
                {
                    ItemID = o.ItemID,
                    Name = o.Name,
                    PutID = o.PutID,
                    RuleID = o.RuleID,
                    Type = o.Type,
                    VCode = o.VCode,
                    RewardBonus = o.RewardBonus,
                    RewardTime = o.RewardTime,
                    EnableTime = o.EnableTime,
                    ExpiredTime = o.ExpiredTime,
                }),
            };
        }

        #endregion


        #region 邀请付费会员奖励 

        public static async Task<InvitingRecord> GetInviteMemberPlusWaitRewardRecordByUID(long mallId, long UID)
        {
            return await invitingRecordRepo.GetInviteMemberPlusWaitRewardRecordByUID(mallId, UID);

            //return await invitingRecordRepo.GetAsync(o => o.MallID == mallId && o.BeInviteUID == UID && (o.RewardStatus == RewardStatus.WaitReward || o.RewardStatus == RewardStatus.NotReward) && o.InviteType == InviteRecordType.MemberPlue);
        }


        #region 邀请事件 记录
        /// <summary>
        /// 邀请付费会员 成功逻辑 （包含被邀请处理）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> InviteMemberPlueSuccess(InvitSuccessRequest request)
        {
            if (request.InvitedUID == 0)
            {
                return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "无邀请"
                };
            }

            // 当前的邀请活动
            var invitingActivity = await invitingActivityRepo.GetAsync(e => e.MallID == request.MallID && e.Status == Enum.InviteStatus.OnLine && e.StartTime <= DateTime.Now && e.EndTime > DateTime.Now);
            if (invitingActivity == null)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    BeInviteUID = request.UID,
                    BeInviteMobile = request.Mobile,
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = request.ApplyTime,
                    MallID = request.MallID,
                    Msg = "当前无有效的邀请活动",
                });
                return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "当前无有效的邀请活动"
                };
            }

            request.ApplyTime = DateTime.Now;
            // 邀请成为付费会员的用户已被邀请 根据活动ID筛选
            var inInvited = await invitingRecordRepo.ExistsAsync(e => e.MallID == request.MallID && e.ActivityID == invitingActivity.ID && e.BeInviteUID == request.UID && e.InviteType == InviteRecordType.MemberPlue);
            if (inInvited)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    BeInviteUID = request.UID,
                    BeInviteMobile = request.Mobile,
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = request.ApplyTime,
                    MallID = request.MallID,
                    Msg = $"活动{invitingActivity.ID}中用户{request.UID}手机号{request.Mobile}已存在邀请记录"
                });
                return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>
                {
                    Code = 1,
                    Message = $"活动{invitingActivity.ID}中用户{request.UID}手机号{request.Mobile}已存在邀请记录"
                };
            }



            // 查询邀请人卡信息
            var inviteCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.InvitedUID
            });
            // 查询邀请人用户信息
            var inviteUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest
            {
                MallID = request.MallID,
                UID = request.InvitedUID
            });
            if (inviteCardRes.Code != 1 || inviteUser.Code != 1)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    ActivityID = invitingActivity.ID,
                    ActivityName = invitingActivity.Name,
                    BeInviteUID = request.UID,
                    BeInviteMobile = request.Mobile,
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = request.ApplyTime,
                    MallID = request.MallID,
                    Msg = "邀请会员不存在," + inviteCardRes.Message,
                });
                return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "邀请会员不存在," + inviteCardRes.Message
                };
            }

            //查询被邀请人信息
            var beInviteUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (beInviteUser.Code != 1)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    ActivityID = invitingActivity.ID,
                    ActivityName = invitingActivity.Name,
                    BeInviteUID = request.UID,
                    BeInviteMobile = request.Mobile,
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = request.ApplyTime,
                    MallID = request.MallID,
                    Msg = "被邀请用户不存在," + beInviteUser.Message,
                });
                return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "被邀请用户不存在," + beInviteUser.Message
                };
            }

            // 新增或更新邀请记录
            var inviteRecord = new InvitingRecord
            {
                MallID = request.MallID,
                InviteType = InviteRecordType.MemberPlue,//邀新记录类型，付费会员邀新
                ActivityID = invitingActivity.ID,
                ActivityNo = invitingActivity.ActivityNo,
                ActivityName = invitingActivity.Name,
                //BeInviteCardNo = request.CardNo,
                BeInviteMobile = beInviteUser.Data.Mobile,
                BeInviteName = beInviteUser.Data.UserName,
                BeInviteUID = request.UID,
                InviteCardNo = inviteCardRes.Data.CardNo,
                InviteMobile = inviteCardRes.Data.Mobile,
                InviteName = inviteUser.Data.UserName,
                InviteTime = DateTime.Now,// request.CreateTime,
                InviteUID = request.InvitedUID,
                RewardStatus = Enum.RewardStatus.NotReward,
                BeRewardStatus = Enum.RewardStatus.WaitReward,//被邀请人 奖励状态
                InviteNo = await autoIncrementedRepo.GetSerialNumberWidthMallID("InvitingRecord", "InviteNo", request.MallID)
            };
            var filter = InvitingRecordRepo.Filter.Where(e => e.MallID == request.MallID && e.BeInviteUID == request.UID && e.InviteUID == request.InvitedUID && e.InviteType == InviteRecordType.MemberPlue);
            inviteRecord = await invitingRecordRepo.FindOneAndUpdateAsync(filter, inviteRecord, true);


            //// 已奖励次数
            //var rewardedCount = await invitingRewardLogRepo.CountAsync(e => e.MallID == request.MallID && e.ActivityID == invitingActivity.ID && e.InviteUID == request.InvitedUID && e.IsReward);
            //if (rewardedCount >= invitingActivity.RewardUpperLimit)
            //{
            //    await invitingLogRepo.InsertAsync(new InvitingLog
            //    {
            //        ActivityID = invitingActivity.ID,
            //        ActivityName = invitingActivity.Name,
            //        BeInviteUID = request.UID,
            //        BeInviteMobile = request.Mobile,
            //        CreateTime = DateTime.Now,
            //        InviteUID = request.InvitedUID,
            //        InviteTime = request.ApplyTime,
            //        MallID = request.MallID,
            //        Msg = $"已超过当前活动{invitingActivity.Name}奖励次数上线{invitingActivity.RewardUpperLimit}",
            //    });
            //    return new ContractModel.ResponseModel<string>
            //    {
            //        Code = 0,
            //        Message = $"已超过当前活动{invitingActivity.Name}奖励次数上线{invitingActivity.RewardUpperLimit}",
            //    };
            //}

            //// 当前未奖励记录
            //var logfilter = InvitingRewardLogRepo.Filter.Where(e => e.MallID == request.MallID && e.InviteUID == request.InvitedUID && e.ActivityID == invitingActivity.ID && !e.IsReward && e.InviteCount < invitingActivity.InvitingCount);
            //var logUpdator = Builders<InvitingRewardLog>.Update.Set(e => e.MallID, request.MallID).Set(e => e.ActivityID, invitingActivity.ID).Set(e => e.ActivityName, invitingActivity.Name)
            //    .Set(e => e.InviteUID, request.InvitedUID).Set(e => e.InviteMobile, inviteCardRes.Data.Mobile).Inc(e => e.InviteCount, 1)
            //    .Set(e => e.UpdateTime, DateTime.Now).Push(e => e.RecordIDList, inviteRecord.ID);
            //var rewardLog = await invitingRewardLogRepo.FindOneAndUpdateAsync(logfilter, logUpdator, true);
            //inviteRecord.InvitingRewardLogID = rewardLog.ID;
            //if (rewardLog.InviteCount == invitingActivity.InvitingCount)
            //{
            //    inviteRecord.RewardStatus = Enum.RewardStatus.WaitReward;
            //    await invitingRecordRepo.UpdateOneAsync(e => e.ID == inviteRecord.ID, inviteRecord);
            //}
            return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>
            {
                Code = 1,
            };
        }

        #endregion

        #region 付费会员状态变更 发放奖励

        public static async Task InviteMemberPlusChangeStatus(InvitingRecord inviteRecord, InvitingActivity invitingActivity, DateTime applyTime, string mobile)
        {
            if (invitingActivity.IsRewardBonusFriends || invitingActivity.IsRewardCouponFriends || invitingActivity.IsRewardGameFriends)
            {
                //被邀请人发放奖励
                await BeInviteSendRewardAndSaveToRewardRecord(inviteRecord, invitingActivity);
            }

            // 已奖励次数
            var rewardedCount = await invitingRewardLogRepo.CountAsync(e => e.MallID == inviteRecord.MallID && e.ActivityID == invitingActivity.ID && e.InviteUID == inviteRecord.InviteUID && e.IsReward);
            if (rewardedCount >= invitingActivity.RewardUpperLimit)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    ActivityID = invitingActivity.ID,
                    ActivityName = invitingActivity.Name,
                    BeInviteUID = inviteRecord.BeInviteUID,
                    BeInviteMobile = mobile,//被邀请人手机号
                    CreateTime = DateTime.Now,
                    InviteUID = inviteRecord.InviteUID,
                    InviteTime = applyTime,
                    MallID = inviteRecord.MallID,
                    Msg = $"已超过当前活动{invitingActivity.Name}奖励次数上线{invitingActivity.RewardUpperLimit}",
                });
                //return new ContractModel.ResponseModel<string>
                //{
                //    Code = 0,
                //    Message = $"已超过当前活动{invitingActivity.Name}奖励次数上线{invitingActivity.RewardUpperLimit}",
                //};
            }
            else
            {

                // 当前未奖励记录
                var logfilter = InvitingRewardLogRepo.Filter.Where(e => e.MallID == inviteRecord.MallID && e.InviteUID == inviteRecord.InviteUID && e.ActivityID == invitingActivity.ID && !e.IsReward && e.InviteCount < invitingActivity.InvitingCount);
                var logUpdator = Builders<InvitingRewardLog>.Update.Set(e => e.MallID, inviteRecord.MallID).Set(e => e.ActivityID, invitingActivity.ID).Set(e => e.ActivityName, invitingActivity.Name)
                    .Set(e => e.InviteUID, inviteRecord.InviteUID).Set(e => e.InviteMobile, inviteRecord.InviteMobile).Inc(e => e.InviteCount, 1)
                    .Set(e => e.UpdateTime, DateTime.Now).Push(e => e.RecordIDList, inviteRecord.ID);
                var rewardLog = await invitingRewardLogRepo.FindOneAndUpdateAsync(logfilter, logUpdator, true);
                inviteRecord.InvitingRewardLogID = rewardLog.ID;
                if (rewardLog.InviteCount == invitingActivity.InvitingCount)
                {
                    inviteRecord.RewardStatus = Enum.RewardStatus.WaitReward;
                    await invitingRecordRepo.UpdateOneAsync(e => e.ID == inviteRecord.ID, inviteRecord);

                    //邀请人 发放奖励
                    await InviteSendRewardAndSaveToRewardRecord(inviteRecord, invitingActivity, rewardLog);//可以直接使用 SendReward();
                }
            }


        }

        #endregion

        #region 邀请人 用户及会员状态
        public static async Task<InvitedUserResponse> GetInvitedUser(InvitedUserRequest request)
        {
            var result = new InvitedUserResponse() { };

            // 查询邀请人卡信息
            var inviteCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.InvitedUID
            });
            if (inviteCardRes.Code != 1)
            {
                result.Code = inviteCardRes.Code;
                result.Message = inviteCardRes.Message;
                return result;
            }
            // 查询邀请人用户信息
            var inviteUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest
            {
                MallID = request.MallID,
                UID = request.InvitedUID
            });
            if (inviteUser.Code != 1)
            {
                result.Code = inviteUser.Code;
                result.Message = inviteUser.Message;
                return result;
            }

            if (inviteUser.Code == 1)
            {
                result.Data = new InvitedUserModel()
                {
                    ID = inviteUser.Data.ID,
                    UserName = inviteUser.Data.UserName,
                    Avatar = inviteUser.Data.Avatar,
                    NickName = inviteUser.Data.NickName
                };
            }
            else
            {
                result.Code = 0;
            }
            return result;
        }

        #endregion

        #endregion

        #region 邀请成功 发信息

        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="rewardLog"></param>
        /// <returns></returns>
        private static async Task InviteActivitySendMessage(InvitingRewardLog rewardLog)
        {
            var userInfo = await GetInvitedUserName(new InvitedUserNameRequest()
            {
                MallID = rewardLog.MallID,
                InvitedUID = rewardLog.InviteUID,
            });
            if (userInfo.Code == 1 && rewardLog.RewardLogList.Count > 0)
            {
                var rewardName = "";
                foreach (var item in rewardLog.RewardLogList)
                {
                    if (item.RewardType == RewardType.Bonus)
                    {
                        rewardName = rewardName + item.Count + item.Name + "/";
                    }
                    else if (item.RewardType == RewardType.Coupon)
                    {
                        rewardName = rewardName + item.Name + item.Count + "张/";
                    }
                    else if (item.RewardType == RewardType.Game)
                    {
                        rewardName = rewardName + item.Name + "游戏机会" + item.Count + "次/";
                    }
                }

                try
                {

                    var wxRes = Mc.MessageCenter.Client.TemplateMessageService.Instance.Send(new MessageCenter.Protocol.TemplateMessage()
                    {
                        MallId = (int)rewardLog.MallID,
                        UserId = rewardLog.InviteUID,
                        Channel = MessageCenter.Protocol.MessageChannel.Wechat,
                        // 业务模块编号
                        BusinessModuleId = "InviteActivity",
                        // 节点编号
                        BusinessNodeId = "InviteActivityAward",
                        Parameters = new Dictionary<string, string>
                    {
                        { "UserName",userInfo.Data},
                        { "InviteReward",rewardName},
                        { "RewardTime",rewardLog.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss")},
                     }
                    });

                    var smsRes = Mc.MessageCenter.Client.TemplateMessageService.Instance.Send(new MessageCenter.Protocol.TemplateMessage()
                    {
                        MallId = (int)rewardLog.MallID,
                        Mobile = rewardLog.InviteMobile,
                        Channel = MessageCenter.Protocol.MessageChannel.Mobile,
                        // 业务模块编号
                        BusinessModuleId = "InviteActivity",
                        // 节点编号
                        BusinessNodeId = "InviteActivityAward",
                        // 参数
                        Parameters = new Dictionary<string, string>
                    {
                        { "UserName",userInfo.Data},
                        { "InviteReward",rewardName},
                        { "RewardTime",rewardLog.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss")},
                     }
                    });

                    var appRes = Mc.MessageCenter.Client.TemplateMessageService.Instance.Send(new MessageCenter.Protocol.TemplateMessage()
                    {
                        MallId = (int)rewardLog.MallID,
                        Mobile = rewardLog.InviteMobile,
                        UserId = rewardLog.InviteUID,
                        Channel = MessageCenter.Protocol.MessageChannel.App,
                        // 业务模块编号
                        BusinessModuleId = "InviteActivity",
                        // 节点编号
                        BusinessNodeId = "InviteActivityAward",
                        // 参数
                        Parameters = new Dictionary<string, string>
                    {
                        { "UserName",userInfo.Data},
                        { "InviteReward",rewardName},
                        { "RewardTime",rewardLog.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss")},
                     }
                    });

                }
                catch (Exception)
                {

                }

                try
                {
                    //var filter = InvitingAuthApplyIDRepo.Filter.Where(x => x.ActivityID == rewardLog.ActivityID && x.MallID == rewardLog.MallID && x.InviteUID == rewardLog.InviteUID);
                    //var authApplyRes = await authApplyIDRepo.GetAsync(filter);

                    //if (!string.IsNullOrEmpty(authApplyRes.AuthApplyId))
                    //{
                        _ = Task.Run(
                     async () =>
                     await Mc.MessageCenter2.Client.MessageService.Instance.SendMessage(new MessageCenter2.Client.contract.SendMessageRequest()
                     {
                         MallId = rewardLog.MallID,
                         Module = "InviteActivity",
                         Event = "InviteActivityAward_LiteApp",
                         UserAuth = new MessageCenter2.Client.contract.UserAuth()
                         {
                             UserId = rewardLog.InviteUID
                         },
                         Order = new MessageCenter2.Client.contract.OrderCollection()
                         {
                             //BusinessId = order.OrderNo,
                             //AuthApplyId = authApplyRes.AuthApplyId,
                             //RelationId = authApplyRes.ID.ToString()
                         },
                         Parameters = new Dictionary<string, string>
                         {
                             { "UserName",userInfo.Data},
                             { "InviteReward",rewardName},
                             { "RewardTime",rewardLog.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss")}
                         }
                     }));
                    //}
                }
                catch (Exception)
                {

                }

            }


        }



        #endregion

        #region 阶梯奖励发放

        /// <summary>
        /// 送积分
        /// </summary>
        /// <param name="record"></param>
        /// <param name="bonus"></param>
        /// <returns></returns>
        public static async Task<RewardLog> LadderRewardBonus(InvitingRecord record, InviteRewardRuleModel rewardRule)
        {
            var modifyRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest
            {
                Bonus = rewardRule.RewardBonus,
                BonusAction = ClientUser.Enum.BonusAction.Others,
                Reason = "邀请送积分",
                BonusTime = DateTime.Now,
                CreatorID = record.BeInviteUID,
                MallID = record.MallID,
                UserID = record.InviteUID,
                RefID = $"{record.ID}-{rewardRule.InviteRewardRuleNo}"
            });
            var rewardLog = new RewardLog
            {
                Count = rewardRule.RewardBonus,
                Name = "积分",
                RewardType = Enum.RewardType.Bonus,
                IsSuccess = false
            };
            rewardLog.ErrorMsg = modifyRes.Message;
            if (modifyRes.Code == 1)
            {
                rewardLog.IsSuccess = true;
                record.IsRewardBonus = true;
                record.RewardBonus = rewardRule.RewardBonus;
            }
            return rewardLog;
        }

        public static async Task<List<RewardLog>> LadderRewardCoupon(InvitingRecord record, InvitingActivity activity, InviteRewardRuleModel rewardRule)
        {
            var rewardLogList = new List<RewardLog>();
            var rewardedCouponList = new List<Entity.RewardedCoupon>();

            foreach (InviteRewardRuleModel ruleModel in activity.InviteRewardRuleList)
            {
                if (ruleModel.InviteRewardRuleNo == rewardRule.InviteRewardRuleNo)
                {
                    var inviteRuleIndex = activity.InviteRewardRuleList.IndexOf(ruleModel);

                    foreach (var couponRule in rewardRule.CouponRuleList)
                    {
                        var ruleIndex = rewardRule.CouponRuleList.IndexOf(couponRule);
                        var rewardedCoupon = new Entity.RewardedCoupon
                        {
                            Count = couponRule.RewardCount,
                            Name = couponRule.Name,
                            PutID = couponRule.PutID,
                            RuleID = couponRule.RuleID,
                        };

                        var userCouponList = new List<SendCoupon_UserInfo>();
                        for (int i = 0; i < couponRule.RewardCount; i++)
                        {
                            userCouponList.Add(new SendCoupon_UserInfo
                            {
                                CardNo = record.InviteCardNo,
                                Mobile = record.InviteMobile,
                                PICMID = couponRule.PutID,
                                UserID = record.InviteUID,
                                UserName = record.InviteName,
                                TraceID = record.ID.ToString() + '-' + rewardRule.InviteRewardRuleNo + "-n" + "-" + ruleIndex + "-" + i,
                                BussinessID = record.InviteNo
                            });
                        }
                        var sendRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new SendCouponParam
                        {
                            MallID = record.MallID,
                            ReceiveState = CouponCenter.Enum.ReceiveState.Receive,
                            ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Invitation,
                            IsAllSuccess = true,
                            ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.WiXin,
                            UserList = userCouponList
                        });
                        var rewardLog = new RewardLog
                        {
                            Count = couponRule.RewardCount,
                            Name = couponRule.Name,
                            RewardType = Enum.RewardType.Coupon,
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
                            await invitingActivityRepo.FindOneAndUpdateAsync(e => e.ID == activity.ID, Builders<InvitingActivity>.Update.Inc(e => e.InviteRewardRuleList[inviteRuleIndex].CouponRuleList[ruleIndex].RemainCount, -couponRule.RewardCount));
                        }
                        rewardLogList.Add(rewardLog);
                        rewardedCouponList.Add(rewardedCoupon);
                    }

                    break;
                }
            }

            record.IsRewardCoupon = true;
            record.RewardCouponList = rewardedCouponList;
            return rewardLogList;
        }

        public static async Task<List<RewardLog>> LadderRewardGames(InvitingRecord record, InviteRewardRuleModel activity)
        {
            var rewardLogList = new List<RewardLog>();

            var rewardedGameList = new List<Entity.RewardedGame>();
            foreach (var game in activity.RewardGameList)
            {
                var rewardedGame = new Entity.RewardedGame
                {
                    ID = game.ID,
                    Name = game.Name,
                    Count = game.RewardCount,
                    EnableTime = game.EStartTime,
                    ExpiredTime = game.EEndTime
                };

                var lotteryRes = await Mc.Lottery.Service.Client.APIClient.GetInstance.AddUserChance(new Lottery.ContractModel.DTO.AddUserChanceParam
                {
                    BiID = game.ID,
                    ChanceType = Lottery.Enum.ChanceType.Largess,
                    Count = game.RewardCount,
                    MallID = record.MallID,
                    UserID = record.InviteUID
                });
                var rewardLog = new RewardLog
                {
                    Count = game.RewardCount,
                    Name = game.Name,
                    RewardType = Enum.RewardType.Game,
                    IsSuccess = false,
                    ErrorMsg = lotteryRes.Message
                };
                if (lotteryRes.Code == Lottery.Enum.Code.Success)
                {
                    rewardLog.IsSuccess = true;
                }
                rewardLogList.Add(rewardLog);
                rewardedGameList.Add(rewardedGame);
            }
            record.IsRewardGame = true;
            record.RewardGameList = rewardedGameList;
            return rewardLogList;
        }

        #endregion

        #region 邀请有礼拆分步骤给外部调用
        /// <summary>
        /// 获取邀请中的邀请记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="UID"></param>
        /// <returns></returns>
        public static async Task<InvitingRecord> GetInvitingRecordByUID(long mallId, long UID)
        {
            return await invitingRecordRepo.GetAsync(o => o.MallID == mallId && o.BeInviteUID == UID && o.RecordStatus == InvitingRecordStatus.Inviting);
        }
        /// <summary>
        /// 更新邀请记录的记录状态并发奖励
        /// </summary>
        /// <returns></returns>
        public static async Task<Tuple<bool, string>> ChangeInviteSuccess(long ID)
        {
            try
            {
                #region 变更邀请记录状态
                var update = Builders<InvitingRecord>.Update.Set(x => x.RecordStatus, InvitingRecordStatus.InviteSuccess);
                var inviteRecord = await invitingRecordRepo.FindOneAndUpdateAsync(x => x.ID == ID, update);
                #endregion
                #region 查看邀请活动是否存在
                var invitingActivity = await GetInvitingActivity(inviteRecord.MallID, inviteRecord.ActivityID);
                if (invitingActivity == null)
                {
                    return new Tuple<bool, string>(false, "邀请记录中的邀请活动已经过期");
                }
                #endregion
                #region 被邀请人奖励
                if (invitingActivity.IsRewardBonusFriends || invitingActivity.IsRewardCouponFriends || invitingActivity.IsRewardGameFriends)
                {
                    //被邀请人发放奖励
                    await BeInviteSendRewardAndSaveToRewardRecord(inviteRecord, invitingActivity);
                }
                #endregion
                #region 阶梯奖励 验证及发放奖励
                //判断是阶梯奖励 邀请活动
                if (invitingActivity.InviteRewardRuleList != null && invitingActivity.InviteRewardRuleList.Count > 0)
                {
                    //查询当前总共邀请数量 ,
                    var totalInviteCount = await invitingRecordRepo.CountAsync(e => e.MallID == inviteRecord.MallID && e.ActivityID == invitingActivity.ID && e.InviteUID == inviteRecord.InviteUID && e.RecordStatus == InvitingRecordStatus.InviteSuccess, readPreference: ReadPreference.Primary);

                    InviteRewardRuleModel inviteRewardRule = null;

                    //循环阶梯奖励规则，找出最近可发放规则
                    foreach (InviteRewardRuleModel rewardRule in invitingActivity.InviteRewardRuleList)
                    {
                        //查询当前规则已奖励次数；
                        var rewardLogCount = await invitingRewardLogRepo.CountAsync(e => e.MallID == inviteRecord.MallID && e.InviteUID == inviteRecord.InviteUID && e.ActivityID == invitingActivity.ID && e.IsReward && e.InviteRewardRuleNo == rewardRule.InviteRewardRuleNo);

                        //计算当前邀请次数，可执行奖励规则，有可能多次触发发放奖励
                        var invitingCount = totalInviteCount % rewardRule.InvitingCount;
                        if (invitingCount == 0 && rewardLogCount < rewardRule.RewardUpperLimit)
                        {//当前规则，达到发放奖励标准, 发放奖励

                            inviteRewardRule = rewardRule;

                            // 当前阶梯奖励规则中， 当前未奖励记录
                            var invitingRewardLogFilter = InvitingRewardLogRepo.Filter.Where(e => e.MallID == inviteRecord.MallID && e.InviteUID == inviteRecord.InviteUID && e.ActivityID == invitingActivity.ID && !e.IsReward && e.InviteRewardRuleNo == rewardRule.InviteRewardRuleNo);
                            var invitingRewardLogUpdate = Builders<InvitingRewardLog>.Update.Set(e => e.MallID, inviteRecord.MallID).Set(e => e.ActivityID, invitingActivity.ID)
                                  .Set(e => e.ActivityName, invitingActivity.Name).Set(e => e.InviteRewardRuleNo, rewardRule.InviteRewardRuleNo)
                                    .Set(e => e.InviteUID, inviteRecord.InviteUID).Set(e => e.InviteMobile, inviteRecord.InviteMobile).Set(e => e.InviteCount, rewardRule.InvitingCount)
                                     .Set(e => e.UpdateTime, DateTime.Now).Push(e => e.RecordIDList, inviteRecord.ID);

                            var invitingRewardLog = await invitingRewardLogRepo.FindOneAndUpdateAsync(invitingRewardLogFilter, invitingRewardLogUpdate, true);//查不到就创建
                            inviteRecord.InvitingRewardLogID = invitingRewardLog.ID;
                            inviteRecord.InviteRewardRuleNo = rewardRule.InviteRewardRuleNo;

                            //同一邀请记录多次奖励 不重复重置 奖励状态；
                            if (inviteRecord.RewardStatus == RewardStatus.NotReward)
                            {
                                inviteRecord.RewardStatus = Enum.RewardStatus.WaitReward;
                            }

                            await invitingRecordRepo.UpdateOneAsync(e => e.ID == inviteRecord.ID, inviteRecord);
                            //邀请人 发放奖励
                            await InviteSendRewardAndSaveToRewardRecord(inviteRecord, invitingActivity, invitingRewardLog, inviteRewardRule);
                        }
                    }
                    if (inviteRewardRule == null)
                    {//没有可用奖励规则
                        await invitingLogRepo.InsertAsync(new InvitingLog
                        {
                            ActivityID = invitingActivity.ID,
                            ActivityName = invitingActivity.Name,
                            BeInviteUID = inviteRecord.BeInviteUID,
                            BeInviteMobile = inviteRecord.BeInviteMobile,
                            CreateTime = DateTime.Now,
                            InviteUID = inviteRecord.InviteUID,
                            InviteTime = inviteRecord.InviteTime,
                            MallID = inviteRecord.MallID,
                            Msg = $"已超过当前活动{invitingActivity.Name}所有阶梯奖励次数",
                        });
                        return new Tuple<bool, string>(false, $"已超过当前活动{invitingActivity.Name}所有阶梯奖励次数");
                    }
                    return new Tuple<bool, string>(true, "");
                }
                #endregion
                return new Tuple<bool, string>(false, "当前活动没有可用奖励");
            }
            catch (Exception ex)
            {

                return new Tuple<bool, string>(false, ex.Message);
            }

        }
        /// <summary>
        /// 添加邀请记录
        /// </summary>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel> AddInvitingRecord(InvitSuccessRequest request)
        {
            #region 判断参数
            if (request.InvitedUID == 0)
            {
                return new ContractModel.ResponseModel
                {
                    Code = 0,
                    Message = "无邀请人"
                };
            }
            #endregion
            #region  验证用户是否已被邀请
            // 邀请的用户已被邀请
            var inInvited = await invitingRecordRepo.ExistsAsync(e => e.MallID == request.MallID && e.BeInviteUID == request.UID && (e.RecordStatus == InvitingRecordStatus.Inviting || e.RecordStatus == InvitingRecordStatus.InviteSuccess),readPreference:ReadPreference.Primary);
            if (inInvited)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    BeInviteUID = request.UID,
                    BeInviteMobile = request.Mobile,
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = request.ApplyTime,
                    MallID = request.MallID,
                    Msg = $"用户{request.UID}手机号{request.Mobile}已存在邀请记录"
                });
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = $"用户{request.UID}手机号{request.Mobile}已存在邀请记录"
                };
            }
            #endregion
            #region 验证邀请活动是否存在
            // 当前的邀请活动
            var invitingActivity = await invitingActivityRepo.GetAsync(e => e.MallID == request.MallID && e.Status == Enum.InviteStatus.OnLine && e.StartTime <= DateTime.Now && e.EndTime > DateTime.Now);
            if (invitingActivity == null)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    BeInviteUID = request.UID,
                    BeInviteMobile = request.Mobile,
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = request.ApplyTime,
                    MallID = request.MallID,
                    Msg = "当前无有效的邀请活动",
                });
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "当前无有效的邀请活动"
                };
            }
            #endregion
            #region 查看邀请人信息
            // 查询邀请人卡信息
            var inviteCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.InvitedUID
            });
            // 查询邀请人信息
            var inviteUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest
            {
                MallID = request.MallID,
                UID = request.InvitedUID
            });
            if (inviteCardRes.Code != 1 || inviteUser.Code != 1)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    ActivityID = invitingActivity.ID,
                    ActivityName = invitingActivity.Name,
                    BeInviteUID = request.UID,
                    BeInviteMobile = request.Mobile,
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = request.ApplyTime,
                    MallID = request.MallID,
                    Msg = "邀请会员不存在," + inviteCardRes.Message,
                });
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "邀请会员不存在," + inviteCardRes.Message
                };
            }
            #endregion
            #region  查询被邀请人信息
            //查询被邀请人信息
            var beInviteUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (beInviteUser.Code != 1)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    ActivityID = invitingActivity.ID,
                    ActivityName = invitingActivity.Name,
                    BeInviteUID = request.UID,
                    BeInviteMobile = request.Mobile,
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = request.ApplyTime,
                    MallID = request.MallID,
                    Msg = "被邀请用户不存在," + beInviteUser.Message,
                });
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "被邀请用户不存在," + beInviteUser.Message
                };
            }
            #endregion
            #region 新增或更新邀请记录
            // 新增或更新邀请记录
            var inviteRecord = new InvitingRecord
            {
                MallID = request.MallID,
                InviteType= request.InviteType,
                ActivityID = invitingActivity.ID,
                ActivityNo = invitingActivity.ActivityNo,
                ActivityName = invitingActivity.Name,
                BeInviteCardNo = request.CardNo,
                BeInviteMobile = request.Mobile,
                BeInviteName = string.IsNullOrEmpty(request.UserName) ? beInviteUser.Data.NickName : request.UserName,
                BeInviteUID = request.UID,
                InviteCardNo = inviteCardRes.Data.CardNo,
                InviteMobile = inviteCardRes.Data.Mobile,
                InviteName = inviteUser.Data.UserName,
                InviteTime = request.CreateTime,
                InviteUID = request.InvitedUID,
                RewardStatus = Enum.RewardStatus.NotReward,
                BeRewardStatus = Enum.RewardStatus.WaitReward,//被邀请人 奖励状态
                InviteNo = await autoIncrementedRepo.GetSerialNumberWidthMallID("InvitingRecord", "InviteNo", request.MallID),
                //新增邀请记录状态
                CreateTime = request.CreateTime,
                RecordStatus = request.RecordStatus
            };
            var filter = InvitingRecordRepo.Filter.Where(e => e.MallID == request.MallID && e.BeInviteUID == request.UID && e.InviteUID == request.InvitedUID);
            inviteRecord = await invitingRecordRepo.FindOneAndUpdateAsync(filter, inviteRecord, true);
            #endregion
            #region 状态是邀请成功，直接发奖励
            if (inviteRecord.RecordStatus == InvitingRecordStatus.InviteSuccess)
            {
                if (invitingActivity.IsRewardBonusFriends || invitingActivity.IsRewardCouponFriends || invitingActivity.IsRewardGameFriends)
                {
                    //被邀请人发放奖励
                    await BeInviteSendRewardAndSaveToRewardRecord(inviteRecord, invitingActivity);
                }

                #region 阶梯奖励 验证及发放奖励
                //判断是阶梯奖励 邀请活动
                if (invitingActivity.InviteRewardRuleList != null && invitingActivity.InviteRewardRuleList.Count > 0)
                {
                    //查询当前总共邀请数量 ,
                    var totalInviteCount = await invitingRecordRepo.CountAsync(e => e.MallID == inviteRecord.MallID && e.ActivityID == invitingActivity.ID && e.InviteUID == inviteRecord.InviteUID && e.RecordStatus == InvitingRecordStatus.InviteSuccess, readPreference: ReadPreference.Primary);

                    InviteRewardRuleModel inviteRewardRule = null;

                    //循环阶梯奖励规则，找出最近可发放规则
                    foreach (InviteRewardRuleModel rewardRule in invitingActivity.InviteRewardRuleList)
                    {
                        //查询当前规则已奖励次数；
                        var rewardLogCount = await invitingRewardLogRepo.CountAsync(e => e.MallID == inviteRecord.MallID && e.InviteUID == inviteRecord.InviteUID && e.ActivityID == invitingActivity.ID && e.IsReward && e.InviteRewardRuleNo == rewardRule.InviteRewardRuleNo);

                        //计算当前邀请次数，可执行奖励规则，有可能多次触发发放奖励
                        var invitingCount = totalInviteCount % rewardRule.InvitingCount;
                        if (invitingCount == 0 && rewardLogCount < rewardRule.RewardUpperLimit)
                        {//当前规则，达到发放奖励标准, 发放奖励

                            inviteRewardRule = rewardRule;

                            // 当前阶梯奖励规则中， 当前未奖励记录
                            var invitingRewardLogFilter = InvitingRewardLogRepo.Filter.Where(e => e.MallID == inviteRecord.MallID && e.InviteUID == inviteRecord.InviteUID && e.ActivityID == invitingActivity.ID && !e.IsReward && e.InviteRewardRuleNo == rewardRule.InviteRewardRuleNo);
                            var invitingRewardLogUpdate = Builders<InvitingRewardLog>.Update.Set(e => e.MallID, inviteRecord.MallID).Set(e => e.ActivityID, invitingActivity.ID)
                                  .Set(e => e.ActivityName, invitingActivity.Name).Set(e => e.InviteRewardRuleNo, rewardRule.InviteRewardRuleNo)
                                    .Set(e => e.InviteUID, inviteRecord.InviteUID).Set(e => e.InviteMobile, inviteRecord.InviteMobile).Set(e => e.InviteCount, rewardRule.InvitingCount)
                                     .Set(e => e.UpdateTime, DateTime.Now).Push(e => e.RecordIDList, inviteRecord.ID);

                            var invitingRewardLog = await invitingRewardLogRepo.FindOneAndUpdateAsync(invitingRewardLogFilter, invitingRewardLogUpdate, true);//查不到就创建
                            inviteRecord.InvitingRewardLogID = invitingRewardLog.ID;
                            inviteRecord.InviteRewardRuleNo = rewardRule.InviteRewardRuleNo;

                            //同一邀请记录多次奖励 不重复重置 奖励状态；
                            if (inviteRecord.RewardStatus == RewardStatus.NotReward)
                            {
                                inviteRecord.RewardStatus = Enum.RewardStatus.WaitReward;
                            }

                            await invitingRecordRepo.UpdateOneAsync(e => e.ID == inviteRecord.ID, inviteRecord);
                            //邀请人 发放奖励
                            await InviteSendRewardAndSaveToRewardRecord(inviteRecord, invitingActivity, invitingRewardLog, inviteRewardRule);
                        }
                    }
                    if (inviteRewardRule == null)
                    {//没有可用奖励规则
                        await invitingLogRepo.InsertAsync(new InvitingLog
                        {
                            ActivityID = invitingActivity.ID,
                            ActivityName = invitingActivity.Name,
                            BeInviteUID = inviteRecord.BeInviteUID,
                            BeInviteMobile = inviteRecord.BeInviteMobile,
                            CreateTime = DateTime.Now,
                            InviteUID = inviteRecord.InviteUID,
                            InviteTime = inviteRecord.InviteTime,
                            MallID = inviteRecord.MallID,
                            Msg = $"已超过当前活动{invitingActivity.Name}所有阶梯奖励次数",
                        });
                        return new ContractModel.ResponseModel
                        {
                            Code = 0,
                            Message = $"已超过当前活动{invitingActivity.Name}所有阶梯奖励次数"
                        };
                    }
                    return new ContractModel.ResponseModel
                    {
                        Code = 1,
                        Message = "发送奖励成功"
                    };
                }
                #endregion
            }
            #endregion
            return new ContractModel.ResponseModel
            {
                Code = 0,
                Message = "添加邀新记录成功"
            };
        }
        /// <summary>
        /// 变更邀请记录状态
        /// </summary>
        /// <returns></returns>
        public static async Task<bool> ChangeInvitingRecordStatus(long ID, InvitingRecordStatus status)
        {
            var update = Builders<InvitingRecord>.Update.Set(x => x.RecordStatus, status);
            var inviteRecord = await invitingRecordRepo.FindOneAndUpdateAsync(x => x.ID == ID, update);
            return inviteRecord != null;
        }
        #endregion

        #region 刷数据
        /// <summary>
        /// 更新邀请记录的记录状态并发奖励
        /// </summary>
        /// <returns></returns>
        public static async Task<Tuple<bool, string>> ChangeInviteSuccess_v2(long ID)
        {
            try
            {
                #region 变更邀请记录状态
                var update = Builders<InvitingRecord>.Update.Set(x => x.RecordStatus, InvitingRecordStatus.InviteSuccess);
                var inviteRecord = await invitingRecordRepo.FindOneAndUpdateAsync(x => x.ID == ID, update);
                #endregion
                #region 查看邀请活动是否存在
                var invitingActivity = await GetInvitingActivityV2(inviteRecord.MallID, inviteRecord.ActivityID);
                if (invitingActivity == null)
                {
                    return new Tuple<bool, string>(false, "邀请记录中的邀请活动已经过期");
                }
                #endregion
                #region 被邀请人奖励
                if (invitingActivity.IsRewardBonusFriends || invitingActivity.IsRewardCouponFriends || invitingActivity.IsRewardGameFriends)
                {
                    //被邀请人发放奖励
                    await BeInviteSendRewardAndSaveToRewardRecord(inviteRecord, invitingActivity);
                }
                #endregion
                #region 阶梯奖励 验证及发放奖励
                //判断是阶梯奖励 邀请活动
                if (invitingActivity.InviteRewardRuleList != null && invitingActivity.InviteRewardRuleList.Count > 0)
                {
                    //查询当前总共邀请数量 ,
                    var totalInviteCount = await invitingRecordRepo.CountAsync(e => e.MallID == inviteRecord.MallID && e.ActivityID == invitingActivity.ID && e.InviteUID == inviteRecord.InviteUID && e.RecordStatus == InvitingRecordStatus.InviteSuccess, readPreference: ReadPreference.Primary);

                    InviteRewardRuleModel inviteRewardRule = null;

                    //循环阶梯奖励规则，找出最近可发放规则
                    foreach (InviteRewardRuleModel rewardRule in invitingActivity.InviteRewardRuleList)
                    {
                        //查询当前规则已奖励次数；
                        var rewardLogCount = await invitingRewardLogRepo.CountAsync(e => e.MallID == inviteRecord.MallID && e.InviteUID == inviteRecord.InviteUID && e.ActivityID == invitingActivity.ID && e.IsReward && e.InviteRewardRuleNo == rewardRule.InviteRewardRuleNo);

                        //计算当前邀请次数，可执行奖励规则，有可能多次触发发放奖励
                        var invitingCount = totalInviteCount % rewardRule.InvitingCount;
                        if (invitingCount == 0 && rewardLogCount < rewardRule.RewardUpperLimit)
                        {//当前规则，达到发放奖励标准, 发放奖励

                            inviteRewardRule = rewardRule;

                            // 当前阶梯奖励规则中， 当前未奖励记录
                            var invitingRewardLogFilter = InvitingRewardLogRepo.Filter.Where(e => e.MallID == inviteRecord.MallID && e.InviteUID == inviteRecord.InviteUID && e.ActivityID == invitingActivity.ID && !e.IsReward && e.InviteRewardRuleNo == rewardRule.InviteRewardRuleNo);
                            var invitingRewardLogUpdate = Builders<InvitingRewardLog>.Update.Set(e => e.MallID, inviteRecord.MallID).Set(e => e.ActivityID, invitingActivity.ID)
                                  .Set(e => e.ActivityName, invitingActivity.Name).Set(e => e.InviteRewardRuleNo, rewardRule.InviteRewardRuleNo)
                                    .Set(e => e.InviteUID, inviteRecord.InviteUID).Set(e => e.InviteMobile, inviteRecord.InviteMobile).Set(e => e.InviteCount, rewardRule.InvitingCount)
                                     .Set(e => e.UpdateTime, DateTime.Now).Push(e => e.RecordIDList, inviteRecord.ID);

                            var invitingRewardLog = await invitingRewardLogRepo.FindOneAndUpdateAsync(invitingRewardLogFilter, invitingRewardLogUpdate, true);//查不到就创建
                            inviteRecord.InvitingRewardLogID = invitingRewardLog.ID;
                            inviteRecord.InviteRewardRuleNo = rewardRule.InviteRewardRuleNo;

                            //同一邀请记录多次奖励 不重复重置 奖励状态；
                            if (inviteRecord.RewardStatus == RewardStatus.NotReward)
                            {
                                inviteRecord.RewardStatus = Enum.RewardStatus.WaitReward;
                            }

                            await invitingRecordRepo.UpdateOneAsync(e => e.ID == inviteRecord.ID, inviteRecord);
                            //邀请人 发放奖励
                            await InviteSendRewardAndSaveToRewardRecord(inviteRecord, invitingActivity, invitingRewardLog, inviteRewardRule);
                        }
                    }
                    if (inviteRewardRule == null)
                    {//没有可用奖励规则
                        await invitingLogRepo.InsertAsync(new InvitingLog
                        {
                            ActivityID = invitingActivity.ID,
                            ActivityName = invitingActivity.Name,
                            BeInviteUID = inviteRecord.BeInviteUID,
                            BeInviteMobile = inviteRecord.BeInviteMobile,
                            CreateTime = DateTime.Now,
                            InviteUID = inviteRecord.InviteUID,
                            InviteTime = inviteRecord.InviteTime,
                            MallID = inviteRecord.MallID,
                            Msg = $"已超过当前活动{invitingActivity.Name}所有阶梯奖励次数",
                        });
                        return new Tuple<bool, string>(false, $"已超过当前活动{invitingActivity.Name}所有阶梯奖励次数");
                    }
                    return new Tuple<bool, string>(true, "");
                }
                #endregion
                return new Tuple<bool, string>(false, "当前活动没有可用奖励");
            }
            catch (Exception ex)
            {

                return new Tuple<bool, string>(false, ex.Message);
            }

        }

        public static async Task<InvitingActivity> GetInvitingActivityV2(long mallId, long activityId)
        {
            return await invitingActivityRepo.GetAsync(e => e.MallID == mallId && e.ID == activityId);
        }
        #endregion
    }
}
