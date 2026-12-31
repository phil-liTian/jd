using Mc.CardVoucher.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 核销统计返回结果
    /// </summary>
    public class VerifyStatisticsModels
    {
        /// <summary>
        /// 今日核销数量
        /// </summary>
        public long DailyCount { get; set; }

        /// <summary>
        /// 累计核销数量
        /// </summary>
        public long TotalCount { get; set; }
    }
}
