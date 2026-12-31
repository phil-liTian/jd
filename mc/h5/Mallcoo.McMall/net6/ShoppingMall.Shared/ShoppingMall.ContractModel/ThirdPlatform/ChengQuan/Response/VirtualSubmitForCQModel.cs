using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ThirdPlatform.Response
{
    /// <summary>
    /// 订单提交（立即下单）
    /// </summary>
    public class VirtualSubmitForCQModel
    {
        /// <summary>
        /// 第三方单号（唯一）
        /// </summary>
        public string ThirdOrderID { get; set; }

        /// <summary>
        /// 京东订单号
        /// </summary>
        public string OrderNo { get; set; }


        /// <summary>
        /// 充值账号（话费商品则为手机号）
        /// </summary>
        public string RechargeNumber { get; set; }


        /// <summary>
        /// 订单状态 10 充值中 20 充值成功  30 充值失败
        /// </summary>
        public int State { get; set; }
    }
}
