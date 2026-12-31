using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPAuth.Open.ContractModel
{
    /// <summary>
    /// 权限点实体
    /// </summary>
    public class PermissionsModel
    {

        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 站点ID
        /// </summary>
        public long SiteID { get; set; }

        /// <summary>
        /// 父权限ID
        /// </summary>
        public long? ParentID { get; set; }

        /// <summary>
        /// 权限名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 更新日期(数据同步依赖字段)
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public PermissionsModel()
        {
        }

    }
}
