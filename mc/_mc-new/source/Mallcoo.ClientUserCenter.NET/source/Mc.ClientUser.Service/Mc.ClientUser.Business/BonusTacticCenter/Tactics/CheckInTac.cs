using Mc.ClientUser.Code;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.Util;
using Mc.CouponCenter.Enum;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mallcoo.Fun.Service.ContractModel;
using Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param;
using RewardPlan = Mc.ClientUser.Entity.RewardPlan;
using MallCoo.Framework.MongoDB;

namespace Mc.ClientUser.Business.BonusTacticCenter.Tactics
{
    /// <summary>
    /// 签到奖励
    /// </summary>
    public class CheckInTac : BonusTacticSuper
    {
        #region 仓储
        private static CheckinActivityStatisticsRepo checkinActivityStatisticsRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CheckinActivityStatisticsRepo>();
            }
        }

        private static CheckinActivityRepo checkinActivityRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CheckinActivityRepo>();
            }
        }

        private static BonusHistoryUserRepo bonushistoryuserrep
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }

        private static CheckinRepo checkinRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CheckinRepo>();
            }
        }

        private static CheckinRewardRepo checkinRewardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CheckinRewardRepo>();
            }
        }

        private static UserCouponRepo userCouponRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserCouponRepo>();
            }
        }

        private static string lottery_Service = System.Configuration.ConfigurationManager.AppSettings["lottery_Service"];
        #endregion

        public override async Task<Service.ContractModel.BonusPostResponse> Handling(long mallID, long shopID, long userID, Enum.BonusAction bac, string refid, string r, double? bonus, double? cost, string tradeSerialNo, DateTime? BonusTime, long creatorID, string Creator, bool isOnlyCkeck = false, string shopCode = "", string deviceID = "", int channelID = 0, string channelName = ""
             , string remark1 = ""
            , string remark2 = ""
            , string remark3 = ""
            , string remark4 = ""
            , string other = ""
            , string appchannelID = ""
            , string appchannelName = ""
             , Mc.ClientUser.Enum.PayType paytype = 0, int BusinessSourceID = 0,
            string BusinessSourceData = ""
            , double totalAmount = 0
            , double promotionAmount = 0
            , List<ConsumePromotion> consumePromotionList = null
            , List<ConsumePay> consumePayList = null
            , List<ConsumeSku> consumeSkuList = null
            , bool isBatch = false
            , bool isAsynchronous = false
            , string rollBackRefID = ""
            , List<string> consumePhotoList = null
            , string tradeNo = ""
            , DateTime? bonusClearTime = null
            , DateTime? submitTime = null
            , string kfDesc = ""
            , Currency? currency = null
            , double currencyAmount = 0
            , decimal exchangeRate = 1
            , List<ExchangeRateItem> exchangeRateItems = null)
        {
            BonusPostResponse res = new BonusPostResponse();

            //获取当前的签到匹配到的活动规则
            var now = DateTime.Now;
            var checkactlist = await checkinActivityRepo.GetListAsync(filterExp: t => t.MallID == mallID && t.EffectTime <= now && t.EffectEndTime >= now && t.IsOpenCheckin && t.CheckInActivityStatus == CheckInActivityStatus.Normal, sortExp: t => t.EffectTime, sortType: SortType.Descending);
            if (checkactlist == null || checkactlist.Count() == 0)
            {
                res.Code = CheckInCodeEnum.CheckTimeError.GetValue();
                res.Message = CheckInCodeEnum.CheckTimeError.GetDesc();
                return res;
            }

            var checkact = checkactlist.FirstOrDefault();

            var checkactstat = await checkinActivityStatisticsRepo.GetAsync(t => t.UID == userID && t.MallID == mallID);
            if (checkactstat == null)
            {
                checkactstat = new CheckinActivityStatistics();
            }

            // 重新计算奖励天数
            checkactstat.CheckinDays = RecalculateCheckinDays(now, checkact, checkactstat);

            // 生成奖励计划字典信息
            var rewardPlanDict = GenerateRewardPlanDict(checkactlist);

            //积分条件判断
            if (rewardPlanDict.Count() > 0)
            {
                //签到奖励登记
                var checkinReward = new CheckinReward();
                checkinReward.MallID = mallID;
                //checkinReward.MallName = checkactstat.MallName;
                checkinReward.UID = userID;
                //checkinReward.ActivityID = checkact.ID;
                //checkinReward.ActivityName = checkact.Name;
                checkinReward.Status = Status.Normal;

                long ckeckinID;
                long.TryParse(refid, out ckeckinID);
                checkinReward.CheckInID = ckeckinID;

                //判断是否使用每日奖励

                Mc.ClientUser.Entity.RewardPlan reward = null;

                if (rewardPlanDict.Keys.Contains(checkactstat.CheckinDays))
                {
                    reward = rewardPlanDict[checkactstat.CheckinDays];
                }
                //else if (rewardPlanDic.Keys.Contains(1))
                //{
                //    reward = rewardPlanDic[1];
                //}
                if (reward == null)
                {
                    res.Code = Code.CheckInCodeEnum.CheckinRewardPlanIsNull.GetValue();
                    res.Message = Code.CheckInCodeEnum.CheckinRewardPlanIsNull.GetDesc();
                    return res;
                }
                checkinReward.RewardPlanID = reward.ID;
                //每日上限判断，个人上限判断，签到后台配置应该都配置为不设置上限，顾暂未做该判断
                if (reward.RewardType == RewardType.Bonus && reward.Points.HasValue)
                {
                    res.Data.GetBonus = reward.Points.Value;
                    res.Data.RewardType = RewardType.Bonus;
                    checkinReward.Points = reward.Points.Value;
                    checkinReward.RewardType = RewardType.Bonus;
                    if (!reward.Points.HasValue)
                    {
                        res.Code = BonusCodeEnum.BonusValueError.GetValue();
                        res.Message = BonusCodeEnum.BonusValueError.GetDesc();
                        return res;
                    }

                    //判断积分上限
                    var historylimit = await BasicTac.BonusHistoryLimitCheck(mallID, userID, bac, reward.Points.Value, BonusTime.Value, shopID);
                    if (!historylimit)
                    {
                        res.Code = BonusCodeEnum.AboveLimit.GetValue();
                        res.Message = BonusCodeEnum.AboveLimit.GetDesc();
                        //return res;
                        checkinReward.GiveStatus = 2;
                        checkinReward.GiveFailMsg = BonusCodeEnum.AboveLimit.GetDesc();
                    }
                    else
                    {
                        //更改积分
                        var userhelper = await ThirdPartContext.GetUserHelper(mallID);
                        var result = await userhelper.UpdateBonus(mallID, userID, reward.Points.Value, "", bac, bac.GetDesc(), refid, other: other, isAsynchronous: isAsynchronous, creatorID: creatorID, creator: Creator);

                        if (result.DStatus == 1 || result.DStatus == 11 || result.DStatus==12)
                        {
                            //会员积分历史
                            var model = new BonusHistoryUser();
                            model.MallID = mallID;

                            model.UserID = userID;
                            model.RefID = refid;
                            model.BonusAction = bac;
                            model.ActionName = bac.GetDesc();
                            model.Bonus = reward.Points.Value;
                            model.UsableBonus = result.MallCard.Bonus;
                            model.RealBonus = reward.Points.Value;
                            model.DesiredBonus = reward.Points.Value;
                            //model.Desc = checkact.Desc;
                            model.MallCardID = result.MallCard.ID;
                            model.CardNo = result.MallCard.CardNo;
                            model.OpenCardNo = result.MallCard.RefID;
                            model.Mobile = result.MallCard.Mobile;
                            model.BonusTime = BonusTime.HasValue ? BonusTime.Value : DateTime.Now;
                            model.UpdateTime = DateTime.Now;
                            model.CreatorID = creatorID;
                            model.Creator = Creator;
                            model.UpdatorID = creatorID;
                            model.Updator = Creator;
                            model.CalculateTime = BonusTime.HasValue ? BonusTime.Value : model.UpdateTime;
                            model.AppchannelID = appchannelID;
                            model.AppchannelName = appchannelName;

                            model.BusinessSourceID = BusinessSourceID;
                            model.BusinessSourceData = BusinessSourceData;

                            model.Remark1 = remark1;
                            model.Remark2 = remark2;
                            model.Remark3 = remark3;
                            model.Remark4 = remark4;
                            model.Other = other;
                            model.CardTypeID = result.CardTypeID;
                            //接口返回11（风控中心待审核）
                            if (result.DStatus == 11)
                            {
                                model.AuditStatus = BonusVerifyStatus.WaitVerify;
                                result.DStatus = 1;
                                result.Message = "";
                            }
                            //接口返回12（异步积分处理中）
                            if (result.DStatus == 12)
                            {
                                model.BonusAsyncStatus = BonusAsyncStatus.Wait;
                                result.DStatus = 1;
                                result.Message = "";
                            }
                            await bonushistoryuserrep.InsertAsync(model);
                            res.Data.GetBonus = reward.Points.Value;
                            res.Data.RewardType = RewardType.Bonus;
                            res.Data.Bonus = result.MallCard.Bonus;
                            res.Data.TotalBonus = result.MallCard.TotalBonus;
                            res.Data.Desc = "积分10分钟以内发放";
                            res.Data.CardTypeID = result.CardTypeID;

                            //积分上限历史
                            await BasicTac.UpdateBonusHistoryLimit(mallID, userID, bac, reward.Points.Value, BonusTime.Value, shopID);
                        }
                        else
                        {
                            checkinReward.GiveStatus = 2;
                            checkinReward.GiveFailMsg = result.Message;
                            res.Code = result.DStatus;
                            res.Message = result.Message;
                        }
                    }
                    await checkinRewardRepo.InsertAsync(checkinReward);

                }
                else if (reward.RewardType == RewardType.CardVoucher)
                {
                    checkinReward.CardVoucherID = reward.CardVoucherID;
                    checkinReward.RewardType = RewardType.CardVoucher;
                    await checkinRewardRepo.InsertAsync(checkinReward);

                    var inID = await userCouponRepo.CreateIncIDAsync();
                    //用户发放券
                    UserCoupon usercoupon = new UserCoupon()
                    {
                        BusinessType = 1,
                        CouponIsGet = false,
                        CouponRuleID = reward.CardVoucherID,
                        LaunchID = reward.RefID,
                        UserID = userID,
                        MallID = mallID,
                        TranID = "checkin" + inID,
                        ID = inID,
                        RefID = checkinReward.ID.ToString()
                    };
                    await userCouponRepo.InsertAsync(usercoupon);

                    res.Data.PutInID = reward.RefID;
                    res.Data.TranID = usercoupon.TranID;
                    res.Data.CouponRuleID = reward.CardVoucherID;
                    res.Data.RewardType = RewardType.CardVoucher;
                    res.Data.CouponRewardTitle = reward.CouponRewardTitle;

                    CardVoucherType cardvouchertype = (CardVoucherType)reward.CardVoucherTypeID;
                    res.Data.Desc = "恭喜您获得" + cardvouchertype.GetDesc();
                }
                else if (reward != null && reward.RewardType == RewardType.Lottery)
                {
                    //投放抽奖机会
                    //Dictionary<string, string> urlParameters = new Dictionary<string, string>();
                    //urlParameters.Add("mallID", mallID.ToString());
                    //urlParameters.Add("biid", reward.LotteryID.ToString());
                    //urlParameters.Add("userID", userID.ToString());
                    //urlParameters.Add("count", reward.LotteryCount.ToString());

                    //Raven.Rpc.HttpProtocol.RpcHttpClient rpcclient = new Raven.Rpc.HttpProtocol.RpcHttpClient(lottery_Service);
                    //var result = await rpcclient.PostAsync<LotteryResult<int>>(url: "Lottery/AddUserChance", data: new Dictionary<string, string>(), urlParameters: urlParameters);
                    //if (result.code != 1)
                    //{
                    //    res.Code = CodeEnum.Fail.GetValue();
                    //    res.Message = result.msg + "(" + result.code + ")";
                    //    return res;
                    //}
                    try
                    {
                        if (reward.LotteryVersion == 2)
                        {
                            // 增加新版抽奖机会发放
                            var param = BuildUserAddChanceParam(mallID, userID, checkact?.ID.ToString(), checkact?.Name, reward);
                            var result = await Mallcoo.Fun.Service.Client.APIClient.GetInstance.SendUserChance(param);
                            if (result.Code != CodeEnum.Success.GetValue())
                            {
                                res.Code = CodeEnum.Fail.GetValue();
                                res.Message = result.Message + "(" + result.Code + ")";
                                checkinReward.GiveStatus = 2;
                                checkinReward.GiveFailMsg = res.Message;
                            }
                        }
                        else
                        {
                            // 旧版抽奖机会
                            var param = new Lottery.ContractModel.DTO.AddUserChanceParam()
                            {
                                MallID = mallID,
                                UserID = userID,
                                BiID = reward.LotteryID,
                                Count = reward.LotteryCount,
                                ChanceType = Lottery.Enum.ChanceType.SignIn
                            };
                            var result = await Mc.Lottery.Service.Client.APIClient.GetInstance.AddUserChance(param);
                            if (result.Code != Lottery.Enum.Code.Success)
                            {
                                res.Code = CodeEnum.Fail.GetValue();
                                res.Message = result.Message + "(" + result.Code + ")";
                                //return res;
                                checkinReward.GiveStatus = 2;
                                checkinReward.GiveFailMsg = res.Message;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        res.Code = CodeEnum.Fail.GetValue();
                        res.Message = ex.Message;
                        //return res;
                        checkinReward.GiveStatus = 2;
                        checkinReward.GiveFailMsg = res.Message;
                    }

                    //查询抽奖详情
                    //Dictionary<string, string> urlParameters1 = new Dictionary<string, string>();
                    //urlParameters1.Add("mallID", mallID.ToString());
                    //urlParameters1.Add("biid", reward.LotteryID.ToString());
                    //var result1 = await rpcclient.PostAsync<LotteryResult<LotteryInfoResult>>(url: "Lottery/GetLotteryInfo", data: new Dictionary<string, string>(), urlParameters: urlParameters1);
                    //if (result1.code != 1)
                    //{
                    //    res.Code = CodeEnum.Fail.GetValue();
                    //    res.Message = result.msg + "(" + result.code + ")";
                    //    return res;
                    //}
                    checkinReward.LotteryID = reward.LotteryID;
                    checkinReward.LotteryCount = reward.LotteryCount;
                    checkinReward.RewardType = RewardType.Lottery;
                    checkinReward.LotteryName = reward.LotteryName;
                    checkinReward.LotteryVersion = reward.LotteryVersion;
                    checkinReward.LotteryUrl = reward.LotteryUrl;
                    checkinReward.LotteryTimeBegin = reward.LotteryTimeBegin;
                    checkinReward.LotteryTimeEnd = reward.LotteryTimeEnd;
                    await checkinRewardRepo.InsertAsync(checkinReward);

                    res.Data.LotteryUrl = reward.LotteryUrl;
                    res.Data.LotteryVersion = reward.LotteryVersion;
                    res.Data.LotteryRewardTitle = reward.LotteryName;
                    res.Data.LotteryCount = reward.LotteryCount;
                    res.Data.LotteryID = reward.LotteryID;
                    res.Data.RewardType = RewardType.Lottery;
                    res.Data.Desc = "恭喜您获得" + reward.LotteryCount + "次抽奖机会";
                }

            }
            return res;
        }

        /// <summary>
        /// 构建发送抽奖机会请求参数
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="userId">用户ID</param>
        /// <param name="channelBusinessId"></param>
        /// <param name="channelBusinessName"></param>
        /// <param name="reward"></param>
        /// <returns></returns>
        public static UserAddChanceParam BuildUserAddChanceParam(long mallId, long userId, string channelBusinessId, string channelBusinessName, RewardPlan reward)
        {
            return new UserAddChanceParam()
            {
                TracID = Guid.NewGuid().ToString("N"),
                MallID = mallId,
                ChannelNo = 30, // 签到
                ChannelBusinessID = channelBusinessId ?? string.Empty,
                ChannelBusinessName = string.IsNullOrWhiteSpace(channelBusinessName) ? "签到" : channelBusinessName,
                SendUserChances = new List<SendUserChance>()
                {
                    new SendUserChance()
                    {
                        UserID = userId,
                        SendUserChanceItems = new List<SendUserChanceItem>()
                        {
                            new SendUserChanceItem()
                            {
                                Count = reward.LotteryCount,
                                LotteryID = reward.LotteryID,
                                LotteryType = reward.CardVoucherTypeID
                            }
                        }
                    }
                }
            };
        }

        /// <summary>
        /// 生成奖励计划字典（Key为对应奖励的天数，Value为奖励计划详情）
        /// </summary>
        /// <param name="checkinActivityList">签到活动列表（理论上只有一个签到规则）</param>
        /// <returns></returns>
        private static Dictionary<int, Entity.RewardPlan> GenerateRewardPlanDict(List<CheckinActivity> checkinActivityList)
        {
            var rewardPlanDict = new Dictionary<int, Mc.ClientUser.Entity.RewardPlan>();
            foreach (var act in checkinActivityList)
            {
                if (act.RewardPlanList == null || act.RewardPlanList.Count <= 0)
                {
                    continue;
                }
                foreach (var rp in act.RewardPlanList)
                {
                    // 区分是累计签到奖励还是连续签到奖励
                    if (act.CheckinRewardRuleType == CheckinRewardRuleType.Cumulative)
                    {
                        if (!rewardPlanDict.Keys.Contains(rp.EndDay))
                        {
                            rewardPlanDict.Add(rp.EndDay, rp);
                        }
                    }
                    else
                    {
                        if (rp.EndDay - rp.StartDay > 0)
                        {
                            for (int i = rp.StartDay; i <= rp.EndDay; i++)
                            {
                                if (!rewardPlanDict.Keys.Contains(i))
                                {
                                    rewardPlanDict.Add(i, rp);
                                }
                            }
                        }
                        else if (rp.EndDay - rp.StartDay == 0)
                        {
                            if (!rewardPlanDict.Keys.Contains(rp.StartDay))
                            {
                                rewardPlanDict.Add(rp.StartDay, rp);
                            }
                        }
                    }
                }
            }

            return rewardPlanDict;
        }

        /// <summary>
        /// 重新计算签到天数（累计天数、连续天数）
        /// </summary>
        /// <param name="now"></param>
        /// <param name="checkinActivity">签到活动详情</param>
        /// <param name="checkinActivityStatistics">用户签到活动统计记录</param>
        /// <returns></returns>
        public static int RecalculateCheckinDays(DateTime now, CheckinActivity checkinActivity, CheckinActivityStatistics checkinActivityStatistics)
        {
            var checkinDays = checkinActivityStatistics.CheckinDays;
            if (checkinActivity.CheckinRewardRuleType == CheckinRewardRuleType.Continuity && now.Date.AddDays(-1) > checkinActivityStatistics.LastUpdateTime.Date)
            {
                checkinDays = 1; // 连续签到中，中断后会重新计算签到
            }
            else if (checkinActivity.CheckinRewardRuleType == CheckinRewardRuleType.Cumulative && checkinActivity.EffectTime.Date > checkinActivityStatistics.LastUpdateTime.Date)
            {
                // 注：累计签到，在活动有效期内的签到累加（不需要连续的签到）
                checkinDays = 1; // 累计签到的上次签到时间小于签到规则生效日期，则重新计算
            }
            else
            {
                var maxEndDay = checkinActivity.RewardPlanList!= null && checkinActivity.RewardPlanList.Any() ? checkinActivity.RewardPlanList.Max(x => x.EndDay) : 0;
                if (checkinActivity.IsOpenLoop && checkinActivityStatistics.CheckinDays >= maxEndDay)
                {
                    checkinDays = 1; // 开启循环签到，并且连续或累计签到已大于最大的奖励计划天数时，重新计算
                }
                else if (checkinActivity.EffectTime.Date == now.Date)
                {
                    checkinDays = 1; // 签到生效起始日期重新计算
                }
                else
                {
                    checkinDays++;
                }
            }
            return checkinDays;
        }

        public class LotteryResult<Data>
        {
            public int code { get; set; }
            public string msg { get; set; }
            public Data data { get; set; }
        }
        public class LotteryInfoResult
        {
            public DateTime DisplayTimeBegin { get; set; }
            public DateTime DisplayTimeEnd { get; set; }
            public string Name { get; set; }
        }
    }
}
