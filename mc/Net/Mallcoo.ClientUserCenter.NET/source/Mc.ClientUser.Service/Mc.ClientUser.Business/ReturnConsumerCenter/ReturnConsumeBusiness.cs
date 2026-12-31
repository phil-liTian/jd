using Mc.ClientUser.Business.BonusTacticCenter;
using Mc.ClientUser.Business.ReturnConsumerCenter.Model;
using Mc.ClientUser.Code;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Bonus;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.ThirdPartAgent;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Code;
using MongoDB.Driver;

namespace Mc.ClientUser.Business
{
    /// <summary>
    /// 退货退积分处理
    /// </summary>
    public static class ReturnConsumeBusiness
    {
        public static ReturnBonusHistoryRepo returnBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReturnBonusHistoryRepo>();
            }
        }
        public static ReturnBonusRuleRepo returnBonusRuleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReturnBonusRuleRepo>();
            }
        }
        public static ConsBonusHistoryRepo consBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryRepo>();
            }
        }
        public static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        public static BonusHistoryUserRepo bonusHistoryUserRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }
        /// <summary>
        /// 退消费积分
        /// </summary>
        /// <returns></returns>
        public static async Task<ReturnConsumeBonusDModel> ReturnConsumeBonus(long MallID, long UID, double Amount, double bonusAmountDifference, bool isAmountDifference, ReturnBonusRule returnBonusRule, ConsBonusHistory consBonusHistory, long returnBonusHistoryID, long updateID, string updator,bool isAliPay)
        {
            ReturnConsumeBonusDModel rcdmodel = new ReturnConsumeBonusDModel();
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == MallID && t.UID == UID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);
            //ReturnBonusHistory rbh = new ReturnBonusHistory();

            if (mallcard == null)
            {
                rcdmodel.DStatus = 0;
                rcdmodel.Message = "用户会员卡不存在";
                return rcdmodel;
            }

            decimal damount = (decimal)Amount;
            decimal dscale = (decimal)consBonusHistory.Bonus / (decimal)consBonusHistory.Amount;//;   consBonusHistory.Scale;
            decimal dbonus = damount * dscale;
            double returndoubus = (double)dbonus;
            returndoubus = Math.Floor(returndoubus);//向下取整//Math.Round(returndoubus, 0, MidpointRounding.AwayFromZero);

            //四舍五入
            double realbonus = returndoubus;
            double bonusDifference = 0;
            double lowerLimitBonus = 0;
            if (returnBonusRule != null)
            {
                lowerLimitBonus = returnBonusRule.LowerLimitBonus;
            }
            if ((mallcard.Bonus - returndoubus) < lowerLimitBonus)
            {
                if (mallcard.Bonus < lowerLimitBonus)
                {
                    bonusDifference = returndoubus;
                }
                else
                {
                    bonusDifference = returndoubus - (mallcard.Bonus - lowerLimitBonus);
                }

                if (!isAmountDifference)
                {
                    if (isAliPay)
                    {
                        //积分差值
                        rcdmodel.BonusDifference = bonusDifference;
                        realbonus = mallcard.Bonus - lowerLimitBonus;
                        if (realbonus < 0)
                        {
                            realbonus = 0;
                        }
                    }
                    else
                    {
                        rcdmodel.DStatus = ConsumeCodeEnum.BonusNeedDifference.GetValue();
                        rcdmodel.Message = "积分余额不足，请补积分差价";
                        rcdmodel.BonusDifference = bonusDifference;
                        rcdmodel.BonusErrMsg = "积分余额不足，请补积分差价";
                        rcdmodel.BonusSyncState = Enum.SyncState.Fail;
                        return rcdmodel;
                    }
                }
                else
                {
                    //积分差值
                    rcdmodel.BonusDifference = bonusDifference;
                    realbonus = mallcard.Bonus - lowerLimitBonus;
                    if (realbonus < 0)
                    {
                        realbonus = 0;
                    }
                }
            }
            var super = await Business.BonusTacticCenter.BonusTacticFactary.HandlerFactory(MallID, BonusAction.Cost_Return);
            BonusTacticContext context = new BonusTacticContext(super);
            var res = await context.BonusTactic(MallID, 0, UID, BonusAction.Cost_Return, returnBonusHistoryID.ToString(), -realbonus, 0, "", DateTime.Now, "", updateID, updator);
            if (res.Code == 1)
            {
                consBonusHistory.ReturnAmount = (double)((decimal)consBonusHistory.ReturnAmount + (decimal)Amount);
                consBonusHistory.ReturnBonus += returndoubus;

                consBonusHistory.RealAmount = (double)((decimal)consBonusHistory.Amount - (decimal)consBonusHistory.ReturnAmount);
                consBonusHistory.RealBonus = consBonusHistory.RealBonus - returndoubus;//realbonus;
                //更改用户积分记录
                var bonushistoryuser = await bonusHistoryUserRepo.GetAsync(t => t.MallID == MallID && t.UserID == UID && t.RefID == consBonusHistory.TradeID && t.BonusAction == BonusAction.Cost);
                if (bonushistoryuser != null)
                {
                    bonushistoryuser.RealBonus += -returndoubus;
                    await bonusHistoryUserRepo.FindOneAndUpdateAsync(t => t.ID == bonushistoryuser.ID, BonusHistoryUserRepo.Update.Set("RealBonus", bonushistoryuser.RealBonus).Set("UpdateTime", DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                }
            }
            else
            {
                rcdmodel.DStatus = res.Code;
                rcdmodel.Message = res.Message;
                //rcdmodel.BonusDifference = bonusDifference;
                rcdmodel.BonusErrMsg = res.Message;
                rcdmodel.BonusSyncState = Enum.SyncState.Fail;
            }

            rcdmodel.ComsumeBonus = returndoubus;
            rcdmodel.RealBonus = realbonus;

            return rcdmodel;
        }
    }
}
