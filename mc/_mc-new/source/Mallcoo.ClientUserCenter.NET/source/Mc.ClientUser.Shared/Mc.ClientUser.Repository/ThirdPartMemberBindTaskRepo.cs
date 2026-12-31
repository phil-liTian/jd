

using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class ThirdPartMemberBindTaskRepo : BaseRepository.Mongo.ClientUserBaseRepository_Mongo<ThirdPartMemberBindTask, long>
    {
        
    }
}
