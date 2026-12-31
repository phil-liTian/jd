using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.UpdateBonusCallBackTacticCenter
{
    public static class UpdateBonusCallBackTacticFactory
    {
        public static UpdateBonusCallBackTacticSuper HandlerFactory(long mallID,int bonusType)
        {
            switch (bonusType)
            {
                case 1:
                    return new Tactics.DefaultTac();
                case 2:
                    return new Tactics.CheckInBonusTac();
                default:
                    return null;
            }
        }
    }
}
