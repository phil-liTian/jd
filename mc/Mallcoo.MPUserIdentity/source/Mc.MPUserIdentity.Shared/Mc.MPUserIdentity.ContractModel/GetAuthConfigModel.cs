using Mc.MPUserIdentity.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.ContractModel
{
    /// <summary>
    /// 查询登录配置参数实体
    /// </summary>
    public class GetAuthConfigModel
    {
        /// <summary>
        /// 密码修改天数
        /// </summary>
        public int UpdateDays {get;set;} 

        /// <summary>
        /// 商场ID
        /// </summary>
        public long? MallID { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long? GroupID { get; set; }

        /// <summary>
        /// 用户类型
        /// </summary>
        public AuthOrgType AuthOrgType { get; set; }

    }
}
