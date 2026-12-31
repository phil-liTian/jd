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
    /// 同步订单接口请求
    /// </summary>
    public class SyncOrderRequest:RequestModel,ISearchKey
    {
        /// <summary>
        /// 订单号
        /// </summary>
        [Required(ErrorMessage = "订单号不能为空")]
        public string OrderId { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        [Range(0,int.MaxValue,ErrorMessage = "优惠金额不能为负数")]
        public int TotalDiscount { get; set; }
        /// <summary>
        /// 使用券列表
        /// </summary>
        public List<Coupon> Coupons { get; set; } 
        /// <summary>
        /// 应付金额
        /// </summary>
        [Range(0,int.MaxValue,ErrorMessage = "应付金额不能为负数")]
        public int PayableAmount { get; set; }
        /// <summary>
        /// tracing关键字
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return OrderId;
        }
    }
    /// <summary>
    /// 使用优惠券信息
    /// </summary>
    public class Coupon
    {
        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }
        /// <summary>
        /// 券抵扣金额
        /// </summary>
        public int Discount { get; set; }
    }
}
