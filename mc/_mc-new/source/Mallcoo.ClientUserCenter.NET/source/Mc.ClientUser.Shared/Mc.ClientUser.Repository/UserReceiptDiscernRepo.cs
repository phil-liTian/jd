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
    /// SNS用户
    /// </summary>
    public class UserReceiptDiscernRepo : ClientUserBaseRepository_Mongo<UserReceiptDiscern, long>
    {
    }
}
