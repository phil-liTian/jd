using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XC
{
    /// <summary>
    /// 品牌活动
    /// </summary>
    public class BrandActivity
    {
        /// <summary>
        /// 商铺logo
        /// </summary>
        public string ShopLogo { get; set; }
        /// <summary>
        /// 商铺名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 请求商品的地址
        /// </summary>
        public string CommodityUrl { get; set; }
        /// <summary>
        /// 请求商品的报文
        /// </summary>
        public string PostData { get; set; }
        /// <summary>
        /// 请求商品时是否需要分页
        /// </summary>
        public bool HasPage { get; set; } = false;
        /// <summary>
        /// 商品数据来源
        /// </summary>
        public string Commodityource { get; set; }
    }
    /// <summary>
    /// 商品信息
    /// </summary>
    public class Commodity:ImageInfo
    {
        /// <summary>
        /// 价格
        /// </summary>
        public decimal Price { get; set; }
    }
}
