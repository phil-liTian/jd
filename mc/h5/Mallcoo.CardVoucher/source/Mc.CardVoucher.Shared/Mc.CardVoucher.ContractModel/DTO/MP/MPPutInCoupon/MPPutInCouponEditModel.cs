using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.MPPutInCoupon
{
    /// <summary>
    /// 后台发券Model（只给第三方后台发券使用）
    /// </summary>
    public class MPPutInCouponEditModel
    {
        /// <summary>
        /// 后台发券模板ID
        /// </summary>
        public long MpPutInCouponRuleID { get; set; }

        /// <summary>
        /// 后台发券Title
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 后台发券，需要发送的用户数量
        /// </summary>
        public int MpPutInCouponInfoCount { get; set; }

        /// <summary>
        /// 第三方调用后台发券类型
        /// </summary>
        public MpPutInCouponType ThirdType { get; set; }

        /// <summary>
        /// 当前后台发券的状态
        /// </summary>
        public MPPutInState state { get; set; }

    }
}
