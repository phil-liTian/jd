using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park.Model
{
    public class PayOrder
    {
        /// <summary>
        /// 猫酷订单交易编号
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 第三方支付交易编号（全额抵扣为字符串空）
        /// </summary>
        public string PaymentTradeNo { get; set; }

        /// <summary>
        /// 本次应付停车费用（单位：分，保留到整数）
        /// </summary>
        public string ParkingFee { get; set; }

        /// <summary>
        /// 支付金额（单位：分，保留到整数）
        /// </summary>
        public string PayMoney { get; set; }

        /// <summary>
        /// 抵扣金额（单位：分，保留到整数）
        /// </summary>
        public string Deduction { get; set; }

        /// <summary>
        /// 剩余应缴费用（单位：分，保留到整数）
        /// </summary>
        public string RemainFee { get; set; }

        /// <summary>
        /// 是否结清，0=结清，1=未结清  add by wulefu 2018-04-10
        /// </summary>
        public int IsFixed { get; set; }

        /// <summary>
        /// 支付中心订单ID
        /// </summary>
        public string PayOrderID { get; set; }

        public PayOrder()
        {
            IsFixed = 1;
        }
    }

    public class PayParkFee
    {
        /// <summary>
        /// 猫酷订单交易编号
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 第三方支付交易编号（全额抵扣为字符串空）
        /// </summary>
        public string PaymentTradeNo { get; set; }

        /// <summary>
        /// 本次应付停车费用（单位：分，保留到整数）
        /// </summary>
        public string ParkingFee { get; set; }

        /// <summary>
        /// 支付金额（单位：分，保留到整数）
        /// </summary>
        public string PayMoney { get; set; }

        /// <summary>
        /// 抵扣金额（单位：分，保留到整数）
        /// </summary>
        public string Deduction { get; set; }

        /// <summary>
        /// 是否结清，0=结清，1=未结清  add by wulefu 2018-04-10
        /// </summary>
        public int IsFixed { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public int PayType { get; set; }

        /// <summary>
        /// 支付中心订单ID
        /// </summary>
        public string PayOrderID { get; set; }

        public PayParkFee()
        {
            IsFixed = 1;
        }
    }
}
