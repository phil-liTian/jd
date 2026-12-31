using Mc.Mall.Enum;

namespace Mc.Tuan.API.ContractModel.Order
{
    /// <summary>
    /// 创建请求
    /// </summary>
    public class CreateRequest : AntiRepeatRequest
    {
        /// <summary>
        /// 购买数量
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 团购编号
        /// </summary>
        public long TuanId { get; set; }
        /// <summary>
        /// 团购版本号
        /// </summary>
        public int TuanVersion { get; set; }
        /// <summary>
        /// 团购单价
        /// </summary>
        public decimal TuanPrice { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource datasource { get; set; }
        /// <summary>
        /// 性能诊断标签
        /// </summary>
        public bool _diag { get; set; }
        /// <summary>
        /// 是否启用https
        /// </summary>
        public bool SSL { get; set; }
        /// <summary>
        /// 图形验证码
        /// </summary>
        public string Captch { get; set; }
        /// <summary>
        /// 图形验证码标识
        /// </summary>
        public string CaptchKey { get; set; }
        /// <summary>
        /// 买家留言
        /// </summary>
        public string BuyerMessage { get; set; }

        /// <summary>
        /// 拼团Id
        /// </summary>
        public long GroupId { get; set; }

        /// <summary>
        /// 是否使用积分
        /// </summary>
        public bool IsUseScroe { get; set; }

        /// <summary>
        /// 是否拼单
        /// </summary>
        public bool IsGroupOrder { get; set; }

        /// <summary>
        /// 使用的积分
        /// </summary>
        public long UsedScore { get; set; }
        /// <summary>
        /// 积分抵扣金额
        /// </summary>
        public string ScorePrice { get; set; }

        /// <summary>
        /// 付费会员等级Id
        /// </summary>
        public long PaidMemberCardLevelId { get; set; }

        /// <summary>
        /// 会员卡等级Id
        /// </summary>
        public long MemberCardLevelId { get; set; }
        /// <summary>
        /// 是否支持分账
        /// </summary>
        public bool IsSupportShareProfit { get; set; }
    }
}
