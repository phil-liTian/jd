using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// [删除权限接口]参数
    /// </summary>
    public class DeleteAuthorityParam : BaseParam
    {
        /// <summary>
        /// 权限ID
        /// </summary>
        public long AuthID { get; set; }
    }
}
