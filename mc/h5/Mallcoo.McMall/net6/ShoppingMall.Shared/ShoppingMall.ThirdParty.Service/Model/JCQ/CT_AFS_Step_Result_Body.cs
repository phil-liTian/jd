using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.JCQ
{
    public class CT_AFS_Step_Result_Body
    {
        /// <summary>
        /// 京东服务单号
        /// </summary>
        public long afsServiceId { get; set; }

        /// <summary>
        ///服务单状态。stepType(APPLY) APPLY：创建；stepType(AUDIT) AUDIT_FAIL：审核不通过 CANCEL：审核取消 COMPENSATE_BALANCE：直赔余额
        ///OA_COMPENSATION：直赔商品 PICKWARE_SEND：客户发货 POP_REISSUE：POP补发商品 REFUND_NO_RETURN：退款不退货 
        ///OA_COMPENSATION_NEWORDER：直赔商品生成新订单；stepType(RECEIVED) AFS_RECV_PRODUCT：收到商品；stepType(PROCESS) OA_REWORK：返修换新
        ///RETURN：原返 RETURN_CANCEL：原返取消 FORCECOMPLETE：强制关单 OA_REWORK_NEWORDER：换修换新生成新订单 POP_UNDERLINENEWORDER：pop线下换新
        ///REFUND_APPLY：退款申请；stepType(CONFIRM) CUSTOMER_CONFIRM：待用户确认 REFUND：退款；stepType(COMPLETE) 
        ///CUSTOMER_COMPLETE：用户点击已解决；
        /// </summary>
        public string afsResultType { get; set; }

        /// <summary>
        /// 处理环节（APPLY：申请 AUDIT：审核 RECEIVED：收货 PROCESS：处理 CONFIRM：确认 COMPLETE：用户点击已解决）
        /// </summary>
        public string stepType { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        public string operationDate { get; set; }

        /// <summary>
        /// 京东订单号
        /// </summary>
        public long orderId { get; set; }
    }
}
