using Mc.MPUserIdentity.Enum;
using System.Collections.Generic;

namespace Mc.MPUserIdentity.ContractModel
{

    /// <summary>
    /// 角色分组实体  
    /// </summary>
    public class RoleGroup
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long? MallID { get; set; }
        /// <summary>
        /// 商场名
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 角色列表
        /// </summary>
        public List<RoleModel> roles { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public RoleGroup()
        {
            roles = new List<RoleModel>();
        }
    }

    /// <summary>
    /// 角色分组实体V2
    /// </summary>
    public class RoleGroupV2
    {
        /// <summary>
        /// 分组ID
        /// </summary>
        public long? ID { get; set; }
        /// <summary>
        /// 分组名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 角色类型
        /// </summary>
        public RoleType RoleType { get; set; }
        /// <summary>
        /// 角色列表
        /// </summary>
        public List<RoleModel> roles { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public RoleGroupV2()
        {
            roles = new List<RoleModel>();
        }
    }
}