using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    /// 商品定制活动数据统计表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomActivityStatistics : BaseEntity,  Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 关联活动Id
        /// </summary>
        public long ActID { get; set; }

        /// <summary>
        /// 活动类型
        /// </summary>
        public ActTypeEnum ActType { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 订单笔数
        /// </summary>
        public int OrderNumber { get; set; }

        /// <summary>
        /// 总交易额
        /// </summary>
        public double OrderAmount { get; set; }


        /// <summary>
        /// 上线状态
        /// </summary>
        public bool IsOnline { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CustomActivityStatistics()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
            ActType = ActTypeEnum.Normal;
        }
    }
}
