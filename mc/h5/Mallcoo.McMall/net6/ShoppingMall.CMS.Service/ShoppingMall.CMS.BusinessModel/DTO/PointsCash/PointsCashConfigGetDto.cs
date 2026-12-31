using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.DTO.PointsCash
{
    /// <summary>
    /// 获取积分动态抵扣配置
    /// </summary>
    public class PointsCashConfigGetDto
    {
        /// <summary>
        /// 默认 积分金额比例（金额）
        /// </summary>
        public decimal RateMoney { get; set; }

        /// <summary>
        /// 默认  积分金额比例（积分）
        /// </summary>
        public decimal RatePoints { get; set; }

        /// <summary>
        /// 卡等级兑换比例配置
        /// </summary>
        public List<PointsCashCardLevelDto> CardRateList { get; set; } = new List<PointsCashCardLevelDto>();
    }
}
