using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Response
{
    /// <summary>
    ///  员工代下单-查询定制sku信息和定制数量
    /// </summary>
    public class GetStaffCustomDetailModel
    {
        /// <summary>
        /// 订货单价
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 电商商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 定制数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 电商商品Sku ID
        /// </summary>
        public string RefSkuID { get; set; }

        /// <summary>
        /// 分销商品规格ID
        /// </summary>
        public long SkuID { get; set; }
    }
}
