using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Model
{
    public class GetCouponTemplateListByMarketingProductIDResult
    {
        /// <summary>
        /// 营销产品ID
        /// </summary>
        public string MarketingProductID { get; set; }

        /// <summary>
        /// 券平台类别: 1猫酷券 3微信券
        /// </summary>
        public int PlatformType { get; set; }

        /// <summary>
        /// 单张补贴
        /// </summary>
        public double Subsidy { get; set; }

        /// <summary>
        /// 抵消时常(分钟)
        /// </summary>
        public long InsteadTime { get; set; }

        /// <summary>
        /// 抵用金额(元)
        /// </summary>
        public double InsteadMoney { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 固定日期[结束]
        /// </summary>        
        public DateTime FixedDateEnd { get; set; }

        /// <summary>
        /// 固定日期[开始]
        /// </summary>
        public DateTime FixedDateBegin { get; set; }

        /// <summary>
        /// 有效期类别
        /// </summary>
        public int IndateType { get; set; }

        /// <summary>
        /// 库存总数(大于等于0)
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 折扣额度【折扣券专用】
        /// </summary>
        public double? DiscountAmount { get; set; }

        /// <summary>
        /// 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
        /// </summary>
        public double? Deductible { get; set; }
        /// <summary>
        /// 减免金额【代金券专用】
        /// </summary>
        public double? ReduceMoney { get; set; }
        /// <summary>
        /// 单张成本[元]
        /// </summary>
        public double SingleCosts { get; set; }
        /// <summary>
        /// 副标题
        /// </summary>
        public string Subtitle { get; set; }
        /// <summary>
        /// 卡券类型
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 券名称(标题)
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 券中心的卡券模板编号
        /// </summary>
        public string RuleNo { get; set; }
        /// <summary>
        ///  券中心的卡券模板ID
        /// </summary>
        public long RuleID { get; set; }
        /// <summary>
        ///  券模板有效期描述
        /// </summary>
        public string ValidityDateDesc { get; set; }
    }
}
