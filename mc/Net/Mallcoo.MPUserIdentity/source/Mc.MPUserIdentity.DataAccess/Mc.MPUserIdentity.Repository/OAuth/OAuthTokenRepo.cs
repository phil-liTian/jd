using Mc.MPUserIdentity.OAuthEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Repository.OAuth
{
    /// <summary>
    /// 令牌表
    /// </summary>
    public class OAuthTokenRepo : BaseRepository_Mongo<OAuthToken, string>
    {
    }
}
