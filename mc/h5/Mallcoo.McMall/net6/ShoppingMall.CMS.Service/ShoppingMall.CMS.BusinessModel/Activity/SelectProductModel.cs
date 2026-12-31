using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class SelectProductModel
    {
        public List<SelectProductItem> Products { get; set; }
      
        /// <summary>
        /// 商品总数量
        /// </summary>
        public int Total { get; set; }
        public SelectProductModel() {
            Products = new List<SelectProductItem>();
        }
    }

    public class SelectProductItem {

        public long MallID { get; set; }

        public long GroupID { get; set; }   

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品Code
        /// </summary>
        public string ProductCode { get; set; }

        /// <summary>
        /// 商品Name
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品图片原始url
        /// </summary>
        public string PhotoUrl { get; set; }

        /// <summary>
        /// 商品图片完整url
        /// </summary>
        public string PhotoFullUrl { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 规格销售价
        /// </summary>
        public decimal SumPrice { get; set; }

        /// <summary>
        /// 规格ID
        /// </summary>
        public long SpecID { get; set; }

        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 规格名称
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 规格库存
        /// </summary>
        public long StoreCount { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 是否已经参与
        /// </summary>
        public bool IsJoin { get; set; }
    }
}
