using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Promotion.WebSite.Util
{
    public class DictData
    {
        /// <summary>
        /// 优惠活动排序
        /// 1：开始时间降序，2：开始时间升序，3：结束时间降序，4：结束时间升序，5：默认排序
        /// </summary>
        public readonly static Dictionary<int, string> PromotionSortDict = new Dictionary<int, string>() {
            {1,"开始时间降序" },
            {2,"开始时间升序" },
            {3,"结束时间降序" },
            {4,"结束时间升序" },
            {5,"默认排序" }
        };
    }
}