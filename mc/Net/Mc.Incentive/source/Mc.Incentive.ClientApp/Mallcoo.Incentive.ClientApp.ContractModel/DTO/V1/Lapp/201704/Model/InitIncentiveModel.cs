using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp._201704
{
    /// <summary>
    /// [初始化满赠发券接口]返回结果
    /// </summary>
    public class InitIncentiveModel
    {
        /// <summary>
        /// 券集合
        /// </summary>
        public List<CouponInfo> CouponList { get; set; }
    }
}
