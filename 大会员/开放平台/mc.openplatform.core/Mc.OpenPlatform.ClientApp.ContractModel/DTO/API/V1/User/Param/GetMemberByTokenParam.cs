using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    /// <summary>
    /// [获取会员信息接口]参数
    /// </summary>
    public class GetMemberByTokenParam : BaseParam
    {
        /// <summary>
        /// 用户Token
        /// </summary>
        public string UserToken { get; set; }
    }
}
