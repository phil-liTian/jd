using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.ContractModel.V1.Stocks
{
    /// <summary>
    /// 批次详情
    /// </summary>
    public class StockEntity
    {
        /// <summary>
        /// 批次id
        /// </summary>
        public string stock_id { get; set; }
        /// <summary>
        /// 微信为创建方商户分配的商户号
        /// </summary>
        public string stock_creator_mchid { get; set; }
        /// <summary>
        /// 批次名称
        /// </summary>
        public string stock_name { get; set; }
        /// <summary>
        /// 批次状态： unactivated-未激活；audit-审核中；running-运行中；stoped-已停止；paused-暂停发放
        /// </summary>
        public string status { get; set; }
        /// <summary>
        /// 批次创建时间
        /// </summary>
        public string create_time { get; set; }
        /// <summary>
        /// 已发券数量
        /// </summary>
        public int distributed_coupons { get; set; }
        /// <summary>
        /// 批次描述信息
        /// </summary>
        public string description { get; set; }
        /// <summary>
        /// 普通发券批次特定信息
        /// </summary>
        public StockUseRule stock_use_rule { get; set; }
        /// <summary>
        /// 可用开始时间
        /// </summary>
        public string available_begin_time { get; set; }
        /// <summary>
        /// 可用结束时间
        /// </summary>
        public string available_end_time { get; set; }
        /// <summary>
        /// 批次激活开启时间
        /// </summary>
        public string start_time { get; set; }
        /// <summary>
        /// 批次永久停止时间
        /// </summary>
        public string stop_time { get; set; }
        /// <summary>
        /// 单品优惠特定信息
        /// </summary>
        public CutToMessage cut_to_message { get; set; }
        /// <summary>
        /// 是否单品优惠:true-是；false-否
        /// </summary>
        public bool singleitem { get; set; }
        /// <summary>
        /// 批次类型：NORMAL-代金券批次；DISCOUNT_CUT-立减与折扣；OTHER-其他
        /// </summary>
        public string stock_type { get; set; }
    }
}
