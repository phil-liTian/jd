using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// [通过开发者ID获取开发者信息接口]参数
    /// </summary>
    public class GetDeveloperInfoByDevIDParam : BaseParam
    {
        /// <summary>
        /// 开发者ID
        /// </summary>
        public long DevID { get; set; }
    }
}
