using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxPayNew
{
    /// <summary>
    /// 申请资金出境请求参数
    /// </summary>
    public class ApplyFundOverseaRequest
    {

        /// <summary>
        ///商户出境单号
        /// </summary>
        public string out_order_id { get; set; }

        /// <summary>
        ///二级商户号
        /// </summary>
        public string sub_mchid { get; set; }

        /// <summary>
        /// 微信支付订单号
        /// </summary>
        public string transaction_id { get; set; }

        /// <summary>
        /// 出境金额，单位为分
        /// </summary>
        public long amount { get; set; }
        /// <summary>
        /// 境外收款币种
        /// </summary>
        public string foreign_currency { get; set; }

        /// <summary>
        /// 商品信息
        /// </summary>
        public List<WxFundOverseaGoodsInfo> goods_info { get; set; }

        /// <summary>
        /// 卖家信息
        /// </summary>
        public WxFundOverseaSellerInfo seller_info { get; set; }

        /// <summary>
        /// 物流信息
        /// </summary>
        public WxFundOverseaExpressInfo express_info { get; set; }

        /// <summary>
        /// 收款人信息
        /// </summary>
        public WxFundOverseaPayeeInfo payee_info { get; set; }
    }



    /// <summary>
    /// 商品信息
    /// </summary>
    public class WxFundOverseaGoodsInfo
    {
        /// <summary>
        /// 商品的名称
        /// </summary>
        public string goods_name { get; set; }

        /// <summary>
        /// 填写说明：商户自编的分类，可支持最短一级，最长二级的分类。如为二级类目，以/间隔
        /// </summary>
        public string goods_category { get; set; }

        /// <summary>
        /// 商品单价，单位：分
        /// </summary>
        public int goods_unit_price { get; set; }

        /// <summary>
        /// 商品的数量
        /// </summary>
        public int goods_quantity { get; set; }
    }

    /// <summary>
    /// 卖家信息
    /// </summary>
    public class WxFundOverseaSellerInfo
    {
        /// <summary>
        /// 境外卖家经营主体名称
        /// </summary>
        public string oversea_business_name { get; set; }

        /// <summary>
        /// 境外卖家店铺名称
        /// </summary>
        public string oversea_shop_name { get; set; }

        /// <summary>
        /// 商户系统内部的卖家ID
        /// </summary>
        public string seller_id { get; set; }
    }

    /// <summary>
    /// 物流信息
    /// </summary>
    public class WxFundOverseaExpressInfo
    {
        /// <summary>
        /// 物流单号
        /// </summary>
        public string courier_number { get; set; }

        /// <summary>
        /// 物流商名称
        /// </summary>
        public string express_company_name { get; set; }
    }

    /// <summary>
    /// 收款人信息
    /// </summary>
    public class WxFundOverseaPayeeInfo
    {
        /// <summary>
        /// 在接入微信支付资金出境服务时，由微信支付分配的收款人识别号
        /// </summary>
        public string payee_id { get; set; }
    }
}
