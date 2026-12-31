using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.Entity.MallExtentionConfig;
using Mc.Mall.Enum;
using Mc.Custom.Entity.YDYun;

namespace Mc.Custom.MP.Repository
{
    /// <summary>
    /// 关键字配置仓储
    /// </summary>
    public class KeywordRepository : CustomBaseRepository_Mongo<Keyword, long>
    {
    }
}
