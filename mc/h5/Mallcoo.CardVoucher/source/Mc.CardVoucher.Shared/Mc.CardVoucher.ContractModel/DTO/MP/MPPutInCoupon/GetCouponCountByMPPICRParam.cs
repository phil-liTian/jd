using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.MPPutInCoupon
{
    /// <summary>
    /// 获取后台发券任务将要发放的券数量 入参DTO
    /// </summary>
    public class GetCouponCountByMPPICRParam : BaseParam
    {
        /// <summary>
        /// 后台发券模板ID
        /// </summary>
        public long MPPICRID { get; set; }
    }
}
