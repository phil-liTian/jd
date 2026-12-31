
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class PayOrderSPModel
    {
        public long oid { get; set; }

        public string no { get; set; }

        public string sn { get; set; }

        public string ct { get; set; }

        public string n { get; set; }

        public string p { get; set; }

        public string tn { get; set; }

        public string url { get; set; }

        public string appId { get; set; }

        public string nonceStr { get; set; }

        public string timeStamp { get; set; }

        public string package { get; set; }

        public string paySign { get; set; }

        public string pf { get; set; }

        public bool success { get; set; }
    }

    public class PayOrderSPRequest : RequestModel, ISearchKey
    {
        public long mid { get; set; }

        public long m { get; set; }

        public long pid { get; set; }

        public int pt { get; set; }

        public string cph { get; set; }

        public string barcode { get; set; }

        public string couponId { get; set; }

        public bool isUseBonus { get; set; }

        public bool isUseMallAllowance { get; set; }

        public string curl { get; set; }

        public string murl { get; set; }

        public string openid { get; set; }

        public string resultURL { get; set; }

        public long poid { get; set; }

        public double chooseBonus { get; set; }

        public bool isUseVipRights { get; set; }

        public string GetSearchKey()
        {
            return $"{mid}";
        }
    }

    [DataContract]
    public class PayOrderSPResponse : ResponseModel<PayOrderSPModel>
    {
        [DataMember(Name = "_e")]
        public string Message1 { get; set; }
    }
}
