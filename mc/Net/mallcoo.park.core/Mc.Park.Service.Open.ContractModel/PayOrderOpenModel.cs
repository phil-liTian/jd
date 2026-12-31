using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Open.ContractModel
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

        /// <summary>
        /// 支付方式
        /// </summary>
        public int PayType { get; set; }

        /// <summary>
        /// 支付中心订单ID
        /// </summary>
        public string PayOrderID { get; set; } = "";
    }

    public enum OrderFixed
    {
        /// <summary>
        /// 已结清
        /// </summary>
        Fixed=0,

        /// <summary>
        /// 未结清
        /// </summary>
        UnFixed=1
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
            //return $"{MallID}_{ParkCode}_{PlateNo}";
            return PlateNo;
        }
    }

    /// <summary>
    /// 缴费通知-订阅消息
    /// </summary>
    public class PayParkFeeNotifyPubMsgModel : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 车场名称
        /// </summary>
        public string ParkName { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 事件发生时间点
        /// </summary>
        public DateTime Time { get; set; }

        /// <summary>
        /// uid
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 订单费用
        /// </summary>
        public double OrderPrice { get; set; }

        /// <summary>
        /// 总免费金额
        /// </summary>
        public double FreeAmount { get; set; }

        /// <summary>
        /// 1|线上缴费，2|无感缴费
        /// </summary>
        public int Action { get; set; }

        /// <summary>
        /// 0 | 普通 ，1|纯电 ，2|混动
        /// </summary>
        public int CarType { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 入场时间
        /// </summary>
        public string InTime { get; set; }

        /// <summary>
        /// 停车时长
        /// </summary>
        public int ParkingMinutes { get; set; } 

        /// <summary>
        /// 无牌车
        /// </summary>
        public string Barcode { get; set; }

        /// <summary>
        /// 3|交易成功，4|交易失败 
        /// </summary>
        public int ParkOrderStatus { get; set; }

        /// <summary>
        /// 待支付|1, 已支付|2
        /// </summary>
        public int PayStatus { get; set; }

        public string GetSearchKey()
        {
            return PlateNo;
        }
    }

    public class PayOrderOpenResponse : ResponseModel<PayOrderOpenModel>
    {

    }
}
