using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.WxMini.Response
{
    /// <summary>
    /// 生成运单
    /// </summary>
    public class ExpressAddOrderModel:BaseResponse
    {
        /// <summary>
        /// 订单ID，下单成功时返回
        /// </summary>
        public string order_id { get; set; }

        /// <summary>
        /// 运单ID，下单成功时返回
        /// </summary>
        public string waybill_id { get; set; }

        ///// <summary>
        ///// 运单信息，下单成功时返回
        ///// </summary>
        //public Dictionary<string,string> waybill_data { get; set; }
    }

}
