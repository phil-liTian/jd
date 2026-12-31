using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    public class UpdateAppTypeParam
    {
        /// <summary>
        /// 应用类型ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 开发者ID
        /// </summary>
        public long DeveloperInfoID { get; set; }

        /// <summary>
        /// 角色ID集合
        /// </summary>
        public List<long> RoleIDList { get; set; }

        /// <summary>
        /// 应用类型名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 最后修改人ID
        /// </summary>
        public long UpdateID { get; set; }

        /// <summary>
        /// 最后修改人名称
        /// </summary>
        public string UpdateName { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
    }
}
