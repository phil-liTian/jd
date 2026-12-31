using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.MP.Config
{
    public class PromotionResponse
    {
        /// <summary>
        /// 优惠金额
        /// </summary>
        public decimal PromotionPrice { get; set; }
        /// <summary>
        /// 优惠积分
        /// </summary>
        public decimal PromotionPoints { get; set; }

        public string PromotionName { get; set; }
    }

    public class PromotionResult
    {
        /// <summary>
        /// 优惠内容
        /// </summary>
        public List<PromotionResponse> Promotions { get; set; }

        /// <summary>
        /// 提示
        /// </summary>
        public string Tips { get; set; }

        public PromotionResult()
        {
            Promotions = new List<PromotionResponse>();
        }
    }
}
