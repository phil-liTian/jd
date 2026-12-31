using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.CatCoupon.API.ContractModel.DTO
{
    /// <summary>
    /// 轻应用端获取优惠券列表前的领取检查 接口回参Model
    /// </summary>
    public class CheckRecieveALLCatCouponModel
    {
        /// <summary>
        /// Code类型
        /// 1. 正常
        /// 2. 是含会员领取条件+其他券，含会员条件  且用户当前非会员
        /// 3. 会员领取条件的券，用户非会员
        /// 4. 含会员领取条件的券，含会员条件  且用户当前是会员但不满足条件
        /// 5. 含会员领取条件+其他的券，含会员条件  且用户当前是会员但不满足条件
        /// </summary>
        public int CodeType { get; set; }

        /// <summary>
        /// 完整描述（弹窗内容）
        /// </summary>
        public string CodeMsg { get; set; }
    }
}
