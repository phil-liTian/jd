using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// [修改应用状态接口]参数
    /// </summary>
    public class UpdateAppStateParam : BaseParam
    {
        /// <summary>
        /// 应用ID
        /// </summary>
        public string APPID { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int State { get; set; }
    }
}
