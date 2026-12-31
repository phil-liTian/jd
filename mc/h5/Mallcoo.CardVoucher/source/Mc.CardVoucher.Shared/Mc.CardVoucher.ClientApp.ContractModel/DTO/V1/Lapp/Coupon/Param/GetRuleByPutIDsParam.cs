using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon
{
    /// <summary>
    /// 获取投放的券规则基本信息列表 入参 
    /// </summary>
    public class GetRuleByPutIDsParam : LappBaseParam
    {
        /// <summary>
        /// 投放ID集合【必填】
        /// </summary>
        public List<long> PICMIDList { get; set; }
    }
}
