using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon
{
    /// <summary>
    /// [我的券包列表页面]参数 
    /// </summary>
    public class MyCouponListParam : LappBasePagingParam
    {
        /// <summary>
        /// 用户ID【必传】
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 使用状态（单券状态）1: 正常状态的券 2: 非正常状态的券【必传】
        /// </summary>
        public long UseState { get; set; }

        /// <summary>
        /// 分类下的历史券
        /// </summary>
        public long _UseState { get; set; }

        /// <summary>
        /// 状态【必传】
        /// </summary>
        public State State { get; set; }

        /// <summary>
        /// 券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 领取状态【必传】
        /// </summary>
        public ReceiveState ReceiveState { get; set; }

        /// <summary>
        /// 过期时间[开始]
        /// </summary>
        public DateTime VerdueTimeBegin { get; set; }

        /// <summary>
        /// 过期时间[结束]
        /// </summary>
        public DateTime VerdueTimeEnd { get; set; }
    }
}
