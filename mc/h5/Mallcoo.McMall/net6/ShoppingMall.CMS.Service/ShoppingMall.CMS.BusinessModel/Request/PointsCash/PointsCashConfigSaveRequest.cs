using ShoppingMall.CMS.BusinessModel.DTO.PointsCash;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request.PointsCash
{
    /// <summary>
    /// 积分抵现活动配置
    /// </summary>
    public class PointsCashConfigSaveRequest
    {
        /// <summary>
        /// 项目ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 积分金额比例（金额）
        /// </summary>
        public decimal RateMoney { get; set; }

        /// <summary>
        /// 积分金额比例（积分）
        /// </summary>
        public decimal RatePoints { get; set; }

        /// <summary>
        /// 卡等级兑换比例配置
        /// </summary>
        public List<PointsCashCardLevelDto> CardRateList { get; set; } = new List<PointsCashCardLevelDto>();
    }
}
