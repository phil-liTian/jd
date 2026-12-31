using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.ExcelModel
{

    /// <summary>
    /// 勋章活动列表导出
    /// </summary>
    public class MedalExcelModel: ExcelModelBase
    {
    
        [ExcelField("活动名称", 0)]
        public string Name { get; set; }

        [ExcelField("活动有效期", 1)]
        public string ActivityDate { get; set; }

        [ExcelField("勋章专享", 2)]
        public string MedalOnly { get; set; }

        [ExcelField("勋章优惠", 3)]
        public string MedalPromotion { get; set; }

        [ExcelField("当前状态", 4)]
        public string Status { get; set; }
    }
}
