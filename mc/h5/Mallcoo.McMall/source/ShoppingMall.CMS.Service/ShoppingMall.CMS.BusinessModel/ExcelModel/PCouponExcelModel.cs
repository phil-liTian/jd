using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.ExcelModel
{
    /// <summary>
    /// 优惠券活动 导出
    /// </summary>
    public class PCouponExcelModel:ExcelModelBase
    {

        [ExcelField("券名称", 0)]
        public string CouponName { get; set; }

        [ExcelField("券编号", 1)]
        public string CouponCode { get; set; }

        [ExcelField("券类型", 2)]
        public string CouponType { get; set; }

        [ExcelField("单人使用上限", 3)]
        public long PerUsedLimit { get; set; } 
        
        [ExcelField("单笔订单使用上限", 4)]
        public long OrderUsedLimit { get; set; }
        

        [ExcelField("当前状态", 5)]
        public string Status { get; set; }
    }
}
