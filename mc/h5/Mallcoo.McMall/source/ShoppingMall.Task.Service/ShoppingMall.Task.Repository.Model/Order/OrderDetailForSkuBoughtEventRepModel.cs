using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Model
{
    public class OrderDetailForSkuBoughtEventRepModel
    {
        public long Id { get; set; }
        public long MallId { get; set; }
        public long OrderId { get; set; }
        public string OrderNo { get; set; }
        public long ProductId { get; set; }

        public string PropertyValueIds { get; set; }
        public string PropertyValueNames { get; set; }
        public int Quantity { get; set; }
        public decimal SubTotalPrice { get; set; }
        public decimal SubTotalPoints { get; set; }

        /// <summary>
        /// 小计2；SubTotalPrice(小计) - BackPrice(退款金额)
        /// </summary>
        public double SubTotalPrice2 { get; set; }

        /// <summary>
        /// 小计总折扣积分2；小计总抵扣积分1(SubTotalPoints) - BackPoints(退还抵扣积分)
        /// </summary>
        public double SubTotalPoints2 { get; set; }
    }
}
