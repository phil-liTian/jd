using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.Statistics
{
    /// <summary>
    /// 券发放统计明细（分页，每日发放明细） 实体
    /// </summary>
    public class GetDetailSendStatisticsList_Out
    {
        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 券副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 发券时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 用户昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 券类别
        /// </summary>
        public CardVoucherType Type { get; set; }
    }
}
