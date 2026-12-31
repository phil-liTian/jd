using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Custom.ClientApp.Service.ContractModel.NoCarNotify
{
    public class MQPayParkFeeMsgModel
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        /// <summary>
        /// 停车场名称
        /// </summary>
        public string ParkName { get; set; }
        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 虚拟车牌号(无牌车)
        /// </summary>
        public string Barcode { get; set; }

        /// <summary>
        /// 消息发布的时间
        /// </summary>
        public DateTime Time { get; set; }
        /// <summary>
        /// 订单金额
        /// </summary>
        public double OrderPrice { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double FreeAmount { get; set; }
        /// <summary>
        /// 支付渠道-1，2 定义暂时未知
        /// </summary>
        public int Action { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string OrderTradeNo { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int ParkingMinutes { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime? InTime { get; set; }
    }
}
