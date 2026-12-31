using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 冗余实体
    /// </summary>
    public class RedundanceDModel
    {
    }

    /// <summary>
    /// 消费支付实体(暂MP后台客服台积分&&拍照积分使用)
    /// </summary>
    public class ConsumePayDModel
    {
        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType PayType { get; set; }
        /// <summary>
        ///支付金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 支付单号
        /// </summary>
        public string PayNo { get; set; }
    }

    /// <summary>
    /// 消费优惠实体(暂MP后台客服台积分&&拍照积分使用)
    /// </summary>
    public class ConsumePromotionDModel
    {
        /// <summary>
        /// 优惠类型
        /// </summary>
        public PromotionType PromotionType { get; set; }
        /// <summary>
        /// 优惠说明
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double Amount { get; set; }
    }
}
