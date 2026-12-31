using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity
{
    public class GoodsTagConfig : IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// GoodsTag
        /// </summary>
        public string GoodsTag { get; set; }

        /// <summary>
        /// 允许的商场ID列表
        /// </summary>
        public long[] MallIds { get; set; }
        /// <summary>
        /// 允许的应用ID列表
        /// </summary>
        public int[] AppIds { get; set; }
        /// <summary>
        /// GoodsTag类型
        /// </summary>
        public GoodsTagType Type { get; set; }
        /// <summary>
        /// 享受次数限制
        /// </summary>
        public int EnjoyLimit { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BeginTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }
        /// <summary>
        /// 支付平台类型
        /// </summary>
        public PayPlatformType PayPlatformType { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 用户人数
        /// </summary>
        public int UserNumber { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdateID { get; set; }
        /// <summary>
        /// 更新人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public BaseConfigStatus Status { get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        public int Version { get; set; }


        public GoodsTagConfig()
        {
            BeginTime = DateTime.Now;
            EndTime = DateTime.Now.AddMonths(1);
        }
    }
}
