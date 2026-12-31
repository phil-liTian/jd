namespace Mc.PayCenter.Protocol.FundOversea
{
    /// <summary>
    /// 资金出境信息完善
    /// </summary>
    public class OrderFundOverseaMsgCompleteRequest : PayOrderBase,IRequestValidate
    {
        /// <summary>
        /// 业务订单出境订单号
        /// </summary>
        public string FundOverseaOrderNo { get; set; }

        /// <summary>
        /// 商品信息
        /// </summary>
        public OrderFundOverseaGoodsInfo GoodsInfo { get; set; }

        /// <summary>
        /// 物流信息
        /// </summary>
        public OrderFundOverseaExpressInfo ExpressInfo { get; set; }

        /// <summary>
        /// 卖家信息
        /// </summary>
        public OrderFundOverseaSellerInfo SellerInfo { get; set; }


        /// <summary>
        /// 收款人信息
        /// </summary>
        public OrderFundOverseaPayeeInfo PayeeInfo { get; set; }


        /// <summary>
        /// 校验参数
        /// </summary>
        /// <returns></returns>
        public bool Validate()
        {
            if (string.IsNullOrEmpty(OrderNo) || MallId <= 0)
            {
                return false;
            }

            if (string.IsNullOrEmpty(FundOverseaOrderNo))
            {
                return false;
            }
            return true;
        }
    }

    /// <summary>
    /// 商品信息
    /// </summary>
    public class OrderFundOverseaGoodsInfo
    {
        /// <summary>
        /// 商品的名称
        /// </summary>
        public string GoodsName { get; set; }

        /// <summary>
        /// 填写说明：商户自编的分类，可支持最短一级，最长二级的分类。如为二级类目，以/间隔
        /// </summary>
        public string GoodsCategory { get; set; }

        /// <summary>
        /// 商品单价，单位：分
        /// </summary>
        public int GoodsUnitPrice { get; set; }

        /// <summary>
        /// 商品的数量
        /// </summary>
        public int GoodsQuanity { get; set; }
    }

    /// <summary>
    /// 卖家信息
    /// </summary>
    public class OrderFundOverseaSellerInfo
    {
        /// <summary>
        /// 境外卖家经营主体名称
        /// </summary>
        public string OverseaBusinessName { get; set; }

        /// <summary>
        /// 境外卖家店铺名称
        /// </summary>
        public string OverseaShopName { get; set; }

        /// <summary>
        /// 商户系统内部的卖家ID
        /// </summary>
        public string SellerId { get; set; }
    }

    /// <summary>
    /// 物流信息
    /// </summary>
    public class OrderFundOverseaExpressInfo
    {
        /// <summary>
        /// 物流单号
        /// </summary>
        public string CourierNumber { get; set; }

        /// <summary>
        /// 物流商名称
        /// </summary>
        public string ExpressCompanyName { get; set; }
    }

    /// <summary>
    /// 收款人信息
    /// </summary>
    public class OrderFundOverseaPayeeInfo
    {
        /// <summary>
        /// 在接入微信支付资金出境服务时，由微信支付分配的收款人识别号
        /// </summary>
        public string PayeeId { get; set; }
    }
}
