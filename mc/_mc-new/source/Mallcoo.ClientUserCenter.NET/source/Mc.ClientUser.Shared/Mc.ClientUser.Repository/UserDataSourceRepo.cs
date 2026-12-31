
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    ///用户来源统计 临时表
    /// </summary>
    public class UserDataSourceRepo : ClientUserBaseRepository_Mongo<UserDataSource, string>
    {
    }
}
