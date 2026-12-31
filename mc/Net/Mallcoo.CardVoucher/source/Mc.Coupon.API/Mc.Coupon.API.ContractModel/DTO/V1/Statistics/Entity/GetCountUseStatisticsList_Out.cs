using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.Statistics
{
    /// <summary>
    /// 券核销统计数量（分页，每日/每月 数量统计） 实体
    /// </summary>
    public class GetCountUseStatisticsList_Out
    {
        /// <summary>
        /// 所属日期（每日：yyyy-MM-dd，每月：yyyy-MM）
        /// </summary>
        public string DateString { get; set; }

        /// <summary>
        /// 核销量
        /// </summary>
        public long VeriCount { get; set; }
    }
}
