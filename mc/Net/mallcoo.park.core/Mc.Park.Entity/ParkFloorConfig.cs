using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// cms楼层和第三方停车场楼层对应配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ParkFloorConfig
    {
        /// <summary>
        /// 第三方楼层
        /// </summary>
        public string Floor;

        /// <summary>
        /// cms楼层
        /// </summary>
        public string CmsFloor;
    }
}
