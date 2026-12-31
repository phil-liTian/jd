using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sqltomongo
{
    [BsonIgnoreExtraElements]
    public class Mall_CRM
    {/// <summary>
     /// 子集团ID
     /// </summary>
        public long SubGroupID { get; set; }
        public long RefID { get; set; }
        public string OutID { get; set; }
        public long _id { get; set; }

    }
}
