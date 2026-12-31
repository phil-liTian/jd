using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    public class UpdateRoleParam
    {
        /// <summary>
        /// 接口角色ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 角色名称
        /// </summary>
        public string RoleName { get; set; }

        /// <summary>
        /// 角色描述
        /// </summary>
        public string RoleDesc { get; set; }

        /// <summary>
        /// 权限点集合
        /// </summary>
        public List<long> AuthorityIDList { get; set; }
        
        /// <summary>
        /// 最后一次修改人ID
        /// </summary>
        public long LastUpdatorID { get; set; }

        /// <summary>
        /// 最后一次修改人
        /// </summary>
        public string LastUpdator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        public DateTime LastUpdateTime { get; set; }
    }
}
