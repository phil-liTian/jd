using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business.ProductPromotion.Model
{
    /// <summary>
    /// 获取优惠信息入参
    /// </summary>
    public class GetExtendOutResultRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public List<string> VCodes { get; set; }

        /// <summary>
        /// 商品相关内容
        /// </summary>
        public string ExtendIn { get; set; }

        /// <summary>
        /// 优惠核销组件选择优惠内容
        /// </summary>
        public List<DiscountIn_Items> DiscountInData { get; set; }

        /// <summary>
        /// 用户积分
        /// </summary>
        public decimal UserPoints { get; set; } 
 
        /// <summary>
        /// 用户使用积分（积分抵现）
        /// </summary>
        public decimal UsePoints { get; set; }

        /// <summary>
        /// 0 获取用户可抵扣最大 积分  1 获取用户手动输入积分抵扣金额（积分抵现）
        /// </summary>
        public int UseBonusType { get; set; }

       /// <summary>
       /// 交易单号
       /// </summary>
        public string OrderTradeNo { get; set; }


        /// <summary>
        ///是否是拼团
        /// </summary>
        public bool isGroup { get; set; }

    }
}
