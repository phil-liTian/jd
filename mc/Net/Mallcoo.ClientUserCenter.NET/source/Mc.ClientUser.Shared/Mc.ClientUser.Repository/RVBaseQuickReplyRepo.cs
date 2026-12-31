using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.OutSourcing;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// 小票审核平台-标准快捷回复仓储
    /// </summary>
    public class RVBaseQuickReplyRepo : ClientUserBaseRepository_Mongo<RVBaseQuickReply, long>
    {
    }
}
