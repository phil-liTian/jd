using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Business.MallCardUpDeCenter.Model;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using MongoDB.Repository;

namespace Mc.ClientUser.Business.MallCardUpDeCenter.Tactics.De.ConsumeTime
{
    public class FiscalYearTac : MallCardDeSuper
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

        private static MallCardUpDeQueueRepo mallCardUpDeQueueRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardUpDeQueueRepo>();
            }
        }

        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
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

        public override async Task<MallCardUpDeModel> Handling(long mallID, long userID, long CurrentMemberCardConfigID, long PositionMemberCardConfigID, long gradeChangeRuleID, DeGradeTimeCondition deGradeTimeCondition, GradeYearCondition gradeYearCondition, DeGradeCondition deGradeCondition, double ConditionValue, Mc.ClientUser.Entity.MallCard mallCard)
        {
            MallCardUpDeModel model = new MallCardUpDeModel();
            model = await MallCardDeByConsumeTime(mallID, userID, CurrentMemberCardConfigID, PositionMemberCardConfigID, gradeChangeRuleID, deGradeTimeCondition, gradeYearCondition, deGradeCondition, ConditionValue);
            return model;
        }
    }
}
