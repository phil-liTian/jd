using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 活动日历返回实体
    /// </summary>
    public class ActivityCalendarResponseModel : ResponseModel<List<ActivityCalendarModel>>
    {

    }

    /// <summary>
    /// 有效日期
    /// </summary>
    public class ActivityCalendarModel
    {
        /// <summary>
        /// 日期天数【】
        /// </summary>
        public long TimeLong { get; set; }

        /// <summary>
        /// 展示日期
        /// </summary>
        public DateTime ShowDate { get; set; }

        /// <summary>
        /// 是否展示背景
        /// </summary>
        public bool IsShowBG { get; set; }
        /// <summary>
        /// 是否有剩余场次
        /// </summary>
        public bool IsHasSession { get; set; }

        /// <summary>
        /// 是否已报名
        /// </summary>
        public bool IsSignIn { get; set; }
        /// <summary>
        /// 场次数量
        /// </summary>
        public int SessionQuantity { get; set; }

        public ActivityCalendarModel()
        {
            IsShowBG = false;
            IsSignIn = false;
        }
    }
}
