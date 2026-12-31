using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HL
{
    public class GetRewardDetailTypeRequest : RequestModel
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public int PhoneCountryCode { get; set; } = 86;//国家电话代码
        public string MobileNumber { get; set; }

        public long PageIndex { get; set; }
        public long PageSize { get; set; }
    }



    public class GetRewardDetailTypeResponse : ResponseModel<GetRewardDetailTypeModel>
    {

    }

    public class GetRewardDetailTypeModel
    {
        public int RecordCount { get; set; }
        public List<RewardDetailTypeList> RewardDetailTypeList { get; set; }
        public int ReturnCode { get; set; }
        public string ReturnMessage { get; set; }
        public string ReturnTime { get; set; }
    }

    public class RewardDetailTypeList
    {
        public string RewardDetailTypeName { get; set; }

    }


    public class GetTransactionDetailRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public string TransactionCode { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }

    }



    public class GetTransactionDetailResponse : ResponseModel<GetTransactionDetailModel>
    {

    }

    public class GetTransactionDetailModel
    {
        /// <summary>
        /// 交易记录编号
        /// </summary>
        public string TransactionCode { get; set; }

        /// <summary>
        /// 消费日期，格式：yyyy-MM-dd
        /// </summary>
        public string TransactionDate { get; set; }

        /// <summary>
        /// 消费金额
        /// </summary>
        public decimal TransactionAmount { get; set; }

        /// <summary>
        /// 商户名称，交易记录对应的商户名称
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
        /// 状态，参考Status选项字典
        /// 100000000	审批通过
        /// 100000001	待审批
        /// 100000002	已退货
        /// 100000003	已作废
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 来源，参考Source选项字典
        /// 100000000	CS Portal
        /// 100000001	Mallcoo
        /// 100000002	SmartPost
        /// </summary>
        public int Source { get; set; }

        /// <summary>
        /// 录入方式，参考下方字典
        /// 100000000	手动录入
        /// 100000001	扫码录入
        /// 100000002	微信录入
        /// 100000003	OCR录入
        /// </summary>
        public int InputMethod { get; set; }

        /// <summary>
        /// 录入日期	string	格式：yyyy-MM-dd
        /// </summary>
        public string InputDate { get; set; }

        /// <summary>
        ///  审批日期 string 格式：yyyy-MM-dd
        /// </summary>
        public string ApproveDate { get; set; }
        /// <summary>
        /// 拒绝原因
        /// </summary>
        public string RejectReason { get; set; }

        /// <summary>
        /// 商场名称，商场的编号，参考3.1.1.商场
        /// </summary>
        public string BusinessUnit { get; set; }

        /// <summary>
        /// 小票Url
        /// </summary>
        public string TicketPictureCode { get; set; }

        /// <summary>
        /// 返回代码，操作成功返回值为0，否则返回错误代码
        /// </summary>
        public int ReturnCode { get; set; }

        /// <summary>
        /// 返回信息，操作失败时返回错误信息
        /// </summary>
        public string ReturnMessage { get; set; }

        /// <summary>
        /// 返回时间，操作完成的时间，格式：yyyy-MM-dd HH:mm:ss
        /// </summary>
        public string ReturnTime { get; set; }
    }

}
