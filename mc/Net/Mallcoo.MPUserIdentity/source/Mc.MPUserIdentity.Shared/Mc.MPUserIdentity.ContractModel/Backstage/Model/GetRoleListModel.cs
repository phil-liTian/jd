using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.ContractModel.Backstage.Model
{
    /// <summary>
    /// 角色集合
    /// </summary>
    public class GetRoleListModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 角色名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 站点名称
        /// </summary>
        public List<long> SiteIDList { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 权限点列表
        /// </summary>
        public List<long> PerIDList { get; set; }

    }
}
