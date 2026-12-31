using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon
{
    public class ThirdVCodeBatchAddParam : BaseParam
    {
        /// <summary>
        /// 需要导入第三方券码的券规则编号【必填】
        /// </summary>
        public string CardVoucherRuleNo { get; set; }

        /// <summary>
        /// 需要导入的第三方券码集合【必填】
        /// </summary>
        public List<VCode> VCodeList { get; set; }
    }
}
