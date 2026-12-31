using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 线下发券
    /// </summary>
    public class OfflineCouponModel
    {
        /// <summary>
        /// 线下发券ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PIMID { get; set; }

        /// <summary>
        /// 是否固定日期
        /// </summary>
        public bool? IsFixedDate { get; set; }

        /// <summary>
        /// 固定结束日期
        /// </summary>
        public DateTime? FixedEndTime { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 卡券名称
        /// </summary>
        public string CVRName { get; set; }

        /// <summary>
        /// 有效期描述(拼接)
        /// </summary>
        public string CVRValidity { get; set; }



    }
}
