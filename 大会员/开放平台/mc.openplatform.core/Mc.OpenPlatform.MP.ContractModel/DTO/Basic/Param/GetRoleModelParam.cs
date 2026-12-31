using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// 角色查询实体
    /// </summary>
    public class GetRoleModelParam : BasePageListParam
    {
        /// <summary>
        /// 角色名称
        /// </summary>
        public string RoleName { get; set; }

        /// <summary>
        /// 方法
        /// </summary>
        public string JsFunc { get; set; }
    }
}
