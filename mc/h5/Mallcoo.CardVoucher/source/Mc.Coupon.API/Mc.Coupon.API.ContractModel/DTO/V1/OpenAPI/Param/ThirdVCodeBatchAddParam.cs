using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI
{
    /// <summary>
    /// 导入第三方券码接口 入参
    /// </summary>
    public class ThirdVCodeBatchAddParam : BaseParam
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 需要导入第三方券码的券模板编号【与 CardVoucherRuleID 二选一】
        /// </summary>
        public string CardVoucherRuleNo { get; set; }

        /// <summary>
        /// 需要导入第三方券码的券模板ID【与 CardVoucherRuleNo 二选一，优先使用此列】
        /// </summary>
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 需要导入的第三方券码集合【必填】
        /// </summary>
        public List<VCode> VCodeList { get; set; }

        /// <summary>
        /// 操作人ID【必填】
        /// </summary>
        public long OperateID { get; set; }

        /// <summary>
        /// 操作人姓名【必填】
        /// </summary>
        public string OperateName { get; set; }

    }
}
