using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.ReceiptDiscernBackTacticCenter
{
    public static class ReceiptDiscernBackTacticFactory
    {
        public static ReceiptDiscernBackTacticSuper HandlerFactory(long mallID)
        {
            return new Tactics.DefaultTac();
        }
    }
}
