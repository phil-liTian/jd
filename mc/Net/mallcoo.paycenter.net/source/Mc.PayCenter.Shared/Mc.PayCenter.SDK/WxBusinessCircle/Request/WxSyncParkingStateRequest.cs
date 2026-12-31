using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCircle
{
    /// <summary>
    /// 同步停车状态请求参数
    /// </summary>
    public class WxSyncParkingStateRequest
    {
        /// <summary>
        /// 子商户号	
        /// </summary>
        public string sub_mchid { get; set; }
        /// <summary>
        /// 品牌ID	
        /// </summary>
        public int brandid { get; set; }
        /// <summary>
        /// 小程序appid	
        /// </summary>
        public string appid { get; set; }
        /// <summary>
        /// 用户标识
        /// </summary>
        public string openid { get; set; }
        /// <summary>
        /// 车牌号
        /// </summary>
        public string plate_number { get; set; }
        /// <summary>
        /// 状态IN：入场，用户开车进入商圈 OUT：离场，用户开车离开商圈
        /// </summary>
        public string state { get; set; }
        /// <summary>
        /// 时间,在场状态更新时间，按照使用rfc3339所定义的格式，格式为yyyy-MM-DDThh:mm:ss+TIMEZONE
        /// 示例值：2022-06-01T10:43:39+08:00
        /// </summary>
        public string time { get; set; }
    }
}
