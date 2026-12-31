using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.AliPay;
using Mallcoo.BzLog;
using System.Linq.Expressions;
using MongoDB.Bson;
using Mallcoo.BzLog.AOP;
using Mallcoo.BzLog.Enum;
using Mc.ClientUser.Entity.WinXin;

namespace Mc.ClientUser.Repository
{
    public class WxMemberJoinMallConfigRepo : ClientUserBaseRepository_Mongo<WxMemberJoinMallConfig, long>
    {
        
    }
    
}
