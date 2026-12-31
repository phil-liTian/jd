using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.RMIS.Response.Product
{
    /// <summary>
    /// 获取门店商品sku信息接口 回参Model
    /// </summary>
    public class GetSkuInfos_Model
    {
        /// <summary>
        /// 门店编码
        /// </summary>
        public string c_store_id { get; set; }

        /// <summary>
        /// 商品编码
        /// </summary>
        public string c_gcode { get; set; }

        /// <summary>
        /// SKUId
        /// </summary>
        public string c_sku_id { get; set; }

        /// <summary>
        /// 库存数量
        /// </summary>
        public decimal c_number { get; set; }

        /// <summary>
        /// 零售价格
        /// </summary>
        public decimal c_price { get; set; }

        /// <summary>
        /// 促销价格
        /// </summary>
        public decimal c_price_disc { get; set; }

        /// <summary>
        /// 会员价格
        /// </summary>
        public decimal c_m_price { get; set; }

        /// <summary>
        /// 会员促销价格
        /// </summary>
        public decimal c_m_price_disc { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        public DateTime c_modified_dt { get; set; }
    }
}
