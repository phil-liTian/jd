using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.Entity.YDYun;
using Mc.Custom.MP.Repository;
using MongoDB.Driver;
using MongoDB.Repository;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.Custom.Service.HostWins.Job
{
    /// <summary>
    /// 运动云运动数据统计服务
    /// </summary>
    public class MotionStatisticsJob : IJob
    {

        private MotionStatisticsRepository motionStatisticsRepository => RepositoryContainer.Resolve<MotionStatisticsRepository>();
        private MedalRepository medalRepository => RepositoryContainer.Resolve<MedalRepository>();
        private UserMedalRepository userMedalRepository => RepositoryContainer.Resolve<UserMedalRepository>();
        private MedalRewardRecordRepository rewardRecordRepository => RepositoryContainer.Resolve<MedalRewardRecordRepository>();

        public void Execute(IJobExecutionContext context)
        {
            Action ac = async () =>
            {
                try
                {
                    await ExecuteAsync(context);
                }
                catch (Exception ex)
                {
                    Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
                }
            };
            ac.Invoke();
        }

        private async Task ExecuteAsync(IJobExecutionContext context)
        {
            // 暂获取最近的2天的数据(单次处理50条数据)
            var staticList = await motionStatisticsRepository.GetListAsync(Builders<MotionStatistics>.Filter.Where(e => e.OperateTime < DateTime.Now && e.OperateTime < DateTime.Now.AddDays(-2)),
                sort: Builders<MotionStatistics>.Sort.Ascending(e => e.LastDealTime), limit: 50);
            // 勋章列表
            var medalList = await medalRepository.GetListAsync(e => e.Status == Mall.Enum.Status.Normal);

            foreach (var stat in staticList)
            {
                // 当前用户已获得勋章
                var userMedalList = await userMedalRepository.GetListAsync(e => e.UID == stat.UID && e.Status == 1);

                // 当前可获取的勋章
                var canHavaMedals = medalList.Where(e =>
                        (e.MedalType == Enum.YDYun.MedalType.ContinueMotion && e.Count <= stat.ContinueMotionDays) ||
                        (e.MedalType == Enum.YDYun.MedalType.TotalMotion && e.Count <= stat.TotalMotionDays) ||
                        (e.MedalType == Enum.YDYun.MedalType.TotalDistance && e.Count <= stat.TotalMotionDistance) ||
                        (e.MedalType == Enum.YDYun.MedalType.RuningCount && e.Count <= stat.TotalRuningCount));
                if (userMedalList.Count > 0)
                {
                    var usedMedalIDS = userMedalList.Select(f => f.MedalID).ToList();
                    canHavaMedals = canHavaMedals.Where(e => !usedMedalIDS.Contains(e.ID));
                }
                var haveMedals = canHavaMedals.Select(e => new UserMedal
                {
                    MallID = stat.MallID,
                    CardID = stat.CardID,
                    CardNo = stat.CardNo,
                    Count = e.Count,
                    MedalDesc = e.Description,
                    MedalIcon = e.Icon,
                    MedalID = e.ID,
                    MedalName = e.Name,
                    MedalOrder = e.Order,
                    MedalType = e.MedalType,
                    MedalUrl = e.Url,
                    Mobile = stat.Mobile,
                    Status = 1,
                    Time = DateTime.Now,
                    UID = stat.UID
                }).ToList();
                if (haveMedals.Count > 0)
                {
                    // 批量添加勋章
                    await userMedalRepository.InsertBatchAsync(haveMedals);
                    // 发放奖励
                    foreach(var medal in canHavaMedals)
                    {
                        await SendRewardAsync(medal,stat);
                    }
                }
                await motionStatisticsRepository.FindOneAndUpdateAsync(Builders<MotionStatistics>.Filter.Where(e => e.ID == stat.ID),
                    Builders<MotionStatistics>.Update.Set(e => e.LastDealTime, DateTime.Now));
            }
        }


        private async Task SendRewardAsync(Medal medal, MotionStatistics statis)
        {
            // 送积分
            if (medal.IsSendBonus && medal.SendBonus > 0)
            {
                await SendBonusAsync(medal,statis);
            }
            // 送游戏机会
            if (medal.IsSendGames && medal.SendGames != null)
            {
                await SendGameChanceAsync(medal, statis);
            }
            // 送券
            if (medal.IsSendCoupon && medal.SendCoupon != null)
            {
                await SendCouponAsync(medal, statis);
            }
        }

        /// <summary>
        /// 送积分
        /// </summary>
        /// <param name="medal"></param>
        /// <param name="statis"></param>
        /// <returns></returns>
        private async Task SendBonusAsync(Medal medal,MotionStatistics statis)
        {
            var reward = new MedalRewardRecord {
                CardID = statis.CardID,
                CardNo = statis.CardNo,
                CreateTime = DateTime.Now,
                MallID = medal.MallID,
                Mobile = statis.Mobile,
                RewardName = $"{medal.SendBonus}积分",
                RewardType = 1,
                UID = statis.UID,
                MedalID = medal.ID,
                MedalName = medal.Name,
                MedalType = medal.MedalType,
                RewardValue = medal.SendBonus.ToString("F2"),
                IsSuccess = true
            };
            try
            {
                var bonusResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest
                {
                    Bonus = medal.SendBonus,
                    BonusAction = ClientUser.Enum.BonusAction.Others,
                    BonusTime = DateTime.Now,
                    CreatorID = statis.UID,
                    MallID = statis.MallID,
                    Reason = $"获取{medal.Name}送{medal.SendBonus}积分",
                    UserID = statis.UID,
                    Cost = 0,
                    Pwd = string.Empty,
                    RefID = $"survey-{statis.UID}{medal.ID}",// 用户ID,勋章ID
                });
                reward.Message = bonusResult.Message;
                if (bonusResult.Code != 1)// 成功
                {
                    // 奖励积分成功
                    reward.IsSuccess = false;
                }
            }
            catch (Exception ex)
            {
                reward.IsSuccess = false;
                reward.Message = ex.Message;
            }

            await rewardRecordRepository.InsertAsync(reward);
        }

        /// <summary>
        /// 送游戏机会
        /// </summary>
        /// <param name="medal"></param>
        /// <param name="statis"></param>
        /// <returns></returns>
        private async Task SendGameChanceAsync(Medal medal, MotionStatistics statis)
        {
            var reward = new MedalRewardRecord
            {
                CardID = statis.CardID,
                CardNo = statis.CardNo,
                CreateTime = DateTime.Now,
                MallID = medal.MallID,
                Mobile = statis.Mobile,
                RewardType = 2,
                UID = statis.UID,
                MedalID = medal.ID,
                MedalName = medal.Name,
                MedalType = medal.MedalType,
                RewardValue = medal.SendGames.Times,
                IsSuccess = true
            };

            var reg = new Regex(@"(?:^|\?|&)BIID=(.*)(?:&|$)");
            var match = reg.Match(medal.SendGames.Url.ToUpper()).Value;
            var lotteryID = match.Substring(match.IndexOf("=") + 1);

            if(Convert.ToInt64(lotteryID) <= 0 || Convert.ToInt32(medal.SendGames.Times) <= 0)
            {
                reward.Message = "送游戏机会配置错误";
                reward.IsSuccess = false;
                await rewardRecordRepository.InsertAsync(reward);
                return;
            }
            try
            {
                var lotteryChanceResult = await Mc.Lottery.Service.Client.APIClient.GetInstance.AddUserChance(new Lottery.ContractModel.DTO.AddUserChanceParam
                {
                    BiID = Convert.ToInt64(lotteryID),
                    ChanceType = Lottery.Enum.ChanceType.Largess,
                    Count = Convert.ToInt32(medal.SendGames.Times),
                    MallID = medal.MallID,
                    UserID = statis.UID
                });
                reward.RewardName = medal.SendGames.Name;
                reward.Message = lotteryChanceResult.Message;
                if(lotteryChanceResult.Code != Lottery.Enum.Code.Success)
                {
                    reward.IsSuccess = false;
                }
            }
            catch (Exception ex)
            {
                reward.IsSuccess = false;
                reward.Message = ex.Message;
            }
            await rewardRecordRepository.InsertAsync(reward);
        }


        /// <summary>
        /// 发券
        /// </summary>
        /// <param name="medal"></param>
        /// <param name="statis"></param>
        /// <returns></returns>
        private async Task SendCouponAsync(Medal medal, MotionStatistics statis)
        {
            var reward = new MedalRewardRecord
            {
                CardID = statis.CardID,
                CardNo = statis.CardNo,
                CreateTime = DateTime.Now,
                MallID = medal.MallID,
                Mobile = statis.Mobile,
                RewardType = 3,
                UID = statis.UID,
                MedalID = medal.ID,
                MedalName = medal.Name,
                MedalType = medal.MedalType,
                IsSuccess = true
            };

            var userCouponList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
            for (int i = 0; i < medal.SendCoupon.CountPerPerson; i++)
            {
                userCouponList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo
                {
                    CardNo = statis.CardNo,
                    Mobile = statis.Mobile,
                    PICMID = long.Parse(medal.SendCoupon.VoucherRealID),
                    UserID = statis.UID,
                    TraceID = medal.ID.ToString() + "-" + statis.UID + "-n" + "-" + i,
                });
            }

            try
            {
                var couponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam
                {
                    MallID = medal.MallID,
                    ReceiveState = CardVoucher.Enum.ReceiveState.Receive,
                    ChangeChannel = CardVoucher.Enum.CouponChangeChannelV2.MovementOfCloudMedal,
                    IsAllSuccess = true,
                    ChangePlatform = CardVoucher.Enum.CouponChangePlatformV2.WinFrom,
                    UserList = userCouponList
                });

                reward.RewardName = medal.SendCoupon.VorcherName;
                reward.Message = couponResult.Message;
                if (couponResult.Code == Coupon.API.ClientCode.APIClientCode.Success) {
                    reward.RewardValue =  string.Join(",", couponResult.Data.Select(e => e.CVIID));
                }
                else
                {
                    reward.IsSuccess = false;
                }
            }
            catch (Exception ex)
            {
                reward.IsSuccess = false;
                reward.Message = ex.Message;
            }

            await rewardRecordRepository.InsertAsync(reward);
        }

        
    }
}
