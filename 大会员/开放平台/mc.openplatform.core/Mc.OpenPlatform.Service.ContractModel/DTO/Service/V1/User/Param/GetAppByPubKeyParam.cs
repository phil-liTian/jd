using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.User
{
    /// <summary>
    /// 根据PublicKey获取APPInfo的 入参
    /// </summary>
    public class GetAppByPubKeyParam : BaseParam
    {
        /// <summary>
        /// 应用公钥（正在使用的）【必填】
        /// </summary>
        public string PublicKey { get; set; }

        /// <summary>
        /// 接口地址（用来做权限管控）【必填】
        /// </summary>
        public string ApiName { get; set; }
    }
}
