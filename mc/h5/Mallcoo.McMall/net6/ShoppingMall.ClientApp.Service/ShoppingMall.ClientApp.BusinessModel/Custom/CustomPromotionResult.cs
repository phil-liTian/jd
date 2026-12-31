using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel.Custom
{
    /// <summary>
    /// 
    /// </summary>
    public class CustomPromotionResult
    {
        /// <summary>
        /// 优惠内容
        /// </summary>
        public List<PromotionBResponse> Promotions { get; set; }

        /// <summary>
        /// 提示
        /// </summary>
        public string Tips { get; set; }

        /// <summary>
        /// 积分抵扣金额
        /// </summary>
        public decimal DeductMoney { get; set; }

        /// <summary>
        /// 抵扣积分
        /// </summary>
        public decimal DeductBonus { get; set; }

        /// <summary>
        /// 用户当前积分
        /// </summary>
        public decimal UserBonus { get; set; }

        public CustomPromotionResult()
        {
            Promotions = new List<PromotionBResponse>();
        }
    }
}
