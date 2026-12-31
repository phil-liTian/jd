using Mc.ClientUser.Enum;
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
    /// 小票审核记录
    /// 索引PosTicketBonusID
    /// 索引TaskID
    /// 索引ReceiptVerifyStatus+ApprovedStartTime
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ReceiptVerifyRecord : IAutoIncr<long>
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
        /// 拍照积分记录关联ID
        /// </summary>
        public long PosTicketBonusID { get; set; }
        /// <summary>
        /// 拍照积分上传时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime PosTicketBonusUploadTime { get; set; }
        /// <summary>
        /// 任务关联ID(小票审核任务关联ID)
        /// </summary>
        public long TaskNO { get; set; }
        /// <summary>
        /// 审核开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ApprovedStartTime { get; set; }

        /// <summary>
        /// 审核结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ApprovedEndTime { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary> 
        public ReceiptVerifyStatus ReceiptVerifyStatus { get; set; }
        /// <summary>
        /// 是否复审单
        /// </summary>
        public bool IsReVerify { get; set; }

        /// <summary>
        /// 是否重审单
        /// </summary>
        public bool IsAgainVerify { get; set; }
        /// <summary>
        /// 小票审核类型
        /// </summary>
        public ReceiptVerifyType ReceiptVerifyType { get; set; }

        #region 单据信息
        /// <summary>
        /// 交易时间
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
        /// 备注
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 驳回描述(原驳回原因)
        /// </summary>
        public string RejectReason { get; set; }
        /// <summary>
        /// 回复类型(驳回)
        /// </summary>
        public Enum.RVReplyMaxType RVReplyMaxType { get; set; }
        /// <summary>
        /// 回复原因(驳回)
        /// </summary>
        public string RVReplyReason { get; set; }
        /// <summary>
        /// 最终审核状态
        /// </summary> 
        public ReceiptVerifyStatus FinalReceiptVerifyStatus { get; set; }
        /// <summary>
        /// 最终驳回描述
        /// </summary>
        public string FinalRejectReason { get; set; }
        /// <summary>
        /// 最终回复类型(驳回)
        /// </summary>
        public Enum.RVReplyMaxType FinalRVReplyMaxType { get; set; }
        /// <summary>
        /// 最终回复原因(驳回)
        /// </summary>
        public string FinalRVReplyReason { get; set; }

        #endregion

        /// <summary>
        /// 是否锁定
        /// </summary>
        public bool IsLocked { get; set; }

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

        #endregion

        /// <summary>
        /// 票据类型（驳回）
        /// </summary>
        public BillTypeEnum AuditBillType { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public ReceiptVerifyRecord()
        {
            ReceiptVerifyType = ReceiptVerifyType.Verify;
            ReceiptVerifyStatus = ReceiptVerifyStatus.Approving;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            ApprovedStartTime = DateTime.Now;
        }
    }
}
