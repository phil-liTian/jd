using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.OpenAPI
{
    public class GetConsumeSendCouponResponse : ResponseModel<ConsumeSendCouponModel>
    {

    }

    public class ConsumeSendCouponModel
    {
        /// <summary>
        /// 券列表
        /// </summary>
        public List<ConsumeSendCouponListItem> CouponInfoList { get; set; }
        /// <summary>
        /// 总数
        /// </summary>
        public int Count { get { return CouponInfoList.Count(); } }
    }

    public class ConsumeSendCouponListItem
    {
        /// <summary>
        /// 事务ID
        /// </summary>
        public string BussinessID { get; set; }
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
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 启用时间
        /// </summary>
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime OverdueTime { get; set; }

        /// <summary>
        /// 券简介
        /// </summary>
        public string CouponDesc { get; set; }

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
        /// 使用状态
        /// </summary>
        public int UseState { get; set; }
    }
}
