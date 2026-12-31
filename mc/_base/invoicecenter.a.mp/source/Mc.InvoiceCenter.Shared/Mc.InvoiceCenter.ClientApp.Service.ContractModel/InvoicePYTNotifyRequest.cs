using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.ClientApp.Service.ContractModel
{
    public class InvoicePYTNotifyRequest
    {
        public InvoiceMain invoiceMain { get; set; }
    }

    public class InvoicePYTCancelRequest
    {
        public List<InvoiceMainCancel> main { get; set; }
    }

    public class InvoiceMainCancel
    {
        /// <summary>
        /// 业务单号
        /// </summary>
        public string salesbillNo { get; set; }

        /// <summary>
        /// 操作备注
        /// </summary>
        public string processRemark { get; set; }
    }

    public class InvoiceMain
    {
        public string abandonFlag { get; set; }
        public object amountWithTax { get; set; }
        public object amountWithoutTax { get; set; }
        public object batchNo { get; set; }
        public string billType { get; set; }
        public string businessBillType { get; set; }
        public string cashierName { get; set; }
        public object channel { get; set; }
        public string checkCode { get; set; }
        public string checkerName { get; set; }
        public string cipherText { get; set; }
        public string cipherTextTwoCode { get; set; }
        public object createTime { get; set; }
        public string createUserId { get; set; }
        public string createUserName { get; set; }
        public string customerNo { get; set; }
        public object deposeTime { get; set; }
        public string deposeUserId { get; set; }
        public string deposeUserName { get; set; }
        public string diskNo { get; set; }
        public string electronicSignature { get; set; }
        public string handleRemark { get; set; }
        public string handleStatus { get; set; }
        public string identifyStatus { get; set; }
        public object imageUrl { get; set; }

        /// <summary>
        /// 发票代码
        /// </summary>
        public string invoiceCode { get; set; }

        /// <summary>
        /// 红蓝标识 1-蓝票 2-红票 3-红冲票
        /// </summary>
        public string invoiceColor { get; set; }
        public string invoiceFrom { get; set; }
        public object invoiceKind { get; set; }
        /// <summary>
        /// 发票号码
        /// </summary>
        public string invoiceNo { get; set; }
        public string invoiceOrigin { get; set; }
        public string invoiceType { get; set; }
        public string invoiceUrl { get; set; }
        public string invoicerName { get; set; }
        public string lockFlag { get; set; }
        public string machineCode { get; set; }
        public string makeOutUnitCode { get; set; }
        public string makeOutUnitName { get; set; }
        public string makingReason { get; set; }
        public string ofdPath { get; set; }
        public string originInvoiceCode { get; set; }
        public string originInvoiceNo { get; set; }
        public object outBatchNo { get; set; }
        public string outCheckStatus { get; set; }
        public string outLockConfig { get; set; }

        /// <summary>
        /// 开票日期
        /// </summary>
        public string paperDrewDate { get; set; }
        public string paymentStatus { get; set; }
        /// <summary>
        /// pdf路径
        /// </summary>
        public string pdfPath { get; set; }
        public object preInvoiceId { get; set; }
        public object printContentFlag { get; set; }
        public string printStatus { get; set; }
        public string purchaserAddrTel { get; set; }
        public string purchaserAddress { get; set; }
        public string purchaserBankAccount { get; set; }
        public string purchaserBankInfo { get; set; }
        public string purchaserBankName { get; set; }
        public object purchaserGroupId { get; set; }
        public object purchaserId { get; set; }
        public string purchaserName { get; set; }
        public string purchaserNo { get; set; }
        public string purchaserTaxNo { get; set; }
        public string purchaserTel { get; set; }
        public object purchaserTenantId { get; set; }
        public string receiveUserEmail { get; set; }
        public int redFlag { get; set; }
        public string redNotificationNo { get; set; }
        public object redStatus { get; set; }
        public object redTime { get; set; }
        public string redUserId { get; set; }
        public string redUserName { get; set; }
        public string remark { get; set; }
        public string retreatStatus { get; set; }
        public string salesbillId { get; set; }

        /// <summary>
        /// 业务单号
        /// </summary>
        public string salesbillNo { get; set; }
        public string sellerAddrTel { get; set; }
        public string sellerAddress { get; set; }
        public string sellerBankAccount { get; set; }
        public string sellerBankInfo { get; set; }
        public string sellerBankName { get; set; }
        public string sellerCode { get; set; }
        public object sellerGroupId { get; set; }
        public object sellerId { get; set; }
        public string sellerName { get; set; }
        public string sellerNo { get; set; }
        public string sellerTaxNo { get; set; }
        public string sellerTel { get; set; }
        public object sellerTenantId { get; set; }
        public string specialInvoiceFlag { get; set; }

        /// <summary>
        /// 发票状态 1-正常
        /// </summary>
        public int status { get; set; }
        public object sysOrgId { get; set; }
        public string systemOrig { get; set; }
        public object taxAmount { get; set; }
        public object taxInvoiceSource { get; set; }
        public string taxRate { get; set; }
        public object updateTime { get; set; }
        public string updateUserId { get; set; }
        public string updateUserName { get; set; }
        public object vehicle { get; set; }
        public object veriStatus { get; set; }
        public string virtualFlag { get; set; }
        public object xmlUrl { get; set; }
        public string allElectricInvoiceNo { get; set; }
    }
}
