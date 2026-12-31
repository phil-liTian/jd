using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Custom.YOD.VO
{
    /// <summary>
    /// 获取批量定制单 发票信息
    /// </summary>
    public class YODGetBatchOrderInvoiceVO
    {
        /// <summary>
        /// 批量定制单ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 批量定制单单号
        /// </summary>
        public string BatchOrderNo { get; set; }

        /// <summary>
        /// 批量定制商品集合
        /// </summary>
        public List<BatchSkuListSpec> BatchSkuListSpecList { get; set; }

        /// <summary>
        /// 发票信息
        /// </summary>
        public InvoiceDto Invoice { get; set; }

        /// <summary>
        /// 发票总金额
        /// </summary>
        public decimal InvoiceTotalAmount { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public YODGetBatchOrderInvoiceVO()
        {
            Invoice = new InvoiceDto();
            BatchSkuListSpecList = new List<BatchSkuListSpec>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="batchOrderNo"></param>
        /// <param name="invoiceTotalAmount"></param>
        public YODGetBatchOrderInvoiceVO(long id, string batchOrderNo, decimal invoiceTotalAmount)
        {
            ID = id;
            BatchOrderNo = batchOrderNo;
            InvoiceTotalAmount = invoiceTotalAmount;
            Invoice = new InvoiceDto();
            BatchSkuListSpecList = new List<BatchSkuListSpec>();
        }
    }

    /// <summary>
    /// 批量订单开票内容
    /// </summary>
    public class BatchSkuListSpec
    {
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
        /// 该商品对应的默认封面图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 实际单价    
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 发票总金额
        /// </summary>
        public decimal InvoiceTotalAmount { get; set; }

        /// <summary>
        /// 发票商品数量
        /// </summary>
        public int InvoiceQuantity { get; set; }
    }
}
