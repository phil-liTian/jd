using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Content.Enum.CM;
using Mc.Content.Enum.Common;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.Content.Entity.CM
{
    /// <summary>
    /// 泊/取车信息
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ItemPark
    {

        /// <summary>
        /// 车牌号   
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 车位号   
        /// </summary>
        public string ParkNo { get; set; }

        /// <summary>
        /// 泊车/取车时间   
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ActionTime { get; set; }

      
    }
}
