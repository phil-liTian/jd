using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.ContractModel.Backstage
{
    /// <summary>
    /// 查询权限点数据
    /// </summary>
    public class GetPermissionListParam:BaseParam
    {
        /// <summary>
        /// 站点ID
        /// </summary>
        public int SiteID { get; set; }

        /// <summary>
        /// 父类ID
        /// </summary>
        public long ParentID { get; set; }

        /// <summary>
        /// 权限名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

    }
}
