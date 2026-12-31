using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Param
{
    /// <summary>  
    /// /// 券 撤销核销   
    /// /// </summary> 
    public class CancelUseBySerialNumberParam : BaseParam_Page
    {
        /// <summary>
        /// 撤销类型（1:正常退单；2:异常退单）
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        ///  原流水号
        /// </summary>
        public string TradeSerialNo { get; set; }

        /// <summary>
        /// 退单流水号
        /// </summary>
        public string RefundTradeSerialNo { get; set; }

        /// <summary>
        ///  销售订单号 
        /// </summary>
        public string OrderID { get; set; }


    }
}
