using ShoppingMall.CMS.BusinessModel.ExcelModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.ExcelModel
{
    /// <summary>
    /// 西瓜券券码导出
    /// </summary>
    public class XGCouponDetailExcelModel : ExcelModelBase
    {
        /// <summary>
        /// 投放批次号
        /// </summary>
        [ExcelCol("投放批次号")]
        public string PutInCode { get; set; }

        /// <summary>
        /// 券模板编号
        /// </summary>
        [ExcelCol("券模板编号")]
        public string CouponCode { get; set; }

        /// <summary>
        /// 券模板名称
        /// </summary>
        [ExcelCol("券模板名称")]
        public string CouponName { get; set; }


        /// <summary>
        /// 西瓜券码
        /// </summary>
        [ExcelCol("券码")]
        public string VCode { get; set; }

    }
}
