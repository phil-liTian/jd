using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.ExcelModel
{
    /// <summary>
    /// 满减导出
    /// </summary>
    public class MoneyOffExcelModel:ExcelModelBase
    {
        
        [ExcelField("活动名称",0)]
        public string Name { get; set; }

        [ExcelField("活动有效期", 1)]
        public string ActivityDate { get; set; }
        
        [ExcelField("优惠规则", 2)]
        public string ActivityRule { get; set; } 
        
        [ExcelField("当前状态", 3)]
        public string Status { get; set; }

    }
}
