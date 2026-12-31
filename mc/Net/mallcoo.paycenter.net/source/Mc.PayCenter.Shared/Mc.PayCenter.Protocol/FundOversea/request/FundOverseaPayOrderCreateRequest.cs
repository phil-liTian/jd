using System.Collections.Generic;

namespace Mc.PayCenter.Protocol.FundOversea
{
    /// <summary>
    /// 资金出境单创建请求参数
    /// </summary>
    public class FundOverseaPayOrderCreateRequest : PayOrderBase, IRequestValidate
    {
        /// <summary>
        /// 业务订单出境订单号
        /// </summary>
        public string FundOverseaOrderNo { get; set; }

        /// <summary>
        /// 应用类型（交易中心）
        /// </summary>
        public int PayTarget { get; set; }
        /// <summary>
        /// 出境金额
        /// </summary>
        public long Amount { get; set; }

        /// <summary>
        /// 商品信息
        /// </summary>
        public List<OrderFundOverseaGoodsInfo> GoodsInfoList { get; set; }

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
            if (string.IsNullOrEmpty(OrderNo) || MallId <= 0 || Amount <= 0)
            {
                return false;
            }

            if (string.IsNullOrEmpty(FundOverseaOrderNo))
            {
                return false;
            }


            if (GoodsInfoList == null || GoodsInfoList.Count <= 0)
            {
                return false;
            }

            if (ExpressInfo == null)
            {
                return false;
            }
            return true;
        }
    }
}
