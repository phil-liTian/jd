using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    /// 活动二维码绑定记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TasteActQRBindRecord : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 下单人用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 三五好友 活动ID
        /// </summary>
        public string TacID { get; set; }

        /// <summary>
        /// 二维码唯一code参数
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 订单类型  1邮寄单 2出库单
        /// </summary>
        public int OrderType { get; set; }

        /// <summary>
        /// 订单ID type=1 定制单ID  type=2 出库单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单明细
        /// </summary>
        public long COrderDetailID { get; set; }


        /// <summary>
        /// 关联订单商品明细ID
        /// </summary>
        public long COrderSkuID { get; set; }


        /// <summary>
        /// 酒码
        /// </summary>
        public string BarCode { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }
    }
}
