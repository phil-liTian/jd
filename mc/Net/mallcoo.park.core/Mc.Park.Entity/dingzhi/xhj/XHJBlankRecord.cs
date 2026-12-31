using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 新鸿基 - 白名单
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class XHJBlankRecord : IAutoIncr<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员等级名称
        /// </summary>
        public string CardTitle { get; set; }

        /// <summary>
        /// 会员卡等级ID
        /// </summary>
        public long CardTypeID { get; set; }

        /// <summary>
        /// 0:会员权益; 1:积分; 2:券;
        /// </summary>
        public int RecordType { get; set; }

        /// <summary>
        /// 状态（1|未使用，0|已使用）
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        public XHJBlankRecord()
        {
            CreateTime = DateTime.Now;
        }
    }
}
