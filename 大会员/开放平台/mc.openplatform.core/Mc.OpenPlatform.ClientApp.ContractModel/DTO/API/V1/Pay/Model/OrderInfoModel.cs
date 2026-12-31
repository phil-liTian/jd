using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/****************************************************************

*   作者：景江涛
*   创建时间：2017/11/9 16:32:57
*   描述说明：
*
*   修改历史：
*

*****************************************************************/

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Pay.Model
{
    public class OrderInfoModel
    {
        /// <summary>
        /// 订单金额
        /// </summary>
        public int Amount { get; set; }
        /// <summary>
        /// 收银员
        /// </summary>
        public string CashierID { get; set; }
        /// <summary>
        /// 优惠券信息
        /// </summary>
        public List<Entity.Coupon> CouponList { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatTime { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        public string DevShopID { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string MallCardNo { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderID { get; set; }
        /// <summary>
        /// 应付金额
        /// </summary>
        public int PayableAmount { get; set; }
        /// <summary>
        /// 支付金额
        /// </summary>
        public int PaymentAmount { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int PayMethod { get; set; }
        /// <summary>
        /// /支付时间
        /// </summary>
        public DateTime PayTime { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public int PayType { get; set; }
        /// <summary>
        /// 外部订单号
        /// </summary>
        public string PosOrderID { get; set; }
        /// <summary>
        /// 终端号
        /// </summary>
        public string PostID { get; set; }
        /// <summary>
        /// 支付状态
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 总优惠金额
        /// </summary>
        public int TotalDiscount { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }

    }
}
