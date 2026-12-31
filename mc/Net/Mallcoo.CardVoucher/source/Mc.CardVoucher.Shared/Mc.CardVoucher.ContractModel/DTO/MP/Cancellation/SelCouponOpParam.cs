using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP
{
    /// <summary>
    /// 券状态变更记录查询实体
    /// </summary>
    public class SelCouponOpParam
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
        /// 券ID
        /// </summary>
        public long CVIID { get; set; }

        /// <summary>
        /// 变更类型
        /// </summary>
        public CouponChangeType ChangType { get; set; }

        /// <summary>
        /// 变更开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 变更结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页数据
        /// </summary>
        public int PageSize { get; set; }

    }
}
