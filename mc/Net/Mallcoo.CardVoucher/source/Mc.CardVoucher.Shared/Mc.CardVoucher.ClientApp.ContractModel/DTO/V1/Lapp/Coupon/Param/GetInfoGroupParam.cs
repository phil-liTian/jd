using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon
{
    /// <summary>
    /// 根据发券订单/券码集合，获取对应的券信息整合 入参
    /// </summary>
    public class GetInfoGroupParam : LappBaseParam
    {
        /// <summary>
        /// 三级渠道ID/发券订单ID【必填】
        /// </summary>
        public List<string> BusinessIDList { get; set; }

        /// <summary>
        /// 卡券规则编号（填入则 根据“BusinessIDList”来做二次过滤）【选填】
        /// </summary>
        public string RuleNo { get; set; }
    }
}
