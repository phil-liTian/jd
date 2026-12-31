using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.ExcelModel
{
    public class PointsCashExcelModel: ExcelModelBase
    {
        [ExcelField("活动名称", 0)]
        public string Name { get; set; }

        [ExcelField("活动有效期", 1)]
        public string ActivityDate { get; set; }
        

        [ExcelField("剩余预算/活动总预算（元）", 2)]
        public string BudgetDesc { get; set; }

        [ExcelField("参与商户", 3)]
        public string JoinShop { get; set; }

        [ExcelField("优惠规则", 4)]
        public string ActivityRule { get; set; }

        [ExcelField("当前状态", 5)]
        public string Status { get; set; }
    }
}
