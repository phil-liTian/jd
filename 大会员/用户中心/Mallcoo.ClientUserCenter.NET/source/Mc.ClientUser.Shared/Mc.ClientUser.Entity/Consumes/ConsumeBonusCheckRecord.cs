using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.ClientUser.Entity.Consumes
{
    /// <summary>
    /// 消费积分核查记录
    /// MongoDB 索引规划（需运维手工创建）：
    /// 1. ux_mallid_consbonushistoryid 部分唯一：{ MallID:1, ConsBonusHistoryID:1 }，仅 ConsBonusHistoryID 大于 0
    ///    （数据补全中单据 ConsBonusHistoryID=0，不能进这条唯一索引）
    /// 1b. ux_mallid_tradeid unique：{ MallID:1, TradeID:1 }  补全中单幂等，并供作废事件按 TradeID 回写；替换原非唯一 ix_mallid_tradeid
    /// 2. ix_mallid_status_createtime：{ MallID:1, CheckStatus:1, CreateTime:-1 }  列表默认按核查单创建时间
    /// 3. ix_mallid_status_recordcreatetime：{ MallID:1, CheckStatus:1, RecordCreateTime:-1 }  补录时间筛选
    /// 关联反查（落库用，非本集合）：Consume(MallID+TradeID)；CsTicketBonus(MallID+CsTicketBonusIncNo)；PosTicketBonus(_id)
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ConsumeBonusCheckRecord : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        ///消费积分流水ID，唯一关联
        /// </summary>
        public long ConsBonusHistoryID { get; set; }
        /// <summary>
        ///交易ID
        /// </summary>
        public string TradeID { get; set; }
        /// <summary>
        ///交易号（作废链路 SerialNumberStrong 用）
        /// </summary>
        public string TradeNo { get; set; }
        /// <summary>
        ///交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        ///用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        ///卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        ///手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        ///店铺ID
        /// </summary>
        public long? ShopID { get; set; }
        /// <summary>
        ///店铺名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        ///商家编号（作废链路 SerialNumberStrong 需要）
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        ///交易金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        ///消费积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        ///积分来源，仅 {CRMRecord, PhotoBonus, CRM} 即 {3,4,6}（客服台/拍照积分含猫管家代传/线下CRM）
        /// </summary>
        public ConsBonusOrigin ConsBonusOrigin { get; set; }
        /// <summary>
        ///交易时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? TradeTime { get; set; }
        /// <summary>
        ///核查状态
        /// </summary>
        public ConsumeBonusCheckStatus CheckStatus { get; set; }
        /// <summary>
        ///处理方式
        /// </summary>
        public CheckHandleType HandleType { get; set; }
        /// <summary>
        ///退货处理中预标记
        /// </summary>
        public bool ReturnProcessing { get; set; }
        /// <summary>
        ///作废处理中预标记（核查页发起作废时置位，作废事件回写时区分来源）
        /// </summary>
        public bool DiscardProcessing { get; set; }
        /// <summary>
        ///补录时间（客服台/拍照业务表 CreateTime；反查失败回退 ConsBonusHistory.CreateTime）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? RecordCreateTime { get; set; }
        /// <summary>
        ///补录人员（客服台/拍照 Approver；反查失败回退 ConsBonusHistory.Creator）
        /// </summary>
        public string RecordUser { get; set; }
        /// <summary>
        ///小票图冗余（来自 Consume.ConsumePhotoList）
        /// </summary>
        public List<string> TicketPhotoList { get; set; }
        /// <summary>
        ///对内模板图快照（落库时读 ShopReceiptTemplate）
        /// </summary>
        public string InnerTemplatePhoto { get; set; }
        /// <summary>
        ///对内模板备注快照
        /// </summary>
        public string InnerRemark { get; set; }
        /// <summary>
        ///来源业务单 ID（CsTicketBonus.ID / PosTicketBonus.ID）
        /// </summary>
        public long? SourceTicketID { get; set; }
        /// <summary>
        ///来源业务关联键（Consume.RefID：客服台=CsTicketBonusIncNo，拍照=PosTicketBonus.ID）
        /// </summary>
        public string SourceRefID { get; set; }
        /// <summary>
        ///是否商场小票快照（来自 Cs/Pos.IsMallReceiptSnapshot）
        /// </summary>
        public bool IsMallReceiptSnapshot { get; set; }
        /// <summary>
        ///作废原因ID
        /// </summary>
        public long DiscardReasonID { get; set; }
        /// <summary>
        ///作废原因名称
        /// </summary>
        public string DiscardReasonName { get; set; }
        /// <summary>
        ///核查人ID
        /// </summary>
        public long CheckUserID { get; set; }
        /// <summary>
        ///核查人
        /// </summary>
        public string CheckUserName { get; set; }
        /// <summary>
        ///核查时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? CheckTime { get; set; }
        /// <summary>
        ///处理时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? HandleTime { get; set; }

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
        public ConsumeBonusCheckRecord()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
            CheckStatus = ConsumeBonusCheckStatus.WaitCheck;
            HandleType = CheckHandleType.None;
            ReturnProcessing = false;
            DiscardProcessing = false;
        }
    }
}
