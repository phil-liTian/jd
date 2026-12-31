using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.BatchUploadMemberTagTacticCenter
{
    public static class BatchUploadMemberTagTacticFactory
    {
        public static BatchUploadMemberTagTacticSuper HandlerFactory(long mallID)
        {
            return new Tactics.DefaultTac();
        }
    }
}
