using Mallcoo.Lib.Enum;
using ShoppingMall.Enum.BatchCustom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.BatchCustom.Response
{
    /// <summary>
    /// 申请退款
    /// </summary>
    public class BCReturnOrderDto
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 退款单号
        /// </summary>
        public string RefundNo { get; set; }

        /// <summary>
        ///批量定制单ID
        /// </summary>
        public long BCOrderID { get; set; }

        /// <summary>
        /// 批量订单单号， bco开头
        /// </summary>
        public string BCOrderNo { get; set; }

        /// <summary>
        /// 退款总金额
        /// </summary>
        public decimal ReturnAmount { get; set; }

        /// <summary>
        /// 退款总积分
        /// </summary>
        public decimal ReturnBonus { get; set; }

        /// <summary>
        /// 退款原因
        /// </summary>
        public string ReturnReason { get; set; }

        /// <summary>
        /// 退款说明
        /// </summary>
        public string ReturnNote { get; set; }

        /// <summary>
        /// 驳回原因
        /// </summary>
        public string RejectReason { get; set; }

        /// <summary>
        /// 审批时间
        /// </summary>
        public DateTime ApplyTime { get; set; }


        /// <summary>
        /// 审核时间
        /// </summary>
        public DateTime? CheckTime { get; set; }

        /// <summary>
        /// 退款状态
        /// </summary>
        public BCReturnStatus ReturnStatus { get; set; }

        /// <summary>
        /// 退款完成时间
        /// </summary>
        public DateTime? CompleteTime { get; set; }

        /// <summary>
        /// 取消时间
        /// </summary>
        public DateTime? CancelTime { get; set; }

        /// <summary>
        /// 支付方式 关联批量订单PayType
        /// </summary>
        public PayType PayType { get; set; }
    }
}
