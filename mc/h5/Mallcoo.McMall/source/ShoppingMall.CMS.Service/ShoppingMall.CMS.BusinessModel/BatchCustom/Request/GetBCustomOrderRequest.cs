using ShoppingMall.Enum.BatchCustom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.BatchCustom
{
    /// <summary>
    /// 获取批量下单列表接口
    /// </summary>
    public class GetBCustomOrderRequest:PageBase
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 批量下单编号
        /// </summary>
        public string BCOrderNo { get; set; }

        /// <summary>
        /// 下单人昵称
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 下单人手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        ///  0|全部 1|线上支付 2|线下支付
        /// </summary>
        public int PayType { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public BCOrderStatus OrderStatus { get; set; }

        /// <summary>
        /// 1 退款中 10 已退款
        /// </summary>
        public int BCReturnStatus { get; set; }
    }
}
