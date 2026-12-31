using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request.PointsCash
{
    /// <summary>
    /// 调整预算
    /// </summary>
    public class PointsCashAdjustBudgetRequest
    {

        /// <summary>
        /// 积分抵现活动ID
        /// </summary>
        public long ID { get; set; }


        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 调整类型 1 新增  -1 减少
        /// </summary>
        public int AdjustType {  get; set; }

        /// <summary>
        /// 调整的预算
        /// </summary>
        public decimal AdjustBudget {  get; set; }
    }
}
