using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.Test
{
    [BsonIgnoreExtraElements]
    public class MobileBI
    {
        public long mallid { get; set; }
        public long mobile { get; set; }
    }
}
