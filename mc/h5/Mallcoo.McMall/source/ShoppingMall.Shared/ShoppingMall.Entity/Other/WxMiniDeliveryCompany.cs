using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 微信物流助手支持的快递公司
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxMiniDeliveryCompany: Repository.IEntity.IAutoIncr<long>
    {
        public WxMiniDeliveryCompany()
        {
            CreateTime=DateTime.Now;
            UpdateTime=DateTime.Now;
            Status = Status.Normal;
            ServiceTypes = new List<DeliveryServiceType>();
        }



        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 	快递公司 ID
        /// </summary>
        public string DeliveryID { get; set; }

        /// <summary>
        /// 快递公司名称
        /// </summary>
        public string DeliveryName { get; set; }

        /// <summary>
        /// 支持的服务类型
        /// </summary>
        public List<DeliveryServiceType> ServiceTypes { get; set; }


        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }


        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }


        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

    }

    /// <summary>
    /// 支持的服务类型
    /// </summary>
    public class DeliveryServiceType
    {

        /// <summary>
        /// 服务类型
        /// </summary>
        public int ServiceType { get; set; }

        /// <summary>
        /// 服务类型名称
        /// </summary>
        public string ServiceName { get; set; }
    }
}
