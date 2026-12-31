using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 同一时段参与的商品或商户id 集合
    /// </summary>
    public class MemberSamePeriodDTO
    {
        /// <summary>
        /// 已参与的商户ID集合
        /// </summary>
        public List<long> ShopIDList { get; set; }

        /// <summary>
        /// 已参与商品集合
        /// </summary>
        public List<SamePeriodProductDTO> ProductList { get; set; }

        public MemberSamePeriodDTO() {
            ShopIDList = new List<long>();
            ProductList = new List<SamePeriodProductDTO>();
        }
    }

    public class SamePeriodProductDTO { 
    

        /// <summary>
        /// 商品sku 
        /// </summary>
        public string SkuID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }


        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopID { get; set; }

    }
}
