using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.BatchCustom.Response
{
    /// <summary>
    /// 获取退款详情
    /// </summary>
    public class GetOrderRefundDetailDto
    {
        /// <summary>
        /// 批量下单ID
        /// </summary>
        public long BCOrderID { get; set; }

        /// <summary>
        /// 批量下单单号
        /// </summary>
        public string BCOrderNo { get; set; }

       /// <summary>
       /// 批量下单退单Id
       /// </summary>
        public long BCOrderRefundID { get; set; }

        /// <summary>
        /// 店铺名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 退单状态 1 申请中 2 审核通过 3 打款中 4 驳回 5 退款完成
        /// </summary>
        public int ReturnStatus { get; set; }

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
        /// 申请时间
        /// </summary>
        public DateTime ReturnTime { get; set; }
    }
}
