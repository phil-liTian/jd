using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity
{
    /// <summary>
    /// 退款单详情
    /// </summary>
    public class RefundOrderItem : IAutoIncr<long>
    {
        public long ID { get; set; }
        /// <summary>
        /// 订单详情Id
        /// </summary>
        public string OrderItemId { get; set; }
        /// <summary>
        /// 退款单Id
        /// </summary>
        public string RefundOrderId { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
    }
}
