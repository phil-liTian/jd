using Mc.ClientUser.Business.MallCardUpDeCenter.Tactics.De;
using Mc.ClientUser.Business.MallCardUpDeCenter.Tactics.UP;
using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.MallCardUpDeCenter
{
    public class MallCardDeFactory
    {
        public static MallCardDeSuper HandlerFactory(long mallID, DeGradeCondition? deGradeBonusCondition, DeGradeTimeCondition? deGradeTimeCondition)
        {
            //降级
            if (deGradeBonusCondition.HasValue && deGradeTimeCondition.HasValue)
            {
                switch (deGradeTimeCondition.Value)
                {
                    case DeGradeTimeCondition.CurrentTotalYear:
                        if (deGradeBonusCondition.Value == DeGradeCondition.BonusLess)
                        {
                            return new Tactics.De.Bonus.CurrentTotalYearTac();
                        }
                        else if (deGradeBonusCondition.Value == DeGradeCondition.MoneyLess)
                        {
                            return new Tactics.De.Consume.CurrentTotalYearTac();
                        }
                        else if (deGradeBonusCondition.Value == DeGradeCondition.ConsumeTimeLess)
                        {
                            return new Tactics.De.ConsumeTime.CurrentTotalYearTac();
                        }
                        break;
                    case DeGradeTimeCondition.FiscalYear:
                        if (deGradeBonusCondition.Value == DeGradeCondition.BonusLess)
                        {
                            return new Tactics.De.Bonus.FiscalYearTac();
                        }
                        else if (deGradeBonusCondition.Value == DeGradeCondition.MoneyLess)
                        {
                            return new Tactics.De.Consume.FiscalYearTac();
                        }
                        else if (deGradeBonusCondition.Value == DeGradeCondition.ConsumeTimeLess)
                        {
                            return new Tactics.De.ConsumeTime.FiscalYearTac();
                        }
                        break;
                    //case DeGradeTimeCondition.RecentlyOneYear:
                    //    if (deGradeBonusCondition.Value == DeGradeCondition.BonusLess)
                    //    {
                    //        return new Tactics.De.Bonus.RecentlyOneYearV2Tac();
                    //    }
                    //    break;
                    default:
                        break;
                }
                //降级积分条件
                //if (deGradeTimeCondition.Value == DeGradeTimeCondition.FiscalYear && deGradeBonusCondition.Value == DeGradeCondition.BonusLess)
                //{
                //    return new Tactics.De.Bonus.FiscalYearTac();
                //}
                //if (deGradeTimeCondition.Value == DeGradeTimeCondition.CurrentTotalYear && deGradeBonusCondition.Value == DeGradeCondition.BonusLess)
                //{
                //    return new Tactics.De.Bonus.CurrentTotalYearTac();
                //}
                //if (deGradeTimeCondition.Value == DeGradeTimeCondition.RecentlyOneYear && deGradeBonusCondition.Value == DeGradeCondition.BonusLess)
                //{
                //    return new Tactics.De.Bonus.RecentlyOneYearTac();
                //}
                //降级消费条件
            }

            return null;
        }
    }
}
