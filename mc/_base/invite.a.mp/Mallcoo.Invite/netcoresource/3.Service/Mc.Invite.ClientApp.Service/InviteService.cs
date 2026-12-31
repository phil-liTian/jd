using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Invite.AllAPIClient;
using Mc.Invite.BaseRepository.Mongo;
using Mc.Invite.ClientApp.Repository;
using Mc.Invite.ClientApp.Repository.Invite;
using Mc.Invite.ClientApp.Service.ContractModel.Invite;
using Mc.Invite.Entity.Invite;
using Mc.Invite.Enum;
using Mc.Invite.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Mc.Invite.ClientApp.Service.ContractModel;
using System.Security.Cryptography;

namespace Mc.Invite.ClientApp.Service
{
    public class InviteService
    {
        private static CustomBaseRepository_Mongo<InvitingActivity, long> invitingActivityRepo => ServiceContainer.Resolve<CustomBaseRepository_Mongo<InvitingActivity, long>>();
        private static InvitingRecordRepo invitingRecordRepo => ServiceContainer.Resolve<InvitingRecordRepo>();
        private static InvitingRewardRecordRepo invitingRewardRecordRepo => ServiceContainer.Resolve<InvitingRewardRecordRepo>();
        private static CustomBaseRepository_Mongo<InvitingRewardLog, string> invitingRewardLogRepo => ServiceContainer.Resolve<CustomBaseRepository_Mongo<InvitingRewardLog, string>>();
        private static CustomBaseRepository_Mongo<InvitingLog, long> invitingLogRepo => ServiceContainer.Resolve<CustomBaseRepository_Mongo<InvitingLog, long>>();
        private static AutoIncrementedRepo autoIncrementedRepo => ServiceContainer.Resolve<AutoIncrementedRepo>();
        private static CustomBaseRepository_Mongo<InvitingAuthApplyID, string> authApplyIDRepo => ServiceContainer.Resolve<CustomBaseRepository_Mongo<InvitingAuthApplyID, string>>();



        /// <summary>
        /// 获取当前生效的邀请活动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<InvitingActivityResponse> GetInvitingActivity(InvitingActivityRequest request)
        {
            //查询当前有效活动
            var filter = Builders<InvitingActivity>.Filter.Where(e => e.MallID == request.MallID && e.Status == Enum.InviteStatus.OnLine && e.StartTime <= DateTime.Now && e.EndTime > DateTime.Now);
            if (request.ActivityType.HasValue && request.ActivityType.Value == InviteActivityType.StudentInvite)
            {
                filter = Builders<InvitingActivity>.Filter.And(filter, Builders<InvitingActivity>.Filter.Where(e => e.ActivityType == InviteActivityType.StudentInvite));
            }
            else
            {
                filter = Builders<InvitingActivity>.Filter.And(filter, Builders<InvitingActivity>.Filter.Where(e => e.ActivityType != InviteActivityType.StudentInvite));
            }

            var activity = await invitingActivityRepo.GetAsync(filter);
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
            var data = Mc.Util.ModelConverter.ConvertObject<InvitingActivity, InvitingActivityModel>(activity);
            //处理 阶梯规则中奖励券的剩余量
            bool isOver = true;
            if (data.InviteRewardRuleList != null)
            {
                foreach (var ruleModel in data.InviteRewardRuleList)
                {
                    if (ruleModel.IsRewardCoupon && ruleModel.CouponRuleList != null && ruleModel.CouponRuleList.Any(couponRule => couponRule.RemainCount <= 0))
                    {
                        ruleModel.IsOver = true;
                    }
                    if (!ruleModel.IsOver)
                    {
                        isOver = false;
                    }
                }
            }

            if (activity.IsRewardCouponFriends && activity.CouponRuleListFriends != null && activity.CouponRuleListFriends.Any(couponRule => couponRule.RemainCount <= 0))
            {
                isOver = true;
            }
            data.IsOver = isOver;

            return new InvitingActivityResponse
            {
                Data = data
            };
        }

        public static async Task<InvitingActivityResponse> GetInvitingActivityByOnLine(InvitingActivityRequest request)
        {
            //查询当前有效活动
            var filter = Builders<InvitingActivity>.Filter.Where(e => e.MallID == request.MallID && e.Status == Enum.InviteStatus.OnLine);
            if (request.ActivityType.HasValue && request.ActivityType.Value == InviteActivityType.StudentInvite)
            {
                filter = Builders<InvitingActivity>.Filter.And(filter, Builders<InvitingActivity>.Filter.Where(e => e.ActivityType == InviteActivityType.StudentInvite));
            }
            else
            {
                filter = Builders<InvitingActivity>.Filter.And(filter, Builders<InvitingActivity>.Filter.Where(e => e.ActivityType != InviteActivityType.StudentInvite));
            }

            var activity = await invitingActivityRepo.GetAsync(filter);
            if (activity == null)
            {
                return new InvitingActivityResponse
                {
                    Code = 0,
                    Message = "当前无有效的邀请活动"
                };
            }

            var data = Mc.Util.ModelConverter.ConvertObject<InvitingActivity, InvitingActivityModel>(activity);
            //处理 阶梯规则中奖励券的剩余量
            bool isOver = true;
            if (data.InviteRewardRuleList != null)
            {
                foreach (var ruleModel in data.InviteRewardRuleList)
                {
                    if (ruleModel.IsRewardCoupon && ruleModel.CouponRuleList != null && ruleModel.CouponRuleList.Any(couponRule => couponRule.RemainCount <= 0))
                    {
                        ruleModel.IsOver = true;
                    }
                    if (!ruleModel.IsOver)
                    {
                        isOver = false;
                    }
                }
            }

            if (activity.IsRewardCouponFriends && activity.CouponRuleListFriends != null && activity.CouponRuleListFriends.Any(couponRule => couponRule.RemainCount <= 0))
            {
                isOver = true;
            }
            data.IsOver = isOver;
            return new InvitingActivityResponse
            {
                Data = data
            };
        }

        public static async Task<InvitingActivity> GetInvitingActivity(long mallId, long activityId)
        {
            return await invitingActivityRepo.GetAsync(e => e.MallID == mallId && e.ID == activityId && e.Status == Enum.InviteStatus.OnLine && e.StartTime <= DateTime.Now && e.EndTime > DateTime.Now);
        }

