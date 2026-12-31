using Mc.ClientUser.Business.MallCardUpDeCenter.Model;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.MallCardUpDeCenter
{
    public class MallCardDeContext
    {
        MallCardDeSuper super;
        public MallCardDeContext(long mallID, DeGradeCondition? deGradeBonusCondition, DeGradeTimeCondition? deGradeTimeCondition)
        {
            super = MallCardDeFactory.HandlerFactory(mallID, deGradeBonusCondition, deGradeTimeCondition);
        }

        public async Task<MallCardUpDeModel> MallCardDeTatic(long mallID, long userID, long CurrentMemberCardConfigID, long PositionMemberCardConfigID,long gradeChangeRuleID, DeGradeTimeCondition deGradeTimeCondition, GradeYearCondition gradeYearCondition, DeGradeCondition deGradeCondition, double ConditionValue, Mc.ClientUser.Entity.MallCard mallCard)
        {
            if (super != null)
            {
                try
                {
                    return await super.Handling(mallID, userID, CurrentMemberCardConfigID, PositionMemberCardConfigID, gradeChangeRuleID, deGradeTimeCondition, gradeYearCondition, deGradeCondition, ConditionValue, mallCard);

                }
                catch (Exception ex)
                {

                }
            }
            return null;
        }
    }
}
