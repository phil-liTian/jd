using Mc.Custom.Enum.Community;
using Mc.Custom.Enum.XYTGH;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.YJHJ
{
    /// <summary>
    /// 宜家荟聚 车牌已使用权益记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class YJHJPlateRightsRecord : LIDEntity
    {
        /// <summary>
        /// 权益记录编号
        /// </summary>
        public string RecordNo { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }
        /// <summary>
        ///写入/使用时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///使用时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UseTime { get; set; }

        /// <summary>
        /// 使用状态
        /// </summary>
        public UseStatus UseStatus { get; set; }

        /// <summary>
        /// 优惠金额（记录时的设置金额）
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        ///撤销/回滚时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ReturnTime { get; set; }

    }

}
