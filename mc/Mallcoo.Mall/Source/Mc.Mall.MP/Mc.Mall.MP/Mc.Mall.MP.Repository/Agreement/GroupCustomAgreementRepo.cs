using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Mc.Mall.MP.Repository;
using Mc.ClientUser.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.Mall.MP.Repository
{
    /// <summary>
    /// 集团自定义协议2.0仓储
    /// </summary>
    public class GroupCustomAgreementRepo : ClientUserBase_OPLog_Repository_Mongo<GroupCustomAgreement, long>
    {
        
    }
}
