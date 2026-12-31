using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// 用户协议确认仓储
    /// </summary>
    public class UserAgreementConfirmationRepo : ClientUserBaseRepository_Mongo<UserAgreementConfirmation, long>
    {
    }
}
