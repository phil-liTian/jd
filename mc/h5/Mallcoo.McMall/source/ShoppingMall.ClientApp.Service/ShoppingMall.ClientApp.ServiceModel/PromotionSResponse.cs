using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    public class PromotionSResponse
    {
        /// <summary>
        /// 优惠类型
        /// </summary>
        public PromotionCatetory PromotionType { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public decimal PromotionPrice { get; set; }
        /// <summary>
        /// 优惠积分
        /// </summary>
        public decimal PromotionPoints { get; set; }

        public string PromotionName { get; set; }

        /// <summary>
        /// 是否展示优惠提示，目前仅满减预算
        /// </summary>
        public bool ShowTips { get; set; }
    }

    public class PromotionResult
    {
        /// <summary>
        /// 优惠内容
        /// </summary>
        public List<PromotionSResponse> Promotions { get; set; }

        /// <summary>
        /// 提示
        /// </summary>
        public string Tips { get; set; }


        /// <summary>
        /// 商品运费模板相关
        /// </summary>
        public List<OrderConfirmDeliverAllSModel> OrderConfirmDeliverList { get; set; }

        public PromotionResult()
        {
            Promotions = new List<PromotionSResponse>();
        }
    }
}
