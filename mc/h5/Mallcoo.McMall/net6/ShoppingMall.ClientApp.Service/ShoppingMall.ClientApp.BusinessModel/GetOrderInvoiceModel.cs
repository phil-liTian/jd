using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    /// <summary>
    /// 获取订单开票相关信息
    /// </summary>
    public class GetOrderInvoiceModel
    {
        /// <summary>
        /// 开票总金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 开票类型
        /// </summary>
        public string InvoiceType { get; set; }

        /// <summary>
        /// 发票内容
        /// </summary>
        public string InvoiceConent { get; set; }

        /// <summary>
        /// 发票抬头
        /// </summary>
        public string InvoiceTitle { get; set; }

        /// <summary>
        /// 申请时间
        /// </summary>
        public string ApplyTime { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public string OrderStatus { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        public string OrderTime { get; set; }

        public List<ProductDto> Products { get; set; }


        /// <summary>
        /// 联系电话
        /// </summary>
        public string ContactNum { get; set; }

        /// <summary>
        /// 税号
        /// </summary>
        public string TaxNo { get; set; }

        /// <summary>
        /// 企业地址
        /// </summary>

        public string CompanyAddress { get; set; }

        /// <summary>
        /// 企业电话
        /// </summary>
        public string CompanyMobile { get; set; }


        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }


        /// <summary>
        /// 开票状态  1 开票申请中  10 开票成功 20 开票失败
        /// </summary>
        public InvoiceStatusEnum InvoiceStatus { get; set; }


        /// <summary>
        /// 开票失败原因
        /// </summary>
        public string InvoiceFailMsg { get; set; }


        /// <summary>
        /// 是否支持开增值税发票
        /// </summary>
        public bool SupportVATInvoice { get; set; }

        /// <summary>
        /// 不支持开增值税发票提示
        /// </summary>
        public string VATInvoiceTips { get; set; }

        /// <summary>
        /// 开票商品明细
        /// </summary>
        public GetOrderInvoiceModel() {
            Products = new List<ProductDto>();
        }
    }

    /// <summary>
    /// 发票商品明细
    /// </summary>
    public class ProductDto
    {

        public long ProductId { get; set; }
        /// <summary>
        /// 商品信息
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商品规格
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 单价
        /// </summary>
        public string UnitPrice { get; set; }

        /// <summary>
        /// 购买数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        ///商品图片
        /// </summary>
        public string Photo { get; set; }
    }
}
