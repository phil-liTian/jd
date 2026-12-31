using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCirclePay.CircleResult
{
    /// <summary>
    /// 微信支付回调数据
    /// </summary>
    public class CombineOrderNotify: WxBusinessCirclePayBaseResult
    {
        public string combine_appid { get; set; }

        public string combine_mchid { get; set; }

        public string combine_out_trade_no { get; set; }

        public scene_info scene_info { get; set; }

        public List<sub_orders> sub_orders { get; set; }

        public combine_payer_info combine_payer_info { get; set; }
    }

    public class scene_info
    {
        public string device_id { get; set; }

    }

    public class sub_orders
    {
        public string mchid { get; set; }

        public string trade_type { get; set; }

        public string trade_state { get; set; }

        public string bank_type { get; set; }

        public string attach { get; set; }

        public string success_time { get; set; }

        public string transaction_id { get; set; }

        public string out_trade_no { get; set; }

        public string sub_mchid { get; set; }

        public amount amount { get; set; }




    }

    public class amount
    {
        public long total_amount { get; set; }
        public string currency { get; set; }

        public long payer_amount { get; set; }

        public string payer_currency { get; set; }
    }

    public class combine_payer_info
    {
        public string openid { get; set; }
    }

}
