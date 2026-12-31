using Mc.ClientUser.Business.ReturnConsumerCenter.Model;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Bonus;
using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Business.BonusTacticCenter.Tactics;

namespace Mc.ClientUser.Business.ReturnConsumerCenter
{
    public class ReturnConsumeContext
    {
        ReturnConsumeSuper super;

        public ReturnConsumeContext(ReturnConsumeSuper bsuper = null)
        {
            super = bsuper;
        }

        /// <summary>
        /// 退货退积分策略
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="UID"></param>
        /// <param name="Amount"></param>
        /// <param name="bonusAmountDifference"></param>
        /// <param name="isAmountDifference"></param>
        /// <param name="returnBonusRule"></param>
        /// <param name="consBonusHistory"></param>
        /// <param name="returnBonusHistoryID"></param>
        /// <param name="updateID"></param>
        /// <param name="updator"></param>
        /// <returns></returns>
        public async Task<ReturnConsumeBonusDModel> ReturnConsumeTactic(long MallID, long UID, double Amount, double bonusAmountDifference, bool isAmountDifference, ReturnBonusRule returnBonusRule, ConsBonusHistory consBonusHistory, long returnBonusHistoryID, long updateID, string updator,ReturnChannelType channel, bool isAliPay=false, bool isOnlyCheck = false, string remarks="", string returnSerialNo="",List<Mc.ClientUser.Service.ContractModel.ConsumePay> consumePayList=null)
        {
            if (super != null)
            {
                try
                {
                    var res = await super.Handling(MallID,UID,Amount,bonusAmountDifference,isAmountDifference,returnBonusRule,consBonusHistory,returnBonusHistoryID,updateID,updator,channel, isAliPay,isOnlyCheck,remarks,returnSerialNo,consumePayList);
                    //成功&&非退货退积分预计算
                    if (res.DStatus == 1 && !isOnlyCheck)
                    {
                        await BasicTac.UpdateBonusHistoryLimitReturnBonus(MallID, UID, BonusAction.Cost, -res.ComsumeBonus, consBonusHistory.TradeTime ?? consBonusHistory.CreateTime, consBonusHistory.ShopID ?? 0, (decimal)consBonusHistory.RealAmount == 0);
                    }

                    return res;
                    //return new ReturnConsumeBonusDModel() { DStatus = -1, Message = "超时", BonusSyncState = Enum.SyncState.Fail };
                }
                catch (Exception ex)
                {
                    return new ReturnConsumeBonusDModel() { DStatus =-1, Message = ex.Message,BonusSyncState=Enum.SyncState.Fail };
                }
            }

            return new ReturnConsumeBonusDModel() { DStatus = -1, Message = "退消费策略不存在", BonusSyncState = Enum.SyncState.Fail };
        }
    }
}
