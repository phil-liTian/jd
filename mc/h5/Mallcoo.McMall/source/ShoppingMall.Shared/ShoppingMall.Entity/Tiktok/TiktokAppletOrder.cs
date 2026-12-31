using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Tiktok
{
    /// <summary>
    /// 抖音小程序订单ID
    /// 当前仅在预下单节点接口时生成
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TiktokAppletOrder : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        public TiktokAppletOrder()
        {
            Status = Status.Normal;
        }

        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///猫酷订单ID
        /// </summary>
        public long OrderID { get; set; }


        /// <summary>
        /// 猫酷订单明细ID
        /// </summary>
        public long OrderDetailID { get; set; }

        /// <summary>
        /// 抖音侧订单ID
        /// </summary>
        public string TiktokOrderID { get; set; }

        /// <summary>
        /// 小程序AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 用户 OpenID
        /// </summary>
        public string OpenID { get; set; }

        /// <summary>
        /// 抖音侧 orderItem id 与quantity对应
        /// </summary>
        public List<string> ItemOrderIdList { get; set; }

        /// <summary>
        /// 子单信息
        /// </summary>
        public List<ItemOrderInfo> ItemOrderInfoList { get; set; }

        /// <summary>
        /// 用户的 UnionID
        /// </summary>
        public string UnionID { get; set; }

        /// <summary>
        /// 过期时间 s
        /// </summary>
        public long ExpireTime { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }
    }

    /// <summary>
    /// 子订单信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ItemOrderInfo
    {
        /// <summary>
        /// 子单ID
        /// </summary>
        public string ItemOrderId { get; set; }

        /// <summary>
        /// 价格 单位分
        /// </summary>
        public long price { get; set; }
    }
}
