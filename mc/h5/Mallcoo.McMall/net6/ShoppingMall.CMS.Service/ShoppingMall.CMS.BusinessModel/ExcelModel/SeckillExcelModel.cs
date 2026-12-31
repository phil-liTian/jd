using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.ExcelModel
{
    /// <summary>
    /// 秒杀 导出 model
    /// </summary>
    public class SeckillExcelModel: ExcelModelBase
    {
        /// <summary>
        /// 活动时间
        /// </summary>
        [ExcelField("活动有效期", 0)]
        public string ActivityDate { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        [ExcelField("活动名称", 1)]
        public string Name { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        [ExcelField("权重", 2)]
        public long Rank { get; set; }

        /// <summary>
        /// 订单实付秒杀金额
        /// </summary>
        [ExcelField("订单实付秒杀金额", 3)]
        public string TotalSeckillPrice { get; set; }

        /// <summary>
        /// 秒杀成功付款订单数
        /// </summary>
        [ExcelField("付款订单数", 4)]
        public int PayedOrderCount { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        [ExcelField("当前状态", 5)]
        public string Status { get; set; }
    }
}
