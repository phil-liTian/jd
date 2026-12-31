using Mc.ClientUser.Business.MallCardUpDeCenter.Model;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.MallCardUpDeCenter.Tactics.De.Bonus
{
    public class RecentlyOneYearV2Tac : MallCardDeSuper
    {
        #region 仓储
        private static BonusHistoryUserRepo bonusHistoryUserRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }

        private static GradeChangeRuleRepo gradeChangeRuleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GradeChangeRuleRepo>();
            }
        }

        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private static GradeRecordRepo gradeRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GradeRecordRepo>();
            }
        }

        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }

        private static MallCardUpDeQueueRepo mallCardUpDeQueueRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardUpDeQueueRepo>();
            }
        }

        private static UserBonusStaticByMonthRepo userBonusStaticByMonthRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBonusStaticByMonthRepo>();
            }
        }
        #endregion

        public override async Task<MallCardUpDeModel> Handling(long mallID, long userID, long CurrentMemberCardConfigID, long PositionMemberCardConfigID,long gradeChangeRuleID, DeGradeTimeCondition deGradeTimeCondition, GradeYearCondition gradeYearCondition, DeGradeCondition deGradeCondition, double ConditionValue, Mc.ClientUser.Entity.MallCard mallCard)
        {
            MallCardUpDeModel model = new MallCardUpDeModel();
            if (mallCard == null)
            {
                //获取会员卡
                mallCard = await mallCardRepo.GetAsync(t => t.UID == userID && t.MallID == mallID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            }

            if (mallCard != null)
            {
                //获取等级变更记录
                GradeRecord gradeRecord = await gradeRecordRepo.GetGradeRecord(mallID, userID, mallCard.CardTypeID.Value);
                //var gradeRecord = await gradeRecordRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.CardTypeAfterID == mallCard.CardTypeID.Value, sortExp: t => t.CreateTime, sortType: MongoDB.Repository.SortType.Descending,readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);

                DateTime currentTime = DateTime.Now;
                //第一个月时间条件
                DateTime firstStartTime;
                DateTime firstEndTime;

                if (gradeRecord != null)
                {
                    if (gradeRecord.CreateTime.AddYears(1) > currentTime)
                        return model;

                    firstStartTime = currentTime.AddYears(-1);
                    firstEndTime = firstStartTime.Date.AddDays(1 - firstStartTime.Day).AddMonths(1).AddMilliseconds(-1);
                }
                else
                {
                    if (mallCard.CreateTime.AddYears(1) > currentTime)
                        return model;

                    firstStartTime = currentTime.AddYears(-1);
                    firstEndTime = firstStartTime.Date.AddDays(1 - firstStartTime.Day).AddMonths(1).AddMilliseconds(-1);
                }
                //第一个月积分
                var bhList=await bonusHistoryUserRepo.GetListAsync(t => t.UserID == userID && t.MallID == mallID && t.CreateTime >=firstStartTime && t.CreateTime <= firstEndTime && t.RealBonus > 0 && t.IsReturnBonus != true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred, includeFieldExp: t => new { t.RealBonus });

                //当前月月初（1号）
                DateTime currentDate = currentTime.Date.AddDays(1 - currentTime.Day);
                //积分月度统计时间条件
                DateTime monthStartTime = firstEndTime.AddMilliseconds(1);
                DateTime monthEndTime = currentDate.AddMonths(-1).AddMilliseconds(-1);

                //获取会员积分月度统计
                var userBonusStaticByMonthList = await userBonusStaticByMonthRepo.GetListAsync(t => t.MallID == mallID && t.UserID == userID && t.StaticMonth >= monthStartTime && t.StaticMonth <= monthEndTime && t.TotalBonus > 0, includeFieldExp: t => new { t.TotalBonus });

                //当月时间条件
                DateTime currentStartTime = monthEndTime.AddMilliseconds(1);
                DateTime currentEndTime = currentTime;

                var bonusHistoryList = await bonusHistoryUserRepo.GetListAsync(t => t.UserID == userID && t.MallID == mallID && t.CreateTime >= currentStartTime && t.CreateTime < currentEndTime && t.RealBonus > 0 && t.IsReturnBonus != true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred, includeFieldExp: t => new { t.RealBonus });
                var bonusTotal = (bhList != null && bhList.Count > 0 ? bhList.Sum(t => t.RealBonus) : 0) + (bonusHistoryList != null && bonusHistoryList.Count() > 0 ? bonusHistoryList.Sum(t => t.RealBonus) : 0) + (userBonusStaticByMonthList != null && userBonusStaticByMonthList.Count() > 0 ? userBonusStaticByMonthList.Sum(t => t.TotalBonus) : 0);
                if (bonusTotal < ConditionValue)
                {
                    var memberCardConfig = await memberCardConfigRepo.GetAsync(PositionMemberCardConfigID);
                    if (memberCardConfig != null)
                    {
                        //生成降级记录
                        var graderecord = await AddDeGradeRecord(gradeChangeRuleID,"",mallCard, memberCardConfig);

                        model.IsUp = true;
                        model.CardTypeBefore = graderecord.TitleBefore;
                        model.CardTypeAfter = graderecord.TitleAfter;

                        // await mallCardUpDeQueueRepo.AddAndUpdateUpDeQueue(mallCard.MallID, mallCard.UID, graderecord.CardTypeAfterID);
                    }
                }
            }

            return model;
        }
    }
}
