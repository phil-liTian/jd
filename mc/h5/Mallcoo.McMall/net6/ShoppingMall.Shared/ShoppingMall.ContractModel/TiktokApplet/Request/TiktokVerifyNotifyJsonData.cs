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
    public class TiktokVerifyNotifyJsonData
    {
        /// <summary>
        ///小程序 app_id
        /// </summary>
        public string app_id { get; set; }

        /// <summary>
        /// 核销门店poi_id
        /// </summary>
        public string poi_id { get; set; }

        /// <summary>
        /// 小程序交易系统订单信息
        /// </summary>
        public Order_Info order_info { get; set; }

        /// <summary>
        /// 核销方式，该字段为空说明是接口核销
        /// laike : 来客核销
        /// </summary>
        public string verify_mode { get; set; }

        /// <summary>
        /// 预下单时开发者传入的透传字段（如果开发者未传，此字段为空）
        /// </summary>
        public string cp_extra { get; set; }

        /// <summary>
        /// 券核销信息
        /// </summary>
        public List<Verify_Result> verify_results { get; set; }
    }

    public class Order_Info
    {
        /// <summary>
        /// 交易系统订单号
        /// </summary>
        public string order_id { get; set; }


    }

    public class Verify_Result
    {

        /// <summary>
        /// 核销结果，0为成功，非0失败
        /// </summary>
        public int result_code { get; set; }

        /// <summary>
        /// 核销结果说明
        /// </summary>
        public string result_msg { get; set; }

        /// <summary>
        /// 交易单号
        /// </summary>
        public string item_order_id { get; set; }

        /// <summary>
        /// 核销时间，验券成功才会有。
        /// </summary>
        public long verify_time { get; set; }

        /// <summary>
        /// 用户券码
        /// </summary>
        public string code { get; set; }

    }
}
