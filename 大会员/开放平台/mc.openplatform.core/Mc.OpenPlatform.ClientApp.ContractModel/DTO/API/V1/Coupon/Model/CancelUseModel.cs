using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon
{
    /// <summary>
    /// [撤销核销接口]返回结果
    /// </summary>
    public class CancelUseModel
    {
        /// <summary>
        /// 撤销券操作结果集合
        /// </summary>
        public List<CancelUse_Out> CouponInfoList { get; set; }

        /// <summary>
        /// [撤销核销接口]返回结果
        /// </summary>
        public CancelUseModel()
        {
            CouponInfoList = new List<CancelUse_Out>();
        }
    }
}
