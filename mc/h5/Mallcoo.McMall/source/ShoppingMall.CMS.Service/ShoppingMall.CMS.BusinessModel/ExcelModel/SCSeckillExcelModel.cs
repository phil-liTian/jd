using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.ExcelModel
{
    /// <summary>
    /// 补差营销活动[秒杀] 导出
    /// </summary>
    public class SCSeckillExcelModel: ExcelModelBase
    {
        /// <summary>
        /// 秒杀活动名称
        /// </summary>
        [ExcelField("秒杀活动名称", 0)]
        public string Name { get; set; }

        /// <summary>
        /// 秒杀活动有效期
        /// </summary>
        [ExcelField("秒杀活动有效期", 1)]
        public string SeckillDate { get; set; }

        /// <summary>
        /// 补差活动有效期
        /// </summary>
        [ExcelField("补差活动有效期",2)]
        public string ActivityDate { get; set; }

        /// <summary>
        /// 活动状态
        /// </summary>
        [ExcelField("当前状态", 3)]
        public string Status { get; set; }
    }
}
