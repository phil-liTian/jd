using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.Task;

namespace Mc.ClientUser.Repository
{
    public class MallCardUpdateTaskRepo : ClientUserBaseRepository_Mongo<MallCardUpdateTask, long>
    {
    }
}
