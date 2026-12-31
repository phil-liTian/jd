using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService
{
    public static class ConsumeBonusCallBackTacticFactory
    {
        public static ConsumeBonusCallBackTacticSuper HandlerFactory(long mallID, ConsBonusOrigin origin)
        {
            switch (origin)
            {
                case ConsBonusOrigin.PhotoBonus:
                    return new Tactics.PhotoBonusTac();
                case ConsBonusOrigin.CRMRecord:
                    return new Tactics.CRMRecordTac();
                case ConsBonusOrigin.TMallCloudMall:
                    return new Tactics.TMallCloudMallTac();
                default:
                    return null;
            }
        }
    }
}
