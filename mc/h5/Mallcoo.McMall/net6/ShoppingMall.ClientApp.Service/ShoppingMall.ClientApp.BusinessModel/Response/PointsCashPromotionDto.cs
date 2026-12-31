using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel.Response
{
    /// <summary>
    /// 积分抵现 优惠返回结果
    /// </summary>
    public class PointsCashPromotionDto
    {
        /// <summary>
        /// 展示类型
        /// </summary>
        public Dictionary<int,string> ShowTypeDict { get; set; }

        /// <summary>
        /// 积分兑换比例-金额
        /// </summary>
        public decimal RateMoney { get; set; }

        /// <summary>
        /// 积分兑换比例-积分
        /// </summary>
        public decimal RatePoints { get; set; }

        /// <summary>
        /// 弹框友好 红框内提示
        /// </summary>
        public string FriendlyTips { get; set; }

        /// <summary>
        /// 用户输入积分提示
        /// </summary>
        public string InputTips { get; set; }

        /// <summary>
        /// 是否有预算
        /// </summary>
        public bool HasBudget { get; set; } 

        /// <summary>
        /// 预算是否低于5%
        /// </summary>
        public bool Under5Percent { get; set; }
        public PointsCashPromotionDto()
        {
            ShowTypeDict = new Dictionary<int, string>();
        }
    }
}
