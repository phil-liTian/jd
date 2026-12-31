using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Market.Client.Contract
{
    /// <summary>
    /// 验证单个营销活动商品请结果
    /// </summary>
    public class ActivityGoodsCheckResponse
    {
        /// <summary>
        /// 所属活动集合
        /// </summary>
        public List<ActivityEntity> activityList { get; set; }

        /// <summary>
        /// 商品id
        /// </summary>
        public long goodsId { get; set; }

        /// <summary>
        ///是否是活动商品
        /// </summary>
        public bool isActivityGoods { get; set; }
    }

    /// <summary>
    /// 营销活动实体
    /// </summary>
    public class ActivityEntity
    {
        /// <summary>
        /// 所属活动id
        /// </summary>
        public long activityId { get; set; }
        /// <summary>
        /// 活动规则种类id
        /// </summary>
        public int activityRuleId { get; set; }
    }
}
