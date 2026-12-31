using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.OffLineContract.LaKaLa
{
    /// <summary>
    /// 取消订单接口参数
    /// </summary>
    public class CancelOrderRequest:RequestModel,ISearchKey
    {
        /// <summary>
        /// 订单号
        /// </summary>
        [Required(ErrorMessage = "订单号不能为空")]
        public string OrderId { get; set; }
        /// <summary>
        /// tracing关键字
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return OrderId;
        }
    }
}
