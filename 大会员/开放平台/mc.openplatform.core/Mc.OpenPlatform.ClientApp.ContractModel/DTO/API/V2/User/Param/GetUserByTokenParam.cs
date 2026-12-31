using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.User.Param
{
    /// <summary>
    /// [获取用户信息接口]参数
    /// </summary>
    public class GetUserByTokenParam : BaseParam
    {
        /// <summary>
        /// 用户Token
        /// </summary>
        public string UserToken { get; set; }
    }
}
