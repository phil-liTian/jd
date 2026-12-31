#if Mc_ClientUser_Entity
using Mc.Mall.Enum;
#else
using Mallcoo.Lib.Enum;
#endif
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Entity.Bonus;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 拍照积分
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PosTicketBonus : IAutoIncr<long>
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
        ///商家ID
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        /// 商家名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 用户姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// pos小票图片地址
        /// </summary>
        public string PosTicketPhoto { get; set; }

        /// <summary>
        /// pos小票图片地址
        /// </summary>
        public List<string> PosTicketPhotoList { get; set; }

        /// <summary>
        /// 设备ID
        /// </summary>
        public string DeviceID { get; set; }

        /// <summary>
        /// 交易流水号
        /// </summary>
        public string SerialNo { get; set; }

        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// 积分结果
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 上传时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 状态，0：待审核，1：已审核，-1：驳回
        /// </summary>
        public PosTicketBonusStatus Status { get; set; }

        /// <summary>
        /// 删除状态
        /// </summary>
        public Status DelStatus { get; set; }

        /// <summary>
        /// 审核时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ApprovedTime { get; set; }
        /// <summary>
        /// 服务端处理时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? VerifyTime { get; set; }

        /// <summary>
        /// 审核人ID
        /// </summary>
        public long ApproverID { get; set; }

        /// <summary>
        /// 审核人
        /// </summary>
        public string Approver { get; set; }

        /// <summary>
        /// 回复客户
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// 备注
        /// 三十字以内，该字段可同步CRM，C端用户预计可见（驳回时仅后台可见）
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 操作备注
        /// 一百字以内，此字段仅做后端管理使用
        /// </summary>
        public string OpDesc { get; set; }

        /// <summary>
        /// 积分类型
        /// </summary>
        public BonusAction BonusAction { get; set; }

        /// <summary>
        /// 交易时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? TradeTime { get; set; }
        /// <summary>
        ///  第三个CRM系统，是否拍照积分只使用审批功能
        /// </summary>
        public bool IsOnlyMark { get; set; }
        /// <summary>
        ///审核结果
        /// </summary>
        public string VerifyMsg { get; set; }
        /// <summary>
        /// 审核状态码
        /// </summary>
        public int VerifyErrCode { get; set; }
        /// <summary>
        /// 附加1
        /// </summary>
        public string Additional1 { get; set; }
        /// <summary>
        /// 附加2
        /// </summary>
        public string Additional2 { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public Enum.PayType PayType { get; set; }

        /// <summary>
        /// 驳回原因类型
        /// </summary>
        //public BillBackType? BillBackType;

        /// <summary>
        /// 未通过审核原因
        /// </summary>
        //public string UnApprovedReason;


        /// <summary>
        /// 积分结果：true：积分成，false：积分失败
        /// </summary>
        //public bool IsBonusSuccess;

        /// <summary>
        /// 积分失败原因
        /// </summary>
        //public string BonusFailReason;
        #region 猫酷众包字段
        /// <summary>
        /// 审核人集合(拍照积分众包专用)
        /// </summary>
        public List<long> ApproverList { get; set; }
        /// <summary>
        /// 是否即将超时
        /// </summary>
        public bool IsFastTimeOut { get; set; }
        /// <summary>
        /// 是否复审
        /// </summary>
        public bool IsReVerify { get; set; }
        /// <summary>
        /// 复审锁定
        /// </summary>
        public bool ReVerifyLock { get; set; }
        /// <summary>
        /// 是否猫酷众包审核拍照积分单
        /// </summary>
        public bool IsMcOutSource { get; set; }
        /// <summary>
        /// 是否派单
        /// </summary>
        public bool IsApportion { get; set; }
        /// <summary>
        /// 是否自动审核通过
        /// </summary>
        public bool IsInvoiceAutomaticPass { get; set; }
        /// <summary>
        /// 猫酷众包-异常订单类型
        /// </summary>
        public PosTicketErrorOrderType ErrorOrderType { get; set; }
        /// <summary>
        /// 回复类型(驳回)
        /// </summary>
        public Enum.RVReplyMaxType RVReplyMaxType { get; set; }
        /// <summary>
        /// 猫酷众包-驳回原因
        /// </summary>
        public string RVReplyReason { get; set; }
        /// <summary>
        /// 猫酷众包-审核动作角色
        /// </summary>
        public Enum.RVApprovedActionRole RVApprovedActionRole { get; set; }
        #endregion
        #region 小票识别使用字段
        /// <summary>
        /// 小票流水号(小票识别接口使用)
        /// </summary>
        public string ReceiptSerialNo { get; set; }
        /// <summary>
        /// 是否回调过小票识别人工审核结果回传接口
        /// </summary>
        public bool IsBackInterface { get; set; }
        #endregion

        #region 抽样复审字段
        /// <summary>
        /// 抽样复审状态
        /// </summary>
        public Enum.ReceiptSampleReVerifyStatus ReceiptSampleReVerifyStatus { get; set; }
        #endregion
        /// <summary>
        /// 小票动作状态(暂时为抽样复审)
        /// </summary>
        public ReceiptActionStatus ReceiptActionStatus { get; set; }

        #region 支付优惠相关字段
        /// <summary>
        ///订单总金额=应付金额+优惠金额
        /// </summary>
        public double OrderTotalAmount { get; set; }
        /// <summary>
        /// 优惠总金额
        /// </summary>
        public double PromotionTotalAmount { get; set; }
        /// <summary>
        /// 消费支付明细
        /// </summary>
        public List<ConsumePayModel> ConsumePayList { get; set; }
        /// <summary>
        /// 消费优惠明细
        /// </summary>
        public List<ConsumePromotionModel> ConsumePromotionList { get; set; }
        #endregion

        /// <summary>
        /// 拍照小票数据来源(0:其他，1:微信小程序，2:AIM，3:猫管家代传)
        /// </summary>
        public PosTicketDataSource DataSource { get; set; }

        /// <summary>
        /// 记录创建人ID。HostAPI 登记时写入当前登录人，审核不修改
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 票据类型（驳回）
        /// </summary>
        [BsonIgnore]
        public BillTypeEnum AuditBillType { get; set; }

        #region 外币

        /// <summary>
        /// 录入单据币种
        /// </summary>
        public Currency? Currency { get; set; }

        /// <summary>
        /// 录入的外币金额
        /// </summary>
        public double CurrencyAmount { get; set; }

        /// <summary>
        /// 外币汇率
        /// </summary>
        public List<ExchangeRateItem> ExchangeRateItems { get; set; }

        #endregion

        #region POS验真落库快照

        /// <summary>
        /// 审核时由有权限人员选择跳过验真未通过
        /// </summary>
        public bool IsForceSubmit { get; set; }

        /// <summary>
        /// POS 验真结果快照
        /// </summary>
        public PosVerifyPersistResult PosVerifyResult { get; set; }

        /// <summary>
        /// POS 验真返回文案（Fail 透传/截断）
        /// </summary>
        public string PosVerifyMessage { get; set; }

        /// <summary>
        /// 验真时使用的 ShopCode
        /// </summary>
        public string PosVerifyShopCode { get; set; }

        /// <summary>
        /// 提交/审核瞬间是否商场小票（模板快照）
        /// </summary>
        public bool IsMallReceiptSnapshot { get; set; }

        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public PosTicketBonus()
        {
            DelStatus = Mc.Mall.Enum.Status.Normal;
            Status = PosTicketBonusStatus.WaitApprove;
            CreateTime = DateTime.Now;
            VerifyErrCode = 1;
            ApproverList = new List<long>();
            ErrorOrderType = PosTicketErrorOrderType.None;
        }
    }
}
