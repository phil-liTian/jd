using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.MPPutInCoupon
{
    /// <summary>
    /// 保存投放信息接口返回结果
    /// </summary>
    public class SaveMPPutInCouponModel
    {
        /// <summary>
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string CVRName { get; set; }

        /// <summary>
        /// 是否投放成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 操作描述
        /// </summary>
        public string Message { get; set; }
    }
}
