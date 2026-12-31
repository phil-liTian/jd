using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.ContractModel
{
    /// <summary>
    /// 查询所有权限时需要传递的值
    /// </summary>
    public class AuthorityParam
    {
        /// <summary>
        /// 传输的值
        /// </summary>
        public List<PermissionParam> PerParamList { get; set; }
    }

    /// <summary>
    /// 站点-权限名称
    /// </summary>
    public class PermissionParam
    {
        /// <summary>
        /// 站点ID
        /// </summary>
        public long SiteID { get; set; }
        
        /// <summary>
        /// 权限点集合
        /// </summary>
        public List<string> PermissionNameList { get; set; }

    }
         

}
