using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.ExcelModel
{
    /// <summary>
    /// 会员权益活动列表导出
    /// </summary>
    public class MemberPromotionExcelModel: ExcelModelBase
    {
        [ExcelField("活动名称", 0)]
        public string Name { get; set; }

        [ExcelField("活动有效期", 1)]
        public string ActivityDate { get; set; }

        [ExcelField("会员权益优惠", 2)]
        public string PromotionDesc { get; set; }

        [ExcelField("剩余预算/活动总预算（元）", 3)]
        public string BudgetDes { get; set; }

        [ExcelField("当前状态", 4)]
        public string Status { get; set; }
    }
}
