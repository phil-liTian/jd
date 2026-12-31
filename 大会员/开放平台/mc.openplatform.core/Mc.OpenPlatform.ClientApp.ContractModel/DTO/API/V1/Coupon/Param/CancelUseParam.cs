using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon
{
    /// <summary>
    /// 核销撤销接口[参数]
    /// </summary>
    public class CancelUseParam : BaseParam
    {
        /// <summary>
        /// 待撤销券集合[必填]
        /// </summary>
        public List<CancelUse_In> CouponInfoList { get; set; }

        /// <summary>
        /// 变更平台[必填] 1：Web端 2：IOS 3：Android  4：微信 5：其它
        /// </summary>
        public int ChangePlatform { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public CancelUseParam()
        {
            CouponInfoList = new List<CancelUse_In>();
        }
    }
}
