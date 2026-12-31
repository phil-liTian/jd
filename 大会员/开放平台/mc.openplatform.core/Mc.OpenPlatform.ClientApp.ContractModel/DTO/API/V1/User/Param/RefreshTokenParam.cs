using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    /// <summary>
    /// [更新Token过期时间]接口参数
    /// </summary>
    public class RefreshTokenParam : BaseParam
    {
        /// <summary>
        /// 用户Token
        /// </summary>
        public string UserToken { get; set; }
    }
}
