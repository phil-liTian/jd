using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.OutSourcing
{
    /// <summary>
    /// 小票审核规则配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class RVMallRuleConfig : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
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
        ///// <summary>
        ///// POS机号阈值置信度
        ///// </summary>
        //public int DeviceIDConfidence { get; set; }
        ///// <summary>
        ///// 支付方式阈值置信度
        ///// </summary>
        //public int PayTypeConfidence { get; set; }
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
        #region 次优阈值
        /// <summary>
        /// 消费时间阈值置信度-次优
        /// </summary>
        public int SubTradeTimeConfidence { get; set; }
        /// <summary>
        /// 消费金额阈值置信度-次优
        /// </summary>
        public int SubAmountConfidence { get; set; }
        /// <summary>
        /// 商户阈值置信度-次优
        /// </summary>
        public int SubShopConfidence { get; set; }
        /// <summary>
        /// 交易流水号阈值置信度-次优
        /// </summary>
        public int SubSerialNoConfidence { get; set; }
        /// <summary>
        /// 整体阈值置信度-次优
        /// </summary>
        public int SubWholeConfidence { get; set; }
        /// <summary>
        /// 小票模板阈值置信度-次优
        /// </summary>
        public int SubReceiptTemplateConfidence { get; set; }
        /// <summary>
        /// 综合置信度-次优
        /// </summary>
        public int SubSynthesizeConfidence { get; set; }
        #endregion
        #region 小票审核V5
        ///// <summary>
        ///// 金额限制-人工审核
        ///// </summary>
        //public double ArtificialAuditLimitAmonut { get; set; }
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
        /// <summary>
        /// 是否补充凭证图片
        /// </summary>
        public bool IsSupplementVoucherPic { get; set; }
        /// <summary>
        /// 补充凭证指引
        /// </summary>
        public string SupplementVoucherGuide { get; set; }
        #endregion
        #region 基础字段
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        #endregion
        /// <summary>
        /// ai识别服务
        /// </summary>
        public DiscernServiceType DiscernServiceType { get; set; }
        /// <summary>
        /// 是否初始化商户识别模版
        /// </summary>
        public bool IsInitOCRShopTemplate { get; set; }
        /// <summary>
        /// 是否开启次优置信度
        /// </summary>
        public bool IsOpenSuboptimalConfidence { get; set; }
        /// <summary>
        /// 是否开启人工审核派单时段
        /// </summary>
        public bool IsOpenApportionTimes { get; set; }
        /// <summary>
        /// 人工审核派单开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ApportionStartTime { get; set; }
        /// <summary>
        /// 人工审核派单结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ApportionEndTime { get; set; }
        /// <summary>
        /// 自动通过复审抽样比例值(1/N)
        /// </summary>
        public int PassSampleReVerifyProprotion { get; set; }
        /// <summary>
        /// 商户抽样复审配置集合
        /// </summary>
        public List<RVShopSampleReVerifyConfig> ShopSampleReVerifyConfigList { get; set; }
        /// <summary>
        /// 抽样复审最小金额
        /// </summary>
        public double SampleReVerifyMinAmount { get; set; }
        /// <summary>
        /// 用户单日小票识别上限
        /// </summary>
        public int UserDayReceiptDiscernLimit { get; set; }
        /// <summary>
        /// 用户单日小票提交上限
        /// </summary>
        public int UserDayReceiptSubmitLimit { get; set; }
        /// <summary>
        /// 小票审核人数
        /// </summary>
        public int ReceiptVerifyNumber { get; set; }
        /// <summary>
        /// 是否跳过识别结果确认页
        /// </summary>
        public bool IsSkipConfirmPage { get; set; }
        /// <summary>
        /// 构造函数
        /// </summary>
        public RVMallRuleConfig()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            DiscernServiceType = DiscernServiceType.SelfDevelopAI;
            UserDayReceiptSubmitLimit = 50;
        }
    }


    /// <summary>
    /// 商户抽样复审配置
    /// </summary>
   [BsonIgnoreExtraElements]
    public class RVShopSampleReVerifyConfig
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 商户抽样比例值(1/N)
        /// </summary>
        public int ShopSampleProprotion { get; set; }
    }
}
