using Mc.ClientUser.Entity;
using Mc.Mall.MP.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class QuickReplyRepo : ClientUserBase_OPLog_Repository_Mongo<QuickReply, long>
    {
    }
}
