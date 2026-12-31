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

        /// <summary>
        /// 积分兑换比例-金额
        /// </summary>
        public decimal RateMoney { get; set; }

        /// <summary>
        /// 积分兑换比例-积分
        /// </summary>
        public decimal RatePoints { get; set; }

        /// <summary>
        /// 是否不可以用
        /// </summary>
        public bool IsUnUsed { get; set; }

        /// <summary>
        /// 不可使用提示
        /// </summary>
        public string UnUsedTips { get; set; }
        

        /// <summary>
        /// 弹框友好 红框内提示
        /// </summary>
        public string FriendlyTips { get; set; }

        /// <summary>
        /// 用户输入积分提示
        /// </summary>
        public string InputTips { get; set; }

        /// <summary>
        /// 默认文档，当前仅积分抵现使用
        /// </summary>
        public string DefTips { get; set; } = "请详见商品详情页活动规则";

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
