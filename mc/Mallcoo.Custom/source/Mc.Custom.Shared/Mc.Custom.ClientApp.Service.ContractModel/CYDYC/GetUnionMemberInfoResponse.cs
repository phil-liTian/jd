using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.CYDYC
{
    public class GetUnionMemberInfoResponse : ResponseModel<UnionMemberInfo>
    {

    }
    public class UnionMemberInfo
    {
        public long result_code { get; set; }
        public string result_msg { get; set; }
        public UnionMemberInfoData data { get; set; }
    }
    public class UnionMemberInfoData
    {
        public string cid { get; set; }
        public string accountNo { get; set; }
        public string cardNo { get; set; }
        public string mobile { get; set; }
        public string name { get; set; }
        public string sex { get; set; }
        public string email { get; set; }
        public string birthDay { get; set; }
        public string grade { get; set; }
        public decimal currentBonus { get; set; }
        public string active { get; set; }
        public string issueStore { get; set; }
        public string issueType { get; set; }
        public string attachedId { get; set; }
        public int balance { get; set; }
        public int accumulateScore { get; set; }
        public int scoreBalance { get; set; }
        public int promoBalance { get; set; }
        public int? validated { get; set; }
        public int? superCard { get; set; }
        public string paymentCardExpiredDate { get; set; }
    }
}
