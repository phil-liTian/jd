using Mc.ClientUser.Business.MallCardUpDeCenter.Model;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Enum;

namespace Mc.ClientUser.Business.MallCardUpDeCenter.Tactics.UP.Consume
{
    public class FiscalYearTac : MallCardUpSuper
    {
        #region 仓储
        private static BonusHistoryUserRepo bonusHistoryUserRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }

        private static GradeChangeRuleV2Repo gradeChangeRuleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GradeChangeRuleV2Repo>();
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

        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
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

        public override async Task<MallCardUpDeModel> Handling(long mallID, long userID, long CurrentMemberCardConfigID, long PositionMemberCardConfigID,long gradeChangeRuleID, UpGradeTimeCondition upGradeTimeCondition, GradeYearCondition gradeYearCondition, UpGradeCondition upGradeCondition, double ConditionValue, bool isTriggerUp, MallCard mallCard, DateTime orderTime, DateTime calculateTime, bool isRecalculate = false, bool islast = false, bool islastRule = false, DateTime? consumeCreateTime = null, long? consumeBonusID = null, List<GradeRecord> gradeRecoreList = null)
        {
            MallCardUpDeModel model = new MallCardUpDeModel();
            model = await MallCardUpByConsume(mallID, userID, CurrentMemberCardConfigID, PositionMemberCardConfigID, gradeChangeRuleID, upGradeTimeCondition, gradeYearCondition, upGradeCondition, ConditionValue, isTriggerUp, mallCard, orderTime, calculateTime, isRecalculate, islast, islastRule, consumeCreateTime, consumeBonusID, gradeRecoreList);
            return model;
        }
    }
}
