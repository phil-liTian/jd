using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.CacheUtil
{
    public  class CacheResponse
    {
    }

    public class PromotionDisplayStyleResponse
    {
        /// <summary>
        /// 查询分类 显示类型（true：图文模式，false：大图模式)
        /// </summary>
        public PromotionDisplayStyle PromotionDisplayStyle { get; set; }

        /// <summary>
        ///  日历背景图片【小程序使用】
        /// </summary>
        public string CalendarBgImg { get; set; }

        /// <summary>
        /// 是否在活动优惠首页和列表页展示往期回顾（True：展示，False：不展示，默认True）（以根结点为准）
        /// </summary>
        public bool IsLookBackShow { get; set; }


        public PromotionDisplayStyleResponse()
        {

        }
    }
}
