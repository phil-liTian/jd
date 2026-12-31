using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    /// <summary>
    /// [扣减积分记录]参数
    /// </summary>
    public class GetDeductScoreRecordParam:BaseParam
    {
        /// <summary>
        /// 积分扣减方（1|商场，2|商户）
        /// </summary>
        public int Deduction { get; set; }
        /// <summary>
        /// 猫酷核销商户ID[如果积分扣减方为商户则三选一] （如果此字段被赋值则已此为准）
        /// </summary>
        public long? McShopID { get; set; }
        /// <summary>
        /// CRM商户编号[如果积分扣减方为商户则三选一]（此编号必须在猫酷系统当中存在才可以）
        /// </summary>
        public string CrmShopID { get; set; }
        /// <summary>
        /// 开发者商户编号[如果积分扣减方为商户则三选一]（此编号必须在猫酷系统当中存在才可以）
        /// </summary>
        public string DevShopID { get; set; }
        public int PageIndex { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}
