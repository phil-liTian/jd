using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Distribution
{ 
    /// <summary>
    /// 开始分销分享
    /// </summary>
    public class DisOrderDetailListResponse
    {
        /// <summary>
        /// 分销数据列表
        /// </summary>
        public List<DisOrderDetailMGModel> DisOrderDetails { get; set; }

        /// <summary>
        /// 推广总收益
        /// </summary>
        public decimal TotalIncome { get; set; }

        /// <summary>
        /// 当前周期内总收益
        /// </summary>
        public decimal PeriodTotalIncome { get; set; }

        /// <summary>
        /// 总数量
        /// </summary>
        public long TotalCount { get; set; }
    }

    /// <summary>
    /// 提供给猫管家的分销明细模型
    /// </summary>
    public class DisOrderDetailMGModel
    {
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 分销订单明细类型
        /// </summary>
        public DOrderDetailType DOrderDetailType { get; set; }

        /// <summary>
        /// 下单 或 退款金额
        /// </summary>
        public decimal Amount { get; set; }

    }
}
