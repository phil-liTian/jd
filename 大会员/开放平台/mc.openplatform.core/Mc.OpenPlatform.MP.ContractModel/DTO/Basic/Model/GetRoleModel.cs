using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// 角色查询返回实体
    /// </summary>
    public class GetRoleModel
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
        /// 权限ID集合
        /// </summary>
        public List<long> AuthorityIDList { get; set; }

        /// <summary>
        /// 创建人名称
        /// </summary>
        public string CreateName { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public string CreateTime { get; set; }

        /// <summary>
        /// 最后一次修改人
        /// </summary>
        public string LastUpdator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        public string LastUpdateTime { get; set; }

        /// <summary>
        /// 状态描述
        /// </summary>
        public string StatusDesc { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 排序字段、权重
        /// </summary>
        public int Rank { get; set; }


    }
}
