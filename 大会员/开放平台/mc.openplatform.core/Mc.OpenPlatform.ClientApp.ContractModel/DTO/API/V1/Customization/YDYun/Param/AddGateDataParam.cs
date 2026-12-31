using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.YDYun
{
    /// <summary>
    /// 添加闸机数据
    /// </summary>
    public class AddGateDataParam : BaseParam
    {
        /// <summary>
        /// 猫酷卡号
        /// </summary>
        public string MallCardNo { get; set; }

        /// <summary>
        /// 通道编号
        /// </summary>
        public string PassNum { get; set; }

        /// <summary>
        /// 开闸时间
        /// </summary>
        public DateTime OpenTime { get; set; }
    }
}
