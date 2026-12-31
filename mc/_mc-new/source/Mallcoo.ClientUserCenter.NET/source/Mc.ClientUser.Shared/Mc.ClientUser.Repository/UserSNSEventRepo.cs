using Mc.ClientUser.BaseRepository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;

namespace Mc.ClientUser.Repository
{
    public class UserSNSEventRepo : ClientUserBaseRepository_Mongo<WXUserSNSEvent, long>
    {
    }
}
