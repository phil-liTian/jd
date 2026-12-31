using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HL
{
    public class GetTransactionHistoryResponse : BaseResponse<GetTransactionHistoryData>
    {

    }

    public class GetTransactionHistoryData : BaseResponseDate
    {
        public int RecordCount { get; set; }
        public List<TransactionRecordModel> TransactionRecords { get; set; }
    }

    public class TransactionRecordModel
    {
        /// <summary>
        /// 交易记录编号
        /// </summary>
        public string TransactionCode { get; set; }
        /// <summary>
        /// 消费日期
        /// </summary>
        public string TransactionDate { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public decimal TransactionAmount { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string TenantName { get; set; }
        /// <summary>
        /// 商户编号
        /// </summary>
        public string TenantCode { get; set; }
        /// <summary>
        /// 小票编号
        /// </summary>
        public string ReceiptNo { get; set; }
        /// <summary>
        /// 发票编号
        /// </summary>
        public string InvoiceNo { get; set; }
        /// <summary>
        /// 100000000:审批通过,
        /// 100000001:待审批,
        /// 100000002:已退货,
        /// 100000003:已作废
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 100000000:CS Portal
        /// 100000001:Mallcoo
        /// </summary>
        public int Source { get; set; }
    }
}
