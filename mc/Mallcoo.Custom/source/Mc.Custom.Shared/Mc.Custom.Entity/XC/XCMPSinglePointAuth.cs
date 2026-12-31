using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.XC
{
    public class XCMPSinglePointAuth : LBaseMPEntity
    {
        /// <summary>
        /// 新城AccountID
        /// </summary>
        public string AccountID { get; set; }
        public string Ticket { get; set; }
        /// <summary>
        /// 过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExpiredTime { get; set; }
    }
}
