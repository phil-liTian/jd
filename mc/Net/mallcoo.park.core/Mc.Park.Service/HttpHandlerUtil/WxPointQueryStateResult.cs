using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.HttpHandlerUtil
{
    /// <summary>
    /// 查询车牌服务开通信息
    /// </summary>
    public class WxPointQueryStateResult: WxPointNoSecPayResultBase
    {
        /// <summary>
        /// 车牌号
        /// </summary>
        public string plate_number { get; set; }

        /// <summary>
        /// 车牌颜色	
        /// </summary>
        public string plate_color { get; set; }

        /// <summary>
        /// 车牌服务开通时间	
        /// </summary>
        public string service_open_time { get; set; }

        /// <summary>
        /// 用户标识
        /// </summary>
        public string openid { get; set; }

        /// <summary>
        /// 车牌服务开通状态
        /// </summary>
        public string service_state { get; set; }

    }
}
