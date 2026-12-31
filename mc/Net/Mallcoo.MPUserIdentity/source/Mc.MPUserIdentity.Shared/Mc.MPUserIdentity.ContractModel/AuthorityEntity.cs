using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.ContractModel
{
    /// <summary>
    /// 新接口 权限返回实体
    /// </summary>
    public class AuthorityEntity
    {
        /// <summary>
        /// 权限ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 站点ID
        /// </summary>
        public long SiteID { get; set; }

        /// <summary>
        /// 权限名称
        /// </summary>
        public string Name { get; set; }

    }
}
