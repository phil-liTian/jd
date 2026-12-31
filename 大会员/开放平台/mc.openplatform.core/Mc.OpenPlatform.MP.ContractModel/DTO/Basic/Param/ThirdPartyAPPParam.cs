using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// 查询第三方开发者投放参数
    /// </summary>
    public class ThirdPartyAPPParam : BasePageListParam
    {
        /// <summary>
        /// 应用名称
        /// </summary>
        public string Name { get; set; }
    }
}
