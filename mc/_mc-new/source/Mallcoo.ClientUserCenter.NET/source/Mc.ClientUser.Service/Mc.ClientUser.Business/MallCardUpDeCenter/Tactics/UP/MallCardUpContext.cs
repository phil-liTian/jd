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
    public class MallCardUpContext
    {
        MallCardUpSuper super;
        public MallCardUpContext(long mallID,UpGradeCondition? upGradeCondition, UpGradeTimeCondition? upGradeTimeCondition)
        {
            super = MallCardUpFactory.HandlerFactory(mallID,upGradeCondition, upGradeTimeCondition);
        }

        public async Task<MallCardUpDeModel> MallCardUpTatic(long mallID, long userID, long CurrentMemberCardConfigID, long PositionMemberCardConfigID,long gradeChangeRuleID, UpGradeTimeCondition upGradeTimeCondition,GradeYearCondition gradeYearCondition, UpGradeCondition upGradeCondition, double ConditionValue, bool isTriggerUp, Mc.ClientUser.Entity.MallCard mallCard, DateTime orderTime, DateTime calculateTime, bool isRecalculate = false, bool islast = false,bool islastRule=false, DateTime? consumeCreateTime = null,long? consumeBonusID=null, List<GradeRecord> gradeRecoreList = null)
        {
            if (super != null)
            {
                try
                {
                    return await super.Handling(mallID, userID, CurrentMemberCardConfigID, PositionMemberCardConfigID, gradeChangeRuleID, upGradeTimeCondition, gradeYearCondition, upGradeCondition, ConditionValue,isTriggerUp,mallCard,orderTime,calculateTime, isRecalculate,islast, islastRule, consumeCreateTime, consumeBonusID,gradeRecoreList);

                }
                catch (Exception ex)
                {

                }
            }
            return null;
        }
    }
}
