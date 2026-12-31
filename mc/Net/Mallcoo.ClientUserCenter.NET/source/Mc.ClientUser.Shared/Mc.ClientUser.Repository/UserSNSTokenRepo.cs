using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// SNS用户Token
    /// </summary>
    public class UserSNSTokenRepo : ClientUserBaseRepository_Mongo<UserSNSToken, long>
    {
       
    }
}
