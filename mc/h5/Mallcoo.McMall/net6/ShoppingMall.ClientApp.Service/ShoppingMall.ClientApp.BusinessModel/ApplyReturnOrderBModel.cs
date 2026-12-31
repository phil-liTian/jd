using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    /// <summary>
    /// 申请退款返回
    /// </summary>
    public class ApplyReturnOrderBModel
    {
        /// <summary>
        /// 退单信息
        /// </summary>
        public ReturnOrder ReturnOrder { get; set; }
        
        /// <summary>
        /// 明细
        /// </summary>
        public OrderDetail OrderDetail { get; set; }


        ///// <summary>
        ///// 抖音小程序申请退单参数
        ///// </summary>
        //public string TiktokApplyRefundParam { get; set; }
    }
}
