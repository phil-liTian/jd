using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class AgreementQueryModel
    {
        /// <summary>
        /// 代扣状态
        /// </summary>
        public bool AgreementStatus { get; set; }

        /// <summary>
        /// 开通代扣的地址
        /// </summary>
        public string AgreementUrl { get; set; }
    }

    public class AgreementQueryRequest : RequestModel,ISearchKey
    {
        public long mallID { get; set; }

        public string car_number { get; set; }

        public string GetSearchKey()
        {
            return $"{mallID}_{car_number}";
        }
    }

    public class AgreementQueryResponse : ResponseModel<AgreementQueryModel>
    {

    }

    public class ALiPaymentRequest : RequestModel, ISearchKey
    {
        public long mallID { get; set; }

        public string parking_id { get; set; }

        public string car_number { get; set; }

        public string serial_no { get; set; }

        public DateTime payment_time { get; set; }

        public int payment_free_minutes { get; set; }

        public string GetSearchKey()
        {
            return $"{mallID}_{car_number}";
        }
    }

}