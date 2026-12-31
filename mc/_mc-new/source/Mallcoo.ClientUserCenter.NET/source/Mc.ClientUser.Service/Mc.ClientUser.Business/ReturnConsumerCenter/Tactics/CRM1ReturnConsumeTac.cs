using Mc.ClientUser.Business.BonusTacticCenter;
using Mc.ClientUser.Business.ReturnConsumerCenter.Model;
using Mc.ClientUser.Code;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Bonus;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.Mall.Code;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.ClientUser.Business.ReturnConsumerCenter.Tactics
{
    public class CRM1ReturnConsumeTac : ReturnConsumeSuper
    {

        #region 仓储
        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private static BonusHistoryUserRepo bonusHistoryUserRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }
        #endregion

        public override async Task<ReturnConsumeBonusDModel> Handling(long MallID, long UID, double Amount, double bonusAmountDifference, bool isAmountDifference, ReturnBonusRule returnBonusRule, ConsBonusHistory consBonusHistory, long returnBonusHistoryID, long updateID, string updator, ReturnChannelType channel, bool isAliPay, bool isOnlyCheck = false, string remarks="", string returnSerialNo = "", List<Mc.ClientUser.Service.ContractModel.ConsumePay> consumePayList = null)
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

            //double returndoubus =0;
            //if (consBonusHistory.RealAmount == Amount)
            //{
            //    returndoubus = consBonusHistory.RealBonus;
            //}
            //else
            //{
            //    decimal damount = (decimal)Amount;
            //    decimal dscale = (decimal)consBonusHistory.Bonus / (decimal)consBonusHistory.Amount;//;   consBonusHistory.Scale;
            //    decimal dbonus = damount * dscale;
            //    returndoubus = (double)dbonus;
            //    returndoubus = Math.Floor(returndoubus);//向下取整//Math.Round(returndoubus, 0, MidpointRounding.AwayFromZero);
            //}
            //decimal damount = (decimal)Amount;
            //decimal dscale = (decimal)consBonusHistory.Bonus / (decimal)consBonusHistory.Amount;//;   consBonusHistory.Scale;
            //decimal dbonus = damount * dscale;
            //double returndoubus = (double)dbonus;
            //returndoubus = Math.Floor(returndoubus);//向下取整//Math.Round(returndoubus, 0, MidpointRounding.AwayFromZero);

            //已退金额/总金额*总积分-已退积分=本次需要退的积分；
            //decimal returndoubus = (((decimal) consBonusHistory.ReturnAmount + (decimal) Amount) / (decimal) consBonusHistory.Amount * (decimal) consBonusHistory.Bonus - (decimal) consBonusHistory.ReturnBonus);
            //returndoubus = Math.Floor(decimal.Round(returndoubus, 6, MidpointRounding.AwayFromZero));

            decimal returndoubus = ((((decimal)consBonusHistory.ReturnAmount + (decimal)Amount)  * (decimal)consBonusHistory.Bonus / (decimal)consBonusHistory.Amount) - (decimal)consBonusHistory.ReturnBonus);
            returndoubus = Math.Floor(returndoubus);

            //四舍五入
            double realbonus = (double)returndoubus;
            double bonusDifference = 0;
            double lowerLimitBonus = 0;
            if (returnBonusRule != null)
            {
                lowerLimitBonus = returnBonusRule.LowerLimitBonus;
            }

            if (((decimal)mallcard.Bonus - (decimal)returndoubus) < (decimal)lowerLimitBonus)
            {
                if (mallcard.Bonus < lowerLimitBonus)
                {
                    bonusDifference = (double)returndoubus;
                }
                else
                {
                    bonusDifference = (double)(returndoubus - ((decimal)mallcard.Bonus - (decimal)lowerLimitBonus));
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

            //不为检查，直接执行退
            if (!isOnlyCheck)
            {
                var super = await Business.BonusTacticCenter.BonusTacticFactary.HandlerFactory(MallID, BonusAction.Cost_Return);
                BonusTacticContext context = new BonusTacticContext(super);
                var res = await context.BonusTactic(MallID, 0, UID, BonusAction.Cost_Return, returnBonusHistoryID.ToString(), -realbonus, 0, "", DateTime.Now, "", updateID, updator);
                if (res.Code == 1)
                {
                    consBonusHistory.ReturnAmount = (double)((decimal)consBonusHistory.ReturnAmount + (decimal)Amount);
                    consBonusHistory.ReturnBonus = (double)((decimal)consBonusHistory.ReturnBonus + returndoubus);

                    consBonusHistory.RealAmount = (double)((decimal)consBonusHistory.Amount - (decimal)consBonusHistory.ReturnAmount);
                    consBonusHistory.RealBonus = (double)((decimal)consBonusHistory.RealBonus - returndoubus); //realbonus;
                                                                                                               //更改用户积分记录
                    var bonushistoryuser = await bonusHistoryUserRepo.GetAsync(t => t.MallID == MallID && t.UserID == UID && t.RefID == consBonusHistory.TradeID && t.BonusAction == BonusAction.Cost);
                    if (bonushistoryuser != null)
                    {
                        bonushistoryuser.RealBonus = (double)((decimal)bonushistoryuser.RealBonus - returndoubus);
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
            }

            rcdmodel.ComsumeBonus = (double)returndoubus;
            rcdmodel.RealBonus = realbonus;

            return rcdmodel;
        }
    }
}
