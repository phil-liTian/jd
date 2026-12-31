using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    [BsonIgnoreExtraElements]
    public class IndexPageLog : IndexPage
    {
        /// <summary>
        /// 修改备注
        /// </summary>
        public string Remark { get; set; }
    }
}
