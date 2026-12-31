using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon
{
    /// <summary>
    /// 导入第三方券码 出参
    /// </summary>
    public class ThirdVCodeBatchAddModel
    {
        /// <summary>
        /// 总数据量
        /// </summary>
        public int SumCount { get; set; }

        /// <summary>
        /// 失败的数量
        /// </summary>
        public int FailureCount { get; set; }

        /// <summary>
        /// 失败的券码集合
        /// </summary>
        public List<FailVCode> FailureList { get; set; }

        /// <summary>
        /// 成功的数量
        /// </summary>
        public int SuccessCount { get; set; }
    }
}
