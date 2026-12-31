using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.User.Param
{
    /// <summary>
    /// 检查接口权限入参
    /// </summary>
    public class CheckAPIAuthorityParam : BaseParam
    {
        /// <summary>
        /// 应用ID
        /// </summary>
        public string AppID { get; set; }
        /// <summary>
        /// 公钥
        /// </summary>
        public string PublicKey { get; set; }
        /// <summary>
        /// 接口路由【Ex：/User/OAuth/BaseInfo/】
        /// </summary>
        public string APIName { get; set; }
    }
}
