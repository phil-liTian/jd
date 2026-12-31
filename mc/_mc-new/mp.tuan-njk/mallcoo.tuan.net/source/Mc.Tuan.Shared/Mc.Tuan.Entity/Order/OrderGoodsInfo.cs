using Mc.Tuan.Enum;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity
{
    /// <summary>
    /// 订单商品信息
    /// </summary>
    public class OrderGoodsInfo : Extend,IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 订单Id
        /// </summary>
        public string OrderItemId { get; set; }
        /// <summary>
        /// 用户Id
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 团购Id
        /// </summary>
        public long TuanId { get; set; }
        /// <summary>
        /// 投放Id
        /// </summary>
        public long CouponPutId { get; set; }
        /// <summary>
        /// 卡券Id
        /// </summary>
        public long CouponId { get; set; }
        /// <summary>
        /// 卡券名称
        /// </summary>
        public string CouponName { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
    }
}
