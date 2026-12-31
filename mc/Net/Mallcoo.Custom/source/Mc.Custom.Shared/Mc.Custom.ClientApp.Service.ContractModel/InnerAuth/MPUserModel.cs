using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.InnerAuth
{
    public class MPUserModel
    {
        /// <summary>
        /// 用户编号
        /// </summary>
        public string AccountID { get; set; }

        /// <summary>
        /// 账户名
        /// </summary>
        public string AccountName { get; set; }

        /// <summary>
        /// 真实姓名
        /// </summary>
        public string RealName { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 用户类型    1：集团  2：商场 3:商户  4:多商场账户 
        /// </summary>
        public int UserType { get; set; } = 2;

        /// <summary>
        /// 用户所属组织编号
        /// </summary>
        public string OrgNo { get; set; }

        /// <summary>
        /// 所属商场ID
        /// </summary>
        public List<long> MallIDList { get; set; }

        /// <summary>
        /// 用户所属组织名称
        /// </summary>
        public string OrgName { get; set; }

        /// <summary>
        /// 角色编码
        /// </summary>
        public string RoleCode { get; set; }
    }
}
