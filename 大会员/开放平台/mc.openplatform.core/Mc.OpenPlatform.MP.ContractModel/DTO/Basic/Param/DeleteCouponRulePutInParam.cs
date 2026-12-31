using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// 删除单个券规则投放数据接口参数
    /// </summary>
    public class DeleteCouponRulePutInParam : BaseParam
    {
        /// <summary>
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }
    }
}
