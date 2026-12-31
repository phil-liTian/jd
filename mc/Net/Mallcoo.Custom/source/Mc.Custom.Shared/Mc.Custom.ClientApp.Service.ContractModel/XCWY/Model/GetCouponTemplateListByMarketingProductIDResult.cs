using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XCWY.Model
{
    public class GetCouponTemplateListByMarketingProductIDResult
    {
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

        /// <summary>
        /// 营销产品ID
        /// </summary>
        public string MarketingProductID { get; set; }
    }

    public class GetMarketingProductBindListByMainPrjIDRes
    {
        /// <summary>
        /// 总量
        /// </summary>
        public long Count { get; set; }

        /// <summary>
        /// 绑定数据
        /// </summary>
        public List<GetMarketingProductBindListByMainPrjIDResult> Data { get; set; }
    }
    public class GetMarketingProductBindListByMainPrjIDResult {

        /// <summary>
        /// 项目ID
        /// </summary>
        public string PrjMainID { get; set; }

        /// <summary>
        /// 营销产品ID
        /// </summary>
        public string ProductID { get; set; }

        /// <summary>
        /// 产品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 档期ID
        /// </summary>
        public string SchedulingID { get; set; }

        /// <summary>
        /// 档期
        /// </summary>
        public string Scheduling { get; set; }

        /// <summary>
        /// 爆发期
        /// </summary>
        public string Period { get; set; }

        /// <summary>
        /// 券规则ID
        /// </summary>
        public long CouponRuleID { get; set; }

        /// <summary>
        /// 规则编码
        /// </summary>
        public string CouponRuleNo { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string CouponName { get; set; }

        /// <summary>
        /// 是否开启团购
        /// </summary>
        public bool IsGroupOn { get; set; }

        /// <summary>
        /// 团购活动ID
        /// </summary>
        public long GroupOnID { get; set; }

        /// <summary>
        /// 团购活动名称
        /// </summary>
        public string GroupOnName { get; set; }
    }

}
