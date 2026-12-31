using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity
{
    /// <summary>
    /// 客服台积分
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomCsTicketBonus : LBaseMPEntity
    {
        /// <summary>
        /// 客服台积分自增单号
        /// </summary>
        public long CsTicketBonusIncNo { get; set; }
        /// <summary>
        /// 内部交易号
        /// </summary>
        public string TradeID { get; set; }

        /// <summary>
        /// 关联单号
        /// </summary>
        [SubDisplayName("操作单号", 8.1)]
        public long UnionNo { get; set; }

        /// <summary>
        ///商家ID
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        /// 商家名称
        /// </summary>
        [SubDisplayName("商户", 5)]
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
        [SubDisplayName("手机",1)]
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡卡号
        /// </summary>
        [SubDisplayName("会员卡号",0)]
        public string CardNo { get; set; }

        /// <summary>
        /// 会员卡等级
        /// </summary>
        [SubDisplayName("会员卡等级", 0.01)]
        public string CardTitle { get; set; }

        /// <summary>
        /// pos小票图片地址
        /// </summary>
        public string CsTicketPhoto { get; set; }

        /// <summary>
        /// pos小票图片地址
        /// </summary>
        public List<string> CsTicketPhotos { get; set; }

        /// <summary>
        /// 设备ID
        /// </summary>
        [SubDisplayName("Pos号", 4.02)]
        public string DeviceID { get; set; }

        /// <summary>
        /// 交易流水号
        /// </summary>
        public string SerialNo { get; set; }

        /// <summary>
        /// 消费金额
        /// </summary>
        [SubDisplayName("消费金额", 4.01)]
        public double Amount { get; set; }

        /// <summary>
        /// 积分结果
        /// </summary>
        [SubDisplayName("获得积分", 4)]
        public double Bonus { get; set; }

        /// <summary>
        /// 状态，0：待审核，1：已审核，-1：驳回
        /// </summary>
        public PosTicketBonusStatus Status { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public ClientUser.Enum.PayType PayType { get; set; }

        /// <summary>
        /// 审核时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        [SubDisplayName("录入时间", 10)]
        public DateTime ApprovedTime { get; set; }
        public string StrApprovedTime
        {
            get
            {
                return ApprovedTime.ToString("yyyy-MM-dd HH:mm:ss");
            }
        }
        /// <summary>
        /// 服务端处理时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? VerifyTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        [SubDisplayName("提交时间", 2)]
        public DateTime CreateTime1 { get { return CreateTime; } }

        /// <summary>
        /// 审核人ID
        /// </summary>
        public long ApproverID { get; set; }

        /// <summary>
        /// 审核人
        /// </summary>
        [SubDisplayName("录入人", 9)]
        public string Approver { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [SubDisplayName("备注", 11)]
        public string Desc { get; set; }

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
        [SubDisplayName("失败原因", 3)]
        public string VerifyMsg { get; set; }
        /// <summary>
        /// 审核状态码
        /// </summary>
        public int VerifyErrCode { get; set; }
        /// <summary>
        /// 客服台积分类型
        /// </summary>
        [SubDisplayName("来源", 6)]
        public CsTicketBonusSource CsTicketBonusSource { get; set; }

        /// <summary>
        /// 兑换礼品名称
        /// </summary>
        [SubDisplayName("礼品信息", 7.01)]
        public string RedeemGifts { get; set; }
        /// <summary>
        /// 活动名称
        /// </summary>
        [SubDisplayName("活动名称", 7.02)]
        public string ActivityName { get; set; }
        /// <summary>
        /// 换礼备注
        /// </summary>
        [SubDisplayName("换礼备注", 7.03)]
        public string GiftExchangeRemarks { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [SubDisplayName("多张小票", 7.04)]
        public string Remark { get; set; }
        /// <summary>
        /// 换礼总金额
        /// </summary>
        [SubDisplayName("换礼总金额", 7.021)]
        public double ExchangeTotalAmount { get; set; }

        /// <summary>
        /// 是否兑换
        /// </summary>
        public bool IsRedeemgifts { get; set; }

        /// <summary>
        /// 扣除积分
        /// </summary>
        [SubDisplayName("扣除积分", 8)]
        public double DeductPoints { get; set; }
        /// <summary>
        /// 积分换礼记录
        /// </summary>
        public List<giftRecord> GiftRecords { get; set; }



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
        /// 录入类型
        /// 1:录入换礼消费
        /// 2.绿如
        /// </summary>
        [BsonIgnore]
        public bool IsDefaultPosNo { get; set; } = false;
        /// <summary>
        /// 构造函数
        /// </summary>
        public CustomCsTicketBonus()
        {
            Status = PosTicketBonusStatus.Approving;
            VerifyErrCode = 1;
            CreateTime = DateTime.Now;
            ApprovedTime = DateTime.Now;
            DeductPoints = 0;

        }

    }
    public class ActivityData
    {
        public long id { get; set; }
        public string name { get; set; }
    }
    public class giftRecord
    {
        /// <summary>
        /// 是否发放成功
        /// </summary>
        public bool Success { get; set; }
        /// <summary>
        /// 用户是否可以修改
        /// </summary>
        public bool userChange {  get; set; }
        /// <summary>
        /// 是否后台用户添加
        /// </summary>
        public bool userAdd { get; set; }
        /// <summary>
        /// 积分换礼id
        /// </summary>
        public long GiftId { get; set; }
        public ActivityData Activitie { get; set; }
        /// <summary>
        /// 积分换礼名称
        /// </summary>
        public string GiftName { get; set; }
        /// <summary>
        /// 定制积分换礼名称
        /// </summary>
        public string CustomGiftName { get; set; }
        public long CustomGiftId { get; set; }
        /// <summary>
        /// 积分换礼名称
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 异常消息
        /// </summary>
        public string msg {  get; set; }
    }
    /// <summary>
    /// 消费支付实体(暂MP后台客服台积分&&拍照积分使用)
    /// </summary>
    public class ConsumePayModel
    {

        /// <summary>
        /// 支付方式
        /// </summary>
        public ClientUser.Enum.PayType PayType { get; set; }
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
    public class ConsumePromotionModel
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
