using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.IContractModel;
using System.ComponentModel.DataAnnotations;

namespace Mc.PayCenter.OffLineContract.LaKaLa
{
    /// <summary>
    /// 创建订单请求
    /// </summary>
    public class CreateOrderRequest:RequestModel,ISearchKey
    {
        /// <summary>
        /// 第三方商户号
        /// </summary>
        [Required(ErrorMessage = "第三方商户号不能为空")]
        public string DevelopShopid { get; set; }
        /// <summary>
        /// 终端号（POS机号）
        /// </summary>
        [Required(ErrorMessage = "终端号不能为空")]
        public string PosId { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string MallCardNo { get; set; }
        /// <summary>
        /// 外部订单号
        /// </summary>
        [Required(ErrorMessage = "外部订单号不能为空")]
        public string PosOrderId { get; set; }
        /// <summary>
        /// 收银员编号
        /// </summary>
        [Required(ErrorMessage = "收银员编号不能为空")]
        public string CashierId { get; set; }
        /// <summary>
        /// 订单金额（单位：分）
        /// </summary>
        [Range(0,int.MaxValue,ErrorMessage = "订单金额不能为负数")]
        public int Amount { get; set; }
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
            return PosOrderId;
        }
    }
    /// <summary>
    /// 创建订单响应
    /// </summary>
    public class CreateOrderResponse
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderId { get; set; }
        /// <summary>
        /// 订单创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }


}
