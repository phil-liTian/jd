using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI
{
    /// <summary>
    /// 批量查询券状态【第三方平台专用】 入参
    /// </summary>
    public class GetBatchUseStateByVCodeParam : BaseParam
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 券码集合
        /// </summary>
        public List<string> VCodeList { get; set; }
    }
}
