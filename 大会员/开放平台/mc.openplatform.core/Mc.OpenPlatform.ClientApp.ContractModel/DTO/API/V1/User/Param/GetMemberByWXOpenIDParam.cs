using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    /// <summary>
    /// [根据微信OpenID获取会员接口]参数
    /// </summary>
    public class GetMemberByWXOpenIDParam : BaseParam
    {
        /// <summary>
        /// 用户在商场服务号下的微信openid
        /// </summary>
        public string WXOpenID { get; set; }

    }

}
