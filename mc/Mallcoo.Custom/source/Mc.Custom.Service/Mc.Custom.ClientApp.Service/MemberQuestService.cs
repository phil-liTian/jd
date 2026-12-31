using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Custom.ClientApp.Repository.MemberQuest;
using Mc.Custom.ClientApp.Service.ContractModel.MemberQuest;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.Entity.MemberQuest;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class MemberQuestService
    {
        private static MemberQuestConfigRepo memberQuestConfigRepo => RepositoryContainer.Resolve<MemberQuestConfigRepo>();
        private static MemberQuestHistoryRepo memberQuestHistoryRepo => RepositoryContainer.Resolve<MemberQuestHistoryRepo>();
        private static MemberQuestClearRewardRepo memberQuestClearRewardRepo => RepositoryContainer.Resolve<MemberQuestClearRewardRepo>();

        public static async Task<MemberQuestListResponse> GetQuestList(MemberQuestListRequest request)
        {
            var result = new MemberQuestListResponse();
            var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UID,
            });
            if (mallcardRes.Code != 1)
            {
                result.Code = mallcardRes.Code;
                result.Message = mallcardRes.Message;
                return result;
            }

            if (request.UID != 0)
            {
                result.Data = new List<MemberQuestListItemModel>();
                //所有未领取的奖励
                var waitRewards = await memberQuestClearRewardRepo.GetListAsync(o => o.MallID == request.MallID && o.UID == request.UID && o.Status == Mall.Enum.Status.Normal && o.IsSelect == false && o.IsNowCycle == true);

                //所有相关且有效的活动
                var questList = await memberQuestConfigRepo.GetList(request.MallID, mallcardTypeId: mallcardRes.Data.CardTypeID ?? 0, orIds: waitRewards.Select(o => o.QuestID).Distinct());

                //所有可参与活动ID
                var nowQuestIds = questList.Where(o => o.IsRestrictMallCardTypeID == false || (o.IsRestrictMallCardTypeID == true && o.MallCardTypeIDs.Contains(mallcardRes.Data.CardTypeID ?? 0))).Select(o => o.ID);

                //当前活动奖励
                var nowRewards = await memberQuestClearRewardRepo.GetListAsync(o => o.MallID == request.MallID && o.UID == request.UID && o.Status == Mall.Enum.Status.Normal && o.IsSelect == true && o.IsNowCycle == true && nowQuestIds.Contains(o.QuestID));

                //所有相关的任务完成记录-字典
                var historyDic = (await memberQuestHistoryRepo.GetListAsync(request.MallID, request.UID, questList.Select(o => o.ID))).ToDictionary(o => o.QuestID);

                //已完成任务列表
                var clearList = new List<MemberQuestListItemModel>();
                foreach (var item in questList)
                {
                    //var clearInfo = await memberQuestHistoryRepo.GetAsync(request.MallID, request.UID, item.ID);
                    if (item.QuestClearType == 0)
                    {
                        item.QuestClearType = Enum.MemberQuest.MemberQuestClearType.IMSActiveNum;
                    }
                    var resultItem = new MemberQuestListItemModel()
                    {
                        RuleID = item.RuleID,
                        QuestName = item.QuestName,
                        QuestType = item.QuestType,
                        QuestClearType = item.QuestClearType,
                        QuestAmount = item.Amount,
                        QuestConsumeNum = item.ConsumeNum,
                        QuestIMSActiveNum = item.IMSActiveNum,
                        QuestPrize = item.QuestPrize,
                        ClearUrl = item.ClearUrl,
                        CycleType = item.CycleType,
                        ClearCount = item.ClearCount,
                        CycleClearCount = item.CycleClearCount,
                        Desc = item.Desc,
                        IsLimitClear = item.IsLimitClear,
                        Rank = item.Rank,
                        StartTime = item.StartTime,
                        EndTime = item.EndTime,
                        IsUserSelectReward = item.IsUserSelectReward,
                        RewardInfos = new List<MemberQuestClearRewardModel>(),
                    };
                    if (item.IsRewardBonus)
                    {
                        resultItem.RewardInfos.Add(new MemberQuestClearRewardModel()
                        {
                            Type = Enum.MemberQuest.MemberQuestRewardType.Bonus,
                            Bonus = item.RewardBonus
                        });
                    }
                    if (item.IsRewardCoupon)
                    {
                        resultItem.RewardInfos.Add(new MemberQuestClearRewardModel()
                        {
                            Type = Enum.MemberQuest.MemberQuestRewardType.Coupon,
                            //Coupons = item.CouponRuleList.Where(o => o.RemainCount > 0).Select(o => new MemberQuestClearRewardCouponModel()
                            Coupons = item.CouponRuleList.Select(o => new MemberQuestClearRewardCouponModel()
                            {
                                //RuleID = o.RuleID,
                                //PutID = o.PutID,
                                Name = o.Name,
                                Num = o.RewardCount,
                                IsInStock = o.RemainCount > 0
                            }),
                        });
                    }
                    if (item.IsRewardGame)
                    {
                        resultItem.RewardInfos.Add(new MemberQuestClearRewardModel()
                        {
                            Type = Enum.MemberQuest.MemberQuestRewardType.Game,
                            Games = item.RewardGameList.Select(o => new MemberQuestClearRewardGameModel()
                            {
                                Name = o.Name,
                                Count = o.RewardCount,
                                StartTime = o.EStartTime,
                                EndTime = o.EEndTime
                            }),
                        });
                    }

                    if (resultItem.QuestType == Enum.MemberQuest.MemberQuestType.Cycle)
                    {
                        //可完成次数即为每周期可完成次数
                        resultItem.ClearCount = resultItem.CycleClearCount;
                    }
                    if (historyDic.ContainsKey(item.ID))
                    {
                        var clearInfo = historyDic[item.ID];
                        //获取待领取奖励
                        var _rewards = waitRewards.Where(o => o.QuestID == clearInfo.QuestID);
                        if (_rewards != null && _rewards.Count() > 0)
                        {
                            resultItem.RewardNum = _rewards.Count();
                            resultItem.RewardIds = _rewards.Select(o => o.ID).ToList();
                        }
                        switch (item.QuestClearType)
                        {
                            case Enum.MemberQuest.MemberQuestClearType.ConsumeNum:
                                resultItem.ConsumeNum = clearInfo.ConsumeNum;
                                break;
                            case Enum.MemberQuest.MemberQuestClearType.ConsumeAmount:
                                resultItem.Amount = clearInfo.Amount;
                                break;
                            case Enum.MemberQuest.MemberQuestClearType.IMSActiveNum:
                                resultItem.IMSActiveNum = clearInfo.IMSActiveNum;
                                break;
                            default:
                                break;
                        }

                        #region 任务完成情况处理
                        resultItem.LastClearTime = clearInfo.LastClearTime;
                        if (resultItem.QuestType == Enum.MemberQuest.MemberQuestType.Cycle)
                        {
                            if (clearInfo.CycleClearCount < resultItem.CycleClearCount || (!resultItem.IsLimitClear))
                            {
                                resultItem.UserClearCount = clearInfo.CycleClearCount;
                            }
                            else
                            {
                                //任务已完成
                                resultItem.UserClearCount = resultItem.CycleClearCount;
                                resultItem.IsClear = 1;
                                //clearList.Add(resultItem);
                                //continue;
                            }
                        }
                        else
                        {
                            if ((!resultItem.IsLimitClear) || clearInfo.ClearCount < resultItem.ClearCount)
                            {
                                resultItem.UserClearCount = clearInfo.ClearCount;
                            }
                            else
                            {
                                //任务已完成
                                resultItem.UserClearCount = resultItem.ClearCount;
                                resultItem.IsClear = 1;
                                //clearList.Add(resultItem);
                                //continue;
                            }
                        }
                        #endregion

                        //处理已领取奖励内容
                        if (resultItem.IsClear == 1 && resultItem.RewardNum == 0)
                        {
                            resultItem.RewardInfos = new List<MemberQuestClearRewardModel>();
                            clearList.Add(resultItem);
                            if (resultItem.IsUserSelectReward == true)
                            {
                                //var __rewards = await memberQuestClearRewardRepo.GetListAsync(o => o.MallID == clearInfo.MallID && o.UID == clearInfo.UID && o.QuestID == clearInfo.QuestID && o.Status == Mall.Enum.Status.Normal && o.IsSelect == true && o.IsNowCycle == true);
                                var __rewards = nowRewards.Where(o => o.QuestID == clearInfo.QuestID);
                                if (__rewards != null && __rewards.Count() > 0)
                                {
                                    foreach (var __reward in __rewards)
                                    {
                                        switch (__reward.RewardType)
                                        {
                                            case Enum.MemberQuest.MemberQuestRewardType.Bonus:
                                                resultItem.RewardInfos.Add(new MemberQuestClearRewardModel()
                                                {
                                                    Type = Enum.MemberQuest.MemberQuestRewardType.Bonus,
                                                    Bonus = __reward.Bonus
                                                });
                                                break;
                                            case Enum.MemberQuest.MemberQuestRewardType.Coupon:
                                                var _coupons = new List<MemberQuestClearRewardCouponModel>();
                                                foreach (var _coupon in __reward.CouponList)
                                                {
                                                    if (_coupons.Exists(o => o.PutID == _coupon.PutID))
                                                    {
                                                        _coupons.Find(o => o.PutID == _coupon.PutID).Num++;
                                                    }
                                                    else
                                                    {
                                                        _coupons.Add(new MemberQuestClearRewardCouponModel()
                                                        {
                                                            PutID = _coupon.PutID,
                                                            Name = _coupon.Name,
                                                            Num = 1,
                                                        });
                                                    }
                                                }
                                                resultItem.RewardInfos.Add(new MemberQuestClearRewardModel()
                                                {
                                                    Type = Enum.MemberQuest.MemberQuestRewardType.Coupon,
                                                    Coupons = _coupons,
                                                });
                                                break;
                                            case Enum.MemberQuest.MemberQuestRewardType.Game:
                                                resultItem.RewardInfos.Add(new MemberQuestClearRewardModel()
                                                {
                                                    Type = Enum.MemberQuest.MemberQuestRewardType.Game,
                                                    Games = __reward.GameList.Select(o => new MemberQuestClearRewardGameModel()
                                                    {
                                                        Name = o.Name,
                                                        Count = o.Count,
                                                        StartTime = o.EnableTime,
                                                        EndTime = o.ExpiredTime,
                                                    }),
                                                });
                                                break;
                                        }
                                    }
                                }
                            }
                            continue;
                        }
                    }
                    resultItem.IsRewardInStock = item.IsRewardBonus || item.IsRewardGame || (item.IsRewardCoupon && item.CouponRuleList.Exists(o => o.RemainCount > 0));
                    result.Data.Add(resultItem);
                }
                result.Data.AddRange(clearList);
            }
            return result;
        }

        /// <summary>
        /// 获取任务列表V3
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MemberQuestListResponse> GetQuestListV3(MemberQuestListRequest request)
        {
            var result = new MemberQuestListResponse();
            var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UID,
            });
            if (mallcardRes.Code != 1)
            {
                result.Code = mallcardRes.Code;
                result.Message = mallcardRes.Message;
                return result;
            }

            if (request.UID != 0)
            {
                result.Data = new List<MemberQuestListItemModel>();
                //所有未领取的奖励
                var waitRewards = await memberQuestClearRewardRepo.GetListAsync(o => o.MallID == request.MallID && o.UID == request.UID && o.Status == Mall.Enum.Status.Normal && o.IsSelect == false && o.IsNowCycle == true);

                //所有相关有效且显示的活动
                var questList = await memberQuestConfigRepo.GetList(request.MallID, mallcardTypeId: mallcardRes.Data.CardTypeID ?? 0, orIds: waitRewards.Select(o => o.QuestID).Distinct(), isShow: true);

                //所有可参与活动ID
                var nowQuestIds = questList.Where(o => o.IsRestrictMallCardTypeID == false || (o.IsRestrictMallCardTypeID == true && o.MallCardTypeIDs.Contains(mallcardRes.Data.CardTypeID ?? 0))).Select(o => o.ID);

                //当前活动奖励
                var nowRewards = await memberQuestClearRewardRepo.GetListAsync(o => o.MallID == request.MallID && o.UID == request.UID && o.Status == Mall.Enum.Status.Normal && o.IsSelect == true && o.IsNowCycle == true && nowQuestIds.Contains(o.QuestID));

                //所有相关的任务完成记录-字典
                var historyDic = (await memberQuestHistoryRepo.GetListAsync(request.MallID, request.UID, questList.Select(o => o.ID))).ToDictionary(o => o.QuestID);

                Dictionary<long, MemberCardConfigModel> cardTypeDic = new Dictionary<long, MemberCardConfigModel>();
                var cardTypes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
                {
                    MallID = request.MallID
                });
                if (cardTypes.Code == 1 && cardTypes.Data != null)
                {
                    cardTypeDic = cardTypes.Data.ToDictionary(o => o.ID);
                }
                //已完成任务列表
                var clearList = new List<MemberQuestListItemModel>();
                foreach (var item in questList)
                {
                    //var clearInfo = await memberQuestHistoryRepo.GetAsync(request.MallID, request.UID, item.ID);
                    if (item.QuestClearType == 0)
                    {
                        item.QuestClearType = Enum.MemberQuest.MemberQuestClearType.IMSActiveNum;
                    }
                    var resultItem = new MemberQuestListItemModel()
                    {
                        RuleID = item.RuleID,
                        QuestName = item.QuestName,
                        QuestType = item.QuestType,
                        QuestClearType = item.QuestClearType,
                        QuestAmount = item.Amount,
                        QuestConsumeNum = item.ConsumeNum,
                        QuestIMSActiveNum = item.IMSActiveNum,
                        QuestPrize = item.QuestPrize,
                        ClearUrl = item.ClearUrl,
                        CycleType = item.CycleType,
                        ClearCount = item.ClearCount,
                        CycleClearCount = item.CycleClearCount,
                        Desc = item.Desc,
                        Info = item.Info,
                        IsLimitClear = item.IsLimitClear,
                        Rank = item.Rank,
                        StartTime = item.StartTime,
                        EndTime = item.EndTime,
                        IsUserSelectReward = item.IsUserSelectReward,
                        RewardInfos = new List<MemberQuestClearRewardModel>(),
                        MallCardTypes = new List<MallCardTypeItemModel>(),
                    };
                    if (item.IsRestrictMallCardTypeID && item.MallCardTypeIDs != null)
                    {
                        foreach (var mallcardId in item.MallCardTypeIDs)
                        {
                            if (cardTypeDic.ContainsKey(mallcardId))
                            {
                                resultItem.MallCardTypes.Add(new MallCardTypeItemModel
                                {
                                    Id = cardTypeDic[mallcardId].ID,
                                    Title = cardTypeDic[mallcardId].Title,
                                    Level = (int)cardTypeDic[mallcardId].CardLevel,
                                });
                            }
                        }
                    }
                    if (item.IsRewardBonus)
                    {
                        resultItem.RewardInfos.Add(new MemberQuestClearRewardModel()
                        {
                            Type = Enum.MemberQuest.MemberQuestRewardType.Bonus,
                            Bonus = item.RewardBonus
                        });
                    }
                    if (item.IsRewardCoupon)
                    {
                        resultItem.RewardInfos.Add(new MemberQuestClearRewardModel()
                        {
                            Type = Enum.MemberQuest.MemberQuestRewardType.Coupon,
                            //Coupons = item.CouponRuleList.Where(o => o.RemainCount > 0).Select(o => new MemberQuestClearRewardCouponModel()
                            Coupons = item.CouponRuleList.Select(o => new MemberQuestClearRewardCouponModel()
                            {
                                //RuleID = o.RuleID,
                                //PutID = o.PutID,
                                Name = o.Name,
                                Num = o.RewardCount,
                                IsInStock = o.RemainCount > 0
                            }),
                        });
                    }
                    if (item.IsRewardGame)
                    {
                        resultItem.RewardInfos.Add(new MemberQuestClearRewardModel()
                        {
                            Type = Enum.MemberQuest.MemberQuestRewardType.Game,
                            Games = item.RewardGameList.Select(o => new MemberQuestClearRewardGameModel()
                            {
                                Name = o.Name,
                                Count = o.RewardCount,
                                StartTime = o.EStartTime,
                                EndTime = o.EEndTime
                            }),
                        });
                    }

                    if (resultItem.QuestType == Enum.MemberQuest.MemberQuestType.Cycle)
                    {
                        //可完成次数即为每周期可完成次数
                        resultItem.ClearCount = resultItem.CycleClearCount;
                    }
                    if (historyDic.ContainsKey(item.ID))
                    {
                        var clearInfo = historyDic[item.ID];
                        //获取待领取奖励
                        var _rewards = waitRewards.Where(o => o.QuestID == clearInfo.QuestID);
                        if (_rewards != null && _rewards.Count() > 0)
                        {
                            resultItem.RewardNum = _rewards.Count();
                            resultItem.RewardIds = _rewards.Select(o => o.ID).ToList();
                        }
                        switch (item.QuestClearType)
                        {
                            case Enum.MemberQuest.MemberQuestClearType.ConsumeNum:
                                resultItem.ConsumeNum = clearInfo.ConsumeNum;
                                break;
                            case Enum.MemberQuest.MemberQuestClearType.ConsumeAmount:
                                resultItem.Amount = clearInfo.Amount;
                                break;
                            case Enum.MemberQuest.MemberQuestClearType.IMSActiveNum:
                                resultItem.IMSActiveNum = clearInfo.IMSActiveNum;
                                break;
                            default:
                                break;
                        }

                        #region 任务完成情况处理
                        resultItem.LastClearTime = clearInfo.LastClearTime;
                        if (resultItem.QuestType == Enum.MemberQuest.MemberQuestType.Cycle)
                        {
                            if (clearInfo.CycleClearCount < resultItem.CycleClearCount || (!resultItem.IsLimitClear))
                            {
                                resultItem.UserClearCount = clearInfo.CycleClearCount;
                            }
                            else
                            {
                                //任务已完成
                                resultItem.UserClearCount = resultItem.CycleClearCount;
                                resultItem.IsClear = 1;
                                //clearList.Add(resultItem);
                                //continue;
                            }
                        }
                        else
                        {
                            if ((!resultItem.IsLimitClear) || clearInfo.ClearCount < resultItem.ClearCount)
                            {
                                resultItem.UserClearCount = clearInfo.ClearCount;
                            }
                            else
                            {
                                //任务已完成
                                resultItem.UserClearCount = resultItem.ClearCount;
                                resultItem.IsClear = 1;
                                //clearList.Add(resultItem);
                                //continue;
                            }
                        }
                        //已完成就将对应完成条件加满
                        if (resultItem.IsClear == 1)
                        {
                            switch (item.QuestClearType)
                            {
                                case Enum.MemberQuest.MemberQuestClearType.ConsumeNum:
                                    resultItem.ConsumeNum = item.ConsumeNum;
                                    break;
                                case Enum.MemberQuest.MemberQuestClearType.ConsumeAmount:
                                    resultItem.Amount = item.Amount;
                                    break;
                                case Enum.MemberQuest.MemberQuestClearType.IMSActiveNum:
                                    resultItem.IMSActiveNum = item.IMSActiveNum;
                                    break;
                                default:
                                    break;
                            }
                        }
                        #endregion

                        //处理已领取奖励内容
                        if (resultItem.IsClear == 1 && resultItem.RewardNum == 0)
                        {
                            resultItem.RewardInfos = new List<MemberQuestClearRewardModel>();
                            clearList.Add(resultItem);
                            if (resultItem.IsUserSelectReward == true)
                            {
                                //var __rewards = await memberQuestClearRewardRepo.GetListAsync(o => o.MallID == clearInfo.MallID && o.UID == clearInfo.UID && o.QuestID == clearInfo.QuestID && o.Status == Mall.Enum.Status.Normal && o.IsSelect == true && o.IsNowCycle == true);
                                var __rewards = nowRewards.Where(o => o.QuestID == clearInfo.QuestID);
                                if (__rewards != null && __rewards.Count() > 0)
                                {
                                    foreach (var __reward in __rewards)
                                    {
                                        switch (__reward.RewardType)
                                        {
                                            case Enum.MemberQuest.MemberQuestRewardType.Bonus:
                                                resultItem.RewardInfos.Add(new MemberQuestClearRewardModel()
                                                {
                                                    IsSelect = __reward.IsSelect,
                                                    Type = Enum.MemberQuest.MemberQuestRewardType.Bonus,
                                                    Bonus = __reward.Bonus
                                                });
                                                break;
                                            case Enum.MemberQuest.MemberQuestRewardType.Coupon:
                                                var _coupons = new List<MemberQuestClearRewardCouponModel>();
                                                foreach (var _coupon in __reward.CouponList)
                                                {
                                                    if (_coupons.Exists(o => o.PutID == _coupon.PutID))
                                                    {
                                                        _coupons.Find(o => o.PutID == _coupon.PutID).Num++;
                                                    }
                                                    else
                                                    {
                                                        _coupons.Add(new MemberQuestClearRewardCouponModel()
                                                        {
                                                            PutID = _coupon.PutID,
                                                            Name = _coupon.Name,
                                                            Num = 1,
                                                        });
                                                    }
                                                }
                                                resultItem.RewardInfos.Add(new MemberQuestClearRewardModel()
                                                {
                                                    IsSelect = __reward.IsSelect,
                                                    Type = Enum.MemberQuest.MemberQuestRewardType.Coupon,
                                                    Coupons = _coupons,
                                                });
                                                break;
                                            case Enum.MemberQuest.MemberQuestRewardType.Game:
                                                resultItem.RewardInfos.Add(new MemberQuestClearRewardModel()
                                                {
                                                    IsSelect = __reward.IsSelect,
                                                    Type = Enum.MemberQuest.MemberQuestRewardType.Game,
                                                    Games = __reward.GameList.Select(o => new MemberQuestClearRewardGameModel()
                                                    {
                                                        Name = o.Name,
                                                        Count = o.Count,
                                                        StartTime = o.EnableTime,
                                                        EndTime = o.ExpiredTime,
                                                    }),
                                                });
                                                break;
                                        }
                                    }
                                }
                            }
                            continue;
                        }
                    }
                    resultItem.IsRewardInStock = item.IsRewardBonus || item.IsRewardGame || (item.IsRewardCoupon && item.CouponRuleList.Exists(o => o.RemainCount > 0));
                    result.Data.Add(resultItem);
                }
                result.Data.AddRange(clearList);
            }
            return result;
        }

        /// <summary>
        /// 获取奖励列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MemberQuestRewardListResponse> GetRewardList(MemberQuestRewardListRequest request)
        {
            //查询有效或展示状态的任务
            var questDic = await memberQuestConfigRepo.GetDicAsync(o => o.MallID == request.MallID && (o.Status == Mall.Enum.Status.Normal || (o.Status == Mall.Enum.Status.Freezed && o.IsShow == true)), pageSize: 1000);
            if (questDic != null)
            {
                var questIds = questDic.Keys.ToArray();
                var rewardList = await memberQuestClearRewardRepo.TupleList(o => o.MallID == request.MallID && o.UID == request.UID && questIds.Contains(o.QuestID), sort: o => o.ID, sortType: SortType.Descending, pageIndex: request.PageIndex, pageSize: request.PageSize);
                if (rewardList.Item1 != null && rewardList.Item1.Count > 0)
                {
                    var resList = new List<MemberQuestRewardListItemModel>();
                    rewardList.Item1.ForEach((o) =>
                    {
                        var questItem = questDic[o.QuestID];
                        var item = new MemberQuestRewardListItemModel
                        {
                            RewardId = o.ID,
                            QuestName = questItem.QuestName,
                            QuestType = questItem.QuestType,
                            QuestPrize = questItem.QuestPrize,
                            QuestClearType = questItem.QuestClearType,
                            RuleID = questItem.RuleID,
                            IsUserSelectReward = questItem.IsUserSelectReward,
                            IsRewarded = o.IsSelect,
                            FinalReceiveTime = o.FinalReceiveTime,
                            IsExpired = o.FinalReceiveTime.HasValue ? (o.FinalReceiveTime.Value < DateTime.Now) : false,
                            ClearTime = o.ClearTime,
                            RewardTime = o.RewardTime,
                        };
                        if (questItem.IsUserSelectReward)
                        {
                            item.RewardInfos = new List<MemberQuestClearRewardModel>();
                            if (questItem.IsRewardCoupon)
                            {
                                var rewardItem = new MemberQuestClearRewardModel()
                                {
                                    Name = "券",
                                    Type = Enum.MemberQuest.MemberQuestRewardType.Coupon,
                                };
                                rewardItem.Coupons = questItem.CouponRuleList.Select(c => new MemberQuestClearRewardCouponModel()
                                {
                                    IsInStock = c.RemainCount >= c.RewardCount,
                                    Name = c.Name,
                                    Num = c.RewardCount,
                                    PutID = c.PutID,
                                });
                                item.IsRewardInStock = item.IsRewardInStock || rewardItem.Coupons.All(c => c.IsInStock == true);
                                item.RewardInfos.Add(rewardItem);
                            }
                            if (questItem.IsRewardGame)
                            {
                                var rewardItem = new MemberQuestClearRewardModel()
                                {
                                    Name = "抽奖机会",
                                    Type = Enum.MemberQuest.MemberQuestRewardType.Game,
                                };
                                rewardItem.Games = questItem.RewardGameList.Select(g => new MemberQuestClearRewardGameModel
                                {
                                    ID = g.ID,
                                    Name = g.Name,
                                    StartTime = g.EStartTime,
                                    EndTime = g.EEndTime,
                                    Count = g.RewardCount,
                                });
                                item.IsRewardInStock = item.IsRewardInStock || questItem.RewardGameList.All(c => c.EEndTime > DateTime.Now);
                                item.RewardInfos.Add(rewardItem);
                            }
                            if (questItem.IsRewardBonus)
                            {
                                var rewardItem = new MemberQuestClearRewardModel()
                                {
                                    Name = "积分",
                                    Type = Enum.MemberQuest.MemberQuestRewardType.Bonus,
                                    Bonus = questItem.RewardBonus,
                                };
                                item.IsRewardInStock = item.IsRewardInStock || questItem.IsRewardBonus;
                                item.RewardInfos.Add(rewardItem);
                            }
                            if (o.IsSelect)
                            {
                                item.RewardInfos.Find(r => r.Type == o.RewardType).IsSelect = true;
                            }
                        }
                        resList.Add(item);
                    });
                    return new MemberQuestRewardListResponse()
                    {
                        Count = rewardList.Item2,
                        PageModel = new ContractModel.PageModel { PageIndex = request.PageIndex, PageSize = request.PageSize },
                        Data = resList,
                    };
                }
            }
            return new MemberQuestRewardListResponse() { Data = new List<MemberQuestRewardListItemModel>() };
        }

        /// <summary>
        /// 完成任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> QuestClear(MarketingTaskRequestModel request)
        {
            var result = new MQNoResultResponse();
            int clearNum = 0;
            if (request.UserID == 0)
            {
                //通过手机号获取UID
                var user = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile,
                });
                if (user.Code != 1)
                {
                    result.Code = user.Code;
                    result.Message = user.Message;
                    return result;
                }
                if (user.Data == null)
                {
                    result.Code = 0;
                    result.Message = "无此用户信息";
                    return result;
                }
                request.UserID = user.Data.ID;
            }

            var mallcardRes = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UserID,
                Mobile = request.Mobile,
            });
            if (mallcardRes.Code != 1)
            {
                result.Code = mallcardRes.Code;
                result.Message = mallcardRes.Message;
                return result;
            }
            if (mallcardRes.Data == null)
            {
                result.Code = 0;
                result.Message = "无此用户信息";
                return result;
            }

            var memberQuestConfig = await memberQuestConfigRepo.GetAsync(o => o.MallID == request.MallID && o.RuleID == request.PlanID && o.Status == Mall.Enum.Status.Normal);
            if (memberQuestConfig == null)
            {
                result.Code = 0;
                result.Message = "此规则ID的任务未启用";
                return result;
            }
            switch (memberQuestConfig.QuestType)
            {
                case Enum.MemberQuest.MemberQuestType.Cycle:
                case Enum.MemberQuest.MemberQuestType.Period:
                    //时间条件
                    if (memberQuestConfig.StartTime.HasValue && memberQuestConfig.EndTime.HasValue)
                    {
                        if (memberQuestConfig.StartTime > DateTime.Now || memberQuestConfig.EndTime < DateTime.Now)
                        {
                            result.Code = 0;
                            result.Message = "此任务不在可完成状态";
                            return result;
                        }
                    }
                    break;
            }

            if (memberQuestConfig.MallCardTypeIDs != null)
            {
                if (!(mallcardRes.Data.CardTypeID.HasValue && memberQuestConfig.MallCardTypeIDs.Contains(mallcardRes.Data.CardTypeID.Value)))
                {
                    result.Code = 0;
                    result.Message = "不满足完成任务的条件(会员等级)";
                    return result;
                }
            }

            var memberQuestHistory = await memberQuestHistoryRepo.GetAsync(request.MallID, request.UserID, memberQuestConfig.ID);
            if (memberQuestHistory == null)
            {
                memberQuestHistory = new MemberQuestHistory()
                {
                    ID = -1,
                    MallID = request.MallID,
                    UID = request.UserID,
                    RuleID = request.PlanID,
                    Mobile = request.Mobile,
                    QuestID = memberQuestConfig.ID,
                    QuestName = memberQuestConfig.QuestName,
                    QuestType = memberQuestConfig.QuestType,
                    QuestClearType = memberQuestConfig.QuestClearType,
                    //FirstClearTime = DateTime.Now,
                    LastIMSActiveTime = DateTime.Now,
                    ClearCount = 0
                };
            }
            //周期任务清零
            if (memberQuestConfig.QuestType == Enum.MemberQuest.MemberQuestType.Cycle)
            {
                bool _cycleClear = false;
                DateTime toDay = DateTime.Now.Date;
                DateTime lastTime = memberQuestHistory.LastIMSActiveTime;
                //基础清零条件-上次消费/触达时间小于今天
                switch (memberQuestConfig.QuestClearType)
                {
                    case Enum.MemberQuest.MemberQuestClearType.ConsumeNum:
                    case Enum.MemberQuest.MemberQuestClearType.ConsumeAmount:
                        _cycleClear = memberQuestHistory.LastConsumeTime < toDay;
                        lastTime = memberQuestHistory.LastConsumeTime;
                        break;
                    case Enum.MemberQuest.MemberQuestClearType.IMSActiveNum:
                        _cycleClear = memberQuestHistory.LastIMSActiveTime < toDay;
                        break;
                }
                if (_cycleClear == true)
                {
                    DateTime weekStart = toDay.AddDays(toDay.DayOfWeek == DayOfWeek.Sunday ? -6 : 1 - (int)toDay.DayOfWeek);
                    //周期任务清零条件细分
                    switch (memberQuestConfig.CycleType)
                    {
                        case Enum.MemberQuest.MemberQuestCycleType.Day:
                            _cycleClear = true;
                            break;
                        case Enum.MemberQuest.MemberQuestCycleType.Week:
                            if (weekStart > lastTime)
                            {
                                _cycleClear = true;
                            }
                            break;
                        case Enum.MemberQuest.MemberQuestCycleType.Month:
                            if (toDay.Month > lastTime.Month)
                            {
                                _cycleClear = true;
                            }
                            break;
                        case Enum.MemberQuest.MemberQuestCycleType.Year:
                            if (toDay.Year > lastTime.Year)
                            {
                                _cycleClear = true;
                            }
                            break;
                        default:
                            _cycleClear = false;
                            break;
                    }
                }
                if (_cycleClear == true)
                {
                    memberQuestHistory.CycleClearCount = 0;
                    memberQuestHistory.Amount = 0;
                    memberQuestHistory.ConsumeNum = 0;
                    memberQuestHistory.IMSActiveNum = 0;
                }
            }
            switch (memberQuestConfig.QuestClearType)
            {
                case Enum.MemberQuest.MemberQuestClearType.ConsumeNum:
                    #region 按消费信息 次数
                    if (request.Events == null)
                    {
                        result.Code = 0;
                        result.Message = "无消费信息";
                        return result;
                    }
                    memberQuestHistory.LastConsumeTime = DateTime.Now;
                    if (memberQuestConfig.ConsumeNum == 0)
                    {
                        memberQuestConfig.ConsumeNum = 1;
                    }
                    foreach (var consume in request.Events)
                    {
                        //消费次数累计
                        memberQuestHistory.ConsumeNum++;
                        memberQuestHistory.ConsumeNumTotal++;

                        //本次消费的理论完成次数
                        int _clearNum = memberQuestHistory.ConsumeNum / memberQuestConfig.ConsumeNum;
                        switch (memberQuestConfig.QuestType)
                        {
                            case Enum.MemberQuest.MemberQuestType.Cycle:
                                if (memberQuestHistory.CycleClearCount >= memberQuestConfig.CycleClearCount)
                                {
                                    _clearNum = memberQuestConfig.CycleClearCount - memberQuestHistory.CycleClearCount;
                                    memberQuestHistory.ConsumeNum = memberQuestConfig.ConsumeNum;
                                    result.Message = "任务已完成";
                                }
                                else
                                {
                                    memberQuestHistory.ConsumeNum = memberQuestHistory.ConsumeNum % memberQuestConfig.ConsumeNum;
                                }
                                memberQuestHistory.CycleClearCount += _clearNum;
                                break;
                            case Enum.MemberQuest.MemberQuestType.Forever:
                            case Enum.MemberQuest.MemberQuestType.Period:
                            default:
                                if (memberQuestConfig.IsLimitClear == true && memberQuestConfig.ClearCount <= (memberQuestHistory.ClearCount + _clearNum))
                                {
                                    _clearNum = memberQuestConfig.ClearCount - memberQuestHistory.ClearCount;
                                    //memberQuestHistory.Amount -= (memberQuestConfig.Amount * _clearNum);
                                    memberQuestHistory.ConsumeNum = memberQuestConfig.ConsumeNum;
                                }
                                else
                                {
                                    memberQuestHistory.ConsumeNum = memberQuestHistory.ConsumeNum % memberQuestConfig.ConsumeNum;
                                }
                                if (memberQuestHistory.ClearCount >= memberQuestConfig.ClearCount)
                                {
                                    result.Message = "任务已完成";
                                }
                                break;
                        }
                        memberQuestHistory.ClearCount += _clearNum;
                        clearNum += _clearNum;
                    }
                    #endregion
                    break;
                case Enum.MemberQuest.MemberQuestClearType.ConsumeAmount:
                    #region 按消费信息 金额
                    //if (memberQuestConfig.IsLimitClear == true && memberQuestHistory.ClearCount >= memberQuestConfig.ClearCount)
                    //{
                    //    result.Message = "任务已完成";
                    //    return result;
                    //}
                    if (request.Events == null)
                    {
                        result.Code = 0;
                        result.Message = "无消费信息";
                        return result;
                    }
                    memberQuestHistory.LastConsumeTime = DateTime.Now;
                    foreach (var consume in request.Events)
                    {
                        //消费金额累计
                        memberQuestHistory.AmountTotal += consume.ConsumeAmount;
                        memberQuestHistory.Amount += consume.ConsumeAmount;
                        //本次消费的理论完成次数
                        int _clearNum = (int)(memberQuestHistory.Amount / memberQuestConfig.Amount);

                        switch (memberQuestConfig.QuestType)
                        {
                            case Enum.MemberQuest.MemberQuestType.Cycle:
                                //如果消费金额超过周期达成上限，不超量计算
                                if (memberQuestConfig.CycleClearCount <= (memberQuestHistory.CycleClearCount + _clearNum))
                                {
                                    _clearNum = memberQuestConfig.CycleClearCount - memberQuestHistory.CycleClearCount;
                                    //memberQuestHistory.Amount -= (memberQuestConfig.Amount * _clearNum);
                                    memberQuestHistory.Amount = memberQuestConfig.Amount;
                                }
                                else
                                {
                                    memberQuestHistory.Amount = memberQuestHistory.Amount % memberQuestConfig.Amount;
                                }
                                memberQuestHistory.CycleClearCount += _clearNum;
                                memberQuestHistory.ClearCount += _clearNum;
                                if (memberQuestHistory.CycleClearCount >= memberQuestConfig.CycleClearCount)
                                {
                                    result.Message = "任务已完成";
                                }
                                break;
                            case Enum.MemberQuest.MemberQuestType.Forever:
                            case Enum.MemberQuest.MemberQuestType.Period:
                            default:
                                if (memberQuestConfig.IsLimitClear == true && memberQuestConfig.ClearCount <= (memberQuestHistory.ClearCount + _clearNum))
                                {
                                    _clearNum = memberQuestConfig.ClearCount - memberQuestHistory.ClearCount;
                                    //memberQuestHistory.Amount -= (memberQuestConfig.Amount * _clearNum);
                                    memberQuestHistory.Amount = memberQuestConfig.Amount;
                                }
                                else
                                {
                                    memberQuestHistory.Amount = memberQuestHistory.Amount % memberQuestConfig.Amount;
                                }
                                memberQuestHistory.ClearCount += _clearNum;
                                if (memberQuestHistory.ClearCount >= memberQuestConfig.ClearCount)
                                {
                                    result.Message = "任务已完成";
                                }
                                break;
                        }
                        clearNum += _clearNum;
                    }
                    #endregion
                    break;
                case Enum.MemberQuest.MemberQuestClearType.IMSActiveNum:
                default:
                    #region 按IMS触发次数
                    if (memberQuestConfig.IMSActiveNum == 0)
                    {
                        memberQuestConfig.IMSActiveNum = 1;
                    }
                    memberQuestHistory.LastIMSActiveTime = DateTime.Now;
                    memberQuestHistory.IMSActiveNum++;
                    memberQuestHistory.IMSActiveNumTotal++;
                    clearNum = memberQuestHistory.IMSActiveNum / memberQuestConfig.IMSActiveNum;

                    switch (memberQuestConfig.QuestType)
                    {
                        case Enum.MemberQuest.MemberQuestType.Cycle:
                            //如果超过周期达成上限，不超量计算
                            if (memberQuestConfig.CycleClearCount <= (memberQuestHistory.CycleClearCount + clearNum))
                            {
                                clearNum = memberQuestConfig.CycleClearCount - memberQuestHistory.CycleClearCount;
                                //memberQuestHistory.Amount -= (memberQuestConfig.Amount * _clearNum);
                                memberQuestHistory.IMSActiveNum = memberQuestConfig.IMSActiveNum;
                            }
                            else
                            {
                                memberQuestHistory.IMSActiveNum = memberQuestHistory.IMSActiveNum % memberQuestConfig.IMSActiveNum;
                            }
                            memberQuestHistory.CycleClearCount += clearNum;
                            memberQuestHistory.ClearCount += clearNum;
                            if (memberQuestHistory.CycleClearCount >= memberQuestConfig.CycleClearCount)
                            {
                                result.Message = "任务已完成";
                            }
                            break;
                        case Enum.MemberQuest.MemberQuestType.Forever:
                        case Enum.MemberQuest.MemberQuestType.Period:
                        default:
                            if (memberQuestConfig.IsLimitClear == true && memberQuestConfig.ClearCount <= (memberQuestHistory.ClearCount + clearNum))
                            {
                                clearNum = memberQuestConfig.ClearCount - memberQuestHistory.ClearCount;
                                //memberQuestHistory.Amount -= (memberQuestConfig.Amount * _clearNum);
                                memberQuestHistory.IMSActiveNum = memberQuestConfig.IMSActiveNum;
                            }
                            else
                            {
                                memberQuestHistory.IMSActiveNum = memberQuestHistory.IMSActiveNum % memberQuestConfig.IMSActiveNum;
                            }
                            memberQuestHistory.ClearCount += clearNum;
                            if (memberQuestHistory.ClearCount >= memberQuestConfig.ClearCount)
                            {
                                result.Message = "任务已完成";
                            }
                            break;
                    }

                    #endregion
                    break;
            }
            await memberQuestHistoryRepo.Save(memberQuestHistory, clearNum > 0);
            await AddClearReward(memberQuestConfig, memberQuestHistory, clearNum);
            return result;
        }

        /// <summary>
        /// 添加奖励记录
        /// </summary>
        /// <param name="questConfig"></param>
        /// <param name="questHistory"></param>
        /// <param name="clearNum"></param>
        /// <returns></returns>
        private static async Task AddClearReward(MemberQuestConfig questConfig, MemberQuestHistory questHistory, int clearNum)
        {
            //if (questConfig.IsUserSelectReward == true)
            //{
            DateTime now = DateTime.Now.Date;
            for (int i = 0; i < clearNum; i++)
            {
                var entity = new MemberQuestClearReward()
                {
                    MallID = questHistory.MallID,
                    QuestID = questHistory.QuestID,
                    UID = questHistory.UID,
                    IsSelect = !questConfig.IsUserSelectReward,
                    Status = Mall.Enum.Status.Normal,
                    IsNowCycle = true,
                    ClearTime = questHistory.LastClearTime,
                };
                if (questConfig.IsUserSelectReward)
                {
                    switch (questConfig.QuestType)
                    {
                        case Enum.MemberQuest.MemberQuestType.Cycle:
                            switch (questConfig.CycleType)
                            {
                                case Enum.MemberQuest.MemberQuestCycleType.Day:
                                    entity.FinalReceiveTime = now.AddDays(1).AddMilliseconds(-1);
                                    break;
                                case Enum.MemberQuest.MemberQuestCycleType.Week:
                                    entity.FinalReceiveTime = now.AddDays(((7 - (int)now.DayOfWeek) % 7) + 1).AddSeconds(-1);
                                    break;
                                case Enum.MemberQuest.MemberQuestCycleType.Month:
                                    entity.FinalReceiveTime = new DateTime(now.Year, now.Month, 1).AddMonths(1).AddMilliseconds(-1);
                                    break;
                                case Enum.MemberQuest.MemberQuestCycleType.Year:
                                    entity.FinalReceiveTime = new DateTime(now.Year, 1, 1).AddYears(1).AddMilliseconds(-1);
                                    break;
                            }
                            break;
                        case Enum.MemberQuest.MemberQuestType.Period:
                            entity.FinalReceiveTime = questConfig.EndTime;
                            break;
                    }
                }
                entity.CreateTime = DateTime.Now;
                await memberQuestClearRewardRepo.InsertAsync(entity);
            }
            //}
        }


        /// <summary>
        /// 领取奖励
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MemberQuestReceiveClearRewardResponse> ReceiveClearReward(MemberQuestReceiveClearRewardRequest request)
        {
            var result = new MemberQuestReceiveClearRewardResponse();
            var rewardRecord = await memberQuestClearRewardRepo.GetAsync(o => o.MallID == request.MallID && o.UID == request.UID && o.ID == request.RewardID);
            if (rewardRecord == null)
            {
                result.Code = 0;
                result.Message = "无待领取奖励";
                return result;
            }
            if (rewardRecord.IsSelect == true)
            {
                result.Code = 0;
                result.Message = "奖励已领取";
                return result;
            }
            var questConfig = await memberQuestConfigRepo.GetAsync(o => o.MallID == request.MallID && o.ID == rewardRecord.QuestID && o.Status == Mall.Enum.Status.Normal);
            if (questConfig == null)
            {
                result.Code = 0;
                result.Message = "无相关任务";
                return result;
            }
            rewardRecord.RewardType = request.RewardType;
            switch (request.RewardType)
            {
                case Enum.MemberQuest.MemberQuestRewardType.Bonus:
                    result.Message = await RewardBonus(rewardRecord, questConfig);
                    break;
                case Enum.MemberQuest.MemberQuestRewardType.Coupon:
                    result.Message = await RewardCoupon(rewardRecord, questConfig);
                    break;
                case Enum.MemberQuest.MemberQuestRewardType.Game:
                    result.Message = await RewardGames(rewardRecord, questConfig);
                    break;
                default:
                    result.Code = 0;
                    result.Message = "无此奖励内容";
                    break;
            }
            rewardRecord.RewardTime = DateTime.Now;
            await memberQuestClearRewardRepo.UpdateOneAsync(o => o.ID == rewardRecord.ID, rewardRecord);
            if (!string.IsNullOrEmpty(result.Message))
            {
                result.Code = 0;
            }
            return result;
        }


        #region 奖励发放

        /// <summary>
        /// 送积分
        /// </summary>
        /// <param name="rewardRecord"></param>
        /// <param name="bonus"></param>
        /// <returns></returns>
        public static async Task<string> RewardBonus(MemberQuestClearReward rewardRecord, MemberQuestConfig questConfig)
        {
            string result = "";
            var modifyRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest
            {
                Bonus = questConfig.RewardBonus,
                BonusAction = ClientUser.Enum.BonusAction.TaskReward,
                Reason = "任务奖励",
                BonusTime = DateTime.Now,
                CreatorID = rewardRecord.UID,
                MallID = rewardRecord.MallID,
                UserID = rewardRecord.UID,
                RefID = $"{rewardRecord.ID}"
            });
            if (modifyRes.Code == 1)
            {
                rewardRecord.IsSelect = true;
                rewardRecord.Bonus = questConfig.RewardBonus;
            }
            else
            {
                result = modifyRes.Message;
            }
            return result;
        }

        public static async Task<string> RewardCoupon(MemberQuestClearReward rewardRecord, MemberQuestConfig questConfig)
        {
            List<string> result = new List<string>();
            List<RewardedCoupon> rewardedCouponList = null;
            foreach (var couponRule in questConfig.CouponRuleList)
            {
                var ruleIndex = questConfig.CouponRuleList.IndexOf(couponRule);

                var userCouponList = new List<SendCoupon_UserInfo>();
                for (int i = 0; i < couponRule.RewardCount; i++)
                {
                    userCouponList.Add(new SendCoupon_UserInfo
                    {
                        PICMID = couponRule.PutID,
                        UserID = rewardRecord.UID,
                        TraceID = $"{rewardRecord.QuestID}-{rewardRecord.ID}--{ruleIndex}-{i}",
                        BussinessID = rewardRecord.ID.ToString()
                    });
                }
                var sendRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new SendCouponParam
                {
                    MallID = rewardRecord.MallID,
                    ReceiveState = CouponCenter.Enum.ReceiveState.Receive,
                    ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.ClientUser,
                    IsAllSuccess = true,
                    ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.WiXin,
                    UserList = userCouponList
                });
                if (sendRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    rewardRecord.IsSelect = true;
                    rewardedCouponList = sendRes.Data.Select(e => new RewardedCoupon
                    {
                        Name = couponRule.Name,
                        PutID = couponRule.PutID,
                        RuleID = couponRule.RuleID,
                        ID = e.CVIID,
                        VCode = e.VCode,
                        EnableTime = e.EnableTime,
                        ExpiredTime = e.OverdueTime
                    }).ToList();

                    // 减库存
                    await memberQuestConfigRepo.FindOneAndUpdateAsync(e => e.ID == questConfig.ID, MemberQuestConfigRepo.Update.Inc(e => e.CouponRuleList[ruleIndex].RemainCount, -couponRule.RewardCount));
                }
                else
                {
                    result.Add(sendRes.Message);
                }
            }
            rewardRecord.CouponList = rewardedCouponList;
            return string.Join(",", result);
        }

        public static async Task<string> RewardGames(MemberQuestClearReward rewardRecord, MemberQuestConfig questConfig)
        {
            List<string> result = new List<string>();
            var rewardedGameList = new List<RewardedGame>();
            foreach (var game in questConfig.RewardGameList)
            {
                var rewardedGame = new RewardedGame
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
                    MallID = rewardRecord.MallID,
                    UserID = rewardRecord.UID
                });
                if (lotteryRes.Code == Lottery.Enum.Code.Success)
                {
                    rewardRecord.IsSelect = true;
                    rewardedGameList.Add(rewardedGame);
                }
                else
                {
                    result.Add(lotteryRes.Message);
                }
            }
            rewardRecord.GameList = rewardedGameList;
            return string.Join(",", result);
        }

        #endregion


        public static async Task ClearHistoryDataJob()
        {

            DateTime toDay = DateTime.Now.Date;
            //获取所有的有效周期任务信息
            var allQuestConfigs = await memberQuestConfigRepo.GetListAsync(o => o.Status == Mall.Enum.Status.Normal && o.QuestType == Enum.MemberQuest.MemberQuestType.Cycle);

            DateTime weekStart = toDay.AddDays(toDay.DayOfWeek == DayOfWeek.Sunday ? -6 : 1 - (int)toDay.DayOfWeek);
            DateTime monthStart = new DateTime(toDay.Year, toDay.Month, 1);
            DateTime yearStart = new DateTime(toDay.Year, 1, 1);


            List<long> cycleClearIds = new List<long>();
            //foreach (var quest in allQuestConfigs)
            //{
            //    switch (quest.QuestType)
            //    {
            //        case Enum.MemberQuest.MemberQuestType.Cycle:
            //            switch (quest.CycleType)
            //            {
            //                case Enum.MemberQuest.MemberQuestCycleType.Day:
            //                    cycleClearIds.Add(quest.ID);
            //                    break;
            //                case Enum.MemberQuest.MemberQuestCycleType.Week:
            //                    if (toDay.DayOfWeek == DayOfWeek.Monday)
            //                    {
            //                        cycleClearIds.Add(quest.ID);
            //                    }
            //                    break;
            //                case Enum.MemberQuest.MemberQuestCycleType.Month:
            //                    if (toDay.Day == 1)
            //                    {
            //                        cycleClearIds.Add(quest.ID);
            //                    }
            //                    break;
            //                case Enum.MemberQuest.MemberQuestCycleType.Year:
            //                    if (toDay.DayOfYear == 1)
            //                    {
            //                        cycleClearIds.Add(quest.ID);
            //                    }
            //                    break;
            //            }
            //            break;
            //    }
            //}
            if (allQuestConfigs != null && allQuestConfigs.Count > 0)
            {
                //周期任务完成数及金额清零

                //年
                cycleClearIds = allQuestConfigs.Where(o => o.QuestType == Enum.MemberQuest.MemberQuestType.Cycle && o.CycleType == Enum.MemberQuest.MemberQuestCycleType.Year).Select(o => o.ID).ToList();
                await ClearQuestClearHistoryByDate(cycleClearIds, yearStart);
                cycleClearIds.Clear();
                //月
                cycleClearIds = allQuestConfigs.Where(o => o.QuestType == Enum.MemberQuest.MemberQuestType.Cycle && o.CycleType == Enum.MemberQuest.MemberQuestCycleType.Month).Select(o => o.ID).ToList();
                await ClearQuestClearHistoryByDate(cycleClearIds, monthStart);
                cycleClearIds.Clear();
                //周
                cycleClearIds = allQuestConfigs.Where(o => o.QuestType == Enum.MemberQuest.MemberQuestType.Cycle && o.CycleType == Enum.MemberQuest.MemberQuestCycleType.Week).Select(o => o.ID).ToList();
                await ClearQuestClearHistoryByDate(cycleClearIds, weekStart);
                cycleClearIds.Clear();
                //日
                cycleClearIds = allQuestConfigs.Where(o => o.QuestType == Enum.MemberQuest.MemberQuestType.Cycle && o.CycleType == Enum.MemberQuest.MemberQuestCycleType.Day).Select(o => o.ID).ToList();
                await ClearQuestClearHistoryByDate(cycleClearIds, toDay);



                //await questHistoryRepository.UpdateManyAsync(o => cycleClearIds.Contains(o.QuestID) && o.QuestClearType == Enum.MemberQuest.MemberQuestClearType.Num && o.LastClearTime < now, update: MemberQuestHistoryRepository.Update.Set(o => o.CycleClearCount, 0));
                //await questHistoryRepository.UpdateManyAsync(o => cycleClearIds.Contains(o.QuestID) && o.QuestClearType == Enum.MemberQuest.MemberQuestClearType.Amount && o.LastConsumeTime < now, update: MemberQuestHistoryRepository.Update.Set(o => o.CycleClearCount, 0).Set(o => o.Amount, 0));
                //await questHistoryRepository.UpdateManyAsync(o => cycleClearIds.Contains(o.QuestID) && o.QuestClearType == Enum.MemberQuest.MemberQuestClearType.IMSActiveNum && o.LastClearTime < toDay, update: MemberQuestHistoryRepository.Update
                //    .Set(o => o.CycleClearCount, 0)
                //    .Set(o => o.IMSActiveNum, 0));
                //await questHistoryRepository.UpdateManyAsync(o => cycleClearIds.Contains(o.QuestID) && o.QuestClearType == Enum.MemberQuest.MemberQuestClearType.ConsumeAmount && o.LastConsumeTime < toDay, update: MemberQuestHistoryRepository.Update
                //    .Set(o => o.CycleClearCount, 0)
                //    .Set(o => o.Amount, 0));
                //await questHistoryRepository.UpdateManyAsync(o => cycleClearIds.Contains(o.QuestID) && o.QuestClearType == Enum.MemberQuest.MemberQuestClearType.ConsumeNum && o.LastConsumeTime < toDay, update: MemberQuestHistoryRepository.Update
                //    .Set(o => o.CycleClearCount, 0)
                //    .Set(o => o.ConsumeNum, 0));
            }

            //历史奖励状态变更
            await memberQuestClearRewardRepo.UpdateManyAsync(o => o.IsNowCycle == true && o.FinalReceiveTime < toDay, MemberQuestClearRewardRepo.Update.Set(o => o.IsNowCycle, false));

            //自动禁用过期的任务
            await memberQuestConfigRepo.UpdateManyAsync(o => o.Status == Mall.Enum.Status.Normal && o.QuestType == Enum.MemberQuest.MemberQuestType.Period && o.EndTime < toDay, update: MemberQuestConfigRepo.Update.Set(o => o.Status, Mall.Enum.Status.Freezed));
            await memberQuestConfigRepo.UpdateManyAsync(o => o.Status == Mall.Enum.Status.Normal && o.QuestType == Enum.MemberQuest.MemberQuestType.Cycle && o.EndTime.HasValue && o.EndTime < toDay, update: MemberQuestConfigRepo.Update.Set(o => o.Status, Mall.Enum.Status.Freezed));
        }

        /// <summary>
        /// 清理任务
        /// </summary>
        /// <param name="cycleClearIds"></param>
        /// <param name="targetDate"></param>
        /// <returns></returns>
        private static async Task ClearQuestClearHistoryByDate(List<long> cycleClearIds, DateTime targetDate)
        {
            await memberQuestHistoryRepo.ClearQuestClearHistoryByDate(cycleClearIds, targetDate);
        }
    }
}
