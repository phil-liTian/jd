using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.ExcelModel
{
    /// <summary>
    /// 拼团活动 导出
    /// </summary>
    public class GroupExcelModel:ExcelModelBase
    {

        
        [ExcelField("活动有效期", 0)]
        public string ActivityDate { get; set; }


        [ExcelField("活动名称", 1)]
        public string Name { get; set; }

        [ExcelField("权重", 2)]
        public long Rank { get; set; }

        [ExcelField("成团订单数", 3)]
        public int GroupOrderCount { get; set; }

        [ExcelField("成团总人数", 4)]
        public int GroupPeopleCount { get; set; }

        [ExcelField("销售金额", 5)]
        public string TotalPrice { get; set; }

        [ExcelField("消耗积分", 6)]
        public string TotalPoints { get; set; }

        [ExcelField("拼团类型", 7)]
        public string GAType { get; set; }

        [ExcelField("当前状态", 8)]
        public string Status { get; set; }
    }
}
