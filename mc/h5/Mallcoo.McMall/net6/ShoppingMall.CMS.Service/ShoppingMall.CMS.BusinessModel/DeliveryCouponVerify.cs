using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class DeliveryCouponVerify
    {
        public long MallID { get; set; }

        public long ShopID { get; set; }

        public string OrderNo { get; set; }

        public string SVCode { get; set; }
        /// <summary>
        /// 需要核销的商品
        /// </summary>
        public List<VerifyMv> VerifyProducts { get; set; }

    }

    public class VerifyMv
    {

        public long OrderDetailId { get; set; }
        
        /// <summary>
        /// 核销数量
        /// </summary>
        public int Quantity { get; set; }

    }

}
