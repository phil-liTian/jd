using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request
{
    /// <summary>
    /// 获取会员优惠活动 同一时段参与的商品与商户
    /// </summary>
    public class MemberSamePeriodRequest
    {
        /// <summary>
        /// 当前活动Id
        /// </summary>
        public long ActivityId { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime BeginTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime EndTime { get; set; }


        /// <summary>
        /// 活动类型
        /// </summary>
        public MemberActivityType ActivityType { get; set; }

        public MemberSamePeriodRequest()
        {
            ActivityType = MemberActivityType.Medal;
        }
    }
}
