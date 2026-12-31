using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.AliPay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// SNS用户
    /// </summary>
    public class AliPayPrivilegeRepo : ClientUserBaseRepository_Mongo<AliPayPrivilege, long>
    {
    }
}
