
using Mc.ClientUser.Business.BonusTacticCenter.Tactics;
using Mc.ClientUser.Enum;
using Mc.ClientUser.ThirdPartAgent;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.BonusTacticCenter
{
    public class BonusTacticFactary
    {
        public static async Task<BonusTacticSuper> HandlerFactory(long mallID, BonusAction action, bool isOnlyCkeck = false, bool isrollback = false)
        {
            if (mallID < 10000)
            {
                return new APITac();
            }
            if (isrollback)
            {
                return new RollBackTac();
            }
            switch (action)
            {
                case BonusAction.Activity:
                case BonusAction.Groupon:
                case BonusAction.NewUser:
                case BonusAction.MobileVeryCode:
                case BonusAction.PersonInfo:
                    return new ActiveTac();
                case BonusAction.Cost:
                case BonusAction.CostScan:
                case BonusAction.CostPhotograph:
                    var userhelper = await ThirdPartContext.GetUserHelper(mallID);
                    if (await userhelper.CRMType(mallID) == 3)
                    {
                        return new CRM2_CosumeTac();
                    }
                    else if (await userhelper.CRMType(mallID) == 2)
                    {
                        return new CRM0_CosumeTac();
                    }
                    else if (await userhelper.CRMType(mallID) == 4)
                    {
                        return new CRM2_Local_CosumeTac();
                    }
                    else if (await userhelper.CRMType(mallID) == 5)
                    {
                        return new CRM3_Local_CosumeTac();
                    }
                    else if (await userhelper.CRMType(mallID) == 1)
                    {
                        return new CRM1_ConsumeTac();
                    }
                    else if (await userhelper.CRMType(mallID) == 6)
                    {
                        return new CRM3_CosumeTac();
                    }
                    else
                    {
                        return new CRM1_ConsumeTac();
                    }


                case BonusAction.SignIn:
                    return new CheckInTac();
                case BonusAction.ParkFeeMianmi_Redu:
                    return new ParkFeeMianmiTac();
                ////pos盒子消费
                //case BonusAction.PosCost:
                //    return new PosBoxSpendTac();
                default:
                    return new BasicTac();
            }

        }
    }
}
