using Mc.ClientUser.Business.ReturnConsumerCenter.Model;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Bonus;
using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.ReturnConsumerCenter
{
    public abstract class ReturnConsumeSuper
    {
        public abstract Task<ReturnConsumeBonusDModel> Handling(long MallID, long UID, double Amount, double bonusAmountDifference, bool isAmountDifference, ReturnBonusRule returnBonusRule, ConsBonusHistory consBonusHistory, long returnBonusHistoryID, long updateID, string updator, ReturnChannelType channel, bool isAliPay, bool isOnlyCheck = false, string remarks="", string returnSerialNo="", List<Mc.ClientUser.Service.ContractModel.ConsumePay> consumePayList = null);
    }
}
