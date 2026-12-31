using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.MPPut
{
    /// <summary>
    /// 根据ID获取后台发券任务信息 入参
    /// </summary>
    public class GetmppicrByIDParam : BaseParam
    {
        /// <summary>
        /// 任务规则ID
        /// </summary>
        public long MPPICRID { get; set; }
    }
}
