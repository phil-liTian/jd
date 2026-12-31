using Mc.Tuan.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.Tuan.Entity
{
    /// <summary>
    /// 全局配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class GlobalConfig : IAutoIncr<long>
    {
        /// <summary>
        /// 标识，直接用mallId
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 标识，直接用mallId
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 列表页浏览模式
        /// </summary>
        public TuanListType TuanListType { get; set; }
        /// <summary>
        /// 退款说明
        /// </summary>
        public string RefundReadme { get; set; }
        /// <summary>
        /// 列表页显示已售罄
        /// </summary>
        public bool ShowSoldout { get; set; }
        /// <summary>
        /// 普通团购是否开启图形验证码
        /// </summary>
        public bool Captch { get; set; }
        /// <summary>
        /// 秒杀团购是否开启图形验证码
        /// </summary>
        public bool CaptchForFlash { get; set; }

        /// <summary>
        /// 拼团是否开启图形验证码
        /// </summary>
        public bool CaptchForGroup { get; set; }
        /// <summary>
        /// 拼团是否支持混合支付
        /// </summary>
        public bool CanMixedPay { get; set; }

        /// <summary>
        /// 最小抵现积分
        /// </summary>
        public long MinDeductScore { get; set; }
        /// <summary>
        /// 最小可抵扣金额(以分为单位)
        /// </summary>
        public long MinDeductAmount { get; set; }

           /// <summary>
        /// 分享图片地址
        /// </summary>
        public string SharePicture { get; set; }
        /// <summary>
        /// 分享标题
        /// </summary>
        public string ShareTitle { get; set; }
        /// <summary>
        /// 分享内容
        /// </summary>
        public string ShareContent { get; set; }

        /// <summary>
        /// 是否开启买家留言
        /// </summary>
        public bool? IsOpenBuyerMsg { get; set; }
        /// <summary>
        /// 团购开始提醒，推送时间配置，以分为单位
        /// </summary>
        public int PushMins { get; set; }
        /// <summary>
        /// 团购头图展示类型
        /// </summary>
        public TuanImageShowType ImageShowType { get; set; }

        /// <summary>
        /// 分账配置
        /// </summary>
        public SharingConfig SharingConfig { get; set; }
    }


    /// <summary>
    /// 分账配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class SharingConfig
    {
        /// <summary>
        /// 是否支持分账
        /// </summary>
        public bool EnableShareProfit { get; set; }
        /// <summary>
        /// 支付中心商场抽佣账号Id
        /// </summary>
        public long MallCommissionMchId { get; set; }

        /// <summary>
        /// 团购自动分账开始时间
        /// </summary>
        public int AutoShareHours { get; set; }
    }
}
