using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.ExcelModel
{
    /// <summary>
    /// 分销活动列表导出
    /// </summary>
    public class DActivityExcelModel:ExcelModelBase
    {
        [ExcelField("分销活动ID", 0)]
        public long ID { get; set; }

        [ExcelField("分销活动名称", 1)]
        public string Name { get; set; }

        [ExcelField("分销活动类型", 2)]
        public string DisActivityType { get; set; }

        [ExcelField("活动有效期", 3)]
        public string ActivityDate { get; set; }

        [ExcelField("活动商品数", 4)]
        public long ItemsCount { get; set; }

        [ExcelField("分销员总数", 5)]
        public long DistributersCount { get; set; }  
        
        [ExcelField("参与用户数", 6)]
        public long DisUserCount { get; set; }

        [ExcelField("参与订单数", 7)]
        public long DisOrderCount { get; set; }

        [ExcelField("状态", 8)]
        public string Status { get; set; }
    }
}
