using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Api.Response
{

    public class MallProductResponse
    { 
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品编号
        /// </summary>
        public string ProductCode { get; set; }
        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long  ShopID { get; set; }

        /// <summary>
        /// 商品来源
        /// </summary>
        public string ChannelName { get; set; }

   
        /// <summary>
        /// 状态名称
        /// </summary>
        public string StatusName { get; set; }

        public List<ProductSku> productSkus { get; set; }

    }

    public class ProductSku
    {
        /// <summary>
        /// 需支付价
        /// </summary>
        public decimal Price { get; set; }
        /// <summary>
        /// 需支付积分
        /// </summary>
        public decimal Points { get; set; }
        /// <summary>
        /// 规格名称
        /// </summary>
        public string PropertyValueNames { get; set; }
        /// <summary>
        /// 规格Id
        /// </summary>
        public string PropertyValueIds { get; set; }
        /// <summary>
        /// 库存
        /// </summary>
        public long StoreCount { get; set; }

    }
}
