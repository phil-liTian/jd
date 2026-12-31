using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.PushMessageCallBackTacticCenter
{
    public static class PushMessageCallBackTacticFactory
    {
        public static PushMessageCallBackTacticSuper HandlerFactory(long mallID, int messageType)
        {
            switch (messageType)
            {
                case 1:
                    return new Tactics.DefaultTac();
                default:
                    return null;
            }
        }
    }
}
