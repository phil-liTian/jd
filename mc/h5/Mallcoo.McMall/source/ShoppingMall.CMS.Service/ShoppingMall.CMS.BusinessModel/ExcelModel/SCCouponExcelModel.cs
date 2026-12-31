using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.ExcelModel
{
    /// <summary>
    /// 补差营销活动[优惠券]列表导出 model
    /// </summary>
    public class SCCouponExcelModel : ExcelModelBase
    {
        /// <summary>
        /// 补差活动开始时间
        /// </summary>
        [ExcelField("补差活动有效期", 3)]
        public string ActivityDate { get; set; }

        /// <summary>
        /// 券中心 券名称
        /// </summary>
        [ExcelField("券名称", 0)]
        public string CouponName { get; set; }
        /// <summary>
        /// 券中心 券编号
        /// </summary>
        [ExcelField("券编号", 1)]
        public string CouponCode { get; set; }

        /// <summary>
        /// 券中心 券类型
        /// </summary>
        [ExcelField("券类型", 2)]
        public string CouponType { get; set; }

        /// <summary>
        /// 活动状态
        /// </summary>
        [ExcelField("当前状态", 4)]
        public string Status { get; set; }
    }
}
