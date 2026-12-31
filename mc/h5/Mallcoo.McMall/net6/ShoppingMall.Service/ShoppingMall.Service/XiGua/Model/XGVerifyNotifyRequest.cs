using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.XiGua
{
    /// <summary>
    /// 西瓜券核销通知
    /// </summary>
    public class XGVerifyNotifyRequest
    {

        /// <summary>
        /// 核销券名称
        /// </summary>
        public string CouponName { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public string CouponId { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string CouponNo { get; set; }

        /// <summary>
        /// 核销状态   true：核销 ，false：撤销
        /// </summary>
        public bool Status { get; set; }

        /// <summary>
        /// 支付订单号-西瓜侧支付订单号
        /// </summary>
        public string PaymentOrderId { get; set; }

        /// <summary>
        /// 核销唯一号 --业务单号outBizNo+"_"+品牌ID
        /// </summary>
        public string WriteOffNo { get; set; }

        /// <summary>
        /// 实付金额 --优惠后用户实际支付金额
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// 订单优惠前总额--订单原价
        /// </summary>
        public decimal TotalOrderAmount { get; set; }

        /// <summary>
        /// 券抵扣金额
        /// </summary>
        public decimal VoucherDeductionmount { get; set; }

        /// <summary>
        /// 核销商场ID--猫酷商场代码，参考猫酷商场代码表
        /// </summary>
        public string MallCode { get; set; }

        /// <summary>
        /// 品牌名称 --券所属品牌名称，注意不是ID
        /// </summary>
        public string BrandName { get; set; }

        /// <summary>
        /// 支付时间-- 订单支付完成时间,格式 yyyy-MM-dd HH:mm:ss
        /// </summary>
        public string PayTime { get; set; }

    }
}
