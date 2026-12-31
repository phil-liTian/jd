using Mallcoo.Lib.Enum;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    /// <summary>
    /// 提交订单 传入实体
    /// </summary>
    public class OrderSubmitBModel
    {
        public long MallID { get; set; }
        public long UserID { get; set; }
        public string UserName { get; set; }
        public string Mobile { get; set; }
        /// <summary>
        /// 用户用户购物车IDs
        /// </summary>
        public string ShoppingCartIdsStr { get; set; }
        /// <summary>
        /// 用户收货地址ID
        /// </summary>
        public long? AddrId { get; set; }


        #region 发票信息
        /// <summary>
        /// 发票抬头
        /// </summary>
        public string InvoiceTitle { get; set; }
        /// <summary>
        /// 发票内容
        /// </summary>
        public string InvoiceContent { get; set; }
        /// <summary>
        /// 发票类别
        /// </summary>
        public InvoiceTitleType? invoiceTitleType { get; set; }
        #endregion
        /// <summary>
        /// 支付方式1
        /// </summary>
        public PayType PayType { get; set; }
        /// <summary>
        /// 支付方式2（混合支付时，此列有值）
        /// </summary>
        public PayType? PayType2 { get; set; }

        public List<OrderProductSModel> productModelList

    }
}
