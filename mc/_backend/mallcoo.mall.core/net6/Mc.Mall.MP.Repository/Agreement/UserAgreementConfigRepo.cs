using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Mc.Mall.MP.Repository;
using Mc.ClientUser.Entity;
using MongoDB.Driver;

namespace Mc.Mall.MP.Repository
{
    /// <summary>
    /// 用户协议配置仓储
    /// </summary>
    public class UserAgreementConfigRepo : ClientUserBase_OPLog_Repository_Mongo<UserAgreementConfig, long>
    {
    }
}
