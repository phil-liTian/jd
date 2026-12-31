using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.BatchUploadUpdateMemberTacticCenter
{
    public static class BatchUploadUpdateMemberTacticFactory
    {
        public static BatchUploadUpdateMemberTacticSuper HandlerFactory(long mallID)
        {
            return new Tactics.DefaultTac();
        }
    }
}
