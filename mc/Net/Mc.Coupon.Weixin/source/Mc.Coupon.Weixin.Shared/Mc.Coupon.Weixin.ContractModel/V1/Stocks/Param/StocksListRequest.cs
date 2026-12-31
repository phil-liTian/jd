using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.ContractModel.V1.Stocks
{
    public class StocksListRequest
    {
        /// <summary>
        /// 页码从0开始，默认第0页
        /// </summary>
        public int offset { get; set; }
        /// <summary>
        /// 分页大小，最大10
        /// </summary>
        public int limit { get; set; }
        /// <summary>
        /// 批次创建方商户号
        /// </summary>
        public string stock_creator_mchid { get; set; }
        /// <summary>
        /// 起始创建时间
        /// </summary>
        public string create_start_time { get; set; }
        /// <summary>
        /// 终止创建时间
        /// </summary>
        public string create_end_time { get; set; }
        /// <summary>
        /// 是否只查免充值:true-是；false-否
        /// </summary>
        public bool no_cash_only { get; set; }
        /// <summary>
        /// 批次状态： unactivated-未激活；audit-审核中；running-运行中；stoped-已停止；paused-暂停发放
        /// </summary>
        public string status { get; set; }
    }
}
