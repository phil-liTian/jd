using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.CheckIn;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class CheckinUniqueIndexRepo : ClientUserBaseRepository_Mongo<CheckinUniqueIndex, string>
    {
    }
}
