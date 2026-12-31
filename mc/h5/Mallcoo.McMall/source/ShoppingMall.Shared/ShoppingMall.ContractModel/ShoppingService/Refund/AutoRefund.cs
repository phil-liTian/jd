using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ShoppingService.Refund
{
    /// <summary>
    /// 自动退款请求入参
    /// </summary>
    public class AutoRefundRequest : SignBaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 用户姓名
        /// </summary>
        public string UName { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单明细ID
        /// </summary>
        public long OrderDetailID { get; set; }

        /// <summary>
        /// 退款数量
        /// </summary>
        public int BackQuantity { get; set; }

        /// <summary>
        /// 退款备注
        /// </summary>
        public string ReturnNote { get; set; }

        /// <summary>
        /// 退款原因
        /// </summary>
        public string ReturnReason { get; set; }

        /// <summary>
        /// 默认false, 如果为true，则表示强制退款，不再校验当前订单所处状态
        /// </summary>
        public bool IsForce { get; set; }

        /// <summary>
        /// 默认false, 如果为true， 则表示强制不退运费，不再交易订单状态和是否最后一笔退款
        /// </summary>
        public bool NoReturnPostFee { get; set; }
    }

    /// <summary>
    /// 批量退款
    /// </summary>
    public class AutoRefundBatchRequest : SignBaseRequest
    {
        /// <summary>
        /// 退款订单数据
        /// </summary>
        public List<AutoRefundRequest> param { get; set; }

    }
    /// <summary>
    /// 批量退款返回结果对象
    /// </summary>
    public class AutoRefundBatchResponse
    {
        /// <summary>
        /// 是否全部成功
        /// </summary>
        public bool IsAllSuccess { get; set; }
        /// <summary>
        /// 失败结果集
        /// </summary>
        public List<AutoRefundOrder> ErrorList { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public AutoRefundBatchResponse() {
            IsAllSuccess = false;
            ErrorList = new List<AutoRefundOrder>();
        }
    }
    /// <summary>
    /// 退款失败订单数据
    /// </summary>
    public class AutoRefundOrder
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }
        /// <summary>
        /// 订单明细ID
        /// </summary>
        public long OrderDetailID { get; set; }
    }


}
