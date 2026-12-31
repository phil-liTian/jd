using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon
{
    /// <summary>
    /// 券冻结/解冻接口返回Entity
    /// </summary>
    public class FreezeAndThaw_Out
    {
        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 使用状态（单券状态）
        /// </summary>
        public int UseState { get; set; }

        /// <summary>
        /// 当前券操作结果
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// 当前券操作结果描述
        /// </summary>
        public string Message { get; set; }
    }
}
