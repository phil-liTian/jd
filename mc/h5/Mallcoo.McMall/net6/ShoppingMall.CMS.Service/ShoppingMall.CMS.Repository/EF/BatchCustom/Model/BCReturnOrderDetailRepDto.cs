using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.EF.BatchCustom.Model
{
    /// <summary>
    /// 退款单明细
    /// </summary>
    public class BCReturnOrderDetailRepDto
    {

        /// <summary>
        /// 退款单ID
        /// </summary>
        public long ReturnOrderID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// sku名称
        /// </summary>
        public string SkuName { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 商品价格
        /// </summary>
        public decimal SumPrice { get; set; }


        /// <summary>
        /// 订单实付
        /// </summary>
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// 订单积分
        /// </summary>
        public decimal TotalPoints { get; set; }


        /// <summary>
        /// 实退酒币
        /// </summary>
        public decimal BackPoints { get; set; }

        /// <summary>
        /// 实退金额
        /// </summary>
        public decimal BackPrice { get; set; }
    }
}
