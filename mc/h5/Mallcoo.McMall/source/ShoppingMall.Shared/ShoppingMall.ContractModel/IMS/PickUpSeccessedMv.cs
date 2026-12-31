using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.IMS
{
    public class PickUpSeccessedMv
    {
        public long MallID { get; set; }

        public long ShopID { get; set; }

        public long UserID { get; set; }

        public long OrderID { get; set; }

        /// <summary>
        /// 产品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 自提核销时间
        /// </summary>
        public string PickUpEndDate { get; set; }

        /// <summary>
        /// 提货数量
        /// </summary>
        public long PickUpQuantity { get; set; }

        /// <summary>
        /// 被核销商品总销售价
        /// </summary>
        public decimal SalePrice { get; set; }

        /// <summary>
        /// 被核销商品总实付金额
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 被核销商品总实付积分
        /// </summary>
        public decimal Points { get; set; }
    }
}
