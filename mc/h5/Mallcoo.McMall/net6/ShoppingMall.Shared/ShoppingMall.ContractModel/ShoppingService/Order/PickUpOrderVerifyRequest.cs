using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ShoppingService.Order
{
    /// <summary>
    /// 提货码核销
    /// </summary>
    public class PickUpOrderVerifyRequest : BaseRequest
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 待核销商品
        /// </summary>
        public List<VerifyProductMv> VerifyProducts { get; set; }

        /// <summary>
        /// 操作账号id
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string Operator { get; set; }
    }

    public class VerifyProductMv
    {

        /// <summary>
        /// 订单商品ID
        /// </summary>
        public long OrderProductId { get; set; }

        /// <summary>
        /// 核销数量
        /// </summary>
        public int Quantity { get; set; }
    }

    public class OrderPickUpDetailM
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品编码
        /// </summary>
        public string ProductCode { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品Sku编码
        /// </summary>
        public string ProductSpecCode { get; set; }

        /// <summary>
        /// 属性值名称 | 红色,170
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 销售价；最终售卖的单价
        /// </summary>
        public decimal SalePrice { get; set; }

        /// <summary>
        /// 销售积分：最终售卖的积分
        /// </summary>
        public decimal Points { get; set; }

        /// <summary>
        /// 实际购买数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 退款数量
        /// </summary>
        public int BackQuantity { get; set; }


        /// <summary>
        /// 明细订单状态
        /// </summary>
        public OrderDetailStatus OrderDetailStatus { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单处理状态
        /// </summary>
        public OrderProcessState OrderProcessState { get; set; }


        /// <summary>
        /// 是否已退款
        /// </summary>
        public bool IsRefund { get; set; }

        /// <summary>
        /// 是否退款中    
        /// true： 不可以退款
        /// false: 可以退款
        /// </summary>
        public bool IsRefunding { get; set; }

        /// <summary>
        /// 是否全额退款
        /// </summary>
        public bool IsAllRefund { get; set; }

        /// <summary>
        /// 商品默认图片
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 自提地点
        /// </summary>
        public string PickUpAddress { get; set; }
        /// <summary>
        /// 自提状态
        /// </summary>
        public PickUpStatusEnum PickUpStatus { get; set; }
        /// <summary>
        /// 自提状态 描述
        /// </summary>
        public string PickUpStatusDesc { get; set; }
        /// <summary>
        /// 自提过期时间
        /// </summary>
        public string PickUpExpireDate { get; set; }

        /// <summary>
        /// 可提货数量
        /// </summary>
        public int PickUpQuantity { get; set; }

        /// <summary>
        ///  1 显示开始提货倒计时（距提货开始时间） 2 显示结束提货结束倒计时（距提货结束时间） 3、不需要展示
        /// </summary>
        public int TimeShowType { get; set; }

        /// <summary>
        /// 提货开始时间
        /// </summary>
        public string PickUpStartDate { get; set; }


        /// <summary>
        /// 提货结果状态 10|成功  11|已核销完重复验证 12|提货超时 13|验证数量超过待验证数量 14|提货时间未到，不能提货 15|无可提货数量
        /// </summary>
        public int PickUpResult { get; set; }
    }

    public class OrderPickUpResult
    {
        /// <summary>
        /// 订单商品ID
        /// </summary>
        public long OrderProductId { get; set; }

        /// <summary>
        /// 商品编码
        /// </summary>
        public string ProductCode { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品Sku编码
        /// </summary>
        public string ProductSpecCode { get; set; }

        /// <summary>
        /// 属性值名称 | 红色,170
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 自提数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 商品默认图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 自提结果描述
        /// </summary>
        public string PickUpResultDesc { get; set; }



        /// <summary>
        /// 提货结果状态 10|成功  11|已核销完重复验证 12|提货超时 13|验证数量超过待验证数量 14|提货时间未到，不能提货 15|无可提货数量
        /// </summary>
        public int PickUpResult { get; set; }

    }
}
