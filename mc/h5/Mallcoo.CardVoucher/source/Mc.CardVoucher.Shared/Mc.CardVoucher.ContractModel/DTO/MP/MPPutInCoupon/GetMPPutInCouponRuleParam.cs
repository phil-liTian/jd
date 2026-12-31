using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.MPPutInCoupon
{
    /// <summary>
    /// 查询后台发券模板接口参数
    /// </summary>
    public class GetMPPutInCouponRuleParam : BaseParam
    {
        /// <summary>
        /// 后台发券模板ID
        /// </summary>
        public long MPPICRID { get; set; }
    }
}
