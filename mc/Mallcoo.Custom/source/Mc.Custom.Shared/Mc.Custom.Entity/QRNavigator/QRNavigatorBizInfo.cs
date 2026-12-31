using Mc.Custom.Code;
using MongoDB.Bson.Serialization.Attributes;
using System;
using Mc.Mall.Enum;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.QRNavigator
{
    /// <summary>
    /// 二维码导航
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class QRNavigatorBizInfo : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 铺位ID
        /// </summary>
        public long bizId { get; set; }
        /// <summary>
        /// 铺位类型
        /// </summary>
        public long bizType { get; set; }

        public long floorId { get; set; }

        public string floorName { get; set; }
        public string doorNo { get; set; }
        /// <summary>
        /// 所在地图区域ID
        /// </summary>
        public string mapAreaId { get; set; }
        /// <summary>
        /// name
        /// </summary>
        public string name { get; set; }

        public float dx { get; set; }
        public float dy { get; set; }

    }


}
