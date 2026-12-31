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
    public class MallQueueConfig : IAutoIncr<long>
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
        /// 是否支持排号
        /// </summary>
        public bool IsQueueUp { get; set; }

        /// <summary>
        /// 是否支持订座
        /// </summary>
        public bool IsBook { get; set; }

        /// <summary>
        /// 是否支持订座
        /// </summary>
        public bool IsOrderDishes { get; set; }

        /// <summary>
        /// 排号平台
        /// </summary>
        public QueuePlatForm QueuePlatForm { get; set; }

        /// <summary>
        /// 菜系业态
        /// </summary>
        public List<Cuisine> CuisineList { get; set; }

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
        /// <summary>
        /// 排序规则
        /// </summary>
        public List<OrderItem> OrderRules { get; set; }
    }

    public class Cuisine
    {
        /// <summary>
        /// 菜系名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 业态ID 一级
        /// </summary>
        public int CommercialTypeID { get; set; }

        /// <summary>
        /// 业态名称 一级
        /// </summary>
        public string CommercialTypeName { get; set; }
        /// <summary>
        /// 业态ID 二级
        /// </summary>
        public int SubCommercialTypeID { get; set; }

        /// <summary>
        /// 业态名称 二级
        /// </summary>
        public string SubCommercialTypeName { get; set; }

        /// <summary>
        /// 排序字段、权重
        /// </summary>
        public int Rank { get; set; }
    }

    public class OrderItem
    {
        public int Key { get; set; }
        public string Name { get; set; }
        public bool IsSelected { get; set; }
        public bool IsDefault { get; set; }

        public OrderItem()
        {
            IsSelected = true;
        }
    }
}
