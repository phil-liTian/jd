
using Mc.Park.Enum;
using Mc.Park.Enum.QualificationDiscount;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity.QualificationDiscount
{
    /// <summary>
    /// 记录状态
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ZGDiscountUseInfo : IEntity<string>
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
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 游客身份标识
        /// </summary>
        public string UUID { get; set; }

        /// <summary>
        /// 业务类型
        /// </summary>
        public BusiType BusiType { get; set; }

        /// <summary>
        /// 业务场景ID
        /// </summary>
        public SceneType SceneID { get; set; }

        /// <summary>
        /// 业务内容ID
        /// </summary>
        public string BusinessID { get; set; }

        /// <summary>
        /// 记录使用状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 记录状态
        /// </summary>
        public bool IsDel { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 核销标识
        /// </summary>
        public string SerialNo { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public ZGDiscountUseInfo()
        {
            CreateTime = DateTime.Now.Date;
        }
    }

}
