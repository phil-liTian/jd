using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    /// <summary>
    /// [根据手机号获取会员接口]参数
    /// </summary>
    public class GetMemberInfoByMobileParam : BaseParam
    {
        public string Mobile { get; set; }
    }
}
