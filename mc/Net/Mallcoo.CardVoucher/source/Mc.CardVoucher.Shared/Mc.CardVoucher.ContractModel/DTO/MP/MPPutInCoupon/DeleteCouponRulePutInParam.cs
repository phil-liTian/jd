using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.MPPutInCoupon
{
    /// <summary>
    /// 删除单个券模板投放数据接口参数
    /// </summary>
    public class DeleteCouponRulePutInParam : BaseParam
    {
        /// <summary>
        /// 后台发券模板ID
        /// </summary>
        public long MPPICRID { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }
    }
}
