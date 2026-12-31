using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// [通过开发者ID查询开发者权限接口]参数
    /// </summary>
    public class GetDeveloperAuthorityByDevIDParam : BaseParam
    {
        /// <summary>
        /// 开发者ID
        /// </summary>
        public long DevID { get; set; }
    }
}
