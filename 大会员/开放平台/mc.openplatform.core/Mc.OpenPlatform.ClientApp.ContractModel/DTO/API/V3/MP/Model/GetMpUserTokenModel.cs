using Mc.MPUserIdentity.Enum;
using System.Collections.Generic;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V3.MP
{
    /// <summary>
    /// [获取Token和用户信息接口]返回结果
    /// </summary>
    public class GetMpUserTokenModel
    {
        /// <summary>
        /// 用户Token
        /// </summary>
        public string UserToken { get; set; }
    }
}
