using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 获取可以显示在前台的卡券模板集合【C端接口】 实体
    /// </summary>
    public class GetCouponRuleList_Lapp_Out
    {
        /// <summary>
        /// 卡券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 卡券模板编号
        /// </summary>
        public string RuleNo { get; set; }

        /// <summary>
        /// 券名称(标题)
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string Subtitle { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 封面图片
        /// </summary>
        public string CoverImage { get; set; }

        /// <summary>
        /// 剩余库存
        /// </summary>
        public int StoreOverGount { get; set; }

        /// <summary>
        /// 领取状态
        /// </summary>
        public ReceiveState ReceiveState { get; set; }

        /// <summary>
        /// 券ID
        /// </summary>
        public long CVIID { get; set; }

        /// <summary>
        /// 过期状态 true：过期 false：未过期
        /// </summary>
        public bool IsExpire { get; set; }

        /// <summary>
        /// 投放券模板ID
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 单张成本[元]
        /// </summary>
        public double SingleCosts { get; set; }

        /// <summary>
        /// 减免金额【代金券专用】
        /// </summary>
        public double? ReduceMoney { get; set; }

        /// <summary>
        /// 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
        /// </summary>
        public double? Deductible { get; set; }

        /// <summary>
        /// 折扣额度【折扣券专用】
        /// </summary>
        public double? DiscountAmount { get; set; }

        /// <summary>
        /// 单张补贴
        /// </summary>
        public double Subsidy { get; set; }

        /// <summary>
        /// 每人最大领取数量
        /// </summary>
        public int EPMaxGetCount { get; set; }

        /// <summary>
        /// 当前用户已领取数量
        /// </summary>
        public int UserGetCount { get; set; }

        /// <summary>
        /// 是否固定日期
        /// </summary>
        [Obsolete("使用ValidityDateDesc")]
        public bool IsFixedDate { get; set; }

        /// <summary>
        /// 固定日期[开始]
        /// </summary>
        [Obsolete("使用ValidityDateDesc")]
        public DateTime FixedDateBegin { get; set; }

        /// <summary>
        /// 固定日期[结束]
        /// </summary>
        [Obsolete("使用ValidityDateDesc")]
        public DateTime FixedDateEnd { get; set; }

        /// <summary>
        /// 延后生效天数
        /// </summary>
        [Obsolete("使用ValidityDateDesc")]
        public int DelayEffectiveDays { get; set; }

        /// <summary>
        /// 有效天数
        /// </summary>
        [Obsolete("使用ValidityDateDesc")]
        public int EffectiveDays { get; set; }

        /// <summary>
        /// 券有效期描述
        /// </summary>
        public string ValidityDateDesc { get; set; }

        /// <summary>
        /// 库存总数(大于等于0)
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 是否发送到微信
        /// </summary>
        public bool IsSendWX { get; set; }

        /// <summary>
        /// 是否需要校验使用者手机
        /// </summary>
        public bool IsVerifyPhone { get; set; }

        /// <summary>
        /// 是否开启每人无限领取
        /// </summary>
        public bool IsEPMaxGetInfinite { get; set; }

        /// <summary>
        /// 是否开启每日无限领取
        /// </summary>
        public bool IsEDMaxGetInfinite { get; set; }

        /// <summary>
        /// 是否开启每人每日无限领取
        /// </summary>
        public bool? IsEPEDMaxGetInfinite { get; set; }

        /// <summary>
        /// 当天已发放的数量
        /// </summary>
        public int TodayIssuedQuantity { get; set; }

        /// <summary>
        /// 每日最多领取数量（输入数字正整数）
        /// </summary>
        public int EDMaxGet { get; set; }
    }
}
