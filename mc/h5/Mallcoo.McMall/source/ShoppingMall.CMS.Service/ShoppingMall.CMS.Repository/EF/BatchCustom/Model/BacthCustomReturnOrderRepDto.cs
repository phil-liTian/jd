using Mallcoo.Lib.Enum;
using ShoppingMall.Enum.BatchCustom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.EF.BatchCustom.Model
{
    /// <summary>
    /// 获取退款列表
    /// </summary>
    public class BacthCustomReturnOrderRepDto
    {
        /// <summary>
        /// id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 退款单号
        /// </summary>
        public string ReturnOrderNo { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public BCReturnStatus ReturnOrderStatus { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType PayType { get; set; }

        /// <summary>
        /// 下单人
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 下单人手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        public DateTime OrderTime { get; set; }

        /// <summary>
        /// 申请时间
        /// </summary>
        public DateTime ApplyTime { get; set; }

        /// <summary>
        /// 审核时间
        /// </summary>
        public DateTime? CheckTime { get; set; }

        /// <summary>
        /// 退款完成时间
        /// </summary>
        public DateTime? CompleteTime { get; set; }

        /// <summary>
        /// 驳回时间
        /// </summary>
        public DateTime? RejectTime { get; set; }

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
    }

}
