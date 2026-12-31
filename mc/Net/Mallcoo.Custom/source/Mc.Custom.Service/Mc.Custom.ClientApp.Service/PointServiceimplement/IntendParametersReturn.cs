using Mc.Consume.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.PointServiceimplement
{
    public class IntendParametersReturn
    {
        /// <summary>
        /// 消费金额
        /// </summary>
        public double amt { get; set; }
        /// <summary>
        /// 消费时间
        /// </summary>
        public DateTime tradeTime { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string transaction_id { get; set; }
        /// <summary>
        /// 第三方商户编号
        /// </summary>
        public string shopCode { get; set; }
        /// <summary>
        /// 猫酷商户编号
        /// </summary>
        public long shopId { get; set; }
        /// <summary>
        /// 设备id
        /// </summary>
        public string pos_id { get; set; }

        /// <summary>
        /// 扫码备注
        /// </summary>
        public string scan_remark { get; set; }

        /// <summary>
        /// 其余字段
        /// </summary>
        public string other { get; set; }

        #region 新增字段
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double PromotionAmount { get; set; }

        /// <summary>
        /// 实际付款
        /// </summary>
        public double ReceivableAmount { get; set; }

        /// <summary>
        /// 订单优惠list
        /// </summary>
        public List<ConsumePromotion> ConsumePromotionList { get; set; }

        /// <summary>
        ///  Sku 明细
        /// </summary>
        public List<ConsumeSku> ConsumeSkuList { get; set; }
        /// <summary>
        /// 付费明细
        /// </summary>
        public List<ConsumePay> ConsumePayList { get; set; } 
        #endregion
    }
}
