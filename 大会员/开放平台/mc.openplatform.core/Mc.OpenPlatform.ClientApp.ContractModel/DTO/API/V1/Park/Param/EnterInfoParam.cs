using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park.Param
{
    public class EnterInfoParam : BaseParam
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
        /// 入场时间（yyyy-MM-dd HH：mm：ss）
        /// </summary>
        public string InTime { get; set; }

        /// <summary>
        /// 交易ID
        /// </summary>
        public string TradeID { get; set; }

        /// <summary>
        /// 入场属性1
        /// </summary>
        public string InAttr1 { get; set; }

        /// <summary>
        /// 出场属性1
        /// </summary>
        public string OutAttr1 { get; set; }

        /// <summary>
        /// 汽车品牌
        /// </summary>
        public string Brand { get; set; }

        /// <summary>
        /// 车牌颜色，非必填。有值时透传给微信停车缴费入场同步（对应 plate_color）；
        /// 为空时由系统按车牌规则推断
        /// </summary>
        public string PlateColor { get; set; }

        /// <summary>
        /// 车辆类型，非必填。有值时透传给微信停车缴费入场同步（对应 vehicle_type）；
        /// 为空时使用默认值
        /// </summary>
        public string VehicleType { get; set; }
    }
}
