using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Custom.YOD.VO
{
    /// <summary>
    /// 获取订单列表
    /// </summary>
    public class CustomOrderListVO
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 订单流水号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单交易ID（支付用）
        /// </summary>
        public long OrderTradeID { get; set; }

        /// <summary>
        /// 发货方式  1 物流  2 寄存
        /// </summary>
        public CDeliverTypeEnum DeliverType { get; set; }

        /// <summary>
        /// 订单总金额
        /// </summary>
        public double TotalPrice { get; set; }

        /// <summary>
        /// 订单总积分
        /// </summary>
        public double TotalPoints { get; set; }

        /// <summary>
        /// 订单总金额-退款金额
        /// </summary>
        public double SubTotalPrice { get; set; }

        /// <summary>
        /// 订单总积分-退款积分
        /// </summary>
        public double SubTotalPoints { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public COrderStatus COrderStatus { get; set; }

        /// <summary>
        /// 订单状态名称
        /// </summary>
        public string OrderStatusName { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        public DateTime OrderTime { get; set; }


        /// <summary>
        /// 订单明细集合
        /// </summary>
        public List<CustomOrderDetailListVO> OrderDetailList { get; set; }


        /// <summary>
        /// 发票信息
        /// </summary>
        public InvoiceDto Invoice { get; set; }
    }

    /// <summary>
    /// 定制订单列表 订单详情Model
    /// </summary>
    public class CustomOrderDetailListVO
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商品预览效果图 ID
        /// </summary>
        public long PreProductID { get; set; }

        /// <summary>
        /// 订单总金额
        /// </summary>
        public double TotalPrice { get; set; }

        /// <summary>
        /// 订单总积分
        /// </summary>
        public double TotalPoints { get; set; }

        /// <summary>
        /// 订单总金额-退款金额
        /// </summary>
        public double SubTotalPrice { get; set; }

        /// <summary>
        /// 订单总积分-退款积分
        /// </summary>
        public double SubTotalPoints { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }


        /// <summary>
        /// 属性值Ids | 2,3
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 属性值名称 | 红色,170
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 属性1名称
        /// </summary>
        public string Property1ValueName { get; set; }

        /// <summary>
        /// 属性2名称
        /// </summary>
        public string Property2ValueName { get; set; }

        /// <summary>
        /// 数量 Quantity 
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 商品实际售卖单价
        /// </summary>
        public double SalePrice { get; set; }

        /// <summary>
        /// 明细状态
        /// </summary>
        public COrderDetailStatus COrderDetailStatus { get; set; }

        /// <summary>
        /// 该商品对应的默认封面图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 酒标名称
        /// </summary>
        public string WinesLabelName { get; set; }


    }

    /// <summary>
    /// 发票信息
    /// </summary>
    public class InvoiceDto
    {
        /// <summary>
        /// 是否有发票信息
        /// </summary>
        public bool HaveInvoice { get; set; }
        /// <summary>
        /// 发票抬头
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 抬头类型  1 个人 2 公司
        /// </summary>
        public InvoiceTitleType TitleType { get; set; }

        /// <summary>
        /// 发票类型
        /// </summary>
        public InvoiceIssuedType InvoiceType { get; set; }

        /// <summary>
        /// 发票内容
        /// </summary>
        public string InvoiceContent { get; set; }

        /// <summary>
        /// 税号
        /// </summary>
        public string TaxNO { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 邮寄地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 收货人
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 收货人电话
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 企业地址
        /// </summary>
        public string CompanyAddress { get; set; }

        /// <summary>
        /// 企业电话
        /// </summary>
        public string CompanyMobile { get; set; }

        /// <summary>
        /// 开户银行
        /// </summary>
        public string CompanyBank { get; set; }

        /// <summary>
        /// 银行账户
        /// </summary>
        public string BackAccount { get; set; }

    }
}
