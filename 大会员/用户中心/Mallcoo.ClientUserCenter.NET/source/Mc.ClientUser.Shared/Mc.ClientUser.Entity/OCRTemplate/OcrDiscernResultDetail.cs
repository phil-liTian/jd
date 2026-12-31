using Mc.ClientUser.Enum;
using Mc.ClientUser.Enum.OcrTemplate;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.OCRTemplate
{
    /// <summary>
    /// 商户识别结果明细
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OcrDiscernResultDetail : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 拍照积分单ID
        /// </summary>
        public long PosTicketBonusID { get; set; }
        /// <summary>
        /// 小票识别流水号
        /// </summary>
        public string TraceID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long? ShopID { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 消费时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? TradeTime { get; set; }
        /// <summary>
        /// 申请时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ApplyTime { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string SerialNo { get; set; }
        /// <summary>
        /// 审核状态
        /// </summary>
        public PosTicketBonusStatus AuditStatus { get; set; }
        /// <summary>
        /// 回复类型(驳回)
        /// </summary>
        public Enum.RVReplyMaxType RVReplyMaxType { get; set; }
        /// <summary>
        /// 驳回原因
        /// </summary>
        public string RVReplyReason { get; set; }
        /// <summary>
        /// pos小票图片地址
        /// </summary>
        public string PosTicketPhoto { get; set; }
        /// <summary>
        /// 审核方式(1:手动,2:自动)
        /// </summary>
        public int AuditType { get; set; }
        /// <summary>
        /// 整体置信度
        /// </summary>
        public double WholeConfidence { get; set; }
        /// <summary>
        /// 识别商户ID
        /// </summary>
        public long OcrShopID { get; set; }
        /// <summary>
        /// 识别商户名称
        /// </summary>
        public string OcrShopName { get; set; }
        /// <summary>
        /// 商户输出有效性
        /// </summary>
        public OcrOutputType OcrShopOutputType { get; set; }
        /// <summary>
        /// 商户结果正确性
        /// </summary>
        public OcrResultType OcrShopResultType { get; set; }
        /// <summary>
        /// 识别票据类型
        /// </summary>
        public int OcrTicketType { get; set; }
        /// <summary>
        /// 识别模版编号
        /// </summary>
        public string OcrTemplateCode { get; set; }
        /// <summary>
        /// 识别消费时间
        /// </summary>
        public DateTime? OcrTradeTime { get; set; }
        /// <summary>
        /// 消费日期输出有效性
        /// </summary>
        public OcrOutputType OcrTradeDateOutputType { get; set; }
        /// <summary>
        /// 消费日期结果正确性
        /// </summary>
        public OcrResultType OcrTradeDateResultType { get; set; }
        /// <summary>
        /// 消费时间输出有效性
        /// </summary>
        public OcrOutputType OcrTradeTimeOutputType { get; set; }
        /// <summary>
        /// 消费时间结果正确性
        /// </summary>
        public OcrResultType OcrTradeTimeResultType { get; set; }
        /// <summary>
        /// 识别消费金额
        /// </summary>
        public decimal OcrAmount { get; set; }
        /// <summary>
        /// 金额输出有效性
        /// </summary>
        public OcrOutputType OcrAmountOutputType { get; set; }
        /// <summary>
        /// 金额结果正确性
        /// </summary>
        public OcrResultType OcrAmountResultType { get; set; }
        /// <summary>
        /// 识别交易流水号
        /// </summary>
        public string OcrSerialNo { get; set; }
        /// <summary>
        /// 交易流水号输出有效性
        /// </summary>
        public OcrOutputType OcrSerialNoOutputType { get; set; }
        /// <summary>
        /// 交易流水号结果正确性
        /// </summary>
        public OcrResultType OcrSerialNoResultType { get; set; }
        /// <summary>
        /// 是否本商场小票
        /// </summary>
        public int OcrHasMall { get; set; }
        /// <summary>
        /// 识别本商场小票结果正确性
        /// </summary>
        public OcrHasMallResultType OcrHasMallResultType { get; set; }
        /// <summary>
        /// StopTypes
        /// </summary>
        public int[] StopTypes { get; set; }
        /// <summary>
        /// 识别驳回结果正确性
        /// </summary>
        public OcrReplyResultType OcrReplyResultType { get; set; }
        /// <summary>
        /// 执行状态
        /// </summary>
        public QueueTaskStatus TaskStatus { get; set; }
        /// <summary>
        /// 抽样复审状态
        /// </summary>
        public ReVerifyStatus ReVerifyStatus { get; set; }
        /// <summary>
        /// 数据来源(0:其他1:小程序，2:拍照积分一体机)
        /// </summary>
        public PosTicketDataSource DataSource { get; set; }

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
        /// 构造函数
        /// </summary>
        public OcrDiscernResultDetail()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
