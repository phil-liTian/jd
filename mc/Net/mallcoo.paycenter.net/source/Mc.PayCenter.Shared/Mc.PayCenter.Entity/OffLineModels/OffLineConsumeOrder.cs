using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.OffLineModels
{
    /// <summary>
    /// 线下消费订单
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OffLineConsumeOrder : IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 所属平台类型
        /// </summary>
        public OffLinePlatformType PlatformType { get; set; }
        /// <summary>
        /// 线下支付渠道
        /// </summary>
        public OffLinePayChannel PayChannel { get; set; }
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 渠道商场Id
        /// </summary>
        public string ChannelMallId { get; set; }

        /// <summary>
        /// 消费金额（分）
        /// </summary>
        public long Amount { get; set; }

        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeNo { get; set; }
        /// <summary>
        /// 渠道用户标识（微信openId以及支付宝userId）
        /// </summary>
        public string ChannelUserId { get; set; }

        /// <summary>
        /// 用户Id
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 渠道商户Id
        /// </summary>
        public string ChannelShopId { get; set; }
        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 商家名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 平台产品类型
        /// </summary>
        public OffLineProductType ProductType { get; set; }

        /// <summary>
        /// 线下积分提交类型
        /// </summary>
        public OffLineCommitType CommitType { get; set; }

        /// <summary>
        /// 处理状态,1:待同步,2:同步成功,3:同步失败
        /// </summary>
        public OffLineSyncStatus Status { get; set; }

        /// <summary>
        ///失败原因
        /// </summary>
        public string FailReason { get; set; }

        /// <summary>
        /// 进件账号扩展信息
        /// </summary>
        public MongoDB.Bson.BsonDocument OffLineChannelExt { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime TradeTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 消费项Id
        /// </summary>
        public string ConsumeItemId { get; set; }

        /// <summary>
        /// 积分倍数
        /// </summary>
        public string Multiplier { get; set; }
    }

    /// <summary>
    /// 微信渠道扩展信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OffLineWxExtendInfo
    {
        /// <summary>
        /// 商户号		 
        /// </summary>
        public string MchId { get; set; }
        /// <summary>
        /// 商圈商户名称
        /// </summary>
        public string MerchantName { get; set; }
        /// <summary>
        /// 门店名称，商圈在商圈小程序上圈店时填写的门店名称
        /// </summary>
        public string StoreName { get; set; }

        /// <summary>
        ///小程序appid，顾客授权时使用的小程序的appid
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// 手动提交积分标记,自动提交时无该字段，用于区分用户手动申请后推送的积分数据	 
        /// </summary>
        public string CommitTag { get; set; }

        /// <summary>
        /// OpenId
        /// </summary>
        public string OpenId { get; set; }

        /// <summary>
        /// 会员卡code
        /// </summary>
        public string Code { get; set; }
    }

    /// <summary>
    /// 微信渠道扩展信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OffLineAliExtendInfo
    {
        /// <summary>
        /// 门店ID
        /// </summary>
        public string ShopId { get; set; }
        /// <summary>
        /// 商圈中本次交易发生的商铺的识别类型，可取值：SMID,SHOPID,STOREID
        /// </summary>
        public string MallCellType { get; set; }
        /// <summary>
        /// 门店编号，商户侧系统内编号。
        /// </summary>
        public string MallStoreId { get; set; }

        /// <summary>
        /// 外部商户订单号
        /// </summary>
        public string OutTradeNo { get; set; }
    }


    /// <summary>
    /// 口碑渠道扩展信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OffLineAliKouBeiExtendInfo
    {
        /// <summary>
        /// 口碑门店名称
        /// </summary>
        public string StoreName { get; set; }

        /// <summary>
        /// 分类ID
        /// </summary>
        public string CategoryId { get; set; }
        /// <summary>
        /// 分类名称
        /// </summary>
        public string CategoryName { get; set; }
        /// <summary>
        /// 卡模板ID
        /// </summary>
        public string CardTemplateId { get; set; }
        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 商户提交的会员卡ID
        /// </summary>
        public string ExternalCardNo { get; set; }
        /// <summary>
        /// 用户支付金额（分）
        /// </summary>
        public long BuyerPayAmount { get; set; }
    }

    /// <summary>
    /// 口碑渠道扩展信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OffLineYsfExtendInfo
    {
        /// <summary>
        /// 实付金额
        /// </summary>
        public long SettleAmt { get; set; }
        /// <summary>
        /// 商户代码
        /// </summary>
        public string MerId { get; set; }
        /// <summary>
        /// 商户订单号
        /// </summary>
        public string OrderId { get; set; }
        /// <summary>
        /// 终端号
        /// </summary>
        public string TermId { get; set; }
        /// <summary>
        /// 系统跟踪号
        /// </summary>
        public string TraceNo { get; set; }
        /// <summary>
        /// 退款系统跟踪号
        /// </summary>
        public string RefundTraceNo { get; set; }
    }

    /// <summary>
    /// 点评渠道扩展信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OffLineMeiTuanExtendInfo
    {
        /// <summary>
        /// 所属平台，美团：MT 点评：DP
        /// </summary>
        public string Source { get; set; }
        /// <summary>
        /// 门店编号，商户侧系统内编号。
        /// </summary>
        public string MallStoreId { get; set; }

        /// <summary>
        /// 外部商户订单号
        /// </summary>
        public string OutTradeNo { get; set; }

        /// <summary>
        /// 三方会员卡号ID
        /// </summary>
        public string MemberCard { get; set; }

        /// <summary>
        /// 积分账户ID
        /// </summary>
        public string PointsAccountId { get; set; }

        /// <summary>
        /// 积分账户三方编码
        /// </summary>
        public string PointsAccountExternalCode { get; set; }

        /// <summary>
        /// 会员卡方案适用的三方门店编码
        /// </summary>
        public string PlanShopExternalCode { get; set; }

        /// <summary>
        /// 消费项ID
        /// </summary>
        public string ConsumeItemId { get; set; }
    }
}
