using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// [获取应用详细信息接口]参数
    /// </summary>
    public class GetAppByAPPIDParam : BaseParam
    {
        /// <summary>
        /// 应用ID
        /// </summary>
        public string APPID { get; set; }
    }
}
