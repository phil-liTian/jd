using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// SMS消息列表日志
    /// </summary>
    public class SMSVCodeListLogRepo : ClientUserBaseRepository_Mongo<SMSVCodeListLog, long>
    {
        
    }
}
