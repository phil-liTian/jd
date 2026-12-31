using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.BatchUploadOpenCardTacticCenter
{
    public static class BatchUploadOpenCardTacticFactory
    {
        public static BatchUploadOpenCardTacticSuper HandlerFactory(long mallID)
        {
            return new Tactics.DefaultTac();
        }
    }
}
