using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    /// <summary>
    /// [通过支付宝ID获取用户信息接口]参数
    /// </summary>
    public class GetUserByAliUserIDParam : BaseParam
    {
        /// <summary>
        /// 用户在支付宝下的Userid
        /// </summary>
        public string AliUserID { get; set; }
    }
}
