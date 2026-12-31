using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 退单（申请）
    /// </summary>
    public class ReturnOrder : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单明细ID
        /// </summary>
        public long OrderDetailID { get; set; }

        /// <summary>
        /// 退单订单明细ID
        /// </summary>
        public long ReturnOrderDetailID { get; set; }

        /// <summary>
        /// 退款单号
        /// </summary>
        public string RefundNo { get; set; }

        /// <summary>
        /// 第三方退款单号
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// UID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商铺ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 订单商品所属商场ID
        /// </summary>
        public long SourceMallID { get; set; }

        /// <summary>
        /// 订单商品所属商铺ID
        /// </summary>
        public long SourceShopID { get; set; }

        /// <summary>
        /// 商铺名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        ///  退款金额
        /// </summary>
        public decimal ReturnAmount { get; set; }

        /// <summary>
        /// 退还积分
        /// </summary>
        public decimal ReturnBonus { get; set; }

        /// <summary>
        /// 退款说明
        /// </summary>
        public string ReturnNote { get; set; }

        ///// <summary>
        ///// 退款图片（退款图片统一放到MongoDB的Photo表中存放）
        ///// </summary>
        public string ReturnPhoto { get; set; }

        /// <summary>
        /// 申请退款时间
        /// </summary>
        public DateTime ApplyReturnTime { get; set; }

        /// <summary>
        /// 审核退款时间
        /// </summary>
        public DateTime? CheckReturnTime { get; set; }

        /// <summary>
        /// 用户退货时间
        /// </summary>
        public DateTime? UserDeliveryTime { get; set; }

        /// <summary>
        /// 退款完成时间
        /// </summary>
        public DateTime? ReturnedTime { get; set; }

        /// <summary>
        /// 用户取消退款时间
        /// </summary>
        public DateTime? UserCancelTime { get; set; }

        /// <summary>
        /// 用户退货物流公司
        /// </summary>
        public string ECompany { get; set; }

        /// <summary>
        /// 用户退货快递单号
        /// </summary>
        public string ENumber { get; set; }

        /// <summary>
        /// 退款原因
        /// </summary>
        public string ReturnReason { get; set; }

        /// <summary>
        /// 驳回原因
        /// </summary>
        public string RejectReason { get; set; }

        /// <summary>
        /// 是否线下处理
        /// </summary>
        public bool IsOffline { get; set; }

        #region other

        /// <summary>
        /// 退单状态
        /// </summary>
        public ReturnOrderStatus ReturnOrderStatus { get; set; }

        /// <summary>
        /// 第三方退款状态
        /// </summary>
        public ThirdPartyReturnOrderStatus ThirdPartyReturnOrderStatus { get; set; }

        /// <summary>
        /// 退款失败原因（当ReturnOrderStatus = ReturnFail时可能有值）
        /// </summary>
        public string ReturnFailReason { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Mc.Mall.Enum.Status Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人姓名
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 退单类型，未受理未发货前是“申请退款|1”，发货后是“申请售后|2”
        /// </summary>
        public ReturnOrderType ReturnOrderType { get; set; }

        #endregion

        public ReturnOrder()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Mc.Mall.Enum.Status.Normal;
        }

        public void Valid()
        {
            if (!string.IsNullOrWhiteSpace(this.Updator) && this.Updator.Length > 128)
            {
                throw new Exception("更新人最大长度是128个字符");
            }
            if (!string.IsNullOrWhiteSpace(this.ReturnNote) && this.ReturnNote.Length > 255)
            {
                throw new Exception("更新人最大长度是255个字符");
            }
            if (!string.IsNullOrWhiteSpace(this.ReturnReason) && this.ReturnReason.Length > 255)
            {
                throw new Exception("更新人最大长度是255个字符");
            }
        }
    }
}
