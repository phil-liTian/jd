using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.RMIS.Response.Product
{
    /// <summary>
    /// 获取门店商品价格库存 回参DTO
    /// </summary>
    public class GetPriceAndStoreResponse : RMIS_BasePageResponseModel
    {
        public List<GetPriceAndStore> ReturnObject { get; set; }
    }

    public class GetPriceAndStore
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
        /// 商品条码（可能为空）
        /// </summary>
        public string c_barcode { get; set; }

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
        /// 库存数量
        /// </summary>
        public decimal c_number { get; set; }
    }
}
