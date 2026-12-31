using Raven.Rpc.IContractModel;
using System;
using System.ComponentModel.DataAnnotations;

namespace Mc.PayCenter.OffLineContract.LaKaLa
{
    /// <summary>
    /// 退款请求参数
    /// </summary>
    public class RefundRequest:RequestModel,ISearchKey
    {
        /// <summary>
        /// 订单号
        /// </summary>
        [Required(ErrorMessage = "订单号不能为空")]
        public string OrderId { get; set; }
        /// <summary>
        /// 外部退款单号
        /// </summary>
        [Required(ErrorMessage = "外部退款单号不能为空")]
        public string OutRefundId { get; set; }
        /// <summary>
        /// 退款金额
        /// </summary>
        [Range(0,int.MaxValue,ErrorMessage = "退款金额不能为负数")]
        public int ReturnAmount { get; set; }
        /// <summary>
        /// 终端号
        /// </summary>
        [Required(ErrorMessage = "终端号不能为空")]
        public string PosId { get; set; }
        /// <summary>
        /// 收银员
        /// </summary>
        [Required(ErrorMessage = "收银员不能为空")]
        public string CashierId { get; set; }
        /// <summary>
        /// 退款方式
        /// </summary>
        [Range(1,2,ErrorMessage = "退款方式必须为1原路或2现金")]
        public int ReturnMethod { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        [Required(ErrorMessage = "商户号不能为空")]
        public string DevelopShopId { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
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
    /// 退款响应
    /// </summary>
    public class RefundResponse
    {
        /// <summary>
        /// 退款单号
        /// </summary>
        public string RefundId { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
