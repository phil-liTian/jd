using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.TiktokApplet.Request
{
    /// <summary>
    /// 核销通知data
    /// </summary>
    public class TiktokVerifyCancelNotifyJsonData
    {
        /// <summary>
        ///小程序 app_id
        /// </summary>
        public string app_id { get; set; }

        /// <summary>
        /// 撤销核销状态枚举值：SUCCESS：撤销核销成功FAIL：撤销核销失败
        /// </summary>
        public string status { get; set; }

        /// <summary>
        /// 交易系统商品单号
        /// </summary>
        public string item_order_id { get; set; }

        /// <summary>
        /// 撤销核销失败原因
        /// </summary>
        public string cannot_cancel_msg { get; set; }

        /// <summary>
        /// 小程序交易系统订单信息
        /// </summary>
        public Order_Info order_info { get; set; }

        /// <summary>
        /// 撤销核销时间
        /// </summary>
        public long cancel_time { get; set; }

        /// <summary>
        /// 用户券码
        /// </summary>
        public string code { get; set; }
    }
}
