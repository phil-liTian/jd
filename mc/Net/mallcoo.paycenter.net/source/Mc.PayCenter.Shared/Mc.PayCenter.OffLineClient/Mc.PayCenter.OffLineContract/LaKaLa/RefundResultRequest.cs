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
    /// 退款结果通知参数
    /// </summary>
    public class RefundResultRequest:RequestModel,ISearchKey
    {
        /// <summary>
        /// 退款单号
        /// </summary>
        [Required(ErrorMessage = "退款单号不能为空")]
        public string RefundId { get; set; }
        /// <summary>
        /// 退款流水号
        /// </summary>
        public string RefundOrderId { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        [Range(1,3,ErrorMessage = "退款状态不在取值范围内")]
        public int Statues { get; set; }
        /// <summary>
        /// tracing关键字
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return RefundId;
        }
    }
}
