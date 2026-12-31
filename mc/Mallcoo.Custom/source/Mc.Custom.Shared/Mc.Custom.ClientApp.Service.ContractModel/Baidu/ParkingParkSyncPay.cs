using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Baidu
{
    /// <summary>
    /// 百度停车 - 3rd
    /// </summary>
    public class ParkingParkSyncPayRequest
    {
        /// <summary>
        /// 停车场生成的订单 ID，需要保证全平台唯一
        /// </summary>
        public string park_orderid { get; set; }
        /// <summary>
        /// 车牌号
        /// </summary>
        public string plate { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string mobile { get; set; }
        /// <summary>
        /// 停车场 id,静态唯一 id
        /// </summary>
        public string park_id { get; set; }
        /// <summary>
        /// 进场时间，Unix 时间戳，秒级别
        /// </summary>
        public string entry_time { get; set; }
        /// <summary>
        /// 离开时间，Unix 时间戳，秒级别
        /// </summary>
        public string exit_time { get; set; }
        /// <summary>
        /// 支付时间，Unix 时间戳，秒级别
        /// </summary>
        public string pay_time { get; set; }
        /// <summary>
        /// 实付金额，单位：分
        /// </summary>
        public int order_price { get; set; }
        /// <summary>
        /// 优惠减免，单位：分
        /// </summary>
        public int order_discount_price { get; set; }
        /// <summary>
        /// 停车场订单状态，1-未支付，2-已支付
        /// </summary>
        public int order_status { get; set; }
    }
}
