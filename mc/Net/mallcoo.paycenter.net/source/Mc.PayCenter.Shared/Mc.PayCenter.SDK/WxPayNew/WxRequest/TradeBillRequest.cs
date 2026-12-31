using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxPayNew.WxRequest
{
    /// <summary>
    /// 交易账单查询实体
    /// </summary>
    public class TradeBillRequest
    {
        /// <summary>
        /// 账单日期，格式YYYY-MM-DD 仅支持三个月内的账单下载申请。
        /// </summary>
        public string bill_date { get; set; }
        /// <summary>
        /// 二级商户号
        /// </summary>
        public string sub_mchid { get; set; }

        /// <summary>
        /// 账单类型,不填则默认是ALL ,ALL：返回当日所有订单信息,SUCCESS：返回当日成功支付的订单,REFUND：返回当日退款订单.都不含充值退款订单
        /// </summary>
        public long bill_type { get; set; }

        /// <summary>
        ///压缩类型,不填则默认是数据流 枚举值：GZIP：返回格式为.gzip的压缩包账单
        /// </summary>
        public string tar_type { get; set; }
    }
}
