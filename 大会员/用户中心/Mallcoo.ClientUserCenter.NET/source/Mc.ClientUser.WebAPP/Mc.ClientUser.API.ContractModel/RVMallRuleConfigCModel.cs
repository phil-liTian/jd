using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    /// <summary>
    /// AI小票审核商场配置实体
    /// </summary>
   public class RVMallRuleConfigCModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsEnable { get; set; }
        /// <summary>
        /// 小票识别结果自动通过
        /// </summary>
        public bool IsInvoiceAutomaticPass { get; set; }
        #region 阈值
        /// <summary>
        /// 消费时间阈值置信度
        /// </summary>
        public int TradeTimeConfidence { get; set; }
        /// <summary>
        /// 消费金额阈值置信度
        /// </summary>
        public int AmountConfidence { get; set; }
        /// <summary>
        /// 商户阈值置信度
        /// </summary>
        public int ShopConfidence { get; set; }
        /// <summary>
        /// 交易流水号阈值置信度
        /// </summary>
        public int SerialNoConfidence { get; set; }
        /// <summary>
        /// 整体阈值置信度
        /// </summary>
        public int WholeConfidence { get; set; }
        /// <summary>
        /// 小票模板阈值置信度
        /// </summary>
        public int ReceiptTemplateConfidence { get; set; }
        /// <summary>
        /// 自动审核最大金额
        /// </summary>
        public long AmountThreshold { get; set; }
        /// <summary>
        /// 综合置信度
        /// </summary>
        public int SynthesizeConfidence { get; set; }
        /// <summary>
        /// 最大消费金额
        /// </summary>
        public double MaxAmonut { get; set; }
        #endregion
        #region 小票审核V5
        /// <summary>
        /// 金额限制-指派商场
        /// </summary>
        public double AssignShopLimitAmonut { get; set; }
        /// <summary>
        /// 金额限制-服务台积分
        /// </summary>
        public double ReceptionBonusLimitAmonut { get; set; }
        /// <summary>
        /// (不)可积分票类型定义
        /// </summary>
        public string BonusTicketTypeDefinition { get; set; }
        /// <summary>
        /// (不)计入积分金额类型定义
        /// </summary>
        public string IncludedBonusAmountTypeDefinition { get; set; }
        /// <summary>
        /// 消费金额取值
        /// </summary>
        public string ConsumeAmountDefinition { get; set; }
        /// <summary>
        /// 消费时间取值
        /// </summary>
        public string ConsumeTimeDefinition { get; set; }
        /// <summary>
        /// 流水号取值
        /// </summary>
        public string SerialNumberDefinition { get; set; }
        /// <summary>
        /// 其他-特殊规则
        /// </summary>
        public string OtherSpecialDefinition { get; set; }
        /// <summary>
        /// 是否预选商户
        /// </summary>
        public bool IsPrevSelectShop { get; set; }
        #endregion
        /// <summary>
        /// 是否补充凭证图片
        /// </summary>
        public bool IsSupplementVoucherPic { get; set; }
        /// <summary>
        /// 补充凭证指引
        /// </summary>
        public string SupplementVoucherGuide { get; set; }
        /// <summary>
        /// 是否跳过识别结果确认页
        /// </summary>
        public bool IsSkipConfirmPage { get; set; }
    }


    public class GetRVMallRuleConfigRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    public class GetRVMallRuleConfigResponse : ResponseModel<RVMallRuleConfigCModel>
    {
    }
}
