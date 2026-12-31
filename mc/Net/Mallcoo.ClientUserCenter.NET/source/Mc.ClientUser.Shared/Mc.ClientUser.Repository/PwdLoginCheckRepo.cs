
using Mc.ClientUser.Entity;
using Mc.ClientUser.BaseRepository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using MongoDB.Driver;
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// 密码登陆验证仓储
    /// </summary>
    public class PwdLoginCheckRepo : ClientUserBaseRepository_Mongo<Mc.ClientUser.Entity.PwdLoginCheck, long>
    {
        
    }
}
