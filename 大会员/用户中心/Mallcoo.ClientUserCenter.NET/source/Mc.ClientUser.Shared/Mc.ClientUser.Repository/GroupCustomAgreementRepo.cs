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
    /// 集团自定义协议仓储
    /// </summary>
    public class GroupCustomAgreementRepo : ClientUserBaseRepository_Mongo<GroupCustomAgreement, long>
    {
    }
}
