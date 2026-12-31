using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.MP
{
    /// <summary>
    /// 权限信息
    /// </summary>
    public class Permission
    {
        /// <summary>
        /// 权限代码
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// 权限名称
        /// </summary>
        public string Name { get; set; }
    }
}