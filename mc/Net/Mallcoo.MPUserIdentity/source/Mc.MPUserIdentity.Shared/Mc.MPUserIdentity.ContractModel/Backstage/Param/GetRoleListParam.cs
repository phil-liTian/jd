using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.ContractModel.Backstage.Param
{
    /// <summary>
    /// 角色查询
    /// </summary>
    public class GetRoleListParam:BaseParam
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 关键字
        /// </summary>
        public string KeyWord { get; set; }

        /// <summary>
        /// 角色类型(1:内部角色;2:商场角色)
        /// </summary>
        public int RoleType { get; set; }

    }
}
