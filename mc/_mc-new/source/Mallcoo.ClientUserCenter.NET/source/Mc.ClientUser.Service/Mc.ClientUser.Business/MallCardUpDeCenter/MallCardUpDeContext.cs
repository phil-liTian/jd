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
    public class MallCardUpDeContext
    {
        MallCardUpDeSuper super;
        public MallCardUpDeContext(long mallID, DeGradeBonusCondition? deGradeBonusCondition, DeGradeTimeCondition? deGradeTimeCondition, UpGradeBonusCondition? upGradeBonusCondition, UpGradeTimeCondition? upGradeTimeCondition)
        {
            super = MallCardUpDeFactory.HandlerFactory(mallID, deGradeBonusCondition, deGradeTimeCondition, upGradeBonusCondition, upGradeTimeCondition);
        }

        public async Task<MallCardUpDeModel> MallCardUpDeTatic(long mallID, long userID, GradeChangeRule gradeChangeRule)
        {
            if (super != null)
            {
                try
                {
                    return await super.Handling(mallID, userID, gradeChangeRule);

                }
                catch (Exception ex)
                {

                }
            }
            return null;
        }
    }
}
