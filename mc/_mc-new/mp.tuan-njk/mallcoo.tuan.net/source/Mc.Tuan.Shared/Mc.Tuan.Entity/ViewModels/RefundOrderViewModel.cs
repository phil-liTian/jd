using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity.ViewModels
{
    [NotMapped]
    public class RefundOrderViewModel:RefundOrder
    {
        /// <summary>
        /// 团购分类
        /// </summary>
        public string TuanCategoryName { get; set; }
        /// <summary>
        /// 退积分状态描述
        /// </summary>
        public string ScoreRefundStatusDesc { get; set; }

        /// <summary>
        /// 退金额状态描述
        /// </summary>
        public string CashRefundStatusDesc { get; set; }

        /// <summary>
        /// 支付渠道描述
        /// </summary>
        public string ChannelDesc { get; set; }
    }
}
