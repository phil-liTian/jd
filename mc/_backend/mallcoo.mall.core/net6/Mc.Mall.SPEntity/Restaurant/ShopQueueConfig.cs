using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    [BsonIgnoreExtraElements]
    public class ShopQueueConfig : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>

        public string ShopName { get; set; }

        /// <summary>
        /// 第三方商户ID
        /// </summary>
        public string ThirdPartyShopID { get; set; }

        /// <summary>
        /// 营业时间段1
        /// </summary>
        public string OperationTime1 { get; set; }

        /// <summary>
        /// 营业时间段2
        /// </summary>
        public string OperationTime2 { get; set; }

        /// <summary>
        /// 营业时间类型
        /// </summary>
        public OperatingType OperatingType { get; set; }

        /// <summary>
        /// 排号平台
        /// </summary>
        //public QueuePlatForm QueuePlatForm { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }
        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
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
    }
}
