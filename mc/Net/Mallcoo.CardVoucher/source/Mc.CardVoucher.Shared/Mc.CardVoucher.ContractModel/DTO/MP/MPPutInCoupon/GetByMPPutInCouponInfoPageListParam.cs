using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.MPPutInCoupon
{
    /// <summary>
    /// 后台发券详情集合分页查询接口参数
    /// </summary>
    public class GetByMPPutInCouponInfoPageListParam : BasePageListParam
    {
        /// <summary>
        /// 后台发券模板ID
        /// </summary>
        public long MPPICRID { get; set; }
    }
}
