using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon
{
    /// <summary>
    /// 券核销检查接口[返回结果]
    /// </summary>
    public class CheckByVCodeModel
    {
        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 券标题(名称)
        /// </summary>
        public string CouponName { get; set; }

        /// <summary>
        /// 卡券规则编号
        /// </summary>
        public string CouponRuleNo { get; set; }

        /// <summary>
        /// 券副标题
        /// </summary>
        public string CouponSubtitle { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public int CouponType { get; set; }

        /// <summary>
        /// 券简介
        /// </summary>
        public string CouponDesc { get; set; }

        /// <summary>
        /// 启用时间
        /// </summary>
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime OverdueTime { get; set; }

        /// <summary>
        /// 每周可用时段集合(存储：1 [代表周一]，2 [代表周二]...)
        /// </summary>
        public List<int> PartTimeList { get; set; }

        /// <summary>
        /// 每日可用时段
        /// </summary>
        public List<DailyPartTime> DPTList { get; set; }

        /// <summary>
        /// 单张成本[元]
        /// </summary>
        public double SingleCosts { get; set; }

        /// <summary>
        /// 单张补贴
        /// </summary>
        public double Subsidy { get; set; }

        /// <summary>
        /// 减免金额【代金券专用】
        /// </summary>
        public double ReduceMoney { get; set; }

        /// <summary>
        /// 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
        /// </summary>
        public double Deductible { get; set; }

        /// <summary>
        /// 折扣额度【折扣券专用】
        /// </summary>
        public double DiscountAmount { get; set; }

        /// <summary>
        /// 抵用金额(元)【停车券专用】
        /// </summary>
        public double InsteadMoney { get; set; }

        /// <summary>
        /// 抵消时常(分钟)【停车券专用】
        /// </summary>
        public long InsteadTime { get; set; }

        /// <summary>
        /// 兑换说明【兑换券专用】
        /// </summary>
        public string ExchangeInfo { get; set; }

        /// <summary>
        /// 优惠说明【优惠券专用】
        /// </summary>
        public string PromotionInfo { get; set; }

        /// <summary>
        /// 使用状态 1：已使用 2：未使用
        /// </summary>
        public int UseState { get; set; }

        /// <summary>
        /// 使用时间
        /// </summary>
        [Obsolete("废弃，名字写错了，改为使用 UseTime")]
        public DateTime? UseTiem { get; set; }

        /// <summary>
        /// 使用时间
        /// </summary>
        public DateTime? UseTime { get; set; }

        /// <summary>
        /// 券所属的用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public CheckByVCodeModel()
        {
            PartTimeList = new List<int>();
            DPTList = new List<DailyPartTime>();
        }
    }
}
