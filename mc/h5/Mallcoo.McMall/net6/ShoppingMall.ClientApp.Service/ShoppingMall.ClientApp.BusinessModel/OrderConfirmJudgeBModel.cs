using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    /// <summary>
    /// 订单确认的各种判断存储
    /// </summary>
    public class OrderConfirmJudgeBModel
    {
        /// <summary>
        /// 是否全部支持自提（true：全部支持自提，false：有商品不支持自提）
        /// </summary>
        public bool isAllStorePickup { get; set; }

        /// <summary>
        /// 是否有一个商品支持物流（false：所有商品都不支持物流，ture：里面最少有一个商品支持物流）
        /// </summary>
        public bool isOneExistsLogistics { get; set; }

        /// <summary>
        /// 储值卡金额规定
        /// </summary>
        public long MaxCardMoney { get; set; }

        /// <summary>
        /// 当前选择的所有储值卡金额加起来是否超出国家规定的储值卡金额限制（true：超出限制,false：没有超出限制）
        /// </summary>
        public bool IsTriggerMaxCardMoney { get; set; }

        /// <summary>
        /// 用户当前的可用积分
        /// </summary>
        public double UserBonus { get; set; }

        /// <summary>
        /// 是否需要填写清关信息（true：需要填写）
        /// </summary>
        public bool HasCustomClear { get; set; }

        ///// <summary>
        ///// 京东速配校验失败原因
        ///// </summary>
        //public Result JDSendCheck { get; set; }

        /// <summary>
        /// 服务器当前时间
        /// </summary>
        public DateTime ServerCurrentTime { get; set; }
    }
}
