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

namespace Mc.ClientUser.Business.MallCardUpDeCenter.Tactics.UP.Bonus
{
    /// <summary>
    /// 升级规则（无时间限制，总积分大于等于）
    /// </summary>
    public class AllTimeTac : MallCardUpSuper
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

        private static UserBonusStaticByMonthRepo userBonusStaticByMonthRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBonusStaticByMonthRepo>();
            }
        }

        private static ConsBonusHistoryRepo consBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryRepo>();
            }
        }

        private static UserConsumeStaticByMonthRepo userConsumeStaticByMonthRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserConsumeStaticByMonthRepo>();
            }
        }
        #endregion

        public override async Task<MallCardUpDeModel> Handling(long mallID, long userID, long CurrentMemberCardConfigID, long PositionMemberCardConfigID,long gradeChangeRuleID, UpGradeTimeCondition upGradeTimeCondition, GradeYearCondition gradeYearCondition, UpGradeCondition upGradeCondition, double ConditionValue, bool isTriggerUp, Mc.ClientUser.Entity.MallCard mallCard, DateTime orderTime, DateTime calculateTime, bool isRecalculate = false, bool islast = false, bool islastRule = false, DateTime? consumeCreateTime = null, long? consumeBonusID = null, List<GradeRecord> gradeRecoreList = null)
        {
            MallCardUpDeModel model = new MallCardUpDeModel();
            model= await MallCardUpByBonus(mallID,userID,CurrentMemberCardConfigID,PositionMemberCardConfigID, gradeChangeRuleID, upGradeTimeCondition,gradeYearCondition,upGradeCondition,ConditionValue,isTriggerUp,mallCard,orderTime, calculateTime, isRecalculate,islast,islastRule,consumeCreateTime,consumeBonusID, gradeRecoreList);
            //if (mallCard == null)
            //{
            //    mallCard = await mallCardRepo.GetAsync(t => t.UID == userID && t.MallID == mallID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            //}

            //if (mallCard != null)
            //{
            //    double bonusTotal = 0;
            //    GradeRecord gradeRecord = await gradeRecordRepo.GetGradeRecord(mallID, userID, mallCard.CardTypeID.Value, consumeCreateTime);
            //    //gradeRecord = await gradeRecordRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.CardTypeAfterID == mallCard.CardTypeID.Value, sortExp: t => t.CreateTime, sortType: MongoDB.Repository.SortType.Descending, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);

            //    if (CurrentMemberCardConfigID != -1 && gradeRecord != null)
            //    {
            //        var cgStartTime = gradeRecord.CreateTime;
            //        //获取变更月积分
            //        double bonusTotalByFirst = await MallCardUpDeBusiness.ChangeMonthTotalBonus(mallID, userID, cgStartTime, orderTime);
            //        //获取会员积分月度统计
            //        double bonusTotalByMonth = await MallCardUpDeBusiness.monthTotalBonus(mallID, userID, cgStartTime, orderTime, upGradeTimeCondition, null, null, 0);
            //        //获取结束月积分
            //        double bonusTotalByLast = await MallCardUpDeBusiness.LastMonthTotalBonus(mallID, userID, cgStartTime, orderTime, upGradeTimeCondition, null, null, 0);
            //        bonusTotal = bonusTotalByFirst + bonusTotalByMonth + bonusTotalByLast;
            //    }
            //    else
            //    {
            //        bonusTotal = mallCard.TotalBonus;
            //    }

            //    model.TotalNumber = bonusTotal;
            //    if (!isTriggerUp)
            //        return model;

            //   var res=await AddMallCardUpDe(mallID,userID,mallCard,bonusTotal,ConditionValue,PositionMemberCardConfigID,isRecalculate,islast,islastRule,consumeCreateTime,consumeBonusID);
            //    if (res != null)
            //    {
            //        model.IsUp = res.IsUp;
            //        model.CardTypeBefore = res.CardTypeBefore;
            //        model.CardTypeAfter = res.CardTypeAfter;
            //    }

            //}
            return model;
        }
    }
}
