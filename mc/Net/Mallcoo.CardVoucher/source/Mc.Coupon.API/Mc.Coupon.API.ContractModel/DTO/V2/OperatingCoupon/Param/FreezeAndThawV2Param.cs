using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V2.OperatingCoupon
{
    /// <summary>
    /// 券 冻结/解冻 V2 接口入参
    /// </summary>
    public class FreezeAndThawV2Param : V1.OperatingCoupon.FreezeAndThawParam
    {
        /// <summary>
        /// 是否必须全部成功（如果此字段等于true，有一张券核销失败则全部券都将核销失败）【必填】
        /// </summary>
        public bool IsAllSuccess { get; set; }
    }
}
