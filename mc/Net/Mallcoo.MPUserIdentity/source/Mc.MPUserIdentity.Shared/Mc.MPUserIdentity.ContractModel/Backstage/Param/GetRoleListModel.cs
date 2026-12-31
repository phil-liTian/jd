using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.ContractModel.Backstage.Param
{
    /// <summary>
    /// 角色返回实体
    /// </summary>
    public class GetRoleListModel
    {
        /// <summary>
        /// 角色ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 角色名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 角色描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 角色所属(通用角色Or属于哪个商场)
        /// </summary>
        public string RoleBelongs { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string OperateName { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        public DateTime OperateTime { get; set; }


    }
}
