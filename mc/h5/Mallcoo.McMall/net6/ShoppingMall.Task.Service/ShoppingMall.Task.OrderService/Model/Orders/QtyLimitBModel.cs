using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Model.Orders
{
    /// <summary>
    /// 商品限购数量检查Model
    /// </summary>
    public class QtyLimitBModel
    {
        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 购买数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 是否 限制购买数量
        /// </summary>
        public bool HasQtyLimit { get; set; }

        /// <summary>
        /// 限购类型
        /// </summary>
        public QtyLimitTypeEnum QtyLimitType { get; set; }

        /// <summary>
        /// 周期性限购类型
        /// </summary>
        public PeriodLimitTypeEnum PeriodLimitType { get; set; }

        /// <summary>
        /// 限购数量
        /// </summary>
        public int QtyLimit { get; set; }
    }
}
