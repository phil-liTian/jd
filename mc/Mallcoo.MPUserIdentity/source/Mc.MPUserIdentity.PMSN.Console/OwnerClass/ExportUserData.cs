using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.PMSN.SysConsole.OwnerClass
{
    /// <summary>
    /// 导入用户数据实体
    /// </summary>
    public class ExportUserData
    {
        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 商场
        /// </summary>
        public string MallIDList { get; set; }

        /// <summary>
        /// 角色
        /// </summary>
        public string RoleIDList { get; set; }

        /// <summary>
        /// 用户类型
        /// </summary>
        public int IdentityType { get; set; }

        /// <summary>
        /// 部门(不同的部门角色不一样，1:技术部;2:数据部;3:区域;4:项目部;5:人事;)
        /// </summary>
        public int DepartmentType { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 公司(区域)
        /// </summary>
        public string Company { get; set; }
    }
}
