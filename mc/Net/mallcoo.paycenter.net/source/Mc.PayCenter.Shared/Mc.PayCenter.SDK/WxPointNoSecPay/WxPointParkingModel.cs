using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxPointNoSecPay
{
    /// <summary>
    /// 停车场景信息
    /// </summary>
    public class WxPointParkingModel
    {
        /// <summary>
        /// 停车入场id
        /// </summary>
        [HttpParam("parking_id")]
        public string parking_id { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [HttpParam("plate_number")]
        public string plate_number { get; set; }
        /// <summary>
        /// 车牌颜色
        /// </summary>
        [HttpParam("plate_color")]
        public string plate_color { get; set; }

        /// <summary>
        /// 入场时间
        /// </summary>
        [HttpParam("start_time")]
        public string start_time { get; set; }
        /// <summary>
        /// 出场时间
        /// </summary>
        [HttpParam("end_time")]
        public string end_time { get; set; }

        /// <summary>
        /// 停车场名称
        /// </summary>
        [HttpParam("parking_name")]
        public string parking_name { get; set; }
        /// <summary>
        /// 计费时长,计费的时间长，单位为秒
        /// </summary>
        [HttpParam("charging_duration")]
        public int charging_duration { get; set; }

        /// <summary>
        /// 停车场设备id
        /// </summary>
        [HttpParam("device_id")]
        public string device_id { get; set; }
    }
}
