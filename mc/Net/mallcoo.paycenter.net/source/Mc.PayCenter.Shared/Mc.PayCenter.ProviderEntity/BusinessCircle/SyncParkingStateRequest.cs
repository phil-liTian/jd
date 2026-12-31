using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.ProviderEntity
{

    /// <summary>
    /// 同步停车状态请求参数
    /// </summary>
    public class SyncParkingStateRequest
    {
        /// <summary>
        /// 子商户号	
        /// </summary>
        public string MchId { get; set; }
        /// <summary>
        /// 品牌ID	
        /// </summary>
        public int BrandId { get; set; }
        /// <summary>
        /// 小程序appid	
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// 用户标识
        /// </summary>
        public string OpenId { get; set; }
        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNumber { get; set; }
        /// <summary>
        /// 状态IN：入场，用户开车进入商圈 OUT：离场，用户开车离开商圈
        /// </summary>
        public string State { get; set; }
        /// <summary>
        /// 时间,在场状态更新时间，按照使用rfc3339所定义的格式，格式为yyyy-MM-DDThh:mm:ss+TIMEZONE
        /// 示例值：2022-06-01T10:43:39+08:00
        /// </summary>
        public string Time { get; set; }
    }
}
