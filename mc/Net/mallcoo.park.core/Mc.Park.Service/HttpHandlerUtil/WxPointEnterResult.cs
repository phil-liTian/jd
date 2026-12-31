using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.HttpHandlerUtil
{
    /// <summary>
    /// 
    /// </summary>
    public class WxPointEnterResult: WxPointNoSecPayResultBase
    {
        /// <summary>
        /// 停车入场id
        /// </summary>
        public string id { get; set; }

        /// <summary>
        /// 商户入场id
        /// </summary>
        public string out_parking_no { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string plate_number { get; set; }

        /// <summary>
        /// 车牌颜色	
        /// </summary>
        public string plate_color { get; set; }

        /// <summary>
        /// 入场时间	
        /// </summary>
        public string start_time { get; set; }

        /// <summary>
        /// 停车场名称	
        /// </summary>
        public string parking_name { get; set; }

        /// <summary>
        /// 免费时长	
        /// </summary>
        public string free_duration { get; set; }

        /// <summary>
        /// 停车入场状态	
        /// </summary>
        public string state { get; set; }

        /// <summary>
        /// 不可用状态描述	
        /// </summary>
        public string block_reason { get; set; }


    }
}
