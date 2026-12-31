using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Param
{
    /// <summary>  
    /// /// 消费订单同步接口  
    /// /// </summary> 
    public class ConsumerOrderSubmitOrderIDParam : BaseParam_Page
    {

        /// <summary> 
        /// /// 同步类型（1:销售；2:退单）
        /// /// </summary>  
        public int Type { get; set; }

        /// <summary> 
        /// /// 流水号（Type=1:核销流水号；Type=2:退单流水号）
        /// /// </summary>   
        public string TradeSerialNo { get; set; }

        /// <summary> 
        /// /// 订单号（Type=1:销售订单号；Type=2:退单号）  
        /// /// </summary>  
        public string OrderID { get; set; }
    }
}
