using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    public class AddAppTypeParam
    {
        /// <summary>
        /// 应用类型名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 开发者ID
        /// </summary>
        public long DeveloperInfoID { get; set; }

        /// <summary>
        /// 角色ID集合
        /// </summary>
        public List<long> RoleIDList { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreateID { get; set; }

        /// <summary>
        /// 创建人名称
        /// </summary>
        public string CreateName { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
