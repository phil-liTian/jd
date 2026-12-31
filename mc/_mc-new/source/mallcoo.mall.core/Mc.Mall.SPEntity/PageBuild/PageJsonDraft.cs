using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity.PageBuild
{
    /// <summary>
    /// 草稿对应的PageJson数据
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PageJsonDraft:PageJson
    {
    }
}
