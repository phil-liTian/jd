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
    public class MallCardUpDeFactory
    {
        public static MallCardDeSuper HandlerFactoryDe(long mallID, DeGradeCondition? deGradeBonusCondition, DeGradeTimeCondition? deGradeTimeCondition)
        {
            //降级
            if (deGradeBonusCondition.HasValue && deGradeTimeCondition.HasValue)
            {
                //降级积分条件
                if (deGradeTimeCondition.Value == DeGradeTimeCondition.FiscalYear && deGradeBonusCondition.Value == DeGradeCondition.BonusLess)
                {
                    return new Tactics.De.Bonus.FiscalYearTac();
                }
                if (deGradeTimeCondition.Value == DeGradeTimeCondition.CurrentTotalYear && deGradeBonusCondition.Value == DeGradeCondition.BonusLess)
                {
                    return new Tactics.De.Bonus.CurrentTotalYearTac();
                }
                //if (deGradeTimeCondition.Value == DeGradeTimeCondition.RecentlyOneYear && deGradeBonusCondition.Value == DeGradeCondition.BonusLess)
                //{
                //    return new Tactics.De.Bonus.RecentlyOneYearTac();
                //}
                //降级消费条件
            }

            return null;
        }
        public static MallCardUpSuper HandlerFactoryUp(long mallID, UpGradeCondition? upGradeCondition, UpGradeTimeCondition? upGradeTimeCondition)
        {
            if (upGradeCondition.HasValue && upGradeTimeCondition.HasValue)
            {
                //升级积分条件
                if (upGradeTimeCondition.Value == UpGradeTimeCondition.RecentlyOneYear && upGradeCondition.Value == UpGradeCondition.BonusGreater)
                {
                    //return new Tactics.UP.Bonus.RecentlyOneYear();
                }
                else if (upGradeTimeCondition.Value == UpGradeTimeCondition.AllTime && upGradeCondition.Value == UpGradeCondition.BonusGreater)
                {
                    // return new Tactics.UP.Bonus.AllTimeTac();
                }
                //升级消费条件
                else if (upGradeTimeCondition.Value == UpGradeTimeCondition.AllTime && upGradeCondition.Value == UpGradeCondition.MoneyGreater)
                {
                    return new Tactics.UP.Consume.AllTimeTac();
                }
            }
            return null;
        }
    }
}
