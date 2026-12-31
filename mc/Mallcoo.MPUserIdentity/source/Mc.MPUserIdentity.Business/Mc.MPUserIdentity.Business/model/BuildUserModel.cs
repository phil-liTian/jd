using Mc.MPUserIdentity.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Business
{
    /// <summary>
    /// 批量开户
    /// </summary>
    public class BuildUserModel
    {
        /// <summary>
        /// 开户类型
        /// </summary>
        public CMSUserType Type { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商家帐号是否创建多个
        /// </summary>
        public bool IsRepeat { get; set; }

        /// <summary>
        /// 商家ID列表
        /// </summary>
        public List<long> ShopIDList { get; set; }

        /// <summary>
        /// 角色ID
        /// </summary>
        public List<SelRoleModel> RoleList { get; set; }

    }

    /// <summary>
    /// 角色实体
    /// </summary>
    public class SelRoleModel
    {
        /// <summary>
        /// 角色ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 角色名称
        /// </summary>
        public string Name { get; set; }
    }
}
