using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Open.ContractModel
{
    // <summary>
    /// 猫酷订单查询
    /// </summary>
    public class OrderQueryRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 猫酷订单号
        /// </summary>
        public string OrderTradeNo { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{OrderTradeNo}";
        }
    }

    /// <summary>
    /// 猫酷订单
    /// </summary>
    public class OrderQueryOpenModel
    {
        /// <summary>
        /// 车牌号/磁卡/小票号
        /// </summary>
        public string PlateNo { get; set; }
        /// <summary>
        /// 车场名称
        /// </summary>
        public string ParkName { get; set; }
        /// <summary>
        /// 入场时间
        /// </summary>
        public string EntryTime { get; set; }
        /// <summary>
        /// 停车时长(分钟)
        /// </summary>
        public int ParkingMinutes { get; set; }
        /// <summary>
        /// 停车总费用（分）
        /// </summary>
        public double ParkingTotalFee { get; set; }
        /// <summary>
        /// 总优惠时长（分钟）
        /// </summary>
        public double FreeMinutes { get; set; }
        /// <summary>
        /// 总免费金额（分）
        /// </summary>
        public double FreeAmount { get; set; }
        /// <summary>
        /// 订单状态
        /// </summary>
        public string OrderStatus { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public string PayType { get; set; }
        /// <summary>
        /// 支付时间
        /// </summary>
        public string PayTime { get; set; }
        /// <summary>
        /// 缴费方式
        /// </summary>
        public string PayChannel { get; set; }
        /// <summary>
        /// 订单金额（分）
        /// </summary>
        public int OrderPrice { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public string CreateTime { get; set; }
        /// <summary>
        /// 使用优惠明细集合
        /// </summary>
        public List<DeductionDetailItem> DeductionDetails { get; set; }
        /// <summary>
        /// 微信OpenID
        /// </summary>
        public string OpenID { get; set; }
    }

    /// <summary>
    /// 优惠明细
    /// </summary>
    public class DeductionDetailItem
    {
        /// <summary>
        /// 优惠名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 优惠抵扣时长（分钟）
        /// </summary>
        public int Minutes { get; set; }
        /// <summary>
        /// 优惠抵扣金额（分）
        /// </summary>
        public int Amount { get; set; }
    }

    /// <summary>
    /// 猫酷订单查询返回
    /// </summary>
    public class OrderQueryResponse : ResponseModel<OrderQueryOpenModel>
    {

    }


}
