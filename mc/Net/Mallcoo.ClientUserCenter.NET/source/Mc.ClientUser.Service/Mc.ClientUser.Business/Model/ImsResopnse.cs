using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.Model
{
    /// <summary>
    /// 营销预判结果
    /// </summary>
    public class MarketingPreverifyResult
    {
        /// <summary>
        /// 请求状态（1为成功，其他为失败）
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// 各计划预判结果
        /// </summary>
        public PlanPreverifyResult[] Results { get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        public string Message { get; set; }
    }
    /// <summary>
    /// 营销计划预判结果
    /// </summary>
    public class PlanPreverifyResult
    {
        /// <summary>
        /// 营销计划ID
        /// </summary>
        public long PlanID { get; set; }

        /// <summary>
        /// 营销计划名称
        /// </summary>
        public string PlanName { get; set; }

        /// <summary>
        /// 是否触发
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 无法触发的原因
        /// </summary>
        public string Msg { get; set; }
    }
    /// <summary>
    /// 消费积分事件营销预判请求
    /// </summary>
    public class ConsumeBonusPreverityRequest
    {
        /// <summary>
        /// 商场ID(必填)
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID(必填)
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 交易时间(必填)
        /// </summary>
        public DateTime? TradeTime { get; set; }

        /// <summary>
        /// 店铺ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 店铺编号
        /// </summary>
        public string ShopCode { get; set; }

        /// <summary>
        /// 积分渠道
        /// </summary>
        public int ConsBonusOrigin { get; set; }

        /// <summary>
        /// 交易金额(必填)
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// 交易单号(必填)
        /// </summary>
        public string TradeID { get; set; }

        /// <summary>
        /// 业务来源ID
        /// </summary>
        public int BusinessSourceID { get; set; }

        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }

        /// <summary>
        /// 变更积分
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 指定的规则引擎ID（null或者空时，会返回所有可用计划的预判结果）
        /// </summary>
        public long[] Plans { get; set; }
    }
}
