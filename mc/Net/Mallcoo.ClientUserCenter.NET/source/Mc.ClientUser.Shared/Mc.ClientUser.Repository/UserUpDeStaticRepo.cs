using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.Statistics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class UserUpDeStaticRepo: ClientUserBaseRepository_Mongo<UserUpDeStatic, string>
    {
    }
}
