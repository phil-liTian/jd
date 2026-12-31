using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park.Param
{
    public class PayOrderParam : BaseParam
    {
        /// <summary>
        /// 车场编号（停车场系统中车场编号）
        /// </summary>
        public string ParkCode { get; set; }

        /// <summary>
        /// 车牌号（注：车牌号请注意编码，编码格式为：UTF-8）
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 订单编号（由车场系统生成）
        /// </summary>
        public string OutOrderNo { get; set; }

        /// <summary>
        /// 停车时长（单位：分钟，保留到整数）
        /// </summary>
        public string ParkingMinutes { get; set; }

        /// <summary>
        /// 停车总费用（单位：分，保留到整数）
        /// </summary>
        public string ParkingTotalFee { get; set; }

        /// <summary>
        /// 本次应付费用（单位：分，保留到整数）
        /// </summary>
        public string ParkingFee { get; set; }

        /// <summary>
        /// 已经支付费用（单位：分，保留到整数）
        /// </summary>
        public string PaidAmount { get; set; }

        /// <summary>
        /// 车类型 0蓝牌车，1新能源车，2黄牌车，3特殊车牌（军领学警），4两地车牌（粤港澳）
        /// </summary>
        public int? CarType { get; set; }
    }
}
