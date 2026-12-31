using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class AgreementNotifyModel
    {
        public string agreement_status { get; set; }

        public string car_number { get; set; }

        public string update_time { get; set; }
    }

    public class AgreementNotifyRequest : RequestModel
    {
        public string service { get; set; }

        public string charset { get; set; }

        public string sign_type { get; set; }

        public string sign { get; set; }

        public string biz_content { get; set; }

        public string operate { get; set; }

        public string _request_path { get; set; }
    }

    [DataContract]
    public class AgreementNofifyResponse : ResponseModel
    {
        [DataMember(Name = "code")]
        public override int Code { get; set; }

        [DataMember(Name = "msg")]
        public override string Message { get; set; }

        [DataMember(Name = "sub_code")]
        public string SubCode { get; set; }

        [DataMember(Name = "sub_msg")]
        public string SubMessage { get; set; }

        /// <summary>
        /// 处理状态 success为成功 fail为失败
        /// </summary>
        [DataMember(Name = "econotify")]
        public string DealStatus { get; set; }
    }
}
