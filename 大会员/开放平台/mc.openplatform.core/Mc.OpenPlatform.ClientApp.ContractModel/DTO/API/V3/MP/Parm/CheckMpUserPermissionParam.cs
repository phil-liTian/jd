using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V3.MP
{
    /// <summary>
    /// [通过用户ID获取用户信息接口]参数
    /// </summary>
    public class CheckMpUserPermissionParam : BaseParam
    {
        /// <summary>
        /// 用户在当前应用下的唯一标识(相当于用户ID)
        /// </summary>
        public string OpenUserID { get; set; }

        /// <summary>
        /// 开放平台用户Token
        /// </summary>
        public string UserToken { get; set; }
        /// <summary>
        /// 权限点
        /// </summary>
        public string PermissionName { get; set; }

        /// <summary>
        /// 查询的站点
        /// </summary>
        public int? SiteID { get; set; }
    }
}
