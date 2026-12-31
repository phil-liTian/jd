using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.User.Param
{
    /// <summary>
    /// [根据手机号获取会员卡信息接口]参数
    /// </summary>
    public class GetMemberCardByMobileParam : BaseParam
    {
        public string Mobile { get; set; }
    }

}
