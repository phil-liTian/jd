using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.DiscountService.ContractModel
{
    public class PayOrderOpenModel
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
        /// 是否结清，0=结清，1=未结清  add by wulefu 2018-03-15
        /// </summary>
        public int IsFixed { get; set; }
    }

    public enum OrderFixed
    {
        /// <summary>
        /// 已结清
        /// </summary>
        Fixed = 0,

        /// <summary>
        /// 未结清
        /// </summary>
        UnFixed = 1
    }
    public class PayOrderOpenRequest : RequestModel,ISearchKey
    {
        public long MallID { get; set; }

        /// <summary>
        /// 车场编号（停车场系统中车场编号）
        /// </summary>
        public string ParkCode { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 订单编号（由车场系统生成）
        /// </summary>
        public string OutOrderNo { get; set; }

        /// <summary>
        /// 停车时长（单位：分钟，保留到整数）
        /// </summary>
        public int ParkingMinutes { get; set; }

        /// <summary>
        /// 停车总费用（单位：分，保留到整数）
        /// </summary>
        public int ParkingTotalFee { get; set; }

        /// <summary>
        /// 本次应付费用（单位：分，保留到整数）
        /// </summary>
        public int ParkingFee { get; set; }

        /// <summary>
        /// 已经支付费用（单位：分，保留到整数）
        /// </summary>
        public int PaidAmount { get; set; }

        /// <summary>
        /// 车牌类型
        /// </summary>
        public int? CarType { get; set; }

        public string GetSearchKey()
        {
            return PlateNo;
        }
    }

    public class PayOrderOpenResponse : ResponseModel<PayOrderOpenModel>
    {

    }

}
