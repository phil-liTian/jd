using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.ClientApp.Service.ContractModel
{
	public class Detail
	{
		public double? amount { get; set; }
		public string billSourceId { get; set; }
		public string goodsName { get; set; }
		public double? includeTaxAmount { get; set; }
		public string includeTaxPrice { get; set; }
		public double? lineProperty { get; set; }

		public double? price { get; set; }
		public string privilegeContent { get; set; }
		public double? privilegeFlag { get; set; }
		public string quantity { get; set; }
		public string revenueCode { get; set; }
		public string revenueName { get; set; }
		public double? seq { get; set; }
		public string specification { get; set; }
		public double taxAmount { get; set; }
		public string taxRate { get; set; }
		public string units { get; set; }
		public string zeroTaxRateFlag { get; set; }
	}
	public class InvoiceDetailJDC
	{
		public string abolishReason { get; set; }
		public string batch { get; set; }
		public string billNo { get; set; }
		public string buyerAddressAndTel { get; set; }
		public string buyerBankAndAccount { get; set; }
		public string buyerName { get; set; }
		public double? buyerProperty { get; set; }
		public string buyerRecipientMail { get; set; }
		public string buyerRecipientPhone { get; set; }
		public string buyerTaxpayerId { get; set; }
		public string canceler { get; set; }
		public double? deduction { get; set; }
		public string deviceNo { get; set; }
		public string drawer { get; set; }
		public string payee { get; set; }
		public string reviewer { get; set; }
		public double includeTaxAmount { get; set; }
		public string totalAmount { get; set; }
		public string totalTaxAmount { get; set; }
		public string includeTaxFlag { get; set; }
		public string inventoryMark { get; set; }
		public string invoiceCode { get; set; }
		public string invoiceNum { get; set; }
		public string invoiceStatus { get; set; }
		public string invoiceDate { get; set; }
		public List<Detail> invoiceDetai { get; set; }
		public string invoiceFileUrl { get; set; }
		public string invoiceImageUrl { get; set; }
		public double? invoiceProperty { get; set; }
		public string invoiceType { get; set; }
		public string orderNo { get; set; }
		public string originalInvoiceCode { get; set; }
		public string originalInvoiceNumber { get; set; }
		public string originalInvoiceStatus { get; set; }
		public string originalIssueTime { get; set; }
		public string printFlag { get; set; }
		public string redInfoBillNo { get; set; }
		public string remark { get; set; }
		public string sellerAddressAndTel { get; set; }
		public string sellerBankAndAccount { get; set; }
		public string sellerName { get; set; }
		public string sellerTaxpayerId { get; set; }
		public string serialNo { get; set; }
		public string systemSource { get; set; }
		public string taxedType { get; set; }
		public string terminalNo { get; set; }
		public string checkCode { get; set; }
		public string skm { get; set; }
	}
	public class InvoiceJDCNotify : RequestModel
	{
		/// <summary>
		/// 业务编码，开票回调是INVOICE.OPEN，作废回调是INVOICE.CANCEL，红冲回调是INVOICE.RED
		/// </summary>
		public string interfaceCode { get; set; }
		/// <summary>
		/// 0-成功 9999-失败
		/// </summary>
		public string returnCode { get; set; }
		/// <summary>
		/// 开票失败原因，成功返回 success
		/// </summary>
		public string returnMsg { get; set; }
		/// <summary>
		/// 需要把data里面的base64字符串解密
		/// </summary>
		public string data { get; set; }
		private InvoiceDetailJDC _data;
		public InvoiceDetailJDC Data
		{
			get
			{
				if (_data == null)
				{
					_data = Newtonsoft.Json.JsonConvert.DeserializeObject<InvoiceDetailJDC>(Encoding.UTF8.GetString(Convert.FromBase64String(data)));
				}
				return _data;

			}
		}
	}



	public class InvoiceJDCNotifyResp
	{
		public string message { get; set; }
		public string errorCode { get; set; }
		public bool success { get; set; }
	}

	public class InvoicePYTNotifyResponse {
        public string message { get; set; }
        public string code { get; set; }
    }

}

