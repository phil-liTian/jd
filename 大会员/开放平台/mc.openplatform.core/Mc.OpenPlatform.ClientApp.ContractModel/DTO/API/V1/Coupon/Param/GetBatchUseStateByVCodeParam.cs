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
    public class GetBatchUseStateByVCodeParam : BaseParam
    {
        /// <summary>
        /// 券码集合
        /// </summary>
        public List<string> VCodeList { get; set; }
    }
}
