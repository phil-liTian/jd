using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V2.OperatingCoupon
{
    /// <summary>
    /// 券 冻结/解冻 V2 返回Model
    /// </summary>
    public class FreezeAndThawV2Model
    {
        /// <summary>
        /// 是否成功（注：若不用知道每张券的操作状态，则直接用此列判断操作结果即可）
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 每张券的操作结果
        /// </summary>
        public List<FreezeAndThawV2_Out> FreezeAndThawV2List { get; set; }
    }
}
