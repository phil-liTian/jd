using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace Mc.Custom.Entity
{
    /// <summary>
    /// 预出场记录表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PreExitRecord : Repository.IEntity.IEntity<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 车场ID
        /// </summary>
        public string ParkID { get; set; }

        /// <summary>
        /// 流水ID（用于关联识别图片上报）
        /// </summary>
        public string OrderID { get; set; }

        /// <summary>
        /// 通道ID
        /// </summary>
        public string EntranceID { get; set; }

        /// <summary>
        /// 车道方向 0入口 1出口
        /// </summary>
        public int InOutType { get; set; }

        /// <summary>
        /// 车牌号码
        /// </summary>
        public string CarNo { get; set; }

        /// <summary>
        /// 车牌类型：1、蓝牌 2、绿牌 3、黄牌 4、白牌 5、黑牌 6、其他
        /// </summary>
        public string CarType { get; set; }

        /// <summary>
        /// 凭证号
        /// </summary>
        public string VoucherNo { get; set; }

        /// <summary>
        /// 凭证类别 1-车牌，2-卡 默认：1
        /// </summary>
        public int VoucherType { get; set; }

        /// <summary>
        /// 识别时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EventTime { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }
}
