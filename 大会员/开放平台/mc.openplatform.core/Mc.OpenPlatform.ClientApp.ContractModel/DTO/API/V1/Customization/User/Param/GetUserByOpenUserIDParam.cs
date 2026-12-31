using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.User
{
    /// <summary>
    /// [通过用户ID获取用户信息接口]参数
    /// </summary>
    public class GetUserByOpenUserIDParam : BaseParam
    {
        /// <summary>
        /// 用户在当前应用下的唯一标识(相当于用户ID)
        /// </summary>
        public string OpenUserID { get; set; }
    }
}
