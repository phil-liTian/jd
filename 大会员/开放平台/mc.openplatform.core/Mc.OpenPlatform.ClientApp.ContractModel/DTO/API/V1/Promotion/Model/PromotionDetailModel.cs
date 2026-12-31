using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Promotion
{
    /// <summary>
    /// 活动优惠详情
    /// </summary>
    public class PromotionDetailModel
    {
        public long PromotionID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 规则
        /// </summary>
        public string Pact { get; set; }

        /// <summary>
        ///活动开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        ///活动结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 排序权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 头图
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 活动详情（富文本框）
        /// </summary>
        public string Article { get; set; }

        /// <summary>
        /// 一级分类ID
        /// </summary>
        public long? PromotionCategoryID { get; set; }

        /// <summary>
        /// 二级分类ID
        /// </summary>
        public long? PromotionSubCategoryID { get; set; }

        public List<Promotion_Coupon> CouponList { get; set; }

        /// <summary>
        /// 对应的url
        /// </summary>
        public string PageUrl { get; set; }

        /// <summary>
        /// 对应的小程序url
        /// </summary>
        public string MiniPageUrl { get; set; }
    }
    /// <summary>
    /// 优惠 卡券信息
    /// </summary>
    public class Promotion_Coupon
    {
        /// <summary>
        /// 卡券类型
        /// </summary>
        public int CouponType { get; set; }

        /// <summary>
        /// 券标题(名称)
        /// </summary>
        public string CouponName { get; set; }

        /// <summary>
        /// 是否固定日期
        /// </summary>
        public bool IsFixedDate { get; set; }

        /// <summary>
        /// 固定日期[开始]
        /// </summary>
        public DateTime? FixedDateBegin { get; set; }

        /// <summary>
        /// 固定日期[结束]
        /// </summary>
        public DateTime? FixedDateEnd { get; set; }

        /// <summary>
        /// 延后生效天数
        /// </summary>
        public int DelayEffectiveDays { get; set; }

        /// <summary>
        /// 有效天数
        /// </summary>
        public int EffectiveDays { get; set; }
    }
}
