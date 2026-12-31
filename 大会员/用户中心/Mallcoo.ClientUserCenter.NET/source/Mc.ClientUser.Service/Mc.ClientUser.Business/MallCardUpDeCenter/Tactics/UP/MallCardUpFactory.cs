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
    public class MallCardUpFactory
    {
        public static MallCardUpSuper HandlerFactory(long mallID, UpGradeCondition? upGradeCondition, UpGradeTimeCondition? upGradeTimeCondition)
        {
            if (upGradeCondition.HasValue && upGradeTimeCondition.HasValue)
            {
                switch (upGradeTimeCondition.Value)
                {
                    case UpGradeTimeCondition.AllTime:
                        if (upGradeCondition.Value == UpGradeCondition.BonusGreater)
                        {
                            return new Tactics.UP.Bonus.AllTimeTac();
                        }
                        else if (upGradeCondition.Value == UpGradeCondition.MoneyGreater)
                        {
                            return new Tactics.UP.Consume.AllTimeTac();
                        }
                        break;
                    case UpGradeTimeCondition.CurrentDay:
                        if (upGradeCondition.Value == UpGradeCondition.BonusGreater)
                        {
                            return new Tactics.UP.Bonus.CurrentDayTac();
                        }
                        else if (upGradeCondition.Value == UpGradeCondition.MoneyGreater)
                        {
                            return new Tactics.UP.Consume.CurrentDayTac();
                        }
                        break;
                    case UpGradeTimeCondition.CurrentMonth:
                        if (upGradeCondition.Value == UpGradeCondition.BonusGreater)
                        {
                            return new Tactics.UP.Bonus.CurrentMonthTac();
                        }
                        else if (upGradeCondition.Value == UpGradeCondition.MoneyGreater)
                        {
                            return new Tactics.UP.Consume.CurrentMonthTac();
                        }
                        break;
                    case UpGradeTimeCondition.CurrentTotalYear:
                        if (upGradeCondition.Value == UpGradeCondition.BonusGreater)
                        {
                            return new Tactics.UP.Bonus.CurrentTotalYearTac();
                        }
                        else if (upGradeCondition.Value == UpGradeCondition.MoneyGreater)
                        {
                            return new Tactics.UP.Consume.CurrentTotalYearTac();
                        }
                        break;
                    case UpGradeTimeCondition.FiscalYear:
                        if (upGradeCondition.Value == UpGradeCondition.BonusGreater)
                        {
                            return new Tactics.UP.Bonus.FiscalYearTac();
                        }
                        else if (upGradeCondition.Value == UpGradeCondition.MoneyGreater)
                        {
                            return new Tactics.UP.Consume.FiscalYearTac();
                        }
                        break;
                    case UpGradeTimeCondition.ForThreeMonth:
                        if (upGradeCondition.Value == UpGradeCondition.BonusGreater)
                        {
                            return new Tactics.UP.Bonus.ForThreeMonthTac();
                        }
                        else if (upGradeCondition.Value == UpGradeCondition.MoneyGreater)
                        {
                            return new Tactics.UP.Consume.ForThreeMonthTac();
                        }
                        break;
                    case UpGradeTimeCondition.RecentlyOne180Days:
                        if (upGradeCondition.Value == UpGradeCondition.BonusGreater)
                        {
                            return new Tactics.UP.Bonus.RecentlyOne180DaysTac();
                        }
                        else if (upGradeCondition.Value == UpGradeCondition.MoneyGreater)
                        {
                            return new Tactics.UP.Consume.RecentlyOne180DaysTac();
                        }
                        break;
                    case UpGradeTimeCondition.RecentlyOneNinetyDays:
                        if (upGradeCondition.Value == UpGradeCondition.BonusGreater)
                        {
                            return new Tactics.UP.Bonus.RecentlyOneNinetyDaysTac();
                        }
                        else if (upGradeCondition.Value == UpGradeCondition.MoneyGreater)
                        {
                            return new Tactics.UP.Consume.RecentlyOneNinetyDaysTac();
                        }
                        break;
                    case UpGradeTimeCondition.RecentlyOneThirtyDays:
                        if (upGradeCondition.Value == UpGradeCondition.BonusGreater)
                        {
                            return new Tactics.UP.Bonus.RecentlyOneThirtyDaysTac();
                        }
                        else if (upGradeCondition.Value == UpGradeCondition.MoneyGreater)
                        {
                            return new Tactics.UP.Consume.RecentlyOneThirtyDaysTac();
                        }
                        break;
                    case UpGradeTimeCondition.RecentlyOneYear:
                        if (upGradeCondition.Value == UpGradeCondition.BonusGreater)
                        {
                            return new Tactics.UP.Bonus.RecentlyOneYearV2Tac();
                        }
                        else if (upGradeCondition.Value == UpGradeCondition.MoneyGreater)
                        {
                            return new Tactics.UP.Consume.RecentlyOneYearTac();
                        }
                        break;
                    case UpGradeTimeCondition.TotalYear:
                        if (upGradeCondition.Value == UpGradeCondition.BonusGreater)
                        {
                            return new Tactics.UP.Bonus.TotalYearTac();
                        }
                        else if (upGradeCondition.Value == UpGradeCondition.MoneyGreater)
                        {
                            return new Tactics.UP.Consume.TotalYearTac();
                        }
                        break;
                    default:
                        break;
                }

                //升级积分条件
                //if (upGradeTimeCondition.Value == UpGradeTimeCondition.RecentlyOneYear && upGradeCondition.Value == UpGradeCondition.BonusGreater)
                //{
                //    //return new Tactics.UP.Bonus.RecentlyOneYear();
                //}
                //else if (upGradeTimeCondition.Value == UpGradeTimeCondition.AllTime && upGradeCondition.Value == UpGradeCondition.BonusGreater)
                //{
                //    // return new Tactics.UP.Bonus.AllTimeTac();
                //}
                ////升级消费条件
                //else if (upGradeTimeCondition.Value == UpGradeTimeCondition.AllTime && upGradeCondition.Value == UpGradeCondition.MoneyGreater)
                //{
                //    return new Tactics.UP.Consume.AllTimeTac();
                //}
            }
            return null;
        }
    }
}
