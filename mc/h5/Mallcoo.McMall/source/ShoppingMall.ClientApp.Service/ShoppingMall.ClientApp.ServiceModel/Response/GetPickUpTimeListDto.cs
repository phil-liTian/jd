using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Response
{
    /// <summary>
    /// 获取商品的自提预约时间
    /// </summary>
    public class GetPickUpTimeListDto
    {
        /// <summary>
        /// 第几天 0 当前 1明天 
        /// </summary>
        public int Day { get; set; }

        /// <summary>
        /// 日期描述
        /// </summary>
        public string DateDesc { get; set; }
        
        /// <summary>
        /// 周描述
        /// </summary>
        public string WeekDesc { get; set; }

        /// <summary>
        /// 时段
        /// </summary>
        public List<PeriodItem> Items { get; set; }

        public GetPickUpTimeListDto()
        {
            Items = new List<PeriodItem>();
        }
    }

    /// <summary>
    /// 选择时段
    /// </summary>
    public class PeriodItem
    {

        /// <summary>
        /// 初始时间
        /// </summary>
        public string StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public string EndTime { get; set; }

        /// <summary>
        /// 展示描述
        /// </summary>
        public string Desc { get; set; }
    }
}
