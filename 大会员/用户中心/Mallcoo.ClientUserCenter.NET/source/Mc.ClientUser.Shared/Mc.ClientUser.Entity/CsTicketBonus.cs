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
    /// 客服台积分
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CsTicketBonus:IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 客服台积分自增单号
        /// </summary>
        public long CsTicketBonusIncNo { get; set; }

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
        public string CsTicketPhoto { get; set; }
        /// <summary>
        /// pos小票图片地址
        /// </summary>
        public List<string> CsTicketPhotoList { get; set; }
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
        //[BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        //public DateTime CreateTime { get; set; }

        /// <summary>
        /// 状态，0：待审核，1：已审核，-1：驳回
        /// </summary>
        public PosTicketBonusStatus Status { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public Enum.PayType PayType { get; set; }

        /// <summary>
        /// 审核时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ApprovedTime { get; set; }
        /// <summary>
        /// 服务端处理时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? VerifyTime { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 审核人ID
        /// </summary>
        public long ApproverID { get; set; }

        /// <summary>
        /// 审核人
        /// </summary>
        public string Approver { get; set; }

        /// <summary>
        /// 备注
        /// 三十字以内，该字段可同步CRM，C端用户预计可见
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
        ///审核结果
        /// </summary>
        public string VerifyMsg { get; set; }
        /// <summary>
        /// 审核状态码
        /// </summary>
        public int VerifyErrCode { get; set; }
        /// <summary>
        /// 客服台积分类型
        /// </summary>
        public CsTicketBonusSource CsTicketBonusSource { get; set; }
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
        /// 是否有AI小票识别
        /// </summary>
        public bool IsReceiptDiscern { get; set; }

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

        #region 成都IFS POS验真落库快照

        /// <summary>
        /// 是否强制积分提交（离线二维码；仅客服台）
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
        /// 提交瞬间是否商场小票（模板快照）
        /// </summary>
        public bool IsMallReceiptSnapshot { get; set; }

        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public CsTicketBonus()
        {
            Status = PosTicketBonusStatus.Approving;
            VerifyErrCode = 1;
            CreateTime = DateTime.Now;
            ApprovedTime = DateTime.Now;

        }

    }
}