        public static async Task<InvitedHistoryResponse> GetInvitedHistory(InvitedHistoryRequest request)
        {
            var response = new InvitedHistoryResponse() { Data = new InvitedHistoryModel() };

            //查询当前有效活动
            var filter = Builders<InvitingActivity>.Filter.Where(e => e.MallID == request.MallID && e.Status == Enum.InviteStatus.OnLine && e.StartTime <= DateTime.Now && e.EndTime > DateTime.Now);
            if (request.ActivityType.HasValue && request.ActivityType.Value == InviteActivityType.StudentInvite)
            {
                filter = Builders<InvitingActivity>.Filter.And(filter, Builders<InvitingActivity>.Filter.Where(e => e.ActivityType == InviteActivityType.StudentInvite));
            }
            else
            {
                filter = Builders<InvitingActivity>.Filter.And(filter, Builders<InvitingActivity>.Filter.Where(e => e.ActivityType != InviteActivityType.StudentInvite));
            }

            var activity = await invitingActivityRepo.GetAsync(filter);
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
                    RewardStatus = o.RewardStatus,
                    RecordStatus = o.RecordStatus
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
            inviteRecord = await invitingRecordRepo.FindOneAndUpdateAsync(e => e.MallID == request.MallID && e.BeInviteUID == request.UID && e.InviteUID == request.InvitedUID, inviteRecord, true);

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
            var logfilter = Builders<InvitingRewardLog>.Filter.Where(e => e.MallID == request.MallID && e.InviteUID == request.InvitedUID && e.ActivityID == invitingActivity.ID && !e.IsReward && e.InviteCount < invitingActivity.InvitingCount);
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
                    Url = o.Url,
                }),
            };
        }

        public static async Task<InvitingRecord> GetInviteWaitRewardRecordByUID(long mallId, long UID)
        {
            return await invitingRecordRepo.GetAsync(o => o.MallID == mallId && o.BeInviteUID == UID && o.RewardStatus == RewardStatus.WaitReward);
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
            var rewardedCouponList = new List<Entity.Invite.RewardedCoupon>();
            foreach (var couponRule in activity.CouponRuleList)
            {
                var ruleIndex = activity.CouponRuleList.IndexOf(couponRule);
                var rewardedCoupon = new Entity.Invite.RewardedCoupon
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
                if (sendRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    rewardLog.IsSuccess = true;
                    rewardedCoupon.CouponList = sendRes.Data.Select(e => new Entity.Invite.Coupon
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

            var rewardedGameList = new List<Entity.Invite.RewardedGame>();
            foreach (var game in activity.RewardGameList)
            {
                var rewardedGame = new Entity.Invite.RewardedGame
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
                    irewardLog = await invitingRewardLogRepo.GetAsync(e => e.MallID == record.MallID && e.InviteUID == record.InviteUID && e.ActivityID == activity.ID && !e.IsReward && e.InviteCount < activity.InvitingCount);
                }
                else
                {
                    irewardLog = await invitingRewardLogRepo.GetAsync(e => e.MallID == record.MallID && e.InviteUID == record.InviteUID && e.ActivityID == activity.ID && !e.IsReward && e.InviteCount < activity.InvitingCount && e.InviteRewardRuleNo == inviteRewardRule.InviteRewardRuleNo);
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
                    try
                    {
                        var rLog = await LadderRewardBonus(record, inviteRewardRule);
                        rewardLogList.Add(rLog);
                        if (rLog.IsSuccess)
                        {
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
                    }
                    catch (Exception ex)
                    {
                        var rewardLog = new RewardLog
                        {
                            Count = inviteRewardRule.RewardBonus,
                            Name = "积分",
                            RewardType = Enum.RewardType.Bonus,
                            IsSuccess = false,
                            ErrorMsg = ex.Message
                        };
                        rewardLogList.Add(await LadderRewardBonus(record, inviteRewardRule));
                    }
                }
                if (inviteRewardRule.IsRewardCoupon)
                {
                    try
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
                    catch (Exception ex)
                    {
                        var rewardLog = new RewardLog
                        {
                            Count = 0,
                            Name = "券",
                            RewardType = Enum.RewardType.Coupon,
                            IsSuccess = false,
                            ErrorMsg = ex.Message
                        };
                        rewardLogList.Add(rewardLog);
                    }

                }
                if (inviteRewardRule.IsRewardGame)
                {
                    try
                    {
                        rewardLogList.AddRange(await LadderRewardGames(record, inviteRewardRule, activity.Name));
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
                                Url = inviteRewardRule.RewardGameList.FirstOrDefault(x => x.ID == item.ID).Url
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        var rewardLog = new RewardLog
                        {
                            Count = 0,
                            Name = "抽奖机会",
                            RewardType = Enum.RewardType.Game,
                            IsSuccess = false,
                            ErrorMsg = ex.Message
                        };
                        rewardLogList.Add(rewardLog);
                    }

                }

                if (inviteRewardRule.IsRewardTuan)
                {
                    try
                    {
                        rewardLogList.AddRange(await LadderRewardTuans(record, inviteRewardRule, activity.Name));
                        foreach (var item in record.RewardTuanList)
                        {
                            await invitingRewardRecordRepo.InsertAsync(new Entity.Invite.InvitingRewardRecord()
                            {
                                MallID = record.MallID,
                                InviteNo = record.InviteNo,
                                UID = record.InviteUID,
                                ActivityID = record.ActivityID,
                                Type = RewardType.Tuan,
                                ItemID = item.ID,
                                Name = item.Name,
                                RewardTime = DateTime.Now,
                                Count = item.Count
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        var rewardLog = new RewardLog
                        {
                            Count = 0,
                            Name = "团购",
                            RewardType = Enum.RewardType.Tuan,
                            IsSuccess = false,
                            ErrorMsg = ex.Message
                        };
                        rewardLogList.Add(rewardLog);
                    }

                }
                if (inviteRewardRule.IsRewardManZeng)
                {
                    try
                    {
                        rewardLogList.AddRange(await LadderRewardManZengs(record, inviteRewardRule, activity.Name));
                        foreach (var item in record.RewardManZengList)
                        {
                            await invitingRewardRecordRepo.InsertAsync(new Entity.Invite.InvitingRewardRecord()
                            {
                                MallID = record.MallID,
                                InviteNo = record.InviteNo,
                                UID = record.InviteUID,
                                ActivityID = record.ActivityID,
                                Type = RewardType.Manzeng,
                                ItemID = item.IBRID,
                                Name = item.IBRName,
                                RewardTime = DateTime.Now,
                                Count = item.Count
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        var rewardLog = new RewardLog
                        {
                            Count = 0,
                            Name = "满赠",
                            RewardType = Enum.RewardType.Manzeng,
                            IsSuccess = false,
                            ErrorMsg = ex.Message
                        };
                        rewardLogList.Add(rewardLog);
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
                try
                {
                    var rLog = await RewardBonusFriends(record, activity);
                    rewardLogList.Add(rLog);
                    if (rLog.IsSuccess)
                    {
                        //奖励发放成功，记录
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
                }
                catch (Exception ex)
                {
                    var rewardLog = new RewardLog
                    {
                        Count = activity.RewardBonusFriends,
                        Name = "积分",
                        RewardType = Enum.RewardType.Bonus,
                        IsSuccess = false,
                        ErrorMsg = ex.Message
                    };
                    rewardLogList.Add(rewardLog);
                }

            }
            if (activity.IsRewardCouponFriends)
            {
                try
                {
                    rewardLogList.AddRange(await RewardCouponFriends(record, activity));
                    foreach (var item in record.RewardCouponListFriends)
                    {
                        if (item.CouponList != null)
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
                }
                catch (Exception ex)
                {
                    var rewardLog = new RewardLog
                    {
                        Count = 0,
                        Name = "被邀请人券",
                        RewardType = Enum.RewardType.Coupon,
                        IsSuccess = false,
                        ErrorMsg = ex.Message
                    };
                    rewardLogList.Add(rewardLog);
                }

            }
            if (activity.IsRewardGameFriends)
            {
                try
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
                            Url = activity.RewardGameListFriends.FirstOrDefault(x => x.ID == item.ID).Url
                        });
                    }
                }
                catch (Exception ex)
                {
                    var rewardLog = new RewardLog
                    {
                        Count = 0,
                        Name = "抽奖机会",
                        RewardType = Enum.RewardType.Game,
                        IsSuccess = false,
                        ErrorMsg = ex.Message
                    };
                    rewardLogList.Add(rewardLog);
                }

            }

            if (activity.IsRewardTuanFriends)
            {
                try
                {
                    rewardLogList.AddRange(await RewardTuanFriends(record, activity));
                    foreach (var item in record.RewardTuanListFriends)
                    {
                        await invitingRewardRecordRepo.InsertAsync(new Entity.Invite.InvitingRewardRecord()
                        {
                            IsBeInviteRecord = true,
                            MallID = record.MallID,
                            InviteNo = record.InviteNo,
                            UID = record.BeInviteUID,// record.InviteUID,
                            ActivityID = record.ActivityID,
                            Type = RewardType.Tuan,
                            ItemID = item.ID,
                            Name = item.Name,
                            Count = item.Count,
                            RewardTime = DateTime.Now,
                        });
                    }
                }
                catch (Exception ex)
                {
                    var rewardLog = new RewardLog
                    {
                        Count = 0,
                        Name = "团购",
                        RewardType = Enum.RewardType.Tuan,
                        IsSuccess = false,
                        ErrorMsg = ex.Message
                    };
                    rewardLogList.Add(rewardLog);
                }

            }
            if (activity.IsRewardManZengFriends)
            {
                try
                {
                    rewardLogList.AddRange(await RewardManZengFriends(record, activity));
                    foreach (var item in record.RewardManZengListFriends)
                    {
                        await invitingRewardRecordRepo.InsertAsync(new Entity.Invite.InvitingRewardRecord()
                        {
                            IsBeInviteRecord = true,
                            MallID = record.MallID,
                            InviteNo = record.InviteNo,
                            UID = record.BeInviteUID,// record.InviteUID,
                            ActivityID = record.ActivityID,
                            Type = RewardType.Manzeng,
                            ItemID = item.IBRID,
                            Name = item.IBRName,
                            Count = 1,
                            RewardTime = DateTime.Now,
                        });
                    }
                }
                catch (Exception ex)
                {
                    var rewardLog = new RewardLog
                    {
                        Count = 0,
                        Name = "满赠",
                        RewardType = Enum.RewardType.Manzeng,
                        IsSuccess = false,
                        ErrorMsg = ex.Message
                    };
                    rewardLogList.Add(rewardLog);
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
            await invitingRecordRepo.FindOneAndUpdateAsync(e => e.ID == record.ID, record, false);


            //被邀 领奖励 发消息
            await BeInviteActivitySendMessage(record.MallID, record.ActivityID, record.BeInviteUID, rewardLogList, DateTime.Now);
        }

        #endregion

        #region 企微 邀新成功奖励
        /// <summary>
        /// 企微 邀请成功逻辑（包含被邀请处理）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<string>> WeChatInviteSuccess(WeChatInvitSuccessRequest request)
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
            if (request.UID == 0)
            {
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "无用户信息",
                };
            }
            // 当前的邀请活动
            var invitingActivity = await invitingActivityRepo.GetAsync(e => e.MallID == request.MallID && e.ActivityType == InviteActivityType.WXInvite && e.Status == Enum.InviteStatus.OnLine && e.StartTime <= DateTime.Now && e.EndTime > DateTime.Now);
            if (invitingActivity == null)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    BeInviteUID = request.UID,
                    BeInviteMobile = "",
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = DateTime.Now,
                    MallID = request.MallID,
                    Msg = "当前无有效的企微邀请活动",
                });
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "当前无有效的企微邀请活动"
                };
            }
            if (!invitingActivity.BusinessConfigId.HasValue || invitingActivity.BusinessConfigId.Value == 0 || !invitingActivity.QrCodeId.HasValue || invitingActivity.QrCodeId.Value == 0)
            {
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "当前无有效的企微二维码配置"
                };
            }
            if (request.InvitedUID == request.UID && (!invitingActivity.ItSelf.HasValue || !invitingActivity.ItSelf.Value))
            {

                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "当前邀新活动，邀请人关注企微不计算邀新名额"
                };
            }

            // 被邀请的用户已完成邀新(企微邀新)
            var inInvited = await invitingRecordRepo.ExistsAsync(e => e.MallID == request.MallID && e.ActivityID == invitingActivity.ID && e.BeInviteUID == request.UID && e.InviteType == InviteRecordType.WXInvite);
            if (inInvited)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    BeInviteUID = request.UID,
                    BeInviteMobile = "",
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = DateTime.Now,
                    MallID = request.MallID,
                    Msg = $"用户{request.UID}已完成当前邀新任务"
                });
                return new ContractModel.ResponseModel<string>
                {
                    Code = 1,
                    Message = $"用户{request.UID}已完成当前邀新任务"
                };
            }

            // 被邀请的用户已完成其他邀新活动(企微邀新)（二维码Id ）
            var inInvitedOld = await invitingRecordRepo.ExistsAsync(e => e.MallID == request.MallID && e.QrCodeId == invitingActivity.QrCodeId && e.BeInviteUID == request.UID && e.InviteType == InviteRecordType.WXInvite);
            if (inInvitedOld)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    BeInviteUID = request.UID,
                    BeInviteMobile = "",
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = DateTime.Now,
                    MallID = request.MallID,
                    Msg = $"用户{request.UID}已完成其他邀新任务，企微配置{invitingActivity.BusinessConfigId}"
                });
                return new ContractModel.ResponseModel<string>
                {
                    Code = 999,
                    Message = $"您已在其他活动中添加过企微，无法重复参与哦"
                };
            }


            #region 被邀人 用户查询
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
                    BeInviteMobile = "",
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = DateTime.Now,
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

            #region 查询 被邀人是否关注企微
            var res = await EnterpriseAPIClient.GetInstance.CheckMcUserIsFollower(new AllAPIClient.Entity.CheckMcUserIsFollowerRequest
            {
                businessConfigId = invitingActivity.BusinessConfigId.Value,
                mcUserId = request.UID
            });
            if (res.Code != 1 || res.Data == null || res.Data.data == null)
            {
                string msg = string.IsNullOrWhiteSpace(res.Message) ? "" : res.Message;
                if (res.Data != null)
                {
                    msg += string.IsNullOrWhiteSpace(res.Data.msg) ? "" : res.Data.msg;
                }
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    ActivityID = invitingActivity.ID,
                    ActivityName = invitingActivity.Name,
                    BeInviteUID = request.UID,
                    BeInviteMobile = beInviteUser.Data.Mobile,
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = DateTime.Now,
                    MallID = request.MallID,
                    Msg = "被邀请用户未查询到企微信息：" + msg,
                });
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "当前用户未查询到企微信息"
                };
            }
            #endregion


            #region 邀新人 验证会员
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
                    BeInviteMobile = beInviteUser.Data.Mobile,
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = DateTime.Now,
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

            #endregion 前置条件验证


            // 新增或更新邀请记录
            var inviteRecord = new InvitingRecord
            {
                MallID = request.MallID,
                ActivityID = invitingActivity.ID,
                ActivityNo = invitingActivity.ActivityNo,
                ActivityName = invitingActivity.Name,
                ActivityBusinessConfigId = invitingActivity.BusinessConfigId,
                ActivityBusinessCode = invitingActivity.BusinessCode,
                QrCodeId = invitingActivity.QrCodeId,
                BeInviteCardNo = "",
                BeInviteMobile = beInviteUser.Data.Mobile,
                BeInviteName = string.IsNullOrEmpty(beInviteUser.Data.UserName) ? beInviteUser.Data.NickName : beInviteUser.Data.UserName,
                BeInviteUID = request.UID,
                InviteType = InviteRecordType.WXInvite,
                InviteCardNo = inviteCardRes.Data.CardNo,
                InviteMobile = inviteCardRes.Data.Mobile,
                InviteName = inviteUser.Data.UserName,
                InviteTime = DateTime.Now,
                InviteUID = request.InvitedUID,
                RewardStatus = Enum.RewardStatus.NotReward,
                BeRewardStatus = Enum.RewardStatus.WaitReward,//被邀请人 奖励状态
                InviteNo = await autoIncrementedRepo.GetSerialNumberWidthMallID("InvitingRecord", "InviteNo", request.MallID)
            };
            long totalInviteCount = 0;

            string RedisLock_InviteRewardSyncByMQNotify = $"InviteReward_{request.MallID}_{invitingActivity.ID}_{request.InvitedUID}";
            //超时 n 秒，自动中断
            await RedisLockService.LockStock(RedisLock_InviteRewardSyncByMQNotify, async () =>
            {
                inviteRecord = await invitingRecordRepo.FindOneAndUpdateAsync(e => e.MallID == request.MallID && e.BeInviteUID == request.UID && e.InviteUID == request.InvitedUID && e.ActivityID == invitingActivity.ID && e.InviteType == InviteRecordType.WXInvite, inviteRecord, true);
                //查询当前总共邀请数量 ,
                var totalInviteRecord = await invitingRecordRepo.GetListAsync(e => e.MallID == request.MallID && e.ActivityID == invitingActivity.ID && e.InviteUID == request.InvitedUID, readPreference: ReadPreference.Primary);
                totalInviteCount = totalInviteRecord.Count;
                if (!invitingActivity.ItSelf.HasValue || !invitingActivity.ItSelf.Value)
                {//去除邀请人本身
                    totalInviteCount = totalInviteRecord.Count(e => e.InviteUID != e.BeInviteUID);
                }

            }, 200);


            #region 被邀请人发放奖励
            if (invitingActivity.IsRewardBonusFriends || invitingActivity.IsRewardCouponFriends || invitingActivity.IsRewardGameFriends || invitingActivity.IsRewardTuanFriends || invitingActivity.IsRewardManZengFriends)
            {
                //被邀请人发放奖励
                //异步发奖励
                _ = Task.Run(async () =>
                {
                    await BeInviteSendRewardAndSaveToRewardRecord(inviteRecord, invitingActivity);
                });
            }
            #endregion

            #region 阶梯奖励 验证及发放奖励
            //判断是阶梯奖励 邀请活动
            if (invitingActivity.InviteRewardRuleList != null && invitingActivity.InviteRewardRuleList.Count > 0)
            {

                InviteRewardRuleModel inviteRewardRule = null;

                //循环阶梯奖励规则，找出最近可发放规则
                foreach (InviteRewardRuleModel rewardRule in invitingActivity.InviteRewardRuleList)
                {
                    long rewardLogCount = 0;
                    //计算当前邀请次数，可执行奖励规则，有可能多次触发发放奖励
                    var invitingCount = totalInviteCount % rewardRule.InvitingCount;
                    InvitingRewardLog invitingRewardLog = null;

                    string RedisLock_RewardRule_InviteRewardSyncByMQNotify = $"InviteRewardRule_{request.MallID}_{invitingActivity.ID}_{request.InvitedUID}_{rewardRule.InviteRewardRuleNo}";
                    //超时 n 秒，自动中断
                    await RedisLockService.LockStock(RedisLock_RewardRule_InviteRewardSyncByMQNotify, async () =>
                    {
                        //查询当前规则已奖励次数；
                        rewardLogCount = await invitingRewardLogRepo.CountAsync(e => e.MallID == request.MallID && e.InviteUID == request.InvitedUID && e.ActivityID == invitingActivity.ID && e.IsReward && e.InviteRewardRuleNo == rewardRule.InviteRewardRuleNo, readPreference: ReadPreference.Primary);
                        //long rewardLogCount = await invitingRewardLogRepo.CountAsync(e => e.MallID == request.MallID && e.InviteUID == request.InvitedUID && e.ActivityID == invitingActivity.ID && e.IsReward && e.InviteRewardRuleNo == rewardRule.InviteRewardRuleNo);

                        if (invitingCount == 0 && rewardLogCount < rewardRule.RewardUpperLimit)
                        {//当前规则，达到发放奖励标准, 发放奖励

                            // 当前阶梯奖励规则中， 当前未奖励记录
                            var invitingRewardLogFilter = Builders<InvitingRewardLog>.Filter.Where(e => e.MallID == request.MallID && e.InviteUID == request.InvitedUID && e.ActivityID == invitingActivity.ID && !e.IsReward && e.InviteRewardRuleNo == rewardRule.InviteRewardRuleNo);
                            var invitingRewardLogUpdate = Builders<InvitingRewardLog>.Update.Set(e => e.MallID, request.MallID).Set(e => e.ActivityID, invitingActivity.ID)
                                  .Set(e => e.ActivityName, invitingActivity.Name).Set(e => e.InviteRewardRuleNo, rewardRule.InviteRewardRuleNo).Set(e => e.IsReward, true)
                                    .Set(e => e.InviteUID, request.InvitedUID).Set(e => e.InviteMobile, inviteCardRes.Data.Mobile).Set(e => e.InviteCount, rewardRule.InvitingCount)
                                     .Set(e => e.UpdateTime, DateTime.Now).Push(e => e.RecordIDList, inviteRecord.ID);

                            invitingRewardLog = await invitingRewardLogRepo.FindOneAndUpdateAsync(invitingRewardLogFilter, invitingRewardLogUpdate, true);//查不到就创建
                        }

                    }, 200);

                    if (invitingCount == 0 && rewardLogCount < rewardRule.RewardUpperLimit)
                    {
                        inviteRewardRule = rewardRule;

                        inviteRecord.InvitingRewardLogID = invitingRewardLog.ID;
                        inviteRecord.InviteRewardRuleNo = rewardRule.InviteRewardRuleNo;

                        //同一邀请记录多次奖励 不重复重置 奖励状态；
                        if (inviteRecord.RewardStatus == RewardStatus.NotReward)
                        {
                            inviteRecord.RewardStatus = Enum.RewardStatus.WaitReward;
                        }

                        await invitingRecordRepo.UpdateOneAsync(e => e.ID == inviteRecord.ID, inviteRecord);

                        //异步发奖励
                        _ = Task.Run(async () =>
                        {
                            //邀请人 发放奖励
                            await InviteSendRewardAndSaveToRewardRecord(inviteRecord, invitingActivity, invitingRewardLog, inviteRewardRule);
                        });

                    }

                }

                if (inviteRewardRule == null)
                {//没有可用奖励规则
                    await invitingLogRepo.InsertAsync(new InvitingLog
                    {
                        ActivityID = invitingActivity.ID,
                        ActivityName = invitingActivity.Name,
                        BeInviteUID = request.UID,
                        BeInviteMobile = beInviteUser.Data.Mobile,
                        CreateTime = DateTime.Now,
                        InviteUID = request.InvitedUID,
                        InviteTime = DateTime.Now,
                        MallID = request.MallID,
                        Msg = $"邀请人未符合活动《{invitingActivity.Name}》要求的奖励规则",
                    });
                    return new ContractModel.ResponseModel<string>
                    {
                        Code = 1,
                        Message = $"邀请人未符合活动《{invitingActivity.Name}》要求的奖励规则",
                    };
                }

                return new ContractModel.ResponseModel<string> { };

            }

            #endregion

            //企微邀新 全是阶梯奖励
            return new ContractModel.ResponseModel<string>
            {
                Code = 0,
                Message = $"未配置阶梯奖励",
            };

            //#region 普通邀请 奖励验证及发放
            //// 已奖励次数
            //var rewardedCount = await invitingRewardLogRepo.CountAsync(e => e.MallID == request.MallID && e.ActivityID == invitingActivity.ID && e.InviteUID == request.InvitedUID && e.IsReward);
            //if (rewardedCount >= invitingActivity.RewardUpperLimit)
            //{
            //    await invitingLogRepo.InsertAsync(new InvitingLog
            //    {
            //        ActivityID = invitingActivity.ID,
            //        ActivityName = invitingActivity.Name,
            //        BeInviteUID = request.UID,
            //        BeInviteMobile = beInviteUser.Data.Mobile,
            //        CreateTime = DateTime.Now,
            //        InviteUID = request.InvitedUID,
            //        InviteTime = DateTime.Now,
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

            //    //邀请人 发放奖励
            //    await InviteSendRewardAndSaveToRewardRecord(inviteRecord, invitingActivity, rewardLog);//可以直接使用 SendReward();
            //}
            //return new ContractModel.ResponseModel<string> { };

            //#endregion

        }
        #endregion 企微 邀新成功奖励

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
            if (request.MallID != request.SourceMallID)
            {
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "用户初次开卡商场与当前商场不一致",
                };
            }
            // 当前的邀请活动
            var invitingActivity = await invitingActivityRepo.GetAsync(e => e.MallID == request.MallID && e.Status == Enum.InviteStatus.OnLine && e.ActivityType != InviteActivityType.StudentInvite && e.StartTime <= DateTime.Now && e.EndTime > DateTime.Now);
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
            if (invitingActivity.ActivityType == InviteActivityType.WXInvite)
            {
                return new ContractModel.ResponseModel<string>
                {
                    Code = 1,
                    Message = "当前活动企微邀新活动"
                };
            }

            // 邀请的用户已被邀请
            var inInvited = await invitingRecordRepo.ExistsAsync(e => e.MallID == request.MallID && e.BeInviteUID == request.UID && e.InviteType != InviteRecordType.WXInvite && e.InviteType != InviteRecordType.StudentInvite);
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
            long totalInviteCount = 0;

            string RedisLock_InviteRewardSyncByMQNotify = $"InviteReward_{request.MallID}_{invitingActivity.ID}_{request.InvitedUID}";
            //超时 n 秒，自动中断
            var ret = await RedisLockService.LockStock(RedisLock_InviteRewardSyncByMQNotify, async () =>
            {
                if(await invitingRecordRepo.ExistsAsync(e => e.MallID == request.MallID && e.InviteUID == request.InvitedUID && e.BeInviteUID == request.UID && e.InviteType != InviteRecordType.WXInvite && e.InviteType != InviteRecordType.StudentInvite))
                {
                    return false;
                }
                inviteRecord = await invitingRecordRepo.FindOneAndUpdateAsync(e => e.MallID == request.MallID && e.BeInviteUID == request.UID && e.InviteUID == request.InvitedUID, inviteRecord, true);
                //查询当前总共邀请数量 ,
                totalInviteCount = await invitingRecordRepo.CountAsync(e => e.MallID == request.MallID && e.ActivityID == invitingActivity.ID && e.InviteUID == request.InvitedUID, readPreference: ReadPreference.Primary);
                return true;
            }, 5);
            if (!ret)
            {
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = $"用户{request.UID}手机号{request.Mobile}已存在邀请记录"
                };
            }

            #region 被邀请人发放奖励
            if (invitingActivity.IsRewardBonusFriends || invitingActivity.IsRewardCouponFriends || invitingActivity.IsRewardGameFriends || invitingActivity.IsRewardTuanFriends || invitingActivity.IsRewardManZengFriends)
            {
                //被邀请人发放奖励
                //异步发奖励
                _ = Task.Run(async () =>
                {
                    await BeInviteSendRewardAndSaveToRewardRecord(inviteRecord, invitingActivity);
                });
            }
            #endregion

            #region 阶梯奖励 验证及发放奖励
            //判断是阶梯奖励 邀请活动
            if (invitingActivity.InviteRewardRuleList != null && invitingActivity.InviteRewardRuleList.Count > 0)
            {

                InviteRewardRuleModel inviteRewardRule = null;

                //循环阶梯奖励规则，找出最近可发放规则
                foreach (InviteRewardRuleModel rewardRule in invitingActivity.InviteRewardRuleList)
                {
                    long rewardLogCount = 0;
                    //计算当前邀请次数，可执行奖励规则，有可能多次触发发放奖励
                    var invitingCount = totalInviteCount % rewardRule.InvitingCount;
                    InvitingRewardLog invitingRewardLog = null;

                    string RedisLock_RewardRule_InviteRewardSyncByMQNotify = $"InviteRewardRule_{request.MallID}_{invitingActivity.ID}_{request.InvitedUID}_{rewardRule.InviteRewardRuleNo}";
                    //超时 n 秒，自动中断
                    await RedisLockService.LockStock(RedisLock_RewardRule_InviteRewardSyncByMQNotify, async () =>
                    {
                        //查询当前规则已奖励次数；
                        rewardLogCount = await invitingRewardLogRepo.CountAsync(e => e.MallID == request.MallID && e.InviteUID == request.InvitedUID && e.ActivityID == invitingActivity.ID && e.IsReward && e.InviteRewardRuleNo == rewardRule.InviteRewardRuleNo, readPreference: ReadPreference.Primary);
                        //long rewardLogCount = await invitingRewardLogRepo.CountAsync(e => e.MallID == request.MallID && e.InviteUID == request.InvitedUID && e.ActivityID == invitingActivity.ID && e.IsReward && e.InviteRewardRuleNo == rewardRule.InviteRewardRuleNo);

                        if (invitingCount == 0 && rewardLogCount < rewardRule.RewardUpperLimit)
                        {//当前规则，达到发放奖励标准, 发放奖励

                            // 当前阶梯奖励规则中， 当前未奖励记录
                            var invitingRewardLogFilter = Builders<InvitingRewardLog>.Filter.Where(e => e.MallID == request.MallID && e.InviteUID == request.InvitedUID && e.ActivityID == invitingActivity.ID && !e.IsReward && e.InviteRewardRuleNo == rewardRule.InviteRewardRuleNo);
                            var invitingRewardLogUpdate = Builders<InvitingRewardLog>.Update.Set(e => e.MallID, request.MallID).Set(e => e.ActivityID, invitingActivity.ID)
                                  .Set(e => e.ActivityName, invitingActivity.Name).Set(e => e.InviteRewardRuleNo, rewardRule.InviteRewardRuleNo).Set(e => e.IsReward, true)
                                    .Set(e => e.InviteUID, request.InvitedUID).Set(e => e.InviteMobile, inviteCardRes.Data.Mobile).Set(e => e.InviteCount, rewardRule.InvitingCount)
                                     .Set(e => e.UpdateTime, DateTime.Now).Push(e => e.RecordIDList, inviteRecord.ID);

                            invitingRewardLog = await invitingRewardLogRepo.FindOneAndUpdateAsync(invitingRewardLogFilter, invitingRewardLogUpdate, true);//查不到就创建
                        }

                    }, 200);

                    if (invitingCount == 0 && rewardLogCount < rewardRule.RewardUpperLimit)
                    {
                        inviteRewardRule = rewardRule;

                        inviteRecord.InvitingRewardLogID = invitingRewardLog.ID;
                        inviteRecord.InviteRewardRuleNo = rewardRule.InviteRewardRuleNo;

                        //同一邀请记录多次奖励 不重复重置 奖励状态；
                        if (inviteRecord.RewardStatus == RewardStatus.NotReward)
                        {
                            inviteRecord.RewardStatus = Enum.RewardStatus.WaitReward;
                        }

                        await invitingRecordRepo.UpdateOneAsync(e => e.ID == inviteRecord.ID, inviteRecord);

                        //异步发奖励
                        _ = Task.Run(async () =>
                        {
                            //邀请人 发放奖励
                            await InviteSendRewardAndSaveToRewardRecord(inviteRecord, invitingActivity, invitingRewardLog, inviteRewardRule);
                        });

                    }


                    //long rewardLogCount = await invitingRewardLogRepo.CountAsync(e => e.MallID == request.MallID && e.InviteUID == request.InvitedUID && e.ActivityID == invitingActivity.ID && e.IsReward && e.InviteRewardRuleNo == rewardRule.InviteRewardRuleNo);
                    //计算当前邀请次数，可执行奖励规则，有可能多次触发发放奖励
                    //var invitingCount = totalInviteCount % rewardRule.InvitingCount;
                    //if (invitingCount == 0 && rewardLogCount < rewardRule.RewardUpperLimit)
                    //{//当前规则，达到发放奖励标准, 发放奖励

                    //    inviteRewardRule = rewardRule;

                    //    // 当前阶梯奖励规则中， 当前未奖励记录
                    //    var invitingRewardLogFilter = InvitingRewardLogRepo.Filter.Where(e => e.MallID == request.MallID && e.InviteUID == request.InvitedUID && e.ActivityID == invitingActivity.ID && !e.IsReward && e.InviteRewardRuleNo == rewardRule.InviteRewardRuleNo);
                    //    var invitingRewardLogUpdate = Builders<InvitingRewardLog>.Update.Set(e => e.MallID, request.MallID).Set(e => e.ActivityID, invitingActivity.ID)
                    //          .Set(e => e.ActivityName, invitingActivity.Name).Set(e => e.InviteRewardRuleNo, rewardRule.InviteRewardRuleNo).Set(e => e.IsReward, true)
                    //            .Set(e => e.InviteUID, request.InvitedUID).Set(e => e.InviteMobile, inviteCardRes.Data.Mobile).Set(e => e.InviteCount, rewardRule.InvitingCount)
                    //             .Set(e => e.UpdateTime, DateTime.Now).Push(e => e.RecordIDList, inviteRecord.ID);

                    //    var invitingRewardLog = await invitingRewardLogRepo.FindOneAndUpdateAsync(invitingRewardLogFilter, invitingRewardLogUpdate, true);//查不到就创建
                    //    inviteRecord.InvitingRewardLogID = invitingRewardLog.ID;
                    //    inviteRecord.InviteRewardRuleNo = rewardRule.InviteRewardRuleNo;

                    //    //同一邀请记录多次奖励 不重复重置 奖励状态；
                    //    if (inviteRecord.RewardStatus == RewardStatus.NotReward)
                    //    {
                    //        inviteRecord.RewardStatus = Enum.RewardStatus.WaitReward;
                    //    }

                    //    await invitingRecordRepo.UpdateOneAsync(e => e.ID == inviteRecord.ID, inviteRecord);
                    //    //邀请人 发放奖励
                    //    await InviteSendRewardAndSaveToRewardRecord(inviteRecord, invitingActivity, invitingRewardLog, inviteRewardRule);

                    //}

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
                        Msg = $"未符合活动《{invitingActivity.Name}》要求的奖励规则",
                    });
                    return new ContractModel.ResponseModel<string>
                    {
                        Code = 0,
                        Message = $"未符合活动《{invitingActivity.Name}》要求的奖励规则",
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
            var logfilter = Builders<InvitingRewardLog>.Filter.Where(e => e.MallID == request.MallID && e.InviteUID == request.InvitedUID && e.ActivityID == invitingActivity.ID && !e.IsReward && e.InviteCount < invitingActivity.InvitingCount);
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
            var rewardedCouponListFriends = new List<Entity.Invite.RewardedCoupon>();
            foreach (var couponRule in activity.CouponRuleListFriends)
            {
                var ruleIndex = activity.CouponRuleListFriends.IndexOf(couponRule);
                var rewardedCoupon = new Entity.Invite.RewardedCoupon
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
                if (sendRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    rewardLog.IsSuccess = true;
                    rewardedCoupon.CouponList = sendRes.Data.Select(e => new Entity.Invite.Coupon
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

            var rewardedGameListFriends = new List<Entity.Invite.RewardedGame>();
            foreach (var game in activity.RewardGameListFriends)
            {
                var rewardedGame = new Entity.Invite.RewardedGame
                {
                    ID = game.ID,
                    Name = game.Name,
                    Count = game.RewardCount,
                    EnableTime = game.EStartTime,
                    ExpiredTime = game.EEndTime,
                };

                if (game.TypeId == 0)
                {
                    var lotteryRes = await Mc.Lottery.Service.Client.APIClient.GetInstance.AddUserChance(new Lottery.ContractModel.DTO.AddUserChanceParam()
                    {
                        BiID = game.ID,
                        ChanceType = Lottery.Enum.ChanceType.Largess,
                        Count = game.RewardCount,
                        MallID = record.MallID,
                        UserID = record.BeInviteUID,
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
                }
                else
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
                               UserID=record.BeInviteUID

                         }
                     },
                        ChannelBusinessID = activity.ActivityNo + "_" + record.BeInviteUID + "_" + activity.RewardGameListFriends.IndexOf(game) + "_friends",
                        ChannelBusinessName = activity.Name,
                        ChannelNo = 25,
                        MallID = record.MallID,
                        TracID = activity.ActivityNo + "_" + record.BeInviteUID + "_" + activity.RewardGameListFriends.IndexOf(game) + "_friends",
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
                        rewardLog.IsSuccess = true;
                    }
                    rewardLogList.Add(rewardLog);

                }
                rewardedGameListFriends.Add(rewardedGame);
            }
            record.IsRewardGameFriends = true;
            record.RewardGameListFriends = rewardedGameListFriends;
            return rewardLogList;
        }


        public static async Task<List<RewardLog>> RewardTuanFriends(InvitingRecord record, InvitingActivity activity)
        {
            var rewardLogList = new List<RewardLog>();
            var rewardedTuanListFriends = new List<Entity.Invite.RewardedTuan>();
            foreach (var tuan in activity.RewardTuanListFriends)
            {
                var result = await Tuan.Service.Client.APIClient.GetInstance.AddUserExtraBuyChance(new Tuan.API.ContractModel.AddUserBuyChanceRequest()
                {
                    ActivityId = tuan.ID,
                    BusinessCode = activity.ActivityNo,
                    BusinessOrderId = activity.ActivityNo + "_" + record.BeInviteUID + "_" + activity.RewardTuanListFriends.IndexOf(tuan) + "_friends",
                    BusinessType = Tuan.Enum.BuyChanceBusinessType.Invite,
                    Count = tuan.Count,
                    MallID = record.MallID,
                    UserId = record.BeInviteUID
                });
                var rewardLog = new RewardLog
                {
                    Count = tuan.Count,
                    ErrorMsg = result.Message,
                    Name = tuan.Name,
                    RewardType = RewardType.Tuan
                };
                if (result.Code == 1)
                {
                    rewardLog.IsSuccess = true;
                }
                rewardLogList.Add(rewardLog);
                var rewardedGame = new Entity.Invite.RewardedTuan
                {
                    GoodsNumber = tuan.GoodsNumber,
                    ID = tuan.ID,
                    Name = tuan.Name,
                    TagName = tuan.TagName,
                    Count = tuan.Count,
                };
                rewardedTuanListFriends.Add(rewardedGame);
            }
            record.IsRewardTuanFriends = true;
            record.RewardTuanListFriends = rewardedTuanListFriends;
            return rewardLogList;
        }


        public static async Task<List<RewardLog>> RewardManZengFriends(InvitingRecord record, InvitingActivity activity)
        {
            var rewardLogList = new List<RewardLog>();
            var rewardedmanzengListFriends = new List<Entity.Invite.RewardedManZeng>();
            foreach (var manzeng in activity.RewardManZengListFriends)
            {
                var result = await Mc.Incentive.Service.Client.APIClient.GetInstance.SendChanceAsync(new Incentive.Service.ContractModel.DTO.V1.ExtraChance.SendChanceRequest()
                {
                    Channel = Incentive.Enum.Record.ChannelType.InvitingActivity,
                    SendChance = new Incentive.Service.ContractModel.DTO.V1.ExtraChance.SendChanceEntity()
                    {
                        ChannelTraceID = activity.ActivityNo + "_" + record.BeInviteUID + "_" + activity.RewardManZengListFriends.IndexOf(manzeng) + "_friends",
                        EnableBeginTime = Convert.ToDateTime(manzeng.EnableBeginTime),
                        EnableEndTime = Convert.ToDateTime(manzeng.EnableEndTime),
                        MallID = record.MallID,
                        IBRID = manzeng.IBRID,
                        JoinLimitCount = manzeng.Count,
                        Mobile = record.BeInviteMobile,
                        UserID = record.BeInviteUID,
                    }
                });
                var rewardLog = new RewardLog
                {
                    Count = manzeng.Count,
                    ErrorMsg = result.Message,
                    Name = manzeng.IBRName,
                    RewardType = RewardType.Manzeng,
                };
                if (result.Code == Incentive.Service.Code.ServiceCode.Success)
                {
                    rewardLog.IsSuccess = true;
                }
                rewardLogList.Add(rewardLog);
                var rewardedmanzeng = new Entity.Invite.RewardedManZeng
                {
                    IBRID = manzeng.IBRID,
                    IBRName = manzeng.IBRName,
                    Count = manzeng.Count
                };
                rewardedmanzengListFriends.Add(rewardedmanzeng);
            }
            record.IsRewardManZengFriends = true;
            record.RewardManZengListFriends = rewardedmanzengListFriends;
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
                    Url = o.Url
                }),
            };
        }

        #endregion


        #region 学生邀新成功通知
        /// <summary>
        /// 学生邀新 邀请成功逻辑 （包含被邀请处理）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<string>> StudentInviteSuccess(StudentInvitSuccessRequest request)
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
            if (request.AuthSource != 2)
            {
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "认证来源不属于邀新认证",
                };
            }
            // 当前的邀请活动
            var invitingActivity = await invitingActivityRepo.GetAsync(e => e.MallID == request.MallID && e.Status == Enum.InviteStatus.OnLine && e.ActivityType == InviteActivityType.StudentInvite && e.StartTime <= DateTime.Now && e.EndTime > DateTime.Now);
            if (invitingActivity == null)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    BeInviteUID = request.UID,
                    //BeInviteMobile = request.Mobile,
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

            // 邀请的用户已被邀请
            var inInvited = await invitingRecordRepo.ExistsAsync(e => e.MallID == request.MallID && e.BeInviteUID == request.UID && e.InviteType == InviteRecordType.StudentInvite);
            if (inInvited)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    BeInviteUID = request.UID,
                    //BeInviteMobile = request.Mobile,
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = request.ApplyTime,
                    MallID = request.MallID,
                    Msg = $"用户{request.UID}已存在邀请记录"
                });
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = $"用户{request.UID}已存在邀请记录"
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
                    //BeInviteMobile = request.Mobile,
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
                    //BeInviteMobile = request.Mobile,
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
                InviteType = InviteRecordType.StudentInvite,//学生邀新
                ActivityName = invitingActivity.Name,
                //BeInviteCardNo = request.CardNo,
                BeInviteMobile = beInviteUser.Data.Mobile,
                BeInviteName = string.IsNullOrEmpty(beInviteUser.Data.UserName) ? beInviteUser.Data.UserName : beInviteUser.Data.UserName,
                BeInviteUID = request.UID,
                InviteCardNo = inviteCardRes.Data.CardNo,
                InviteMobile = inviteCardRes.Data.Mobile,
                InviteName = inviteUser.Data.UserName,
                InviteTime = request.ApplyTime,
                InviteUID = request.InvitedUID,
                RewardStatus = Enum.RewardStatus.NotReward,
                BeRewardStatus = Enum.RewardStatus.WaitReward,//被邀请人 奖励状态
                InviteNo = await autoIncrementedRepo.GetSerialNumberWidthMallID("InvitingRecord", "InviteNo", request.MallID)
            };
            long totalInviteCount = 0;

            string RedisLock_InviteRewardSyncByMQNotify = $"StudentInviteReward_{request.MallID}_{invitingActivity.ID}_{request.InvitedUID}";
            //超时 n 秒，自动中断
            var ret = await RedisLockService.LockStock(RedisLock_InviteRewardSyncByMQNotify, async () =>
            {
                if (await invitingRecordRepo.ExistsAsync(e => e.MallID == request.MallID && e.InviteUID == request.InvitedUID && e.BeInviteUID == request.UID && e.InviteType == InviteRecordType.StudentInvite))
                {
                    return false;
                }
                inviteRecord = await invitingRecordRepo.FindOneAndUpdateAsync(e => e.MallID == request.MallID && e.BeInviteUID == request.UID && e.InviteUID == request.InvitedUID, inviteRecord, true);
                //查询当前总共邀请数量 ,
                totalInviteCount = await invitingRecordRepo.CountAsync(e => e.MallID == request.MallID && e.ActivityID == invitingActivity.ID && e.InviteUID == request.InvitedUID, readPreference: ReadPreference.Primary);
                return true;
            }, 5);
            if (!ret)
            {
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = $"用户{request.UID}已存在邀请记录"
                };
            }

            #region 被邀请人发放奖励
            if (invitingActivity.IsRewardBonusFriends || invitingActivity.IsRewardCouponFriends || invitingActivity.IsRewardGameFriends || invitingActivity.IsRewardTuanFriends || invitingActivity.IsRewardManZengFriends)
            {
                //被邀请人发放奖励
                //异步发奖励
                _ = Task.Run(async () =>
                {
                    await BeInviteSendRewardAndSaveToRewardRecord(inviteRecord, invitingActivity);
                });
            }
            #endregion

            #region 阶梯奖励 验证及发放奖励
            //判断是阶梯奖励 邀请活动
            if (invitingActivity.InviteRewardRuleList != null && invitingActivity.InviteRewardRuleList.Count > 0)
            {

                InviteRewardRuleModel inviteRewardRule = null;

                //循环阶梯奖励规则，找出最近可发放规则
                foreach (InviteRewardRuleModel rewardRule in invitingActivity.InviteRewardRuleList)
                {
                    long rewardLogCount = 0;
                    //计算当前邀请次数，可执行奖励规则，有可能多次触发发放奖励
                    var invitingCount = totalInviteCount % rewardRule.InvitingCount;
                    InvitingRewardLog invitingRewardLog = null;

                    string RedisLock_RewardRule_InviteRewardSyncByMQNotify = $"InviteRewardRule_{request.MallID}_{invitingActivity.ID}_{request.InvitedUID}_{rewardRule.InviteRewardRuleNo}";
                    //超时 n 秒，自动中断
                    await RedisLockService.LockStock(RedisLock_RewardRule_InviteRewardSyncByMQNotify, async () =>
                    {
                        //查询当前规则已奖励次数；
                        rewardLogCount = await invitingRewardLogRepo.CountAsync(e => e.MallID == request.MallID && e.InviteUID == request.InvitedUID && e.ActivityID == invitingActivity.ID && e.IsReward && e.InviteRewardRuleNo == rewardRule.InviteRewardRuleNo, readPreference: ReadPreference.Primary);
                        //long rewardLogCount = await invitingRewardLogRepo.CountAsync(e => e.MallID == request.MallID && e.InviteUID == request.InvitedUID && e.ActivityID == invitingActivity.ID && e.IsReward && e.InviteRewardRuleNo == rewardRule.InviteRewardRuleNo);

                        if (invitingCount == 0 && rewardLogCount < rewardRule.RewardUpperLimit)
                        {//当前规则，达到发放奖励标准, 发放奖励

                            // 当前阶梯奖励规则中， 当前未奖励记录
                            var invitingRewardLogFilter = Builders<InvitingRewardLog>.Filter.Where(e => e.MallID == request.MallID && e.InviteUID == request.InvitedUID && e.ActivityID == invitingActivity.ID && !e.IsReward && e.InviteRewardRuleNo == rewardRule.InviteRewardRuleNo);
                            var invitingRewardLogUpdate = Builders<InvitingRewardLog>.Update.Set(e => e.MallID, request.MallID).Set(e => e.ActivityID, invitingActivity.ID)
                                  .Set(e => e.ActivityName, invitingActivity.Name).Set(e => e.InviteRewardRuleNo, rewardRule.InviteRewardRuleNo).Set(e => e.IsReward, true)
                                    .Set(e => e.InviteUID, request.InvitedUID).Set(e => e.InviteMobile, inviteCardRes.Data.Mobile).Set(e => e.InviteCount, rewardRule.InvitingCount)
                                     .Set(e => e.UpdateTime, DateTime.Now).Push(e => e.RecordIDList, inviteRecord.ID);

                            invitingRewardLog = await invitingRewardLogRepo.FindOneAndUpdateAsync(invitingRewardLogFilter, invitingRewardLogUpdate, true);//查不到就创建
                        }

                    }, 200);

                    if (invitingCount == 0 && rewardLogCount < rewardRule.RewardUpperLimit)
                    {
                        inviteRewardRule = rewardRule;

                        inviteRecord.InvitingRewardLogID = invitingRewardLog.ID;
                        inviteRecord.InviteRewardRuleNo = rewardRule.InviteRewardRuleNo;

                        //同一邀请记录多次奖励 不重复重置 奖励状态；
                        if (inviteRecord.RewardStatus == RewardStatus.NotReward)
                        {
                            inviteRecord.RewardStatus = Enum.RewardStatus.WaitReward;
                        }

                        await invitingRecordRepo.UpdateOneAsync(e => e.ID == inviteRecord.ID, inviteRecord);

                        //异步发奖励
                        _ = Task.Run(async () =>
                        {
                            //邀请人 发放奖励
                            await InviteSendRewardAndSaveToRewardRecord(inviteRecord, invitingActivity, invitingRewardLog, inviteRewardRule);
                        });

                    }

                }

                if (inviteRewardRule == null)
                {//没有可用奖励规则
                    await invitingLogRepo.InsertAsync(new InvitingLog
                    {
                        ActivityID = invitingActivity.ID,
                        ActivityName = invitingActivity.Name,
                        BeInviteUID = request.UID,
                        //BeInviteMobile = request.Mobile,
                        CreateTime = DateTime.Now,
                        InviteUID = request.InvitedUID,
                        InviteTime = request.ApplyTime,
                        MallID = request.MallID,
                        Msg = $"未符合活动《{invitingActivity.Name}》要求的奖励规则",
                    });
                    return new ContractModel.ResponseModel<string>
                    {
                        Code = 0,
                        Message = $"未符合活动《{invitingActivity.Name}》要求的奖励规则",
                    };
                }
                return new ContractModel.ResponseModel<string> { };

            }
            #endregion
            return new ContractModel.ResponseModel<string>
            {
                Code = 0,
                Message = $"未配置阶梯奖励",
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
        public static async Task<Mc.Invite.ClientApp.Service.ContractModel.ResponseModel<string>> InviteMemberPlueSuccess(InvitSuccessRequest request)
        {
            if (request.InvitedUID == 0)
            {
                return new Mc.Invite.ClientApp.Service.ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "无邀请"
                };
            }

            // 当前的邀请活动
            var invitingActivity = await invitingActivityRepo.GetAsync(e => e.MallID == request.MallID && e.Status == Enum.InviteStatus.OnLine && e.ActivityType != InviteActivityType.StudentInvite && e.StartTime <= DateTime.Now && e.EndTime > DateTime.Now);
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
                return new Mc.Invite.ClientApp.Service.ContractModel.ResponseModel<string>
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
                return new Mc.Invite.ClientApp.Service.ContractModel.ResponseModel<string>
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
                return new Mc.Invite.ClientApp.Service.ContractModel.ResponseModel<string>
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
                return new Mc.Invite.ClientApp.Service.ContractModel.ResponseModel<string>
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
            inviteRecord = await invitingRecordRepo.FindOneAndUpdateAsync(e => e.MallID == request.MallID && e.BeInviteUID == request.UID && e.InviteUID == request.InvitedUID && e.InviteType == InviteRecordType.MemberPlue, inviteRecord, true);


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
            return new Mc.Invite.ClientApp.Service.ContractModel.ResponseModel<string>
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
                var logfilter = Builders <InvitingRewardLog> .Filter.Where(e => e.MallID == inviteRecord.MallID && e.InviteUID == inviteRecord.InviteUID && e.ActivityID == invitingActivity.ID && !e.IsReward && e.InviteCount < invitingActivity.InvitingCount);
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


        public static async Task<ActivityInvitedUserResponse> GetActivityAndInvitedUser(InvitedUserRequest request)
        {
            var result = new ActivityInvitedUserResponse() { };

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

            //查询当前有效活动
            var filter = Builders<InvitingActivity>.Filter.Where(e => e.MallID == request.MallID && e.Status == Enum.InviteStatus.OnLine && e.StartTime <= DateTime.Now && e.EndTime > DateTime.Now);
            if (request.ActivityType.HasValue && request.ActivityType.Value == InviteActivityType.StudentInvite)
            {
                filter = Builders<InvitingActivity>.Filter.And(filter, Builders<InvitingActivity>.Filter.Where(e => e.ActivityType == InviteActivityType.StudentInvite));
            }
            else
            {
                filter = Builders<InvitingActivity>.Filter.And(filter, Builders<InvitingActivity>.Filter.Where(e => e.ActivityType != InviteActivityType.StudentInvite));
            }

            var activity = await invitingActivityRepo.GetAsync(filter);
            if (activity == null)
            {
                result.Code = 0;
                result.Message = "当前无有效的邀请活动";
                return result;
            }


            var data = Mc.Util.ModelConverter.ConvertObject<InvitingActivity, InvitingActivityModel>(activity);
            //处理 阶梯规则中奖励券的剩余量
            bool isOver = true;
            foreach (var ruleModel in data.InviteRewardRuleList)
            {
                if (ruleModel.IsRewardCoupon && ruleModel.CouponRuleList != null && ruleModel.CouponRuleList.Any(couponRule => couponRule.RemainCount <= 0))
                {
                    ruleModel.IsOver = true;
                }
                if (!ruleModel.IsOver)
                {
                    isOver = false;
                }
            }
            if (activity.IsRewardCouponFriends && activity.CouponRuleListFriends != null && activity.CouponRuleListFriends.Any(couponRule => couponRule.RemainCount <= 0))
            {
                isOver = true;
            }

            string wxCode = "";
            if (activity.ActivityType == InviteActivityType.WXInvite && activity.BusinessConfigId.HasValue && activity.BusinessConfigId.Value > 0)
            {
                var businessModel = await EnterpriseAPIClient.GetInstance.GetBusinessConfig(new AllAPIClient.Entity.GetBusinessConfigRequest()
                {
                    businessConfigId = activity.BusinessConfigId.Value
                });
                if (businessModel.Code == 1 && businessModel.Data != null && businessModel.Data.data != null)
                {
                    wxCode = businessModel.Data.data.weiXinQrCode;
                }
            }

            if (inviteUser.Code == 1)
            {
                result.Data = new ActivityInvitedUserModel()
                {
                    ID = inviteUser.Data.ID,
                    UserName = inviteUser.Data.UserName,
                    Avatar = inviteUser.Data.Avatar,
                    NickName = inviteUser.Data.NickName,
                    BusinessConfigId = activity.BusinessConfigId.HasValue ? activity.BusinessConfigId.Value : 0,
                    WeiXinQrCode = wxCode,
                    ItSelf = activity.ItSelf,
                    IsOver = isOver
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
                string rewardName = "";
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
                    else if (item.RewardType == RewardType.Tuan)
                    {
                        rewardName = rewardName + item.Name + "团购机会" + item.Count + "次/";
                    }
                    else if (item.RewardType == RewardType.Manzeng)
                    {
                        rewardName = rewardName + item.Name + "满赠机会" + item.Count + "次/";
                    }
                }
                rewardName = rewardName.TrimEnd('/');//去除最后分割符；

                try
                {
                    var filter = Builders<InvitingAuthApplyID>.Filter.Where(x => x.ActivityID == rewardLog.ActivityID && x.MallID == rewardLog.MallID && x.InviteUID == rewardLog.InviteUID);
                    var authApplyRes = await authApplyIDRepo.GetAsync(filter);
                    string applyId = "";
                    if (authApplyRes != null && !string.IsNullOrEmpty(authApplyRes.AuthApplyId))
                    {
                        applyId = authApplyRes.AuthApplyId;
                    }

                    await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(new MessageCenter2.Client.Std.contract.SendMessageRequest()
                    {
                        MallId = rewardLog.MallID,
                        Module = "InviteActivity",
                        Event = "InviteActivityAward_LiteApp",
                        UserAuth = new MessageCenter2.Client.Std.contract.UserAuth()
                        {
                            UserId = rewardLog.InviteUID
                        },
                        Order = new MessageCenter2.Client.Std.contract.OrderCollection()
                        {
                            BusinessId = rewardLog.ID,
                            AuthApplyId = applyId,// authApplyRes.AuthApplyId,
                                                  //RelationId = authApplyRes.ID.ToString()
                        },
                        Parameters = new Dictionary<string, string>
                     {
                             { "UserName",userInfo.Data},
                             { "InviteReward",rewardName},
                             { "RewardTime",rewardLog.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss")}
                     }
                    });
                }
                catch (Exception)
                {

                }

            }


        }

        private static async Task BeInviteActivitySendMessage(long mallID, long activityID, long beInviteUID, List<RewardLog> rewardLogs, DateTime updateTime)
        {
            // 查询被邀请人信息
            var beInviteUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest
            {
                MallID = mallID,
                UID = beInviteUID
            });

            if (beInviteUser.Code == 1 && rewardLogs != null && rewardLogs.Count > 0)
            {
                var userName = beInviteUser.Data.UserName;
                if (beInviteUser.Data.UserName == null || beInviteUser.Data.UserName == "")
                {
                    userName = beInviteUser.Data.NickName;
                }
                string rewardName = "";
                foreach (var item in rewardLogs)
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
                    else if (item.RewardType == RewardType.Tuan)
                    {
                        rewardName = rewardName + item.Name + "团购机会" + item.Count + "次/";
                    }
                    else if (item.RewardType == RewardType.Manzeng)
                    {
                        rewardName = rewardName + item.Name + "满赠机会" + item.Count + "次/";
                    }
                }
                rewardName = rewardName.TrimEnd('/');//去除最后分割符；

                try
                {
                    var authApplyRes = await authApplyIDRepo.GetAsync(x => x.ActivityID == activityID && x.MallID == mallID && x.InviteUID == beInviteUID);
                    string applyId = "";
                    if (authApplyRes != null && !string.IsNullOrEmpty(authApplyRes.AuthApplyId))
                    {
                        applyId = authApplyRes.AuthApplyId;
                    }

                    //if (!string.IsNullOrEmpty(authApplyRes.AuthApplyId))
                    //{
                    _ = Task.Run(
                 async () =>
                 await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(new MessageCenter2.Client.Std.contract.SendMessageRequest()
                 {
                     MallId = mallID,
                     Module = "InviteActivity",
                     Event = "BeInviteActivityAward_LiteApp",
                     UserAuth = new MessageCenter2.Client.Std.contract.UserAuth()
                     {
                         UserId = beInviteUID
                     },
                     Order = new MessageCenter2.Client.Std.contract.OrderCollection()
                     {
                         BusinessId = mallID + "_" + activityID + "_" + beInviteUID + "_friends",
                         AuthApplyId = applyId,// authApplyRes.AuthApplyId,
                                               //RelationId = authApplyRes.ID.ToString()
                     },
                     Parameters = new Dictionary<string, string>
                     {
                             { "UserName",userName},
                             { "InviteReward",rewardName},
                             { "RewardTime",updateTime.ToString("yyyy-MM-dd HH:mm:ss")}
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
            var rewardedCouponList = new List<Entity.Invite.RewardedCoupon>();

            foreach (InviteRewardRuleModel ruleModel in activity.InviteRewardRuleList)
            {
                if (ruleModel.InviteRewardRuleNo == rewardRule.InviteRewardRuleNo)
                {
                    var inviteRuleIndex = activity.InviteRewardRuleList.IndexOf(ruleModel);

                    foreach (var couponRule in rewardRule.CouponRuleList)
                    {
                        var ruleIndex = rewardRule.CouponRuleList.IndexOf(couponRule);
                        var rewardedCoupon = new Entity.Invite.RewardedCoupon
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
                        if (sendRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            rewardLog.IsSuccess = true;
                            rewardedCoupon.CouponList = sendRes.Data.Select(e => new Entity.Invite.Coupon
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

        public static async Task<List<RewardLog>> LadderRewardGames(InvitingRecord record, InviteRewardRuleModel activity, string ChannelBusinessName)
        {
            var rewardLogList = new List<RewardLog>();
            var rewardedGameListFriends = new List<Entity.Invite.RewardedGame>();
            foreach (var game in activity.RewardGameList)
            {
                var rewardedGame = new Entity.Invite.RewardedGame
                {
                    ID = game.ID,
                    Name = game.Name,
                    Count = game.RewardCount,
                    EnableTime = game.EStartTime,
                    ExpiredTime = game.EEndTime
                };
                if (game.TypeId == 0)
                {
                    var lotteryRes = await Mc.Lottery.Service.Client.APIClient.GetInstance.AddUserChance(new Lottery.ContractModel.DTO.AddUserChanceParam()
                    {
                        BiID = game.ID,
                        ChanceType = Lottery.Enum.ChanceType.Largess,
                        Count = game.RewardCount,
                        MallID = record.MallID,
                        UserID = record.InviteUID,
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
                }
                else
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
                               UserID=record.InviteUID
                         }
                     },
                        ChannelBusinessID = activity.InviteRewardRuleNo + "_" + record.InviteUID + "_" + record.BeInviteUID + "_" + activity.RewardGameList.IndexOf(game),
                        ChannelBusinessName = ChannelBusinessName,
                        ChannelNo = 25,
                        MallID = record.MallID,
                        TracID = activity.InviteRewardRuleNo + "_" + record.InviteUID + "_" + record.BeInviteUID + "_" + activity.RewardGameList.IndexOf(game)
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
                        rewardLog.IsSuccess = true;
                    }
                    rewardLogList.Add(rewardLog);
                }
                rewardedGameListFriends.Add(rewardedGame);
            }
            record.IsRewardGame = true;
            record.RewardGameList = rewardedGameListFriends;
            return rewardLogList;
        }
        public static async Task<List<RewardLog>> LadderRewardTuans(InvitingRecord record, InviteRewardRuleModel activity, string ChannelBusinessName)
        {
            var rewardLogList = new List<RewardLog>();
            var rewardedTuanListFriends = new List<Entity.Invite.RewardedTuan>();
            foreach (var tuan in activity.RewardTuanList)
            {
                var result = await Tuan.Service.Client.APIClient.GetInstance.AddUserExtraBuyChance(new Tuan.API.ContractModel.AddUserBuyChanceRequest()
                {
                    ActivityId = tuan.ID,
                    BusinessCode = activity.InviteRewardRuleNo,
                    BusinessOrderId = activity.InviteRewardRuleNo + "_" + record.BeInviteUID + "_" + activity.RewardTuanList.IndexOf(tuan),
                    BusinessType = Tuan.Enum.BuyChanceBusinessType.Invite,
                    Count = tuan.Count,
                    MallID = record.MallID,
                    UserId = record.InviteUID
                });
                var rewardLog = new RewardLog
                {
                    Count = tuan.Count,
                    ErrorMsg = result.Message,
                    Name = tuan.Name,
                    RewardType = RewardType.Tuan
                };
                if (result.Code == 1)
                {
                    rewardLog.IsSuccess = true;
                }
                rewardLogList.Add(rewardLog);
                var rewardedGame = new Entity.Invite.RewardedTuan
                {
                    GoodsNumber = tuan.GoodsNumber,
                    ID = tuan.ID,
                    Name = tuan.Name,
                    TagName = tuan.TagName,
                    Count = tuan.Count
                };
                rewardedTuanListFriends.Add(rewardedGame);
            }
            record.IsRewardTuan = true;
            record.RewardTuanList = rewardedTuanListFriends;
            return rewardLogList;
        }
        public static async Task<List<RewardLog>> LadderRewardManZengs(InvitingRecord record, InviteRewardRuleModel activity, string ChannelBusinessName)
        {
            var rewardLogList = new List<RewardLog>();
            var rewardedmanzengListFriends = new List<Entity.Invite.RewardedManZeng>();
            foreach (var manzeng in activity.RewardManZengList)
            {
                var result = await Mc.Incentive.Service.Client.APIClient.GetInstance.SendChanceAsync(new Incentive.Service.ContractModel.DTO.V1.ExtraChance.SendChanceRequest()
                {
                    Channel = Incentive.Enum.Record.ChannelType.InvitingActivity,
                    SendChance = new Incentive.Service.ContractModel.DTO.V1.ExtraChance.SendChanceEntity()
                    {
                        ChannelTraceID = activity.InviteRewardRuleNo + "_" + record.BeInviteUID + "_" + activity.RewardManZengList.IndexOf(manzeng),
                        EnableBeginTime = Convert.ToDateTime(manzeng.EnableBeginTime),
                        EnableEndTime = Convert.ToDateTime(manzeng.EnableEndTime),
                        MallID = record.MallID,
                        IBRID = manzeng.IBRID,
                        JoinLimitCount = manzeng.Count,
                        Mobile = record.InviteMobile,
                        UserID = record.InviteUID,
                    }
                });
                var rewardLog = new RewardLog
                {
                    Count = manzeng.Count,
                    ErrorMsg = result.Message,
                    Name = manzeng.IBRName,
                    RewardType = RewardType.Manzeng
                };
                if (result.Code == Incentive.Service.Code.ServiceCode.Success)
                {
                    rewardLog.IsSuccess = true;
                }
                rewardLogList.Add(rewardLog);
                var rewardedmanzeng = new Entity.Invite.RewardedManZeng
                {
                    IBRID = manzeng.IBRID,
                    IBRName = manzeng.IBRName,
                    Count = manzeng.Count,
                };
                rewardedmanzengListFriends.Add(rewardedmanzeng);
            }
            record.IsRewardManZeng = true;
            record.RewardManZengList = rewardedmanzengListFriends;
            return rewardLogList;
        }
        #endregion


        #region 消息中心2.0
        /// <summary>
        /// 写入订阅授权的Id
        /// </summary>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<bool>> AuthApply(AuthApplyRequest request)
        {
            if (request.ActivityID <= 0)
            {
                return new ContractModel.ResponseModel<bool>()
                {
                    Code = 0,
                    Message = "参数异常"
                };
            }
            #region 新增或更新邀请 授权ID

            var inviteAuth = new InvitingAuthApplyID
            {
                MallID = request.MallID,
                ActivityID = request.ActivityID,
                AuthApplyId = request.AuthApplyId,
                InviteUID = request.UID,
                UpdateTime = DateTime.Now
            };
            var filter = Builders<InvitingAuthApplyID>.Filter.Where(x => x.ActivityID == request.ActivityID && x.MallID == request.MallID && x.InviteUID == request.UID);
            var inviteRecord = await authApplyIDRepo.FindOneAndUpdateAsync(filter, inviteAuth, true);

            #endregion

            return new ContractModel.ResponseModel<bool>()
            {
                Data = true,
                Code = 1
            };
        }

        #endregion


        #region 补发券
        /// <summary>
        /// 补发券
        /// </summary>
        /// <returns></returns>
        public static async Task<Service.ContractModel.ResponseModel<bool>> ReissueCoupon(AuthApplyRequest request)
        {
            // 当前的邀请活动
            var invitingActivity = await invitingActivityRepo.GetAsync(e => e.MallID == request.MallID && e.ID == request.ActivityID);
            if (invitingActivity.IsRewardCouponFriends)
            {//被邀请人奖励券，失败补发；
                var inviteRecords = await invitingRecordRepo.GetListAsync(e => e.MallID == request.MallID && e.ActivityID == request.ActivityID && e.RewardStatus == RewardStatus.NotReward && e.BeRewardStatus == RewardStatus.WaitReward,readPreference:ReadPreference.Primary);
                if (inviteRecords != null && inviteRecords.Count > 0)
                {
                    foreach (InvitingRecord inviteRecord in inviteRecords)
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
                            var totalInviteCount = await invitingRecordRepo.CountAsync(e => e.MallID == request.MallID && e.ActivityID == invitingActivity.ID && e.InviteUID == inviteRecord.InviteUID, readPreference: ReadPreference.Primary);

                            InviteRewardRuleModel inviteRewardRule = null;

                            //循环阶梯奖励规则，找出最近可发放规则
                            foreach (InviteRewardRuleModel rewardRule in invitingActivity.InviteRewardRuleList)
                            {
                                //查询当前规则已奖励次数；
                                var rewardLogCount = await invitingRewardLogRepo.CountAsync(e => e.MallID == request.MallID && e.InviteUID == inviteRecord.InviteUID && e.ActivityID == invitingActivity.ID && e.IsReward && e.InviteRewardRuleNo == rewardRule.InviteRewardRuleNo);

                                //计算当前邀请次数，可执行奖励规则，有可能多次触发发放奖励
                                var invitingCount = totalInviteCount / rewardRule.InvitingCount;//????  9%6 = 3//邀请总量不是依次递增，不能用求余；
                                if (invitingCount >= 1 && rewardLogCount < rewardRule.RewardUpperLimit) //限领1次，还能操作；
                                {//当前规则，达到发放奖励标准, 发放奖励

                                    inviteRewardRule = rewardRule;

                                    // 当前阶梯奖励规则中， 当前未奖励记录
                                    var invitingRewardLogFilter = Builders<InvitingRewardLog>.Filter.Where(e => e.MallID == request.MallID && e.InviteUID == inviteRecord.InviteUID && e.ActivityID == invitingActivity.ID && !e.IsReward && e.InviteRewardRuleNo == rewardRule.InviteRewardRuleNo);
                                    var invitingRewardLogUpdate = Builders<InvitingRewardLog>.Update.Set(e => e.MallID, request.MallID).Set(e => e.ActivityID, invitingActivity.ID)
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
                                    InviteUID = inviteRecord.InviteUID,//.InvitedUID,
                                    InviteTime = inviteRecord.InviteTime,
                                    MallID = request.MallID,
                                    Msg = $"已超过当前活动{invitingActivity.Name}所有阶梯奖励次数",
                                });
                                return new ContractModel.ResponseModel<bool>
                                {
                                    Code = 0,
                                    Message = $"已超过当前活动{invitingActivity.Name}所有阶梯奖励次数",
                                };
                            }

                            return new ContractModel.ResponseModel<bool> { };

                        }

                        #endregion


                    }
                }

            }


            return new ContractModel.ResponseModel<bool>()
            {
                Data = true,
                Code = 1
            };
        }

        #endregion


        #region MQ

        public static void MQOpenOrBindingMallCard(string data)
        {
            new Task(async () =>
            {
                try
                {
                    var request = JsonConvert.DeserializeObject<InvitSuccessRequest>(data);
                    request.CreateTime = DateTime.Now;
                    request.ApplyTime = DateTime.Now;
                    await SBSHGCInviteSuccess(request);
                }
                catch (Exception ex) { }
            }).Start();
        }
        #endregion



        #region 迁移customv1.api 接口

        /// <summary>
        /// 获取用户信息及卡数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetUserAndMallCardResponse> GetUserAndMallCard(CommonRequest request)
        {

            var res = new GetUserAndMallCardModel();
            var response = new GetUserAndMallCardResponse();

            var userReq = new UserGetRequest() { MallID = request.MallID, UID = request.UID };
            var userResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(userReq);

            if (userResponse.Code == 1)
            {
                var data = userResponse.Data;
                res.Avatar = data.Avatar;
                res.Birthday = data.Birthday;
                res.Mobile = data.Mobile;
                res.UserName = data.UserName;
                res.NickName = data.NickName;
                res.Gender = data.Gender_New;
                res.Email = data.Email;
                res.RegisterTime = data.CreateTime;
                res.IDNum = data.IDNum;
            }
            else
            {
                response.Code = userResponse.Code;
                response.Message = userResponse.Message;
                return response;
            }

            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID, ISRealBonus = request.ISRealBonus };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            if (mallCardRes.Code == 1)
            {
                var data = mallCardRes.Data;
                res.CardLevel = data.CardLevel;
                res.CardNo = data.CardNo;
                res.CardPhoto = data.CardPhoto;
                res.CardTitle = data.CardTitle;
                res.CardTitleUP = data.CardTitleUP;
                res.CardTypeID = data.CardTypeID;
                res.CardDegreedeBonus = data.CardDegreedeBonus;
                res.TotalBonus = data.TotalBonus;
                res.TotalConsume = data.TotalConsume;
                res.UpdateBonus = data.UpdateBonus;
                res.Bonus = data.Bonus;
                res.QrCode = data.QrCode;
                res.RefID = data.RefID;
            }
            response.Data = res;
            return response;
        }
        #endregion






    }
}
