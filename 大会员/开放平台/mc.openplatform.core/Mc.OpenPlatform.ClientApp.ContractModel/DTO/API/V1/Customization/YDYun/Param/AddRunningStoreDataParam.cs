using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.YDYun
{
    /// <summary>
    /// 添加 跑步仓 跑步数据
    /// </summary>
    public class AddRunningStoreDataParam : BaseParam
    {
        /// <summary>
        /// 猫酷卡号
        /// </summary>
        public string MallCardNo { get; set; }
        /// <summary>
        /// 设备号
        /// </summary>
        public string DeviceID { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime BeginTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime EndTime { get; set; }
        /// <summary>
        /// 距离 （公里数）
        /// </summary>
        public double Distance { get; set; }
    }
}
