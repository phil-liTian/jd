using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Coupon
{
    /// <summary>
    /// 券规则详情查询
    /// </summary>
    public class RuleDetailRequest : UserRequestBase
    {
        /// <summary>
        /// 券规则Id
        /// </summary>
        public long CVRID { get; set; }
    }
}
