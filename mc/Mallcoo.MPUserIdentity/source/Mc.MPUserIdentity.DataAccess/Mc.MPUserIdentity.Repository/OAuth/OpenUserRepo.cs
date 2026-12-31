using Mc.MPUserIdentity.OAuthEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Repository.OAuth
{
    /// <summary>
    /// 存储第三方平台用户ID
    /// </summary>
    public class OpenUserRepo : BaseRepository_Mongo<OpenUser, string>
    {
    }
}
