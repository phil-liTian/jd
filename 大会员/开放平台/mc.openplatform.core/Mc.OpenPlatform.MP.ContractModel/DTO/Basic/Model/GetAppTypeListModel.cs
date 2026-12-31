using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    public class GetAppTypeListModel
    {
        /// <summary>
        /// 类型ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 角色集合
        /// </summary>
        public List<long> RoleIDList { get; set; }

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
        public int Status { get; set; }

    }
}
