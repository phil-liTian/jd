using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty
{
    /// <summary>
    /// 根据用户账号信息 + 第三方商户外部编号 获取其对应的猫酷商户编号 入参
    /// </summary>
    public class GetThirdPartyInfoListParam : BaseParam
    {
        /// <summary>
        /// 商场ID【必填项】
        /// </summary>
        public long MallID { get; set; }

    }
}
