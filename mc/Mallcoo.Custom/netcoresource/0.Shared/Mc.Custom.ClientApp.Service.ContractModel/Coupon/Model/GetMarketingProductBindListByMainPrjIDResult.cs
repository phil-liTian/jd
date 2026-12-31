using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Model
{
    public class GetMarketingProductBindListByMainPrjIDResult
    {
        /// <summary>
        /// 总量
        /// </summary>
        public long Count { get; set; }

        /// <summary>
        /// 绑定数据
        /// </summary>
        public List<GetMarketingProductBindListByMainPrjIDModel> BindList { get; set; }
    }

    public class GetMarketingProductBindListByMainPrjIDModel
    {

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
