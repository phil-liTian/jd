using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 商场小票抽样复审记录表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallReceiptSampleReVerifyRecord : IAutoIncr<long>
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
        /// 关联ID
        /// </summary>
        public long RefID { get; set; }
        #region 消费积分相关信息
        /// <summary>
        /// 消费时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? TradeTime { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        ///商家ID
        /// </summary>
        public long? ShopID { get; set; }
        /// <summary>
        /// ShopCode
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        /// 商家名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        public string DeviceID { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string SerialNo { get; set; }
        /// <summary>
        /// 回复原因(驳回)
        /// </summary>
        public string RVReplyReason { get; set; }
        /// <summary>
        /// 回复类型(驳回)
        /// </summary>
        public Enum.RVReplyMaxType RVReplyMaxType { get; set; }
        /// <summary>
        /// 拍照积分状态
        /// </summary>
        public PosTicketBonusStatus PosTicketBonusStatus { get; set; }
        #endregion
        #region 抽样复审信息
        /// <summary>
        /// 与复审消费时间是否相等
        /// </summary>
        public bool TradeTimeIsEqual { get; set; }
        /// <summary>
        /// 与复审金额是否相等
        /// </summary>
        public bool AmountIsEqual { get; set; }
        /// <summary>
        /// 与复审商户是否相等
        /// </summary>
        public bool ShopIsEqual { get; set; }
        /// <summary>
        /// 与复审交易流水号是否相等
        /// </summary>
        public bool SerialNoIsEqual { get; set; }
        /// <summary>
        /// 与复审设备ID是否相等
        /// </summary>
        public bool DeviceIDIsEqual { get; set; }
        /// <summary>
        /// 与复审回复原因(驳回)是否相等
        /// </summary>
        public bool RVReplyReasonIsEqual { get; set; }
        /// <summary>
        /// 与复审小票审核状态是否相等
        /// </summary>
        public bool PosTicketBonusStatusIsEqual { get; set; }
        /// <summary>
        /// 复审消费时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? AuditTradeTime { get; set; }
        /// <summary>
        /// 复审消费金额
        /// </summary>
        public double AuditAmount { get; set; }
        /// <summary>
        ///复审商家ID
        /// </summary>
        public long? AuditShopID { get; set; }
        /// <summary>
        /// 复审商家名称
        /// </summary>
        public string AuditShopName { get; set; }
        /// <summary>
        /// 复审交易流水号
        /// </summary>
        public string AuditSerialNo { get; set; }
        /// <summary>
        /// 复审设备ID
        /// </summary>
        public string AuditDeviceID { get; set; }
        /// <summary>
        /// 复审回复原因(驳回)
        /// </summary>
        public string AuditRVReplyReason { get; set; }
        /// <summary>
        /// 复审回复类型(驳回)
        /// </summary>
        public Enum.RVReplyMaxType AuditRVReplyMaxType { get; set; }
        /// <summary>
        /// 复审拍照积分状态
        /// </summary>
        public PosTicketBonusStatus AuditPosTicketBonusStatus { get; set; }
        /// <summary>
        /// 审核人ID
        /// </summary>
        public long ApproverID { get; set; }
        /// <summary>
        /// 审核人
        /// </summary>
        public string Approver { get; set; }
        /// <summary>
        /// 审核时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ApproverTime { get; set; }
        /// <summary>
        /// 抽样复审状态
        /// </summary>
        public Enum.ReceiptSampleReVerifyStatus ReceiptSampleReVerifyStatus { get; set; }
        #endregion
        /// <summary>
        ///拍照积分创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime PosTicketBonusCreateTime { get; set; }
        #region 基础字段
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion

        /// <summary>
        /// 票据类型（驳回）
        /// </summary>
        public BillTypeEnum AuditBillType { get; set; }


        /// <summary>
        /// 构造函数
        /// </summary>
        public MallReceiptSampleReVerifyRecord()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
