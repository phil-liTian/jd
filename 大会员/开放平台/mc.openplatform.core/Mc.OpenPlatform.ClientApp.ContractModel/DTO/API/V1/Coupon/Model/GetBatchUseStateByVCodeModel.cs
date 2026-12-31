using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon
{
    /// <summary>
    /// 根据券码批量查询券状态接口
    /// </summary>
    public class GetBatchUseStateByVCodeModel
    {
        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 使用状态（单券状态）
        /// </summary>
        public int UseState { get; set; }
    }
}
