using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.CheckIn
{
    [BsonIgnoreExtraElements]
    public class CheckinCheck3 : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        public long MallID { get; set; }
        //public string Time { get; set; }
        public long UID { get; set; }
        public int Count { get; set; }
        public string Mobile { get; set; }
        public double TotalBonus { get; set; }
        public double Bonus { get; set; }
    }
}
