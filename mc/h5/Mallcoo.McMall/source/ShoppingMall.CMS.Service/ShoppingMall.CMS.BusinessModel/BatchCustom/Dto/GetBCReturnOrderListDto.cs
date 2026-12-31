using Mallcoo.Lib.Enum;
using ShoppingMall.Enum;
using ShoppingMall.Enum.BatchCustom;
using System;
using System.Collections.Generic;

namespace ShoppingMall.CMS.BusinessModel.BatchCustom.Dto
{

    /// <summary>
    /// 退款列表
    /// </summary>
    public class GetBCReturnOrderListDto
    {
        /// <summary>
        /// id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }


        /// <summary>
        /// 退款单号
        /// </summary>
        public string ReturnOrderNo { get; set; }

        /// <summary>
        /// 退单状态
        /// </summary>
        public BCReturnStatus ReturnOrderStatus { get; set; }


        private string _ReturnOrderStatusDesc;

        /// <summary>
        /// 退单状态描述
        /// </summary>
        public string ReturnOrderStatusDesc
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_ReturnOrderStatusDesc))
                {
                    return _ReturnOrderStatusDesc;
                }
                return this.ReturnOrderStatus.GetDescription();
            }
            set
            {
                _ReturnOrderStatusDesc = value;
            }
        }

        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType PayType { get; set; }

        private string _PayTypeDesc;

        /// <summary>
        /// 支付方式描述
        /// </summary>
        public string PayTypeDesc
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_PayTypeDesc))
                {
                    return _PayTypeDesc;
                }
                return this.PayType.GetDescription();
            }
            set
            {
                _PayTypeDesc = value;
            }
        }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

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
        /// 订单明细信息
        /// </summary>
        public List<BCReturnOrderProductDto> ProductList { get; set; }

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

    /// <summary>
    /// 退单商品详情
    /// </summary>
    public class BCReturnOrderProductDto {
        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// sku名称
        /// </summary>
        public string SkuName { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Quantity { get; set; }


        /// <summary>
        /// 数量
        /// </summary>
        public Decimal SumPrice { get; set; }

        /// <summary>
        /// 订单实付
        /// </summary>
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// 订单积分
        /// </summary>
        public decimal TotalPoints { get; set; }

        /// <summary>
        /// 实退酒币
        /// </summary>
        public decimal BackPoints { get; set; }

        /// <summary>
        /// 实退金额
        /// </summary>
        public decimal BackPrice { get; set; }
    }
}
